using Unity.VisualScripting;
using UnityEngine;

[CreateAssetMenu(menuName = "Hex/Corrupt_base")]
public class Corrupt_Base : ScriptableObject{
    public enum CorruptionType {DESERTIFICATION, RADIATION, RUIN, CHAOS};
    public string displayName;
    public CorruptionType type;
    public Sprite sprite;
    public Color tint = Color.white;
    public int level;
    public Unit_base.UnitType reqUnit;
}