using Unity.VisualScripting;
using UnityEngine;

public class SoundTable : MonoBehaviour
{
    public static SoundTable inst;

    public AudioClip[] bgmClips;
    public AudioClip[] sfxClips;
    public AudioClip[] uiSFXClip;

    private void Awake()
    {
        inst = this;
    }
}
