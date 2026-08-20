using UnityEngine;

namespace VoicePaveRunner
{
    public class FinishLine : MonoBehaviour
    {
        void OnTriggerEnter2D(Collider2D other)
        {
            if (other.CompareTag("Player"))
                App.I?.GameManager?.OnLevelComplete();
        }
    }
}
