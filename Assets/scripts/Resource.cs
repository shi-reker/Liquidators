using UnityEngine;

public class Resource : MonoBehaviour{
    [SerializeField] public Res_base type;
    [SerializeField] public int quantity;
    [SerializeField] public Tile tile;
    public bool isHarvestable = true;
    public bool onCooldonw = false;

    public void Setup(Tile tile, Res_base resourceType){
        this.tile = tile;
        type = resourceType;
        quantity = resourceType.quantity;
        isHarvestable = !tile.isCorrupted;
    }
}