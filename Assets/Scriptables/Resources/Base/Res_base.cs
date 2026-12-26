using UnityEngine;

[CreateAssetMenu(menuName = "Hex/Res_base")]
public class Res_base : ScriptableObject{
    public enum ResType {IRON, GOLD, LITHIUM, URANIUM, GRAPHITE, SILICA, TUNGSTEN};
    public string displayName;
    public ResType type;
    public Sprite sprite;
    public Color tint = Color.white;
    public int quantity = 100;
}