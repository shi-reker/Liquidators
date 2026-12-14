using UnityEngine;
using UnityEngine.InputSystem;

public class Camera_Movement : MonoBehaviour
{
    [SerializeField] Camera cam;
    [SerializeField] float groundHeight = .5f; // Y of the tile tops
    [SerializeField] float cameraSpeed = 14f;
    [SerializeField] float zoomSpeed = 4f;
    [SerializeField] float minHeight = 2f;
    [SerializeField] float maxHeight = 8f;

    Vector3 grabPoint;
    float currentZoom = 0f;

    void Awake(){
        if (cam == null) cam = Camera.main;
    }

    void FixedUpdate(){
        var mouse = Mouse.current;
        var wasd = Keyboard.current;
        if (mouse == null || wasd == null){
            return;
        }

        CheckMouseDrag(mouse);
        CheckWASD(wasd);
        CheckZoom(mouse.scroll.ReadValue().y);
    }

    void CheckMouseDrag(Mouse mouse){
        currentZoom = cam.transform.position.y;
        if (mouse.rightButton.wasPressedThisFrame){
            if (TryGetGroundPoint(out Vector3 p)){
                grabPoint = p;
                // print(transform.position);
            }
        }
        else if (mouse.rightButton.isPressed){
            if (TryGetGroundPoint(out Vector3 current)){
                transform.position += grabPoint - current;
                transform.position = new Vector3(transform.position.x, currentZoom, transform.position.z);
                // print(transform.position);
            }
        }
    }

    void CheckWASD(Keyboard wasd){
        Vector3 move = Vector3.zero;
        if (wasd.wKey.isPressed) move += Vector3.forward;
        if (wasd.sKey.isPressed) move += Vector3.back;
        if (wasd.aKey.isPressed) move += Vector3.left;
        if (wasd.dKey.isPressed) move += Vector3.right;

        transform.position += move * cameraSpeed * Time.fixedDeltaTime;
    }

    void CheckZoom(float scroll){
        if (scroll != 0){
            // Step is proportional to distance, so zoom slows down as you get close
            Vector3 moveBy = transform.forward * scroll * zoomSpeed * Time.fixedDeltaTime;
            Vector3 newPos = transform.position + moveBy;

            if (newPos.y >= minHeight && newPos.y <= maxHeight){
                transform.position += moveBy;
                // print($"Camera position: {transform.position}");
            }
        }
    }

    bool TryGetGroundPoint(out Vector3 point)
    {
        Plane ground = new Plane(Vector3.up, new Vector3(0, groundHeight, 0));
        Ray ray = cam.ScreenPointToRay(Mouse.current.position.ReadValue());
        if (ground.Raycast(ray, out float dist))
        {
            point = ray.GetPoint(dist);
            return true;
        }
        point = default;
        return false;
    }
}