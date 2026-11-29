using System.Xml.Linq;
using UnityEngine;

public class SoundManager : MonoBehaviour
{
    public static SoundManager inst;

    public int channels;
    int channelIndex = 0;
    public AudioSource bgmPlayer;
    AudioSource[] sfxPlayer;
    AudioSource[] uiSfxPlayer;
    AudioSource[] footsteps;

    public enum SFXType { Footstep, Hit = 12, SkillChain = 18, SkillCube = 19, SwitchClick = 20, Heal = 21, Explosion = 22 }
    public enum UISFXType { UIClick = 0, BookPage = 1, BookOnoff = 2, StampOn = 3, HugeDamage = 4, Bell = 5 }

    private void Awake()
    {
        inst = this;
    }

    private void Start()
    {
        Init();
        VolumeSet();
    }

    void Init()
    {
        GameObject sfxObject = new GameObject("SfxPlayer");
        sfxObject.transform.parent = transform;
        sfxPlayer = new AudioSource[channels];

        GameObject uiSfxObject = new GameObject("SfxPlayer");
        uiSfxObject.transform.parent = transform;
        uiSfxPlayer = new AudioSource[channels];

        GameObject footstepsObject = new GameObject("FootstepsPlayer");
        footstepsObject.transform.parent = transform;
        footsteps = new AudioSource[channels];

        for (int i = 0; i < channels; i++)
        {
            sfxPlayer[i] = sfxObject.AddComponent<AudioSource>();
            sfxPlayer[i].playOnAwake = false;
            sfxPlayer[i].volume = GameSetting.Inst.settingVariable.masterSound * GameSetting.Inst.settingVariable.sfxSound;

            uiSfxPlayer[i] = uiSfxObject.AddComponent<AudioSource>();
            uiSfxPlayer[i].playOnAwake = false;
            uiSfxPlayer[i].volume = GameSetting.Inst.settingVariable.masterSound * GameSetting.Inst.settingVariable.uiSfxSound;

            footsteps[i] = footstepsObject.AddComponent<AudioSource>();
            footsteps[i].playOnAwake = false;
            footsteps[i].volume = GameSetting.Inst.settingVariable.masterSound * GameSetting.Inst.settingVariable.footstepSound;
        }
    }

    public void VolumeSet()
    {
        bgmPlayer.volume = GameSetting.Inst.settingVariable.masterSound * GameSetting.Inst.settingVariable.bgmSound;

        for (int i = 0; i < channels; i++)
        {
            sfxPlayer[i].volume = GameSetting.Inst.settingVariable.masterSound * GameSetting.Inst.settingVariable.sfxSound;
            uiSfxPlayer[i].volume = GameSetting.Inst.settingVariable.masterSound * GameSetting.Inst.settingVariable.uiSfxSound;
            footsteps[i].volume = GameSetting.Inst.settingVariable.masterSound * GameSetting.Inst.settingVariable.footstepSound;
        }
    }

    public void PlaySFX(SFXType type, Transform transform)
    {
        for (int i = 0; i < sfxPlayer.Length; i++)
        {
            int loopInd = (i + channelIndex) % sfxPlayer.Length;

            if (sfxPlayer[loopInd].isPlaying)
                continue;

            int rand = 0;
            if (type == SFXType.Footstep)
            {
                rand = Random.Range(0, 12);
            }
            else if (type == SFXType.Hit)
            {
                rand = Random.Range(0, 6);
            }

            channelIndex = loopInd;
            sfxPlayer[loopInd].transform.position = transform.position;
            sfxPlayer[loopInd].clip = SoundTable.inst.sfxClips[(int)type + rand];
            sfxPlayer[loopInd].Play();
            break;
        }
    }

    public void PlayFootsteps()
    {
        for (int i = 0; i < sfxPlayer.Length; i++)
        {
            int loopInd = (i + channelIndex) % sfxPlayer.Length;

            if (footsteps[loopInd].isPlaying)
                continue;

            int rand = Random.Range(0, 12);

            channelIndex = loopInd;
            footsteps[loopInd].clip = SoundTable.inst.sfxClips[rand];
            footsteps[loopInd].Play();
            break;
        }
    }

    public void PlayUISFX(UISFXType type)
    {
        for (int i = 0; i < uiSfxPlayer.Length; i++)
        {
            int loopInd = (i + channelIndex) % uiSfxPlayer.Length;
            if (uiSfxPlayer[loopInd].isPlaying)
                continue;
            channelIndex = loopInd;
            uiSfxPlayer[loopInd].clip = SoundTable.inst.uiSFXClip[(int)type];
            uiSfxPlayer[loopInd].Play();
            break;
        }
    }
}
