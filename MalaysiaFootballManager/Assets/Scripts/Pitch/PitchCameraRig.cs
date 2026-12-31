using UnityEngine;

namespace MalaysiaFootballManager.Pitch
{
    /// <summary>
    /// Slow cinematic orbit so the empty pitch reads clearly in landscape.
    /// </summary>
    public sealed class PitchCameraRig : MonoBehaviour
    {
        [SerializeField] Vector3 lookTarget = new Vector3(0f, 0.4f, 0f);
        [SerializeField] float radius = 52f;
        [SerializeField] float height = 18f;
        [SerializeField] float degreesPerSecond = 4.5f;
        [SerializeField] float startAngle = 38f;

        float angle;

        void Start()
        {
            angle = startAngle;
            Apply();
        }

        void LateUpdate()
        {
            angle += degreesPerSecond * Time.deltaTime;
            Apply();
        }

        void Apply()
        {
            float rad = angle * Mathf.Deg2Rad;
            transform.position = lookTarget + new Vector3(Mathf.Cos(rad) * radius, height, Mathf.Sin(rad) * radius);
            transform.LookAt(lookTarget);
        }
    }
}
