using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;

public class Tile_Selector : MonoBehaviour
{
    [SerializeField] Camera cam;
    [SerializeField] Unit_Spawner spawnController;
    Tile selected;

    void Awake(){
        if (cam == null) cam = Camera.main;
    }

    void Update()
    {
        var mouse = Mouse.current;
        if (mouse == null || !mouse.leftButton.wasPressedThisFrame) return;

        // Ignore clicks that land on UI (only matters once you have a Canvas)
        if (EventSystem.current != null && EventSystem.current.IsPointerOverGameObject()) return;

        Tile hit = null;
        Ray ray = cam.ScreenPointToRay(mouse.position.ReadValue());
        if (Physics.Raycast(ray, out RaycastHit info))
            hit = info.collider.GetComponentInParent<Tile>(); // collider may be on the root or a child
        
        if (spawnController.isPlacing){
            spawnController.OnTrySpawning(hit); // hit may be null → cancels
            return;
        }
        if (spawnController.isMoving && selected != null && selected.currentUnit != null){
            spawnController.OnTryMoving(selected.currentUnit, hit);
        }
        
        if (hit == selected && selected != null){
            selected.SetHighlighted(false);
            selected.OnSelected(Vector3.down);
            spawnController.OnUnitDeselected();
            selected = null; // clicking the same tile deselects
            return;
        }
        
        if (selected != null){
            selected.SetHighlighted(false);
            selected.OnSelected(Vector3.down);
            if (selected.currentUnit != null)
                spawnController.OnUnitDeselected();
        }
        
        selected = hit; // clicking empty space deselects
        
        if (selected != null){
            selected.SetHighlighted(true);
            selected.OnSelected(Vector3.up);
            if (selected.currentUnit != null)
                spawnController.OnUnitSelected(selected.currentUnit);
        }
    }
}
