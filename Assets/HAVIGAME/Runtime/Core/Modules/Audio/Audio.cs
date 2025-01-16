using UnityEngine;

namespace HAVIGAME.Audios {
    [System.Serializable]
    public class Audio {
        [SerializeField] private AudioClip clip;
        public AudioClip Clip => clip;
        public void Play() {
            if (AudioManager.ins) {
                AudioManager.ins.PlaySound(this);
            }
        }
    }
}