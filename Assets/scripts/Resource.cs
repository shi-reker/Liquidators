using System.Resources;
using UnityEngine;
using UnityEngine.PlayerLoop;

public class Resource : MonoBehaviour{
    [SerializeField] public Res_base type;
    [SerializeField] public int quantity;
    public Resource_Manager manager; 
    public Tile tile;
    public bool onCooldonw = false;
    public bool isHarvestable => !tile.isCorrupted && !onCooldonw;
    float harvestRate;
    float recoveryRate;
    int maxQuantity;

    public void Setup(Tile t, Res_base resourceType, float rate){
        tile = t;
        type = resourceType;
        quantity = resourceType.quantity;
        harvestRate = rate;
        maxQuantity = quantity;
        t.resNode = this;
    }

    public void HarvestResource(Unit unit){
        if(!isHarvestable || unit == null) return;
        
        int amount = (int)(unit.level * harvestRate);
        manager.addResource(type.type, amount);
        quantity -= amount;
        if (quantity <= 0){
            onCooldonw = true;
            quantity = 0;
        }
    }

    public void ReplenishResource(){
        quantity += (int)(maxQuantity * recoveryRate);
        if (quantity == maxQuantity*0.5)
            onCooldonw = false;
    }

    public void ReqRegister(bool state){
        manager.RegisterNode(state, this);
    }
}