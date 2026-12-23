using UnityEngine;
using System;
using System.Collections.Generic;
using Unity.VisualScripting;
using System.Text.RegularExpressions;
using System.Linq.Expressions;

public class Unit : MonoBehaviour{
    [SerializeField] public Unit_base template;
    [NonSerialized] public Dictionary<Res_base.ResType, int> materialCosts = new();
    public Tile currentTile;
    public Unit_base.UnitType type;
    public int power;
    public int level;

    public void Setup(Tile tile, Unit_base unitType){
        template = unitType;
        currentTile = tile;
        type = unitType.type;
        power = unitType.power;
        level = 1;
        foreach (Res_base.ResType res in unitType.materials){
            int id = System.Array.IndexOf(unitType.materials, res);
            materialCosts.Add(res, unitType.costs[id]);
        }
    }
}
