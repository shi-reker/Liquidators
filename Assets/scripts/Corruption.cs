using UnityEngine;

public class Corruption : MonoBehaviour{
    [SerializeField] public Corrupt_Base type;
    public Tile currentTile;
    public Tile_base.TileType currentTileType;
    public int level;
    Corruption_Manager manager;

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

    public void ReqDestroy(){
        manager.DestroyCorruption(currentTile);
    }
}
