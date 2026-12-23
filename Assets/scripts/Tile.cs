using UnityEngine;

public class Tile : MonoBehaviour{
    
    [Header("Sections")]
    [SerializeField] SpriteRenderer centerSlot;
    [SerializeField] SpriteRenderer[] sideSlots = new SpriteRenderer[6];

    [Header("Layout (used by Arrange Slots)")]
    [SerializeField] float sideRadius = 0.7f;   // distance from center to side slots
    [SerializeField] float slotHeight = 0.12f;  // just above the top face of your hex
    [SerializeField] float startAngle = 0f;     // 0 for pointy-top, 30 for flat-top

    [Header("Highlight")]
    [SerializeField] LineRenderer outline;
    [SerializeField] float outlineRadius = 0.7f;

    public Tile_base center { get; private set; }
    public Tile_base[] sides { get; private set; } = new Tile_base[6];
    public Tile[] neighbors { get; } = new Tile[6];
    public Unit currentUnit = null;
    public Corruption corr = null;
    public Resource resNode = null;
    public Vector2Int coord;
    public bool isCorrupted => corr != null;
    public bool hasResource => resNode != null;
    public bool isSelected => outline.enabled;

    void Awake(){
        BuildOutline();
        SetHighlighted(false);
    }
    
    public void Setup(Tile_base center, Tile_base[] sides){
        this.center = center;
        Apply(centerSlot, center);
        
        for (int i = 0; i < sideSlots.Length; i++){
            this.sides[i] = sides[i];
            Apply(sideSlots[i], sides[i]);
        }
    }

    static void Apply(SpriteRenderer slot, Tile_base type){
        slot.enabled = type != null;
        if (type == null) return;
        if(type.sprite != null){
            slot.sprite = type.sprite;
        }
        slot.color = type.tint;
    }

    // Right-click the component header in the Inspector to run this once, in the editor
    [ContextMenu("Arrange Slots")]
    void ArrangeSlots(){
        centerSlot.transform.localPosition = new Vector3(0, slotHeight, 0);
        centerSlot.transform.localRotation = Quaternion.Euler(90, 0, 0);

        for (int i = 0; i < 6; i++){
            float angle = startAngle + 60f * i;
            float rad = angle * Mathf.Deg2Rad;
            var t = sideSlots[i].transform;
            t.localPosition = new Vector3(Mathf.Cos(rad) * sideRadius, slotHeight, Mathf.Sin(rad) * sideRadius);
            t.localRotation = Quaternion.Euler(0, -angle, 0) * Quaternion.Euler(90, 0, 0);
        }
    }

    public void OnSelected(Vector3 direction){
        Vector3 next = transform.position + direction * 0.1f;
        
        if (next.y >= 0 && next.y <= 0.1)
            transform.position = next;
    }

    public void SetHighlighted(bool state){
        if (isSelected == state)
            return;
        outline.enabled = state;
    }

    void BuildOutline(){
        outline.useWorldSpace = false;
        outline.loop = true;
        outline.positionCount = 6;
        for (int i = 0; i < 6; i++){
            // Corners sit 30° off the edge midpoints used by the side slots
            float rad = (startAngle + 60f * i) * Mathf.Deg2Rad;
            outline.SetPosition(i, new Vector3(Mathf.Cos(rad) * outlineRadius, slotHeight, Mathf.Sin(rad) * outlineRadius));
        }
    }
}