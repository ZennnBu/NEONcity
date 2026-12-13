using UnityEngine;

namespace NeonCity
{
    public class MobileControls : MonoBehaviour
    {
        public static Vector2 Move { get; private set; }
        public static bool RunHeld { get; private set; }
        public static bool AccelerateHeld { get; private set; }
        public static bool BrakeHeld { get; private set; }
        public static float Steering { get; private set; }
        static bool jumpPressed;
        static bool interactPressed;
        int moveFinger = -1;
        Vector2 moveOrigin;
        Vector2 moveCurrent;

        public static bool ConsumeJump() { bool value = jumpPressed; jumpPressed = false; return value; }
        public static bool ConsumeInteract() { bool value = interactPressed; interactPressed = false; return value; }

        void Update()
        {
            Move = Vector2.zero; RunHeld = false; AccelerateHeld = false; BrakeHeld = false; Steering = 0f;
            for (int i = 0; i < Input.touchCount; i++)
            {
                Touch t = Input.GetTouch(i);
                if (t.phase == TouchPhase.Began && t.position.x < Screen.width * 0.48f && moveFinger == -1)
                { moveFinger = t.fingerId; moveOrigin = t.position; moveCurrent = t.position; }
                if (t.fingerId == moveFinger)
                {
                    if (t.phase == TouchPhase.Moved || t.phase == TouchPhase.Stationary) moveCurrent = t.position;
                    if (t.phase == TouchPhase.Ended || t.phase == TouchPhase.Canceled) moveFinger = -1;
                }
                if (t.phase == TouchPhase.Began && t.position.x > Screen.width * 0.52f)
                {
                    float nx = t.position.x / Screen.width;
                    float ny = t.position.y / Screen.height;
                    if (ny < 0.34f && nx > 0.78f) jumpPressed = true;
                    if (ny < 0.34f && nx < 0.78f) interactPressed = true;
                    if (ny >= 0.34f && nx > 0.72f) AccelerateHeld = true;
                    if (ny >= 0.34f && nx <= 0.72f) BrakeHeld = true;
                }
                if (t.position.x > Screen.width * 0.52f && t.phase != TouchPhase.Ended)
                    Steering = Mathf.Clamp((t.position.x / Screen.width - 0.72f) * 3.5f, -1f, 1f);
            }
            if (moveFinger != -1)
                Move = Vector2.ClampMagnitude((moveCurrent - moveOrigin) / 90f, 1f);
            RunHeld = Move.magnitude > 0.85f;
            if (Input.GetKeyDown(KeyCode.Space)) jumpPressed = true;
            if (Input.GetKeyDown(KeyCode.F)) interactPressed = true;
        }

        void OnGUI()
        {
            if (Application.isEditor && !Application.isMobilePlatform) return;
            float s = Mathf.Clamp(Screen.width / 900f, 0.65f, 1.15f);
            GUIStyle style = new GUIStyle(GUI.skin.box) { alignment = TextAnchor.MiddleCenter, fontSize = Mathf.RoundToInt(17 * s), normal = { textColor = Color.white } };
            GUI.Box(new Rect(24, Screen.height - 150 * s, 126 * s, 126 * s), "MOVE", style);
            GUI.Box(new Rect(Screen.width - 145 * s, Screen.height - 140 * s, 118 * s, 58 * s), "GAS", style);
            GUI.Box(new Rect(Screen.width - 275 * s, Screen.height - 110 * s, 105 * s, 58 * s), "BRAKE", style);
            GUI.Box(new Rect(Screen.width - 140 * s, Screen.height - 220 * s, 105 * s, 58 * s), "JUMP", style);
            GUI.Box(new Rect(Screen.width - 275 * s, Screen.height - 220 * s, 105 * s, 58 * s), "ENTER", style);
        }
    }
}