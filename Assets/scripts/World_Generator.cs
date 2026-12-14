using UnityEngine;
using System.Collections.Generic;

public class World_Generator : MonoBehaviour
{
    [SerializeField] Unit_Spawner unitSpawner;
    [SerializeField] Tile tile;
    [SerializeField] Tile_base[] possibleTypes;
    [SerializeField] int width = 10;
    [SerializeField] int height = 10;
    [SerializeField] float gap = 0f; // the gap between each tile

    const float Sqrt3Over2 = 0.8660254f;

    public Tile[] tiles; // W x H
    public List<Tile> startCandidates = new List<Tile>();

    void Start(){
        tiles = new Tile[width * height];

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
                newTile.name = $"newTile {col},{row}";
                tiles[col + row * height] = newTile;

                var sides = new Tile_base[6];
                for (int i = 0; i < 6; i++)
                    sides[i] = possibleTypes[UnityEngine.Random.Range(0, possibleTypes.Length)];
                newTile.Setup(possibleTypes[UnityEngine.Random.Range(0, possibleTypes.Length)], sides);
                if(newTile.Center.type == Tile_base.TileType.PLAINS){
                    startCandidates.Add(newTile);
                }
            }
        }
        
        Tile firstTile = startCandidates[UnityEngine.Random.Range(0, startCandidates.Count-1)];
        unitSpawner.Setup(firstTile);
    }
}