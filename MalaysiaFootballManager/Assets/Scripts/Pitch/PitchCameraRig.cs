using UnityEngine;
using UnityEngine.EventSystems;

namespace MalaysiaFootballManager.Pitch
{
    /// <summary>
    /// Basic movable camera for the village pitch: orbit, zoom, and reset.
    /// </summary>
    public sealed class PitchCameraRig : MonoBehaviour
    {
        [SerializeField] Vector3 lookTarget = new Vector3(0f, 0.6f, 0f);
        [SerializeField] float distance = 48f;
        [SerializeField] float minDistance = 18f;
        [SerializeField] float maxDistance = 78f;
        [SerializeField] float yaw = 38f;
        [SerializeField] float pitch = 28f;
        [SerializeField] float minPitch = 12f;
        [SerializeField] float maxPitch = 68f;
        [SerializeField] float orbitSensitivity = 0.18f;
        [SerializeField] float keyOrbitSpeed = 55f;
        [SerializeField] float zoomSensitivity = 4.5f;

        float defaultDistance;
        float defaultYaw;
        float defaultPitch;
        Vector2 lastPointer;
        bool dragging;
        float lastPinchDistance;

        public static PitchCameraRig Instance { get; private set; }

        void Awake()
        {
            Instance = this;
            defaultDistance = distance;
            defaultYaw = yaw;
            defaultPitch = pitch;
        }

        void Start()
        {
            Apply();
        }

        void LateUpdate()
        {
            HandleKeyboard();
            HandleMouse();
            HandleTouch();
            Apply();
        }

        public void OrbitYaw(float degrees)
        {
            yaw += degrees;
        }

        public void Zoom(float delta)
        {
            distance = Mathf.Clamp(distance + delta, minDistance, maxDistance);
        }

        public void ResetView()
        {
            distance = defaultDistance;
            yaw = defaultYaw;
            pitch = defaultPitch;
        }

        void HandleKeyboard()
        {
            float yawInput = 0f;
            if (Input.GetKey(KeyCode.A) || Input.GetKey(KeyCode.LeftArrow))
            {
                yawInput -= 1f;
            }

            if (Input.GetKey(KeyCode.D) || Input.GetKey(KeyCode.RightArrow))
            {
                yawInput += 1f;
            }

            yaw += yawInput * keyOrbitSpeed * Time.deltaTime;

            if (Input.GetKey(KeyCode.W) || Input.GetKey(KeyCode.UpArrow))
            {
                pitch = Mathf.Clamp(pitch + keyOrbitSpeed * 0.45f * Time.deltaTime, minPitch, maxPitch);
            }

            if (Input.GetKey(KeyCode.S) || Input.GetKey(KeyCode.DownArrow))
            {
                pitch = Mathf.Clamp(pitch - keyOrbitSpeed * 0.45f * Time.deltaTime, minPitch, maxPitch);
            }

            if (Input.GetKey(KeyCode.Q))
            {
                Zoom(-zoomSensitivity * 8f * Time.deltaTime);
            }

            if (Input.GetKey(KeyCode.E))
            {
                Zoom(zoomSensitivity * 8f * Time.deltaTime);
            }
        }

        void HandleMouse()
        {
            if (Input.touchCount > 0)
            {
                return;
            }

            if (Input.GetMouseButtonUp(0))
            {
                dragging = false;
            }

            if (Input.GetMouseButton(0) && !IsPointerOverUi(-1))
            {
                Vector2 now = Input.mousePosition;
                if (!dragging)
                {
                    dragging = true;
                    lastPointer = now;
                }
                else
                {
                    Vector2 delta = now - lastPointer;
                    lastPointer = now;
                    yaw += delta.x * orbitSensitivity;
                    pitch = Mathf.Clamp(pitch - delta.y * orbitSensitivity, minPitch, maxPitch);
                }
            }
            else if (!Input.GetMouseButton(0))
            {
                dragging = false;
            }

            float scroll = Input.mouseScrollDelta.y;
            if (Mathf.Abs(scroll) > 0.01f)
            {
                Zoom(-scroll * zoomSensitivity);
            }
        }

        void HandleTouch()
        {
            if (Input.touchCount == 1)
            {
                var touch = Input.GetTouch(0);
                if (touch.phase == TouchPhase.Began && !IsPointerOverUi(touch.fingerId))
                {
                    dragging = true;
                    lastPointer = touch.position;
                }
                else if (dragging && (touch.phase == TouchPhase.Moved || touch.phase == TouchPhase.Stationary))
                {
                    Vector2 delta = touch.position - lastPointer;
                    lastPointer = touch.position;
                    yaw += delta.x * orbitSensitivity;
                    pitch = Mathf.Clamp(pitch - delta.y * orbitSensitivity, minPitch, maxPitch);
                }
                else if (touch.phase == TouchPhase.Ended || touch.phase == TouchPhase.Canceled)
                {
                    dragging = false;
                }
            }
            else if (Input.touchCount >= 2)
            {
                dragging = false;
                var a = Input.GetTouch(0);
                var b = Input.GetTouch(1);
                float pinch = Vector2.Distance(a.position, b.position);
                if (a.phase == TouchPhase.Began || b.phase == TouchPhase.Began)
                {
                    lastPinchDistance = pinch;
                }
                else
                {
                    Zoom((lastPinchDistance - pinch) * 0.04f);
                    lastPinchDistance = pinch;
                }
            }
            else
            {
                dragging = false;
            }
        }

        void Apply()
        {
            float yawRad = yaw * Mathf.Deg2Rad;
            float pitchRad = pitch * Mathf.Deg2Rad;
            var offset = new Vector3(
                Mathf.Sin(yawRad) * Mathf.Cos(pitchRad),
                Mathf.Sin(pitchRad),
                Mathf.Cos(yawRad) * Mathf.Cos(pitchRad)) * distance;
            transform.position = lookTarget + offset;
            Vector3 forward = lookTarget - transform.position;
            if (forward.sqrMagnitude > 0.0001f)
            {
                transform.rotation = Quaternion.LookRotation(forward.normalized, Vector3.up);
            }
        }

        static bool IsPointerOverUi(int fingerId)
        {
            if (EventSystem.current == null)
            {
                return false;
            }

            return fingerId < 0
                ? EventSystem.current.IsPointerOverGameObject()
                : EventSystem.current.IsPointerOverGameObject(fingerId);
        }
    }
}
