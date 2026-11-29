using UnityEngine;
using UnityEngine.UI;
using DG.Tweening;
using System.Collections;
using UnityEngine.Rendering.Universal;
using Unity.Cinemachine;
using UnityEngine.Rendering;

public class GameManager : MonoBehaviour
{
    public static GameManager Inst;

    public Player player;
    public TalkManager talkManager;
    public UIManager uiManager;
    public PauseSystem pauseSystem;
    public CinemachineCamera cam;
    public AudioSource bgmPlayer;
    public PoolManager poolManager;
    public SaveManager saveManager;
    public Volume postProcessVolume;

    public bool isTalk = false;
    public bool isDelay = false;
    public Vector2 respawnPoint;
    public float timer = 0f;
    public bool isTimerOn = false;
    public int countValue = 0;
    public Light2D globalLight;

    bool isHit = false;
    bool isDead = false;

    private void Awake()
    {
        Inst = this;
    }

    private void Start()
    {
        bgmPlayer.volume = GameSetting.Inst.settingVariable.masterSound * GameSetting.Inst.settingVariable.bgmSound;
    }

    public void OpningTalk()
    {
        respawnPoint = player.transform.position;

        if (talkManager.startTalk != -1)
        {
            talkManager.TalkStart(talkManager.startTalk);
        }
        else
        {
            talkManager.dialogue.SetActive(false);
            uiManager.fadeOut.gameObject.SetActive(false);
        }
    }

    private void FixedUpdate()
    {
        if (!isDead)
        {
            if (player.transform.position.y <= -15f)
            {
                isDead = true;
                Dead();
                return;
            }

            if (GameSetting.Inst.playerData.health <= 0)
            {
                isDead = true;
                Dead();
                return;
            }
        }
    }

    public void TimerStart()
    {
        timer = 0f;
        uiManager.textTimer.gameObject.SetActive(true);
        isTimerOn = true;
        StartCoroutine(TimerEffect());
    }

    public void TimerStop()
    {
        isTimerOn = false;
        uiManager.textTimer.gameObject.SetActive(false);
        StopCoroutine(TimerEffect());
    }

    IEnumerator TimerEffect()
    {
        while (isTimerOn)
        {
            timer += Time.deltaTime;
            int minute = (int)(timer / 60f);
            int second = (int)(timer % 60f);
            uiManager.textTimer.text = string.Format("{0:00}:{1:00}", minute, second);
            yield return new WaitForSeconds(Time.deltaTime);
        }
    }

    public void Dead()
    {
        StartCoroutine(DeadEffect());
    }

    public void HitDamage(int dmg)
    {
        if (player.invincible) { return; }
        if (isHit) { return; }
        StartCoroutine(HitDamageEffect(dmg));
    }

    IEnumerator HitDamageEffect(int dmg)
    {
        SoundManager.inst.PlaySFX(SoundManager.SFXType.Hit, transform);
        isHit = true;

        GameSetting.Inst.playerData.health -= dmg;
        player.GetComponent<Player>().HitAttack();

        yield return new WaitForSeconds(1.25f);
        isHit = false;
    }

    IEnumerator DeadEffect()
    {
        uiManager.fadeOut.gameObject.SetActive(true);
        uiManager.fadeOut.DOFade(1, 0.5f);

        yield return new WaitForSeconds(2.5f);
        player.transform.position = respawnPoint;
        player.GetComponent<Rigidbody2D>().linearVelocity = Vector2.zero;
        player.StopMoveing();

        uiManager.fadeOut.DOFade(0, 0.5f).OnComplete(() => { uiManager.fadeOut.gameObject.SetActive(false); });
        GameSetting.Inst.playerData.health = GameSetting.Inst.playerData.maxHealth;
        isDead = false;
    }
}
