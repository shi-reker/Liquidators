using UnityEngine;

public class Tile : MonoBehaviour
{
    [SerializeField] SpriteRenderer centerSlot;
    [SerializeField] SpriteRenderer[] sideSlots = new SpriteRenderer[6];

    [Header("Layout (used by Arrange Slots)")]
    [SerializeField] float sideRadius = 0.7f;   // distance from center to side slots
    [SerializeField] float slotHeight = 0.51f;  // just above the top face of your hex
    [SerializeField] float startAngle = 0f;     // 0 for pointy-top, 30 for flat-top

    public Tile_base Center { get; private set; }
    public Tile_base[] Sides { get; private set; } = new Tile_base[6];

    public void SetCenter(Tile_base type)
    {
        Center = type;
        Apply(centerSlot, type);
    }

    public void SetSide(int index, Tile_base type)
    {
        Sides[index] = type;
        Apply(sideSlots[index], type);
    }

    public void Setup(Tile_base center, Tile_base[] sides)
    {
        SetCenter(center);
        for (int i = 0; i < 6; i++) SetSide(i, sides[i]);
    }

    static void Apply(SpriteRenderer slot, Tile_base type)
    {
        slot.enabled = type != null;
        if (type == null) return;
        if(type.sprite != null){
            slot.sprite = type.sprite;
        }
        slot.color = type.tint;
    }

    // Right-click the component header in the Inspector to run this once, in the editor
    [ContextMenu("Arrange Slots")]
    void ArrangeSlots()
    {
        centerSlot.transform.localPosition = new Vector3(0, slotHeight, 0);
        centerSlot.transform.localRotation = Quaternion.Euler(90, 0, 0);

        for (int i = 0; i < 6; i++)
        {
            float angle = startAngle + 60f * i;
            float rad = angle * Mathf.Deg2Rad;
            var t = sideSlots[i].transform;
            t.localPosition = new Vector3(Mathf.Cos(rad) * sideRadius, slotHeight, Mathf.Sin(rad) * sideRadius);
            t.localRotation = Quaternion.Euler(0, -angle, 0) * Quaternion.Euler(90, 0, 0);
        }
    }
}