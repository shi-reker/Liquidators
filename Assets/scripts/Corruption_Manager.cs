using UnityEngine;
using System;
using System.Collections.Generic;

public class Corruption_Manager : MonoBehaviour{
    [SerializeField] World_Generator worldManager;
    [SerializeField] Corruption corrLayer;
    [SerializeField] Corrupt_Base[] possibleTypes;
    [NonSerialized] public List<Corruption> corrs = new();
    List<Corruption> borderCorrs = new();

    public void Setup(Tile tile){
        if (tile == null)
            return;
        
        SpawnCorruption(tile, possibleTypes[0]);
    }
    public void SpawnCorruption(Tile tile, Corrupt_Base corruptionType){
        if (tile == null || corruptionType == null || tile.isCorrupted)
            return;
        
        Corruption newCorruption = Instantiate(corrLayer, tile.transform);
        newCorruption.transform.localPosition = new Vector3(0, 0.14f, 0);
        newCorruption.type = corruptionType;
        newCorruption.Setup(tile, this);
        tile.corr = newCorruption;
        if (tile.resNode != null && tile != null)
            tile.resNode.ReqRegister(false);
        
        worldManager.corrupted.Add(tile);
        corrs.Add(newCorruption);
        DetectBorders();
    }
    public void DestroyCorruption(Tile tile){
        if (tile == null || tile.corr == null)
            return;
        
        var c = tile.corr;
        tile.corr = null;
        corrs.Remove(c);
        if (borderCorrs.Contains(c)) borderCorrs.Remove(c);
        Destroy(c.gameObject);
        
        worldManager.corrupted.Remove(tile);
        worldManager.clean.Add(tile);
        if (tile.resNode != null && tile != null)
            tile.resNode.ReqRegister(true); 
        
        DetectBorders();
    }

    public void Tick(){
        TickSpread();
    }

    public void DetectBorders(){
        foreach(Corruption c in corrs){
            if(c == null){
                if(borderCorrs.Contains(c))
                    borderCorrs.Remove(c);
                
                continue;
            }
            
            c.CheckCandidates();
            if (borderCorrs.Contains(c)){
                if (!c.isBorder)
                    borderCorrs.Remove(c);
            }
            else{
                if (c.isBorder)
                    borderCorrs.Add(c);
            }
        }
    }

    public void TickSpread(){
        foreach (Corruption c in borderCorrs.ToArray()){
            // skip anything that was destroyed earlier in this same loop
            if (c == null || c.currentTile.corr != c) continue;
            c.TrySpread();
        }
    }
}
