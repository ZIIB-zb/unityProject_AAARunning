using UnityEngine;

namespace VoicePaveRunner
{
    public class AudioManager : MonoBehaviour
    {
        AudioSource bgmSource;
        AudioSource sfxSource;

        void Awake()
        {
            bgmSource = gameObject.AddComponent<AudioSource>();
            bgmSource.loop = true;
            bgmSource.playOnAwake = false;

            sfxSource = gameObject.AddComponent<AudioSource>();
            sfxSource.playOnAwake = false;
        }

        void Start()
        {
            if (App.I?.Assets?.bgm != null)
            {
                bgmSource.clip = App.I.Assets.bgm;
                bgmSource.Play();
            }
        }

        public void PlaySFX(SFXType type)
        {
            PlaySFX(App.I?.Assets?.GetSFX(type));
        }

        public void PlaySFX(AudioClip clip)
        {
            if (clip == null) return;
            sfxSource.PlayOneShot(clip);
        }

        public void SetBGM(bool play)
        {
            if (bgmSource.clip == null) return;
            if (play && !bgmSource.isPlaying) bgmSource.Play();
            else if (!play) bgmSource.Pause();
        }

        public void SetBGMVolume(float volume)
        {
            bgmSource.volume = volume;
        }
    }
}
