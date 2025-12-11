using UnityEngine;
using UnityEngine.InputSystem;

public class Player : MonoBehaviour
{   
    public GameObject winText;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        // Detect taps/clicks using the new Input System (touch and mouse) and fall back to legacy Input for Android simulator
        bool clicked = false;
        Vector2 screenPos = default;

#if ENABLE_INPUT_SYSTEM
        // Prefer touch on devices
        if (Touchscreen.current != null)
        {
            // Primary touch (recommended) or iterate all touches
            var primary = Touchscreen.current.primaryTouch;
            if (primary != null && primary.press.wasPressedThisFrame)
            {
                clicked = true;
                screenPos = primary.position.ReadValue();
                Debug.Log($"[Player] New Input System primary touch at {screenPos}");
            }
            else
            {
                foreach (var t in Touchscreen.current.touches)
                {
                    if (t.press.wasPressedThisFrame)
                    {
                        clicked = true;
                        screenPos = t.position.ReadValue();
                        Debug.Log($"[Player] New Input System touch (iter) at {screenPos}");
                        break;
                    }
                }
            }
        }

        // Editor / mouse support via new Input System
        if (!clicked && Mouse.current != null && Mouse.current.leftButton.wasPressedThisFrame)
        {
            clicked = true;
            screenPos = Mouse.current.position.ReadValue();
            Debug.Log($"[Player] New Input System mouse click at {screenPos}");
        }
#endif

        // Legacy fallback (useful for some simulators or if new Input System isn't enabled)
#if ENABLE_LEGACY_INPUT_MANAGER
        if (!clicked)
        {
            if (Input.touchCount > 0)
            {
                var t = Input.GetTouch(0);
                if (t.phase == UnityEngine.TouchPhase.Began)
                {
                    clicked = true;
                    screenPos = t.position;
                    Debug.Log($"[Player] Legacy touch at {screenPos}");
                }
            }
            else if (Input.GetMouseButtonDown(0))
            {
                clicked = true;
                screenPos = Input.mousePosition;
                Debug.Log($"[Player] Legacy mouse click at {screenPos}");
            }
        }
#endif

        if (!clicked)
            return;

        Camera cam = Camera.main;
        if (cam == null)
        {
            Debug.LogWarning("[Player] No main camera found for raycast.");
            return;
        }

        Ray ray = cam.ScreenPointToRay(screenPos);
        if (Physics.Raycast(ray, out RaycastHit hit))
        {
            var hitObj = hit.collider != null ? hit.collider.gameObject : null;
            Debug.Log($"[Player] Raycast hit: {hitObj?.name} (this: {gameObject.name})");
            if (hitObj == gameObject)
            {
                if (winText != null)
                    winText.SetActive(true);
                Debug.Log($"[Player] Destroying gameObject: {gameObject.name}");
                Destroy(gameObject);
            }
        }
        else
        {
            Debug.Log("[Player] Raycast did not hit any collider.");
        }
    }
}
