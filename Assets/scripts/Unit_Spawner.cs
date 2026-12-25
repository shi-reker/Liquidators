using UnityEngine;
using System;
using System.Collections.Generic;

public class Unit_Spawner : MonoBehaviour{

    [SerializeField] World_Generator worldManager;
    [SerializeField] Resource_Manager resources;
    [SerializeField] Corruption_Manager corrManager;
    [SerializeField] Unit unit;
    [SerializeField] Unit_base[] possibleTypes;
    [SerializeField] SpawnPanel panel;
    [NonSerialized] public List<Unit> units = new();
    [NonSerialized] public List<Unit> nobles = new();
    Tile nobleTile;
    Unit_base pending;
    readonly List<Tile> validPlacements = new();
    readonly List<Tile> validMoves = new();

    public bool isPlacing => pending != null;
    public bool isMoving => validMoves.Count > 0 && !isPlacing;

    void Awake() => panel.UnitChosen += BeginPlacing;
    void OnDestroy() => panel.UnitChosen -= BeginPlacing;

    public void Setup(Tile tile){
        if (tile == null)
            return;
        
        SpawnUnit(tile, possibleTypes[0]);

        int a = 0;
        int b = 0;
        List<Tile> validNeighbors = new();
        foreach(Tile n in tile.neighbors){
            if (n != null){
                b++;
                validNeighbors.Add(n);
                if(b>3){
                    b = 3;
                    break;
                }
            }
        }
        while (a < b){
            Tile staringTile = validNeighbors[UnityEngine.Random.Range(0, b)];
            if (staringTile.currentUnit == null){
                SpawnUnit(staringTile, possibleTypes[1]);
                a++;
                // print(a);
            }
        }
    }

    public void Tick(){
        foreach(Unit u in nobles){
            u.TryHarvest();
        }
    }

    public void SpawnUnit(Tile tile, Unit_base unitType = null){
        if (unitType == null || tile == null)
            return;

        if (tile.isCorrupted){
            // print("tile is corr || no normal unit");
            if (unitType.type != Unit_base.UnitType.NOBLE)
                return;
            corrManager.DestroyCorruption(tile);
            foreach (Tile n in tile.neighbors){
                if (n != null && n.isCorrupted){
                    corrManager.DestroyCorruption(n);
                }
            }
        }
        
        Unit newUnit = Instantiate(unitType.model, tile.transform);
        newUnit.transform.localPosition = new Vector3(0, 0.13f, 0);
        newUnit.Setup(tile, unitType);
        if(newUnit.type == Unit_base.UnitType.NOBLE)
            newUnit.resManager = resources;
            nobles.Add(newUnit);
        
        units.Add(newUnit);
        tile.currentUnit = newUnit;
    }

    public void MoveUnit(Unit u, Tile target){
        if(!isMoving) return;

        float h = u.transform.localPosition.y;
        
        u.currentTile.currentUnit = null;
        target.currentUnit = u;
        u.currentTile = target;
        u.transform.SetParent(target.transform);
        u.transform.localPosition = new Vector3(0, h, 0);

        if (target.isCorrupted)
            target.corr.ReqDestroy();
        
        CheckMove(u);
    }

    public void OnUnitSelected(Unit u){
        if (u.type == Unit_base.UnitType.NOBLE){
            nobleTile = u.currentTile;
            panel.Show();
        }
        CheckMove(u);
    }

    public void OnUnitDeselected(){
        CancelPlacing();
        ClearMoves();
        panel.Hide();
    }

    void BeginPlacing(Unit_base type){
        ClearHighlights();
        pending = type;
        foreach (Tile n in nobleTile.neighbors){
            if (n != null && n.currentUnit == null && !n.isCorrupted){
                validPlacements.Add(n);
                n.SetHighlighted(true);
            }
        }
    }

    public void CheckMove(Unit u){
        ClearMoves();
        foreach (Tile n in u.currentTile.neighbors){
            if (n == null || n.currentUnit != null) continue;

            if (n.isCorrupted){
                if (n.corr != null && n.corr.type.reqUnit == u.type && n.corr.level <= u.level){
                    validMoves.Add(n);
                    n.SetHighlighted(true);
                }
            }
            else{
                validMoves.Add(n);
                n.SetHighlighted(true); // uncomment if you want free tiles highlighted too
            }
        }
    }

    public void OnTrySpawning(Tile t){
        if (t != null && validPlacements.Contains(t) && resources.TrySpend(pending)){
            SpawnUnit(t, pending);
        }
        CancelPlacing();
    }

    public void OnTryMoving(Unit u, Tile t){
        if (t != null && u != null && validMoves.Contains(t)){
            MoveUnit(u, t);
        }
    }

    public void CancelPlacing(){
        pending = null;
        ClearHighlights();
    }

    void ClearHighlights(){
        foreach (Tile t in validPlacements) t.SetHighlighted(false);
        validPlacements.Clear();
    }

    void ClearMoves(){
        foreach(Tile t in validMoves){
            t.SetHighlighted(false);
        }
        validMoves.Clear();
    }
}
