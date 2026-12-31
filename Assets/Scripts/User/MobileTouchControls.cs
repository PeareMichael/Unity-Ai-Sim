using UnityEngine;

namespace UnityAiSim.User
{
    /// <summary>Low-overhead, legacy-Input-compatible touch controls for the first Android build.</summary>
    public sealed class MobileTouchControls : MonoBehaviour
    {
        private const float JoystickRadius = 68f;
        private int moveFinger = -1;
        private int lookFinger = -1;
        private Vector2 moveVector;
        private Vector2 lookDelta;
        private bool grabPressed;
        private bool throwPressed;
        private bool nudgePressed;
        private bool moveUp;
        private bool moveDown;

        public Vector2 MoveVector => moveVector;
        public Vector2 ConsumeLookDelta()
        {
            Vector2 value = lookDelta;
            lookDelta = Vector2.zero;
            return value;
        }
        public float VerticalInput => (moveUp ? 1f : 0f) - (moveDown ? 1f : 0f);
        public bool ConsumeGrab() { bool value = grabPressed; grabPressed = false; return value; }
        public bool ConsumeThrow() { bool value = throwPressed; throwPressed = false; return value; }
        public bool ConsumeNudge() { bool value = nudgePressed; nudgePressed = false; return value; }

        private void Update()
        {
            moveVector = Vector2.zero;
            lookDelta = Vector2.zero;
            bool moveFound = false;
            bool lookFound = false;

            for (int i = 0; i < Input.touchCount; i++)
            {
                Touch touch = Input.GetTouch(i);
                if (touch.phase == TouchPhase.Began)
                {
                    if (touch.position.x < Screen.width * 0.48f && touch.position.y < Screen.height * 0.48f && moveFinger == -1)
                        moveFinger = touch.fingerId;
                    else if (touch.position.x >= Screen.width * 0.52f && touch.position.y >= Screen.height * 0.30f && lookFinger == -1)
                        lookFinger = touch.fingerId;
                }

                if (touch.fingerId == moveFinger)
                {
                    moveFound = true;
                    Vector2 origin = new Vector2(Screen.width * 0.115f, Screen.height * 0.115f);
                    Vector2 current = touch.position;
                    Vector2 delta = new Vector2(current.x - origin.x, current.y - origin.y);
                    moveVector = Vector2.ClampMagnitude(new Vector2(delta.x, delta.y) / JoystickRadius, 1f);
                    if (touch.phase == TouchPhase.Ended || touch.phase == TouchPhase.Canceled) moveFinger = -1;
                }
                else if (touch.fingerId == lookFinger)
                {
                    lookFound = true;
                    if (touch.phase == TouchPhase.Moved)
                        lookDelta += new Vector2(touch.deltaPosition.x, touch.deltaPosition.y) * 0.08f;
                    if (touch.phase == TouchPhase.Ended || touch.phase == TouchPhase.Canceled) lookFinger = -1;
                }
            }

            if (!moveFound) moveVector = Vector2.zero;
            if (!lookFound) lookDelta = Vector2.zero;
        }

        private void OnGUI()
        {
            if (Event.current.type != EventType.Repaint && Event.current.type != EventType.Layout) return;
            float h = Screen.height;
            float w = Screen.width;
            GUI.color = new Color(1f, 1f, 1f, 0.65f);
            GUI.Box(new Rect(18f, h - 148f, 128f, 128f), "MOVE");
            GUI.Box(new Rect(48f, h - 118f, 68f, 68f), "●");
            GUI.color = Color.white;

            float buttonW = Mathf.Clamp(w * 0.19f, 62f, 92f);
            float buttonH = 48f;
            float right = w - buttonW - 18f;
            if (GUI.Button(new Rect(right, h - 64f, buttonW, buttonH), "GRAB / DROP")) grabPressed = true;
            if (GUI.Button(new Rect(right - buttonW - 10f, h - 64f, buttonW, buttonH), "THROW")) throwPressed = true;
            if (GUI.Button(new Rect(right, h - 120f, buttonW, buttonH), "NUDGE")) nudgePressed = true;
            if (GUI.RepeatButton(new Rect(18f, h - 204f, 64f, 48f), "UP")) moveUp = true; else moveUp = false;
            if (GUI.RepeatButton(new Rect(90f, h - 204f, 64f, 48f), "DOWN")) moveDown = true; else moveDown = false;
            GUI.Label(new Rect(w * 0.53f, h - 42f, w * 0.35f, 24f), "Drag right side to look");
            GUI.Label(new Rect(w * 0.5f - 8f, h * 0.5f - 12f, 24f, 24f), "+");
        }
    }
}
