using UnityEngine;

public class DeactivateAfter2Seconds : MonoBehaviour
{
    private static bool hasShown = false;

    void OnEnable()
    {
        // 如果已经展示过，直接失活
        if (hasShown)
        {
            gameObject.SetActive(false);
            return;
        }

        // 第一次展示
        hasShown = true;
        Invoke("DeactivateSelf", 2f);
    }

    void DeactivateSelf()
    {
        gameObject.SetActive(false);
    }
}