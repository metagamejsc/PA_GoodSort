using System;
using System.Collections;
using System.Collections.Generic;
using HAVIGAME.Audios;
using UnityEngine;

public class AudioManager : MonoBehaviour
{
    private void Awake()
    {
        ins = this;
    }

    public static AudioManager ins;
    public AudioSource Music, Sound;

    public void PlaySound(Audio audio)
    {
        Sound.PlayOneShot(audio.Clip);
    }
    public void PlayMusic(Audio audio)
    {
        Music.PlayOneShot(audio.Clip);
    }
}
