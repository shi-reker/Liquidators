using UnityEngine;
using System.Collections.Generic;

public class Unit_Spawner : MonoBehaviour{

    [SerializeField] World_Generator worldManager;
    [SerializeField] Unit unit;
    [SerializeField] Unit_base[] possibleTypes;

    public List<Unit> units = new List<Unit>();

    public void Setup(Tile tile){
        if (tile == null)
            return;
        
        SpawnUnit(tile, possibleTypes[0]);
    }

    public void SpawnUnit(Tile tile, Unit_base unitType = null){
        if (unitType == null || tile == null)
            return;
        
        Unit newUnit = Instantiate(unitType.model, tile.transform);
        newUnit.transform.localPosition = new Vector3(0, 0.13f, 0);
        newUnit.currentTile = tile;
        units.Add(newUnit);
        tile.currentUnit = newUnit;
    }
}
