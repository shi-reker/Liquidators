using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

public class Corruption : MonoBehaviour{
    [SerializeField] public Corrupt_Base type;
    public Tile currentTile;
    public Tile_base.TileType currentTileType;
    public int level;
    int spreadThreshold = 100;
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
        TrySpread();
    }

    public void ReqDestroy(){
        manager.DestroyCorruption(currentTile);
    }

    public void TrySpread(){
        CheckCandidates();
        if (spreadCandidates.Count == 0) return;

        foreach (Tile t in new List<Tile>(spreadCandidates.Keys)){
            spreadCandidates[t]++;
            if (spreadCandidates[t] >= spreadThreshold){
                manager.SpawnCorruption(t, type);
                spreadCandidates.Remove(t);
            }
        }
    }

    void CheckCandidates(){
        // Drop candidates that are no longer valid
        foreach (Tile t in new List<Tile>(spreadCandidates.Keys)){
            if (t == null || t.currentUnit != null || t.isCorrupted)
                spreadCandidates.Remove(t);
        }

        // Add new ones
        foreach (Tile n in currentTile.neighbors){
            if (n == null || n.isCorrupted || n.currentUnit != null || spreadCandidates.ContainsKey(n)) continue;
            spreadCandidates.Add(n, 0);
        }
    }
}
