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
    public List<Tile> validMoves = new();
    public bool isMoving => validMoves.Count > 0;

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

    public void MoveUnit(Tile target){
        float h = transform.localPosition.y;
        
        currentTile.currentUnit = null;
        target.currentUnit = this;
        currentTile = target;
        transform.SetParent(target.transform);
        transform.localPosition = new Vector3(0, h, 0);

        if (target.isCorrupted)
            target.corr.ReqDestroy();
        
        clearMoves();
    }

    public void CheckMove(){
        foreach(Tile n in currentTile.neighbors){
            if (n.currentUnit != null){
                continue;
            }
            if (n.isCorrupted){
                if (n.corr.type.reqUnit == type && n.corr.level <= level)
                    validMoves.Add(n);
                    n.SetHighlighted(true);
            }
            else
                validMoves.Add(n);
        }

        // if(tiles.Count >0)
        //     return tiles;
        // else
        //     return null;
    }

    public void clearMoves(){
        foreach(Tile n in validMoves){
            n.SetHighlighted(false);
        }
        validMoves.Clear();
    }
}
