using UnityEngine;
using System.Collections.Generic;

public class Unit_Spawner : MonoBehaviour{

    [SerializeField] World_Generator worldManager;
    [SerializeField] Corruption_Manager corrManager;
    [SerializeField] Unit unit;
    [SerializeField] Unit_base[] possibleTypes;

    public List<Unit> units = new List<Unit>();

    public void Setup(Tile tile){
        if (tile == null)
            return;
        
        SpawnUnit(tile, possibleTypes[0]);

        int i = 0;
        while (i < 3){
            Tile staringTile = tile.neighbors[Random.Range(0, tile.neighbors.Length)];
            if (staringTile != null && staringTile.currentUnit == null){
                SpawnUnit(staringTile, possibleTypes[1]);
                i++;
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
}
