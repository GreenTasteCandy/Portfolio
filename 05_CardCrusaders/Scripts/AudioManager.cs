using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class AudioManager : MonoBehaviour
{
    public static AudioManager instance;

    public AudioClip[] bgmList;
    public AudioClip[] bgsList;
    public AudioClip[] sfxList;
    public AudioClip[] atkList;

    private void Awake()
    {
        instance = this;
    }
}
