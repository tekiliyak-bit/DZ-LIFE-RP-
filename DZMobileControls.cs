using UnityEngine;

// Simple touch-screen controls: left/right steering, right-side throttle and brake.
// Add this component to an empty GameObject in the gameplay scene and assign the bike.
public class DZMobileControls : MonoBehaviour
{
    public DZBikeController bike;
    [Range(0.1f, 0.9f)] public float steeringAreaWidth = 0.42f;

    float throttle;
    float steering;
    bool brake;

    void Update()
    {
        if (bike == null) return;

        throttle = 0f;
        steering = 0f;
        brake = false;

        for (int i = 0; i < Input.touchCount; i++)
        {
            Touch touch = Input.GetTouch(i);
            Vector2 p = touch.position;

            // Left third: steering.
            if (p.x < Screen.width * steeringAreaWidth)
            {
                steering = p.x < Screen.width * steeringAreaWidth * 0.5f ? -1f : 1f;
            }
            // Upper-right: throttle. Lower-right: brake.
            else if (p.y > Screen.height * 0.42f)
            {
                throttle = 1f;
            }
            else
            {
                brake = true;
            }
        }

        // Keyboard fallback for editor testing.
        if (Input.touchCount == 0 && Application.isEditor)
        {
            steering = Input.GetAxisRaw("Horizontal");
            throttle = Mathf.Max(0f, Input.GetAxisRaw("Vertical"));
            brake = Input.GetKey(KeyCode.Space);
        }

        bike.SetInput(throttle, steering, brake);
    }

    void OnGUI()
    {
        if (bike == null) return;

        GUIStyle style = new GUIStyle(GUI.skin.box);
        style.fontSize = Mathf.Max(16, Screen.width / 32);
        style.alignment = TextAnchor.MiddleCenter;
        style.normal.textColor = Color.white;

        float w = Screen.width * 0.17f;
        float h = Screen.height * 0.12f;

        GUI.Box(new Rect(18, Screen.height - h - 18, w, h), "◀  ▶\nSTEER", style);
        GUI.Box(new Rect(Screen.width - w - 18, Screen.height - h * 2 - 30, w, h),
            "ACCELERATE", style);
        GUI.Box(new Rect(Screen.width - w - 18, Screen.height - h - 18, w, h),
            "BRAKE", style);
    }
}
