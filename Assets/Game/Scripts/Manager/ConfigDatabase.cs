using UnityEngine;
using HAVIGAME;
using HAVIGAME.Audios;

[CreateAssetMenu(fileName = "ConfigDatabase", menuName = "Database/ConfigDatabase")]
public class ConfigDatabase : Database<ConfigDatabase>
{

    [SerializeField] private AudioConfigData audioConfig;
    [SerializeField] private VFXConfigData vfxConfig;

    public AudioConfigData AudioConfig => audioConfig;
    public VFXConfigData VfxConfig => vfxConfig;


    [System.Serializable]
    public class AudioConfigData
    {
        [Header("[Music]")]
        public GameAudio victory;
        public GameAudio lose;
        public GameAudio Hammer;

        [Header("UI")]
        public GameAudio buttonPress;

        [Header("Ingame")]
        public GameAudio pickElement;
        public GameAudio dropElement;
    }

    [System.Serializable]
    public class GameAudio
    {
        [SerializeField] public Audio[] audios;

        public float Play()
        {
            if (audios != null && audios.Length > 0)
            {
                Audio audio = audios[UnityEngine.Random.Range(0, audios.Length)];
                audio.Play();
                return audio.Clip.length;
            }

            return 0;
        }
    }


    [System.Serializable]
    public class VFXConfigData
    {
        [Header("Ingame")]
        public GameVFX merge;
        public GameVFX merge2;
        public GameVFX merge3;

        public GameVFX[] mergeComboText;

        public GameVFX dragHighlight;

    }

    [System.Serializable]
    public class GameVFX
    {
        [SerializeField] public ParticleSystem[] particles;
        [SerializeField] public GameAudio audios;


        public ParticleSystem Play(Vector3 position, int capacity = 4)
        {
            if (particles.Length > 0)
            {
                ParticleSystem vfx = particles[UnityEngine.Random.Range(0, particles.Length)].Spawn(position, capacity);
                vfx.Play();
                PlayAudio();
                return vfx;
            }

            return null;
        }

        public ParticleSystem Play(Vector3 position, Quaternion rotation)
        {
            if (particles.Length > 0)
            {
                ParticleSystem vfx = particles[UnityEngine.Random.Range(0, particles.Length)].Spawn(position, rotation);
                vfx.Play(true);
                PlayAudio();
                return vfx;
            }

            return null;
        }

        public ParticleSystem Play(Vector3 position, Quaternion rotation, Vector3 scale)
        {
            if (particles.Length > 0)
            {
                ParticleSystem vfx = particles[UnityEngine.Random.Range(0, particles.Length)].Spawn(position, rotation);
                vfx.transform.localScale = scale;
                vfx.Play(true);
                PlayAudio();
                return vfx;
            }

            return null;
        }

        public void PlayAudio()
        {
            if (audios != null)
            {
                audios.Play();
            }
        }
    }

}
