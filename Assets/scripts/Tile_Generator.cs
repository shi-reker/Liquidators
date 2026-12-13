using UnityEngine;

public class Tile_Generator : MonoBehaviour
{
    [SerializeField] Tile tile;
    [SerializeField] Tile_base[] possibleTypes;
    [SerializeField] int width = 10;
    [SerializeField] int height = 10;
    [SerializeField] float gap = 0f; // set to e.g. 0.05 for a thin border between tiles

    const float Sqrt3Over2 = 0.8660254f;

    void Start()
    {
        // Spawn one hex just to measure it (accounts for any scale/rotation on the prefab)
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
                if (pointyTop)
                {
                    // Rows are packed tighter; every other row shifts half a hex sideways
                    float x = col * step + (row % 2) * step * 0.5f;
                    float z = row * step * Sqrt3Over2;
                    pos = new Vector3(x, 0, z);
                }
                else
                {
                    // Flat-top: columns are packed tighter; every other column shifts half a hex forward
                    float x = col * step * Sqrt3Over2;
                    float z = row * step + (col % 2) * step * 0.5f;
                    pos = new Vector3(x, 0, z);
                }

                Tile newTile = Instantiate(tile, transform);
                newTile.transform.localPosition = pos;
                newTile.name = $"newTile {col},{row}";

                var sides = new Tile_base[6];
                for (int i = 0; i < 6; i++)
                    sides[i] = possibleTypes[Random.Range(0, possibleTypes.Length)];
                newTile.Setup(possibleTypes[Random.Range(0, possibleTypes.Length)], sides);
            }
        }
    }
}