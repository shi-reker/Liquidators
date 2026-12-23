using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

public class Corruption : MonoBehaviour{
    [SerializeField] public Corrupt_Base type;
    public Tile currentTile;
    public Tile_base.TileType currentTileType;
    public int level;
    Corruption_Manager manager;
    Dictionary<Tile, int> spreadCandidates = new();

    public void Setup(Tile tile, Corruption_Manager m){
        SpriteRenderer texture = GetComponent<SpriteRenderer>();
        
        currentTile = tile;
        currentTileType = tile.center.type;
        level = type.level;
        manager = m;

        if (type.sprite != null){
            texture.sprite = type.sprite;
        }
        texture.color = type.tint;
    }

    private void FixedUpdate() {
        // TrySpread();
    }

    public void ReqDestroy(){
        manager.DestroyCorruption(currentTile);
    }

    public void TrySpread(){
        if (spreadCandidates.Count == 0) return;
        CheckCandidates();
        foreach(var (i, j) in spreadCandidates){
            spreadCandidates[i]++;
            if(spreadCandidates[i] >= 100){
                manager.SpawnCorruption(i, type);
                spreadCandidates.Remove(i);
            }
        }
    }

    void CheckCandidates(){
        foreach(Tile n in currentTile.neighbors){
            if (n == null || spreadCandidates.ContainsKey(n) || n.isCorrupted) continue;
            spreadCandidates.Add(n, 0);
        }
        foreach(var (key, val) in spreadCandidates){
            if (!currentTile.neighbors.Contains(key) || key.currentUnit != null){
                spreadCandidates.Remove(key);
            }
        }
    }
}
