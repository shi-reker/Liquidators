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
        
        if (spawnController.IsPlacing){
            spawnController.OnTileClicked(hit); // hit may be null → cancels
            return;
        }
        
        if (hit == selected && selected != null){
            selected.SetHighlighted(false);
            selected.OnSelected(Vector3.down);
            spawnController.OnUnitDeselected();
            if(selected.currentUnit)
                selected.currentUnit.clearMoves();
            selected = null; // clicking the same tile deselects
            return;
        }
        
        if (selected != null){
            selected.SetHighlighted(false);
            selected.OnSelected(Vector3.down);

            if (selected.currentUnit != null){
                if (selected.currentUnit.isMoving){
                    if(selected.currentUnit.validMoves.Contains(hit)){
                        selected.currentUnit.MoveUnit(hit);
                        selected = null;
                    }
                    else
                        selected.currentUnit.clearMoves();
                    
                    if(selected.currentUnit.type == Unit_base.UnitType.NOBLE){
                        spawnController.OnUnitDeselected();
                    }
                    
                    return;
                }
            }
        }
        
        selected = hit; // clicking empty space deselects
        
        if (selected != null){
            selected.SetHighlighted(true);
            selected.OnSelected(Vector3.up);

            if (selected.currentUnit != null){
                selected.currentUnit.CheckMove();
                if(selected.currentUnit.type == Unit_base.UnitType.NOBLE){
                    spawnController.OnUnitSelected(selected.currentUnit);
                }
            }
        }
    }
}
