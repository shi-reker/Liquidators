using UnityEngine;

[CreateAssetMenu(menuName = "Hex/Tile_base")]
public class Tile_base : ScriptableObject
{
    public string displayName;
    public Sprite sprite;
    public Color tint = Color.white;
    public int value; // add whatever gameplay data you need
}