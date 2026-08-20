using UnityEngine;

namespace VoicePaveRunner
{
    public class SoundWaveEffect : MonoBehaviour
    {
        public float duration = 0.5f;
        public float maxScale = 2f;

        SpriteRenderer sr;
        float timer;
        bool playing;

        void Awake()
        {
            sr = GetComponent<SpriteRenderer>();
        }

        public void Play()
        {
            timer = 0f;
            playing = true;
            transform.localScale = Vector3.one * 0.5f;
            if (sr != null)
            {
                var c = sr.color;
                sr.color = new Color(c.r, c.g, c.b, 1f);
            }
        }

        void Update()
        {
            if (!playing) return;
            timer += Time.deltaTime;
            float t = timer / duration;
            transform.localScale = Vector3.one * Mathf.Lerp(0.5f, maxScale, t);
            if (sr != null)
            {
                var c = sr.color;
                sr.color = new Color(c.r, c.g, c.b, 1f - t);
            }
            if (timer >= duration)
            {
                playing = false;
                App.I?.ObjectPool?.Return("SoundWave", gameObject);
            }
        }
    }
}
