using UnityEngine;

public class Resource : MonoBehaviour{
    [SerializeField] public Res_base type;
    [SerializeField] public int quantity;
    public Tile tile;
    public bool isHarvestable => !tile.isCorrupted;
    public bool onCooldonw = false;

    public void Setup(Tile t, Res_base resourceType){
        tile = t;
        type = resourceType;
        quantity = resourceType.quantity;
        t.resNode = this;
    }
}