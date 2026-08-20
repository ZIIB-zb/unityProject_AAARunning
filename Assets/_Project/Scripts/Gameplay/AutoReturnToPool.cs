using UnityEngine;

namespace VoicePaveRunner
{
    public class AutoReturnToPool : MonoBehaviour
    {
        public string poolKey;
        public float margin = 2f;
        public bool useTimer = false;
        public float lifetime = 2f;
        public bool useCameraEdge = true;

        CameraController cam;
        float timer;
        bool active;

        void OnEnable()
        {
            cam = FindObjectOfType<CameraController>();
            timer = 0f;
            active = true;
        }

        void Update()
        {
            if (!active) return;
            if (useTimer)
            {
                timer += Time.deltaTime;
                if (timer >= lifetime) { Return(); return; }
            }
            if (useCameraEdge && cam != null)
            {
                if (transform.position.x < cam.LeftEdge() - margin)
                { Return(); return; }
            }
        }

        public void Activate()
        {
            active = true;
            timer = 0f;
        }

        public void Return()
        {
            if (!active) return;
            active = false;
            if (string.IsNullOrEmpty(poolKey))
                Destroy(gameObject);
            else
                App.I?.ObjectPool?.Return(poolKey, gameObject);
        }
    }
}
