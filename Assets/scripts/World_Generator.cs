using UnityEngine;
using System;
using System.Collections.Generic;

public class World_Generator : MonoBehaviour{
    [Header("managers")]
    [SerializeField] Unit_Spawner unitSpawner;
    [SerializeField] Corruption_Manager corrManager;
    [SerializeField] Resource_Manager resManager;
    
    [Header("World Gen Params")]
    [SerializeField] Tile tile;
    [SerializeField] Tile_base[] possibleTypes;
    [SerializeField] int width = 10;
    [SerializeField] int height = 10;
    [SerializeField] float gap = 0f; // the gap between each tile
    
    [NonSerialized] public Tile[] tiles; // W x H
    [NonSerialized] public List<Tile> clean = new();
    [NonSerialized] public List<Tile> corrupted = new();
    const float Sqrt3Over2 = 0.8660254f;

    // Pointy-top (startAngle 0): sides go E, NE, NW, W, SW, SE
    static readonly Vector2Int[] pointyEven = { new(1,0), new(0,1), new(-1,1), new(-1,0), new(-1,-1), new(0,-1) };
    static readonly Vector2Int[] pointyOdd  = { new(1,0), new(1,1), new(0,1),  new(-1,0), new(0,-1),  new(1,-1) };
    // Flat-top (startAngle 30): sides go upper-right, up, upper-left, lower-left, down, lower-right
    static readonly Vector2Int[] flatEven = { new(1,0), new(0,1), new(-1,0), new(-1,-1), new(0,-1), new(1,-1) };
    static readonly Vector2Int[] flatOdd  = { new(1,1), new(0,1), new(-1,1), new(-1,0),  new(0,-1), new(1,0) };

    void Start(){
        tiles = new Tile[width * height];
        List<Tile> startCandidates = new();
        resManager.nodes = new Resource[(int)(width * height * resManager.resourceDensity)];
        int nRes = resManager.nodes.Length;

        // Spawn one tile for measurement
        Tile probe = Instantiate(tile, transform);
        Vector3 size = probe.GetComponent<Renderer>().bounds.size;
        Destroy(probe);

        // The long axis is corner-to-corner, the short axis is flat-to-flat
        bool pointyTop = size.z > size.x;
        float step = (pointyTop ? size.x : size.z) + gap; // distance between neighbor centers

        for (int row = 0; row < height; row++)
        {
            for (int col = 0; col < width; col++)
            {
                Vector3 pos;
                if (pointyTop){
                    float x = col * step + (row % 2) * step * 0.5f;
                    float z = row * step * Sqrt3Over2;
                    pos = new Vector3(x, 0, z);
                }
                else{
                    float x = col * step * Sqrt3Over2;
                    float z = row * step + (col % 2) * step * 0.5f;
                    pos = new Vector3(x, 0, z);
                }

                Tile newTile = Instantiate(tile, transform);
                newTile.transform.localPosition = pos;
                newTile.coord = new Vector2Int(col, row);
                tiles[col + row * width] = newTile;

                var sides = new Tile_base[6];
                for (int i = 0; i < 6; i++)
                    sides[i] = possibleTypes[UnityEngine.Random.Range(0, possibleTypes.Length)];
                newTile.Setup(possibleTypes[UnityEngine.Random.Range(0, possibleTypes.Length)], sides);
                
                if(newTile.center.type == Tile_base.TileType.PLAINS){
                    startCandidates.Add(newTile);
                }

                corrManager.Setup(newTile);
            }
        }

        LinkNeighbors(pointyTop);
        
        Tile[] tilesWithResources = new Tile[nRes];
        for (int i = 0; i < nRes; i++){
            int index = UnityEngine.Random.Range(0, tiles.Length);
            tilesWithResources[i] = tiles[index];
        }
        
        resManager.Setup(tilesWithResources);
        Tile firstTile = startCandidates[UnityEngine.Random.Range(0, startCandidates.Count)];
        // print(firstTile == null);
        unitSpawner.Setup(firstTile);
    }

    Tile GetTile(int col, int row){
        if (col < 0 || col >= width || row < 0 || row >= height) return null;
        return tiles[col + row * width];
    }

    void LinkNeighbors(bool pointyTop){
        foreach (Tile t in tiles){
            int col = t.coord.x, row = t.coord.y;
            Vector2Int[] offsets = pointyTop
                ? (row % 2 == 0 ? pointyEven : pointyOdd)
                : (col % 2 == 0 ? flatEven : flatOdd);

            for (int i = 0; i < 6; i++)
                t.neighbors[i] = GetTile(col + offsets[i].x, row + offsets[i].y);
        }
    }
}