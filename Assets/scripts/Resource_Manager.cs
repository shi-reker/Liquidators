using UnityEngine;
using System.Collections.Generic;

public class Resource_Manager : MonoBehaviour{
    [SerializeField] World_Generator worldManager;
    [SerializeField] Resource node;
    [SerializeField] Res_base[] possibleTypes;
    [System.NonSerialized] public Dictionary<Res_base.ResType, int> ownedResources;
    public float resourceDensity = 0.1f; // % of the tiles that will become resource nodes
    public Resource[] nodes; // Fixed size. Some % of all the tiles will be set to resource nodes at start
    public List<Resource> open = new List<Resource>();
    public List<Resource> locked = new List<Resource>();
    public List<Resource> onCooldown = new List<Resource>();

    public void Setup(Tile[] canditates){
        ownedResources = new Dictionary<Res_base.ResType, int>();
        foreach (Tile tile in canditates){
            if (tile == null)
                continue;
            
            SpawnResource(tile, possibleTypes[0]);
        }
    }

    public void SpawnResource(Tile tile, Res_base resourceType){
        if (tile == null || resourceType == null)
            return;
        
        Resource newResource = Instantiate(node, tile.transform);
        newResource.transform.localPosition = new Vector3(0, 0.14f, 0);
        newResource.Setup(tile, resourceType);
        tile.hasResource = true;
        if (newResource.isHarvestable){
            open.Add(newResource);
        }
        else{
            locked.Add(newResource);
        }
    }

    public void addResource(Res_base.ResType type, int amount){
        if (ownedResources.ContainsKey(type)){
            ownedResources[type] += amount;
        }
        else{
            ownedResources.Add(type, amount);
        }
    }

    public void subtractResource(Res_base.ResType type, int amount){
        if (ownedResources.ContainsKey(type)){
            ownedResources[type] -= amount;
        }
    }
}