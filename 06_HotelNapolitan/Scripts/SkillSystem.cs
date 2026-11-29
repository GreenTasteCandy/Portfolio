using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using DG.Tweening;

public class SkillSystem : MonoBehaviour
{
    public GameObject cube;
    public GameObject flashTrail;
    public Image[] skills;
    public bool[] skillLocked = new bool[2];
    public float[] skillCoolTimes = new float[2] { 0.75f, 0.75f };
    public LayerMask checkFlash;
    public int explosionGauge = 0;
    public LineRenderer lineRenderer;

    List<GameObject> flashEffects = new List<GameObject>();
    Rigidbody2D rigid;
    CapsuleCollider2D capsuleCollider;
    public bool[] skillCoolDown = new bool[2];
    List<Coroutine> skillCoroutines = new List<Coroutine>();
    Vector3 mouseVec;

    bool cubeRevive = false;
    float detectRadius = 10f;
    float detectAngle = 15f;

    private void Start()
    {
        capsuleCollider = GetComponent<CapsuleCollider2D>();
        rigid = GetComponent<Rigidbody2D>();

        for (int i = 0; i < 10; i++)
        {
            GameObject flash = new GameObject();
            flash.AddComponent<SpriteRenderer>();
            flash.SetActive(false);
            flashEffects.Add(flash);
        }
    }

    public void LateUpdate()
    {

        if (explosionGauge >= 6)
        {
            StopCoroutine(CubeActive());
            Transform explosion = GameManager.Inst.poolManager.GetPool(1).transform;
            explosion.transform.position = new Vector3(cube.transform.position.x, cube.transform.position.y, 0f);
            SoundManager.inst.PlaySFX(SoundManager.SFXType.Explosion, explosion.transform);

            cube.SetActive(false);
            explosionGauge = 0;
        }
    }

    public void Rose_Flash()
    { 
        StartCoroutine(FlashTime());
    }

    IEnumerator FlashTime()
    {
        float delayTime = 0f;
        int check = 0;
        lineRenderer.enabled = true;

        while (delayTime < 0.2f)
        {
            Vector3 mousePos = Camera.main.ScreenToWorldPoint(Input.mousePosition);
            mousePos.z = 0f;

            lineRenderer.SetPosition(0, transform.position + new Vector3(0, 0.7f, 0));
            lineRenderer.SetPosition(1, mousePos);

            check += 1;
            if (check >= 25)
            {
                CreateFlashEffect(delayTime);
                check = 0;
            }

            delayTime += Time.deltaTime;
            yield return new WaitForSeconds(Time.deltaTime);

            if (GameManager.Inst.player.isFlashing == false)
            {
                FlashMove();
                break;
            }
        }

        lineRenderer.enabled = false;
        GameManager.Inst.uiManager.VPReset();
        GameManager.Inst.player.isFlashing = false;
        Time.timeScale = 1f;
    }

    public void FlashMove()
    {
        if (skillLocked[0]) { return; }
        if (skillCoolDown[0]) { return; }

        flashTrail.SetActive(true);
        mouseVec = Camera.main.ScreenToWorldPoint(Input.mousePosition);

        SoundManager.inst.PlaySFX(SoundManager.SFXType.SkillChain, transform);
        Vector2 flashVec = (mouseVec - transform.position).normalized;

        Collider2D[] hits = Physics2D.OverlapCircleAll(transform.position, detectRadius, checkFlash);

        float nearestDist = Mathf.Infinity;
        Transform nearest = null;

        foreach (Collider2D hit in hits)
        {
            Vector2 dirToTarget = (hit.transform.position - transform.position).normalized;
            float angleToTarget = Vector2.Angle(flashVec, dirToTarget);

            if (angleToTarget > detectAngle * 0.5f)
            {
                continue;
            }

            float dist = Vector2.Distance(transform.position, hit.transform.position);

            if (dist < nearestDist)
            {
                nearestDist = dist;
                nearest = hit.transform;
            }
        }

        if (nearest != null)
        {
            flashVec = (nearest.position - transform.position).normalized;
        }

        StartCoroutine(Flash(flashVec));

        skillCoroutines.Add(StartCoroutine(SkillCoolDown(0)));
        skillCoolDown[0] = true;
    }

    public void Rose_Wall()
    {
        //StopCoroutine(CubeActive());
        if (skillLocked[1]) { return; }
        if (skillCoolDown[1])
        {
            cube.SetActive(false);
            return;
        }

        mouseVec = Camera.main.ScreenToWorldPoint(Input.mousePosition);
        SoundManager.inst.PlaySFX(SoundManager.SFXType.SkillCube, transform);

        cube.SetActive(true);
        SpriteRenderer cubeSprite = cube.GetComponentInChildren<SpriteRenderer>();
        cube.GetComponentInChildren<ParticleSystem>().Play();
        cubeSprite.transform.DOScale(Vector3.zero, Time.deltaTime);

        cube.transform.position = new Vector3(mouseVec.x, mouseVec.y, 0f);
        cubeSprite.transform.DOScale(Vector3.one, 0.25f);
        Collider2D overlap = Physics2D.OverlapBox(cube.transform.position, cube.GetComponent<BoxCollider2D>().size * cube.transform.localScale, 0f, LayerMask.GetMask("Ground"));

        if (overlap != null)
        {
            Vector2 direction = (transform.position - overlap.transform.position).normalized;
            cube.transform.position = (Vector2)cube.transform.position + direction;
        }

        //StartCoroutine(CubeActive());
        skillCoroutines.Add(StartCoroutine(SkillCoolDown(1)));
        skillCoolDown[1] = true;
    }

    public void SkillReset()
    {
        for (int i = 0; i < skillCoroutines.Count; i++)
        {
            StopCoroutine(skillCoroutines[i]);
        }

        skills[0].fillAmount = 1f;
        skillCoolDown[0] = false;

        if (cubeRevive == false)
        {
            skills[1].fillAmount = 1f;
            skillCoolDown[1] = false;
        }
    }

    IEnumerator Flash(Vector2 flashVec)
    {
        float time = 0f;
        GameManager.Inst.player.invincible = true;

        GameManager.Inst.player.RotationFreeze();

        rigid.linearVelocity = flashVec.normalized * 95f;

        while (time < 0.09f)
        {
            CreateFlashEffect(time);
            time += Time.deltaTime;
            yield return new WaitForSeconds(Time.deltaTime);
        }

        if (!GameManager.Inst.player.isMove) { GameManager.Inst.player.PositionFreeze(); }
        rigid.linearVelocity = Vector2.zero;

        yield return null;

        flashTrail.SetActive(false);
        GameManager.Inst.player.invincible = false;
    }

    void CreateFlashEffect(float alpha)
    {
        GameObject flashEffect = null;
        bool isCheck = false;

        for (int i = 0; i < flashEffects.Count; i++)
        {
            if (flashEffects[i].activeSelf == false)
            {
                isCheck = true;
                flashEffect = flashEffects[i];
                break;
            }
        }

        if (isCheck == false)
        {
            GameObject flash = new GameObject();
            flash.AddComponent<SpriteRenderer>();
            flashEffects.Add(flash);
            flashEffect = flash;
        }

        flashEffect.SetActive(true);
        flashEffect.transform.position = transform.position;
        flashEffect.GetComponent<SpriteRenderer>().sprite = GameManager.Inst.player.GetComponent<SpriteRenderer>().sprite;
        flashEffect.GetComponent<SpriteRenderer>().flipX = GameManager.Inst.player.GetComponent<SpriteRenderer>().flipX;
        flashEffect.GetComponent<SpriteRenderer>().color = new Color(Random.Range(0f,1f), Random.Range(0f, 1f), Random.Range(0f, 1f), 10 * alpha);

        StartCoroutine(FlashEffect(flashEffect));
    }

    IEnumerator FlashEffect(GameObject obj)
    {
        yield return new WaitForSeconds(0.25f);

        obj.SetActive(false);
    }

    IEnumerator CubeActive()
    {
        float delay = 6.5f;
        while (delay > 0f)
        {
            delay -= Time.deltaTime;
            yield return new WaitForSeconds(Time.deltaTime);
        }

        cube.SetActive(false);
    }

    IEnumerator SkillCoolDown(int ind)
    {
        float delayTime = 0f;
        float coolTime = skillCoolTimes[ind];

        while (delayTime < coolTime)
        {
            skills[ind].fillAmount = delayTime / coolTime;

            delayTime += Time.deltaTime;
            yield return new WaitForSeconds(Time.deltaTime);
        }

        //if (cubeRevive) { cubeRevive = false; }
        skillCoolDown[ind] = false;
    }
}
