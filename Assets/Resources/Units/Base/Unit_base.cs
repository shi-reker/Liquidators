using UnityEngine;

[CreateAssetMenu(menuName = "Units/Unit_base")]
public class Unit_base : ScriptableObject{
    public enum UnitType {SQUARE, CIRCLE, TRIANGLE, NOBLE};
    public string displayName;
    public Unit model;
    public Color tint = Color.white;
    public int power;
    // public int level;
    public UnitType type;
    public Res_base.ResType[] materials;
    public int[] costs;
}