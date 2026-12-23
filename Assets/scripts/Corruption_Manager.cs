using UnityEngine;

public class Corruption_Manager : MonoBehaviour{
    [SerializeField] World_Generator worldManager;
    [SerializeField] Corruption corrLayer;
    [SerializeField] Corrupt_Base[] possibleTypes;

    public void Setup(Tile tile){
        if (tile == null)
            return;
        
        SpawnCorruption(tile, possibleTypes[0]);
    }
    public void SpawnCorruption(Tile tile, Corrupt_Base corruptionType){
        if (tile == null || corruptionType == null)
            return;
        
        Corruption newCorruption = Instantiate(corrLayer, tile.transform);
        newCorruption.transform.localPosition = new Vector3(0, 0.14f, 0);
        newCorruption.type = corruptionType;
        newCorruption.Setup(tile, this);
        tile.corr = newCorruption;
        worldManager.corrupted.Add(tile);
    }
    public void DestroyCorruption(Tile tile){
        if (tile == null || tile.corr == null)
            return;
        
        var c = tile.corr;
        tile.corr = null;
        Destroy(c.gameObject);
        worldManager.corrupted.Remove(tile);
        worldManager.clean.Add(tile);
    }
}
