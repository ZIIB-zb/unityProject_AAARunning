using UnityEngine;

namespace VoicePaveRunner
{
    [CreateAssetMenu(fileName = "GameAssets", menuName = "Voice Pave Runner/Game Assets")]
    public class GameAssets : ScriptableObject
    {
        [Header("Player")]
        public Sprite playerRun1;
        public Sprite playerRun2;
        public Sprite playerRun3;

        [Header("World")]
        public Sprite roadNormal;
        public Sprite roadContinuous;
        public Sprite wall;
        public Sprite spring;
        public Sprite balloon;
        public Sprite obstacle;
        public Sprite micIcon;
        public Sprite arrowDown;
        public Sprite bgSprite;

        [Header("Audio")]
        public AudioClip bgm;
        public AudioClip sfxPop;
        public AudioClip sfxSpring;
        public AudioClip sfxClick;
        public AudioClip sfxFail;
        public AudioClip sfxWin;

        public AudioClip GetSFX(SFXType type)
        {
            return type switch
            {
                SFXType.Pop => sfxPop,
                SFXType.Spring => sfxSpring,
                SFXType.Click => sfxClick,
                SFXType.Fail => sfxFail,
                SFXType.Win => sfxWin,
                _ => null
            };
        }
    }

    public enum SFXType { Pop, Spring, Click, Fail, Win }
}
