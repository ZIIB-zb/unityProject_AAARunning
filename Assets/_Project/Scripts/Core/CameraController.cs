using System.Collections;
using UnityEngine;

namespace VoicePaveRunner
{
    public class CameraController : MonoBehaviour
    {
        public float scrollSpeed = 3f;
        public Transform player;

        [Tooltip("玩家超出摄像机视口多少范围后判定失败（视口坐标）")]
        public float viewportMargin = 0.5f;

        Camera mainCamera;

        void Awake()
        {
            mainCamera = GetComponent<Camera>();
            if (mainCamera == null) mainCamera = Camera.main;
        }

        void Update()
        {
            transform.position += Vector3.right * scrollSpeed * Time.deltaTime;

            if (player != null && !IsPlayerInView())
                App.I?.GameManager?.OnPlayerDeath();
        }

        public void SetPlayer(Transform p)
        {
            player = p;
        }

        public void Shake(float amount, float duration)
        {
            StartCoroutine(ShakeRoutine(amount, duration));
        }

        IEnumerator ShakeRoutine(float amount, float duration)
        {
            float t = 0f;
            Vector3 previousOffset = Vector3.zero;
            while (t < duration)
            {
                t += Time.deltaTime;
                Vector3 newOffset = (Vector3)(Random.insideUnitCircle * amount * (1f - t / duration));
                transform.position += newOffset - previousOffset;
                previousOffset = newOffset;
                yield return null;
            }
            transform.position -= previousOffset;
        }

        public float RightEdge()
        {
            return transform.position.x + OrthographicWidth();
        }

        public float LeftEdge()
        {
            return transform.position.x - OrthographicWidth();
        }

        public Vector3 SafeSpawnPosition(float baselineY)
        {
            float x = LeftEdge() + 1f;
            float y = baselineY + 1f;
            return new Vector3(x, y, 0f);
        }

        bool IsPlayerInView()
        {
            if (mainCamera == null || player == null) return true;

            Vector3 viewport = mainCamera.WorldToViewportPoint(player.position);
            return viewport.x >= -viewportMargin && viewport.x <= 1f + viewportMargin &&
                   viewport.y >= -viewportMargin && viewport.y <= 1f + viewportMargin;
        }

        float OrthographicWidth()
        {
            return mainCamera.orthographicSize * mainCamera.aspect;
        }
    }
}
