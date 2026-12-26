using UnityEngine;
using System;
using System.Collections.Generic;
using UnityEditor.Experimental.GraphView;

public class Resource_Manager : MonoBehaviour{
    [SerializeField] World_Generator worldManager;
    [SerializeField] Resource node;
    [SerializeField] Res_Display display;
    [SerializeField] public Res_base[] possibleTypes;
    [SerializeField] public float resourceDensity = 0.1f; // % of the tiles that will become resource nodes
    [SerializeField] public float harvestRate = 1f;
    [NonSerialized] public Dictionary<Res_base.ResType, int> ownedResources = new();
    [NonSerialized] public Resource[] nodes; // Fixed size. Some % of all the tiles will be set to resource nodes at start
    [NonSerialized] public List<Resource> open = new List<Resource>();
    [NonSerialized] public List<Resource> locked = new List<Resource>();
    [NonSerialized] public List<Resource> onCooldown = new List<Resource>();
    public event Action ResourceOperated;

    public void Setup(Tile[] canditates){
        foreach (Tile tile in canditates){
            if (tile == null)
                continue;
            
            SpawnResource(tile, possibleTypes[0]);
        }
        CheatResources();
    }

    public void SpawnResource(Tile tile, Res_base resourceType){
        if (tile == null || resourceType == null)
            return;
        
        Resource newResource = Instantiate(node, tile.transform);
        newResource.transform.localPosition = new Vector3(0, 0.14f, 0);
        newResource.Setup(tile, resourceType, harvestRate);
        newResource.manager = this;
        if (newResource.isHarvestable){
            open.Add(newResource);
        }
        else{
            locked.Add(newResource);
        }
    }

    public void RegisterNode(bool state, Resource r){
        if(state && !open.Contains(r)){
            open.Add(r);
        }

        else if(!state && !locked.Contains(r)){
            locked.Add(r);
        }
    }

    public void addResource(Res_base.ResType type, int amount){
        if (ownedResources.ContainsKey(type)){
            ownedResources[type] += amount;
        }
        else{
            ownedResources.Add(type, amount);
        }

        display.UpdateDisplay(type, ownedResources[type]);
        ResourceOperated?.Invoke();
    }

    public void subtractResource(Res_base.ResType type, int amount){
        ownedResources[type] -= amount;
        display.UpdateDisplay(type, ownedResources[type]);
        ResourceOperated?.Invoke();
    }

    public bool TrySpend(Unit_base unitType){
        if (!CanAfford(unitType))
            return false;
        foreach (Res_base.ResType res in unitType.materials){
            subtractResource(res, unitType.costs[Array.IndexOf(unitType.materials, res)]);
        }
        return true;
    }

    public bool CanAfford(Unit_base unitType){
        foreach (Res_base.ResType res in unitType.materials){
            if (!ownedResources.ContainsKey(res) || ownedResources[res] < unitType.costs[Array.IndexOf(unitType.materials, res)])
                return false;
        }
        return true;
    }

    void FixedUpdate(){
        foreach(Resource res in open){
            if (res.onCooldonw)
                res.ReplenishResource();
        }
    }

    void CheatResources(){
        foreach(Res_base res in possibleTypes){
            addResource(res.type, 99999);
        }
    }
}