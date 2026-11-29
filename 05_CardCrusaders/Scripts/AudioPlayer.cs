using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class AudioPlayer : MonoBehaviour
{
    public AudioSource bgmPlayer;
    public AudioSource bgsPlayer;
    public AudioSource[] SfxPlayer = new AudioSource[10];

    int channal;

    private void Awake()
    {
        GameObject sfx = new GameObject("SfxPlayer");
        sfx.transform.parent = transform;

        for (int i = 0; i < SfxPlayer.Length; i++)
        {
            SfxPlayer[i] = sfx.AddComponent<AudioSource>();
            SfxPlayer[i].playOnAwake = false;
            SfxPlayer[i].volume = GameSetting.instance.sfxVolume;
        }
    }

    public void TouchButton()
    {
        for (int ind = 0; ind < SfxPlayer.Length; ind++)
        {
            int loop = (ind + channal) % SfxPlayer.Length;

            if (SfxPlayer[loop].isPlaying)
            {
                continue;
            }

            channal = loop;
            SfxPlayer[loop].clip = AudioManager.instance.sfxList[0];
            SfxPlayer[loop].Play();
            break;
        }
    }
    public void TouchButton(int num)
    {
        for (int ind = 0; ind < SfxPlayer.Length; ind++)
        {
            int loop = (ind + channal) % SfxPlayer.Length;

            if (SfxPlayer[loop].isPlaying)
            {
                continue;
            }

            channal = loop;
            SfxPlayer[loop].clip = AudioManager.instance.sfxList[num];
            SfxPlayer[loop].Play();
            break;
        }
    }

    public void AttackSFX(int num)
    {
        for (int ind = 0; ind < SfxPlayer.Length; ind++)
        {
            int loop = (ind + channal) % SfxPlayer.Length;

            if (SfxPlayer[loop].isPlaying)
            {
                continue;
            }

            channal = loop;
            SfxPlayer[loop].clip = AudioManager.instance.atkList[num];
            SfxPlayer[loop].Play();
            break;
        }
    }

    public void PlayBGS(int num)
    {
        bgsPlayer.clip = AudioManager.instance.bgsList[num];
        bgsPlayer.Play();
    }

    public void PlayBGM(int num)
    {
        bgmPlayer.clip = AudioManager.instance.bgmList[num];
        bgmPlayer.Play();
    }
}
