using UnityEngine;
using System.Text;
using System.Collections.Generic;

public class Res_Display : MonoBehaviour{
    [SerializeField] GameObject root;
    [SerializeField] Resource_Manager manager;
    [SerializeField] TMPro.TextMeshProUGUI TMP;
    Dictionary<Res_base.ResType, StringBuilder> resources = new();

    void Start(){
        StringBuilder finalString = new StringBuilder("Resources");
        foreach(Res_base res in manager.possibleTypes){
            if (manager.ownedResources.ContainsKey(res.type)){
                StringBuilder sb = new StringBuilder(res.displayName);
                resources.Add(res.type, sb);
                finalString.Append($"\n{sb}");
            }
        }
        TMP.text = finalString.ToString();
    }

    public void UpdateDisplay(Res_base.ResType type, int amount){
        StringBuilder finalString = new StringBuilder("Resources");
        if (resources.ContainsKey(type)){
            resources[type] = new StringBuilder($" x{amount}");
        }
        else{
            StringBuilder sb = new StringBuilder($" x{amount}");
            resources.Add(type, sb);
        }

        foreach(var (i, j) in resources){
            finalString.Append($"\n{i} {j}");
        }
        // print(finalString);
        TMP.text = finalString.ToString();
    }
}
