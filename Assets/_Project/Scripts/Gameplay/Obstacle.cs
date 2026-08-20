using UnityEngine;

namespace VoicePaveRunner
{
    public class Obstacle : MonoBehaviour
    {
        void OnCollisionEnter2D(Collision2D collision)
        {
            if (collision.collider.CompareTag("Player"))
                PlayerController.I?.Die();
        }
    }
}
