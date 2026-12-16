using UnityEngine;

public class Corruption : MonoBehaviour{
    [SerializeField] public Corrupt_Base type;
    public Tile currentTile;
    public Tile_base.TileType currentTileType;
    public int level;

    public void Setup(Tile tile){
        SpriteRenderer texture = GetComponent<SpriteRenderer>();
        
        currentTile = tile;
        currentTileType = tile.Center.type;
        level = type.level;

        if (type.sprite != null){
            texture.sprite = type.sprite;
        }
        texture.color = type.tint;
    }
}
