using System.Collections;
using System.Collections.Generic;
using Unity.Cinemachine;
using UnityEngine;
using UnityEngine.Rendering.Universal;

public enum EventType 
{ 
    None = 0, Skills, Talk, Notice, Save, Bullet, Timer, Branch, Move, 
    Value, Gate, Light, Delay, Fade, Monster, Camera, BGMSet, Object, 
    BossOn, GoTitle, FadeTalk, SFXSet, ShowEpisode, ShowFin, Archer, 
    Throwzone, Breakwall 
} 

public class EventSystem : MonoBehaviour
{
    [Tooltip("이벤트 타입을 선택하세요.")]
    public EventType type;

    public int ind = 0;

    public float value = 0f;

    public float value2 = 0f;

    public string str = "";

    public List<BranchData> branchDatas = new List<BranchData>();
    public bool isCheck = false;
    public bool isSeveral = false;
    public bool isStay = false;

    public GameObject obj;
    public EventSystem nextEvent;

    int colliderCount = 0;
    bool isHit = false;

    float delayLocal = 0f;

    public void Setup(bool checker, bool enable)
    {
        isCheck = checker;

        if (isCheck == true)
        {
            switch (type)
            {
                case EventType.BGMSet:
                    if (ind == -1) { SoundManager.inst.bgmPlayer.Stop(); }
                    else
                    {
                        SoundManager.inst.bgmPlayer.clip = SoundTable.inst.bgmClips[ind];
                        SoundManager.inst.bgmPlayer.Play();
                    }
                    break;

                case EventType.Light:
                    GameManager.Inst.globalLight.intensity = value;
                    GameManager.Inst.player.playerLight.intensity = ind;
                    break;
            }
        }

        gameObject.SetActive(enable);
    }

    private void Update()
    {
        if (type != EventType.Archer)
            return;

        delayLocal += Time.deltaTime;

        if (delayLocal >= value)
        {
            float angle = ind * Mathf.Deg2Rad;
            float delay = str != "" ? float.Parse(str) : 3f;
            Vector2 dir = new Vector2(Mathf.Cos(angle), Mathf.Sin(angle));
            Transform bullet = GameManager.Inst.poolManager.GetPool(0).transform;
            bullet.transform.position = transform.position;
            bullet.GetComponent<AttackBullet>().FireBullet(value2, dir, delay, false, 1);
            delayLocal = 0f;
        }
    }

    public void EventAction(EventSystem eventVar)
    {
        switch (eventVar.type)
        {
            case EventType.Skills:
                SoundManager.inst.PlaySFX(SoundManager.SFXType.Heal, transform);
                GameManager.Inst.player.skillSystem.SkillReset();
                GetComponent<Token>().DeactiveObject();
                break;

            case EventType.Talk:
                GameManager.Inst.talkManager.nextEvent = eventVar.nextEvent;
                GameManager.Inst.talkManager.TalkStart(eventVar.ind);
                GameManager.Inst.player.StopMoveing();
                break;

            case EventType.Notice:
                GameManager.Inst.uiManager.NoticeOpen(eventVar.ind);
                GameManager.Inst.player.StopMoveing();
                break;

            case EventType.Save:
                SoundManager.inst.PlayUISFX(SoundManager.UISFXType.Bell);
                GameSetting.Inst.playerData.health = GameSetting.Inst.playerData.maxHealth;
                GameManager.Inst.respawnPoint = transform.position;
                GameManager.Inst.saveManager.SaveGame();
                break;

            case EventType.Bullet:
                int dmg = GetComponent<AttackBullet>().dmg;
                GameManager.Inst.HitDamage(dmg);
                if (isSeveral == false) { gameObject.SetActive(false); }
                break;

            case EventType.Timer:
                if (GameManager.Inst.isTimerOn == false) { GameManager.Inst.TimerStart(); }
                else { GameManager.Inst.TimerStop(); }
                break;

            case EventType.Branch:
                bool isCheck = false;

                for (int i = 0; i < branchDatas.Count; i++)
                {
                    isCheck = BranchEvent(i);
                    if (isCheck) { break; }
                }
                break;

            case EventType.Move:
                StartCoroutine(MoveMap(eventVar));
                break;

            case EventType.Value:
                SoundManager.inst.PlaySFX(SoundManager.SFXType.Heal, transform);
                GameManager.Inst.countValue += eventVar.ind;
                GameManager.Inst.uiManager.textTimer.gameObject.SetActive(true);
                GameManager.Inst.uiManager.textTimer.text = string.Format("{0:N0} / 10", GameManager.Inst.countValue);
                if (eventVar.nextEvent != null) { eventVar.nextEvent.EventAction(eventVar.nextEvent); }
                else { gameObject.SetActive(false); }
                break;

            case EventType.Gate:
                SoundManager.inst.PlaySFX(SoundManager.SFXType.SwitchClick, transform);
                Animator anim = GetComponent<Animator>();
                if (anim != null)
                {
                    anim.Play("Used");
                    obj.GetComponent<Animator>().Play("SwitchOn");
                    obj.GetComponent<Light2D>().lightCookieSprite = GetComponent<SpriteRenderer>().sprite;
                }

                if (ind == 0)
                {
                    nextEvent.gameObject.SetActive(false);
                }
                else if (ind == 1)
                {
                    nextEvent.gameObject.SetActive(true);
                }
                break;

            case EventType.Light:
                GameManager.Inst.globalLight.intensity = eventVar.value;
                GameManager.Inst.player.playerLight.intensity = eventVar.ind;
                if (eventVar.nextEvent != null) { eventVar.nextEvent.EventAction(eventVar.nextEvent); }
                break;

            case EventType.Delay:
                StartCoroutine(DelayEvent(eventVar.value, eventVar.nextEvent));
                this.isCheck = true;
                break;

            case EventType.Fade:
                if (eventVar.ind == 1) { GameManager.Inst.uiManager.FadeIn(eventVar.value); }
                else { GameManager.Inst.uiManager.FadeOut(eventVar.value); }
                if (eventVar.nextEvent != null) { eventVar.nextEvent.EventAction(eventVar.nextEvent); }
                break;

            case EventType.FadeTalk:
                if (eventVar.ind == 1) { GameManager.Inst.uiManager.FadeTalkIn(eventVar.value); }
                else { GameManager.Inst.uiManager.FadeTalkOut(eventVar.value); }
                if (eventVar.nextEvent != null) { eventVar.nextEvent.EventAction(eventVar.nextEvent); }
                break;

            case EventType.Monster:
                if (GameManager.Inst.player.invincible)
                {
                    ind -= 1;
                    if (ind <= 0)
                    { 
                        Animator anim_ = GetComponent<Animator>();
                        anim_.SetTrigger("Dead");
                    }
                }
                break;

            case EventType.Camera:
                StartCoroutine(CameraWalk(eventVar.value, eventVar.value2, eventVar.ind, eventVar.str, eventVar.nextEvent));
                break;

            case EventType.BGMSet:
                if (ind == -1) { SoundManager.inst.bgmPlayer.Stop(); }
                else
                {
                    SoundManager.inst.bgmPlayer.clip = SoundTable.inst.bgmClips[ind];
                    SoundManager.inst.bgmPlayer.Play();
                }
                if (eventVar.nextEvent != null) { eventVar.nextEvent.EventAction(eventVar.nextEvent); }
                break;

            case EventType.SFXSet:
                if (value == 0)
                    SoundManager.inst.PlaySFX((SoundManager.SFXType)ind, transform);
                else
                   SoundManager.inst.PlayUISFX((SoundManager.UISFXType)ind);

                if (eventVar.nextEvent != null) { eventVar.nextEvent.EventAction(eventVar.nextEvent); }
                break;

            case EventType.Object:
                if (ind == 0)
                {
                    obj.SetActive(false);
                }
                else if (ind == 1)
                {
                    obj.SetActive(true);
                }
                if (eventVar.nextEvent != null) { eventVar.nextEvent.EventAction(eventVar.nextEvent); }
                break;

            case EventType.BossOn:
                obj.SetActive(true);
                GameManager.Inst.uiManager.bossBar.gameObject.SetActive(true);
                GameManager.Inst.uiManager.bossNow = obj.GetComponent<Boss>();
                GameManager.Inst.uiManager.isBoss = true;
                break;

            case EventType.GoTitle:
                LoadingSystem.MoveScene("Title");
                break;

            case EventType.ShowEpisode:
                GameManager.Inst.uiManager.EpisodeTitleShow(ind, value, value2);
                if (eventVar.nextEvent != null) { eventVar.nextEvent.EventAction(eventVar.nextEvent); }
                break;

            case EventType.ShowFin:
                GameManager.Inst.uiManager.EpisodeFinShow(ind, value, value2);
                if (eventVar.nextEvent != null) { eventVar.nextEvent.EventAction(eventVar.nextEvent); }
                break;

            case EventType.Throwzone:
                GameManager.Inst.player.ThrowPlayer(value, value2);
                break;

            default:
                break;
        }


        if (isSeveral == false) { isCheck = true; }
    }

    IEnumerator CameraWalk(float value, float value2, int speed, string move, EventSystem eventSys)
    {
        GameManager.Inst.isDelay = true;

        float delay = value;
        float delayTime = 0f;
        Vector3 camVec = Vector3.zero;

        while (delayTime < delay)
        {
            GameManager.Inst.cam.GetComponent<CinemachineCameraOffset>().Offset = camVec;
            if (move == "Hor")
            {
                camVec += new Vector3(Time.deltaTime * speed, 0, 0);
            }
            else if (move == "Vec")
            {
                camVec += new Vector3(0, Time.deltaTime * speed, 0);
            }

            delayTime += Time.deltaTime;
            yield return new WaitForSeconds(Time.deltaTime);
        }

        float delayTime2 = 0f;
        yield return new WaitForSeconds(value2);

        while (delayTime2 < delay)
        {
            GameManager.Inst.cam.GetComponent<CinemachineCameraOffset>().Offset = camVec;
            if (move == "Hor")
            {
                camVec -= new Vector3(Time.deltaTime * speed, 0, 0);
            }
            else if (move == "Vec")
            {
                camVec -= new Vector3(0, Time.deltaTime * speed, 0);
            }

            delayTime2 += Time.deltaTime;
            yield return new WaitForSeconds(Time.deltaTime);
        }

        GameManager.Inst.isDelay = false;
        eventSys.EventAction(eventSys);
    }

    IEnumerator DelayEvent(float value, EventSystem eventSys)
    {
        GameManager.Inst.isDelay = true;

        float delay = value;
        float delayTime = 0f;

        while (delayTime < delay)
        {
            delayTime += Time.deltaTime;
            yield return new WaitForSeconds(Time.deltaTime);
        }

        GameManager.Inst.isDelay = false;
        eventSys.EventAction(eventSys);
    }

    IEnumerator MoveMap(EventSystem eventSys)
    {
        float delay = 0f;
        float delayTime = eventSys.value;
        GameManager.Inst.uiManager.FadeOut(eventSys.value);

        while (delay < delayTime)
        {
            delay += Time.deltaTime;
            yield return new WaitForSeconds(Time.deltaTime);
        }

        LoadingSystem.MoveScene(eventSys.str);
    }

    public void OnTriggerEnter2D(Collider2D collision)
    {
        if (type == EventType.None) { return; }
        if (isCheck) { return; }

        if (type == EventType.Gate)
            colliderCount += 1;

        if (collision.CompareTag("Player"))
        {
            EventAction(this);
        }

        else if (type == EventType.Gate && collision.CompareTag("cube"))
        {
            EventAction(this);
        }
    }

    public void OnTriggerExit2D(Collider2D collision)
    {
        if (type == EventType.None) { return; }
        if (isSeveral == false) { return; }

        if (type == EventType.Gate)
        {
            colliderCount -= 1;
            if (isSeveral)
            {
                if (colliderCount > 0) { return; }

                Animator anim = GetComponent<Animator>();
                if (anim != null)
                {
                    anim.Play("Normal");
                    obj.GetComponent<Animator>().Play("SwitchOff");
                    obj.GetComponent<Light2D>().lightCookieSprite = GetComponent<SpriteRenderer>().sprite;
                }
                SoundManager.inst.PlaySFX(SoundManager.SFXType.SwitchClick, transform);

                if (ind == 0)
                {
                    nextEvent.gameObject.SetActive(true);
                }
                else if (ind == 1)
                {
                    nextEvent.gameObject.SetActive(false);
                }

                isCheck = false;
            }
        }

        if (collision.CompareTag("Player"))
        {
            if (!isSeveral)
            {
                isCheck = false;
            }
        }
    }

    public bool BranchEvent(int index)
    {
        switch (branchDatas[index].branchType)
        {
            case EventType.Value:
                if (GameManager.Inst.countValue >= branchDatas[index].condition)
                {
                    branchDatas[index].nextEvent.EventAction(branchDatas[index].nextEvent);
                    return true;
                }
                break;

            case EventType.Timer:
                if (GameManager.Inst.timer <= branchDatas[index].condition)
                {
                    branchDatas[index].nextEvent.EventAction(branchDatas[index].nextEvent);
                    return true;
                }
                break;
        }

        return false;
    }
}

[System.Serializable]
public class BranchData
{
    public EventType branchType;
    public float condition;
    public EventSystem nextEvent;
}
