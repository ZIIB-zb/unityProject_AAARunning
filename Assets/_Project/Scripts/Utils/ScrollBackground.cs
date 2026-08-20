using UnityEngine;

namespace VoicePaveRunner
{
    public class ScrollBackground : MonoBehaviour
    {
        public float speed = 2f;
        public float width = 20f;

        void Update()
        {
            transform.position += Vector3.left * speed * Time.deltaTime;
            if (transform.position.x <= -width)
                transform.position += Vector3.right * width * 2f;
        }
    }
}
