using UnityEngine;
using UnityEngine.UI;

namespace VoicePaveRunner
{
    public class DebugInputPanel : MonoBehaviour
    {
        void Start()
        {
#if !UNITY_EDITOR && !DEVELOPMENT_BUILD
            gameObject.SetActive(false);
            return;
#endif
            BindButton("HoldButton", () =>
            {
                bool active = !App.I.MicInput.IsSustained;
                App.I.MicInput.SimulateHold(active);
            });

            BindButton("LowButton", () => App.I.MicInput.SimulateShortBlow(0.6f, MicInput.PitchBand.Low));
            BindButton("MidButton", () => App.I.MicInput.SimulateShortBlow(0.6f, MicInput.PitchBand.Mid));
            BindButton("HighButton", () => App.I.MicInput.SimulateShortBlow(0.6f, MicInput.PitchBand.High));
            BindButton("BigJumpButton", () => App.I.MicInput.SimulateShortBlow(1f, MicInput.PitchBand.Mid));
        }

        void BindButton(string name, UnityEngine.Events.UnityAction action)
        {
            var btn = transform.Find(name)?.GetComponent<Button>();
            if (btn != null)
                btn.onClick.AddListener(action);
        }
    }
}
