using UnityEngine;
using System.Collections.Generic;

public class Unit_Spawner : MonoBehaviour{

    [SerializeField] World_Generator worldManager;
    [SerializeField] Resource_Manager resources;
    [SerializeField] Corruption_Manager corrManager;
    [SerializeField] Unit unit;
    [SerializeField] Unit_base[] possibleTypes;
    [SerializeField] SpawnPanel panel;

    public List<Unit> units = new List<Unit>();
    Tile nobleTile;
    Unit_base pending;
    readonly List<Tile> valid = new();

    public bool IsPlacing => pending != null;

    void Awake() => panel.UnitChosen += BeginPlacing;
    void OnDestroy() => panel.UnitChosen -= BeginPlacing;

    public void Setup(Tile tile){
        if (tile == null)
            return;
        
        SpawnUnit(tile, possibleTypes[0]);

        int a = 0;
        int b = 3;
        if (tile.neighbors.Length < 3){
            b = tile.neighbors.Length;
        }
        while (a < b){
            Tile staringTile = tile.neighbors[Random.Range(0, tile.neighbors.Length)];
            if (staringTile != null && staringTile.currentUnit == null){
                SpawnUnit(staringTile, possibleTypes[1]);
                a++;
            }
        }
    }

    public void SpawnUnit(Tile tile, Unit_base unitType = null){
        if (unitType == null || tile == null)
            return;

        if (tile.isCorrupted){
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
        units.Add(newUnit);
        tile.currentUnit = newUnit;
    }

    public void OnUnitSelected(Unit u){
        if (u.type.type != Unit_base.UnitType.NOBLE) return;
        nobleTile = u.currentTile;
        panel.Show();
    }

    public void OnUnitDeselected(){
        CancelPlacing();
        panel.Hide();
    }

    void BeginPlacing(Unit_base type){
        ClearHighlights();
        pending = type;
        foreach (Tile n in nobleTile.neighbors){
            if (n != null && n.currentUnit == null && !n.isCorrupted){
                valid.Add(n);
                n.SetHighlighted(true);
            }
        }
    }

    public void OnTileClicked(Tile t){
        if (t != null && valid.Contains(t) && resources.TrySpend(pending)){
            SpawnUnit(t, pending);
        }
        CancelPlacing();
    }

    public void CancelPlacing(){
        pending = null;
        ClearHighlights();
    }

    void ClearHighlights(){
        foreach (Tile t in valid) t.SetHighlighted(false);
        valid.Clear();
    }
}
