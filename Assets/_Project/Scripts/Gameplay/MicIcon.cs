using UnityEngine;

namespace VoicePaveRunner
{
    public class MicIcon : MonoBehaviour
    {
        SpriteRenderer sr;

        void Awake()
        {
            sr = GetComponent<SpriteRenderer>();
            if (sr != null) sr.enabled = false;
        }

        public void Show()
        {
            if (sr != null) sr.enabled = true;
        }

        public void Hide()
        {
            if (sr != null) sr.enabled = false;
        }

        void Update()
        {
            if (sr == null || !sr.enabled) return;
            float alpha = 0.5f + 0.5f * Mathf.Sin(Time.time * 8f);
            sr.color = new Color(sr.color.r, sr.color.g, sr.color.b, alpha);
            float scale = 1f + 0.15f * Mathf.Sin(Time.time * 6f);
            transform.localScale = Vector3.one * scale;
        }
    }
}
