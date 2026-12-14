using UnityEngine;

[CreateAssetMenu(menuName = "Hex/Tile_base")]
public class Tile_base : ScriptableObject{
    public enum TileType {WATER, FOREST, PLAINS, BEACH, DESERT, SNOW};
    public string displayName;
    public TileType type;
    public Sprite sprite;
    public Color tint = Color.white;
    public int value; // add whatever gameplay data you need
}