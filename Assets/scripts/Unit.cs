using UnityEngine;
using System.Collections.Generic;

public class Unit : MonoBehaviour{
    [SerializeField] public Unit_base type;
    public Tile currentTile;
    public int power;
    public int level;
    [System.NonSerialized] public Dictionary<Res_base.ResType, int> materialCosts;

    public void Setup(Tile tile, Unit_base unitType){
        currentTile = tile;
        power = unitType.power;
        level = 1;
        materialCosts = new Dictionary<Res_base.ResType, int>();
        foreach (Res_base.ResType res in unitType.materials){
            int id = System.Array.IndexOf(unitType.materials, res);
            materialCosts.Add(res, unitType.costs[id]);
        }
    }
}
