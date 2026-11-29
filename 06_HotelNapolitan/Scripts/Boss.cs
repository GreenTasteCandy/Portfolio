using DG.Tweening;
using NUnit.Framework;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UIElements;

public class Boss : MonoBehaviour
{
    public int health;
    public int maxHealth;
    public int dmg = 1;
    public int dmgSp = 5;
    public float speed;
    public ParticleSystem hitParticle;
    public ParticleSystem deadParticle;
    public bool isDead;
    public Transform[] bossPos;

    Vector2 location;
    Vector2 moveDir;
    Animator anim;
    SpriteRenderer renderer;
    List<int> positionList = new List<int>();

    public EventSystem endEvent;
    bool hitEffect = false;

    private void Awake()
    {
        anim = GetComponent<Animator>();
        renderer = GetComponent<SpriteRenderer>();
    }

    private void Start()
    {
        for (int i = 0; i < bossPos.Length; i++)
            positionList.Add(i);

        location = transform.position;
    }

    private void OnEnable()
    {
        if (positionList.Count <= 0)
        {
            for (int i = 0; i < bossPos.Length; i++)
                positionList.Add(i);
        }

        /*int randIndex = Random.Range(0, positionList.Count);
        transform.position = bossPos[positionList[randIndex]].position;
        positionList.RemoveAt(randIndex);*/

        StartCoroutine(AttackShoot());
    }

    private void Update()
    {
        if (isDead) return;

        if (health <= 0)
        {
            StopAllCoroutines();
            StartCoroutine(Dead());
        }

        if (transform.position.y <= -15)
        {
            transform.position = location;
        }
    }

    IEnumerator Dead()
    {
        isDead = true;
        deadParticle.Play();
        anim.SetTrigger("Dead");

        yield return new WaitForSeconds(5f);

        deadParticle.Stop();
        endEvent.EventAction(endEvent);
    }

    public void Hit(int damage)
    {
        SoundManager.inst.PlaySFX(SoundManager.SFXType.Hit, transform);
        health -= damage;
        GameManager.Inst.uiManager.bossBar.value = health / (float)maxHealth;
        hitParticle.Play();
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (isDead) return;

        if (collision.gameObject.CompareTag("Attack"))
        {
            Hit(1);
            StartCoroutine(ChagePosition());
        }
        else if (collision.gameObject.CompareTag("Explosion"))
        {
            Hit(5);
            StartCoroutine(ChagePosition());
        }
    }

    IEnumerator AttackShoot()
    {
        float delay = Random.Range(1.0f, 1.5f);
        yield return new WaitForSeconds(delay);

        int rand = Random.Range(0, 3);

        if (rand == 0) { StartCoroutine(AttackSpooky()); }
        else if (rand == 1) { StartCoroutine(AttackRand()); }
        else { StartCoroutine(AttackRing()); }
    }


    IEnumerator AttackSpooky()
    {
        anim.SetTrigger("Attack");

        Transform[] bullets = new Transform[2];

        for (int i = 0; i < 2; i++)
        {
            float rand = Random.Range(0, 360) * Mathf.Deg2Rad;
            Vector2 dir = new Vector2(Mathf.Cos(rand), Mathf.Sin(rand));
            bullets[i] = GameManager.Inst.poolManager.GetPool(0).transform;
            bullets[i].transform.position = transform.position;
            bullets[i].GetComponent<AttackBullet>().FireBullet(8f, dir, 5f, true, dmgSp);

            yield return new WaitForSeconds(0.1f);
        }

        yield return new WaitForSeconds(0.25f);

        for (int i = 0; i < 2; i++)
        {
            Vector2 dir = (GameManager.Inst.player.transform.position - transform.position).normalized;
            bullets[i].GetComponent<AttackBullet>().FireBullet(20f, dir, 5f, true, dmgSp);

            yield return new WaitForSeconds(0.1f);
        }

        yield return new WaitForSeconds(0.5f);

        StartCoroutine(AttackShoot());
    }

    IEnumerator AttackRing()
    {

        anim.SetTrigger("Attack");

        for (int j = 0; j < 3; j++)
        {
            for (int i = 0; i < 8; i++)
            {
                Vector2 dir = new Vector2(Mathf.Cos(Mathf.PI * 2 * i / 8), Mathf.Sin(Mathf.PI * 2 * i / 8));
                Transform bullet = GameManager.Inst.poolManager.GetPool(0).transform;
                bullet.transform.position = transform.position;
                bullet.GetComponent<AttackBullet>().FireBullet(12f, dir, 5f, false, dmg);
            }
            yield return new WaitForSeconds(0.25f);
        }

        yield return new WaitForSeconds(1f);

        StartCoroutine(AttackShoot());
    }


    IEnumerator AttackRand()
    {
        anim.SetTrigger("Attack");
        int current = 0;
        int maxBullet = Random.Range(12, 14);

        while (current < maxBullet)
        {
            float rand = Random.Range(0, 360) * Mathf.Deg2Rad;
            Vector2 dir = new Vector2(Mathf.Cos(rand), Mathf.Sin(rand));
            Transform bullet = GameManager.Inst.poolManager.GetPool(0).transform;
            bullet.transform.position = transform.position;
            bullet.GetComponent<AttackBullet>().FireBullet(12f, dir, 5f, false, dmg);

            yield return new WaitForSeconds(0.2f);
            current++;
        }

        StartCoroutine(AttackShoot());
    }

    IEnumerator ChagePosition()
    {
        hitEffect = true;

        float alpha = 1f;

        anim.SetTrigger("Effect1");
        while (alpha > 0f)
        {
            alpha -= Time.deltaTime * 5f;
            yield return new WaitForSeconds(Time.deltaTime);
        }

        if (positionList.Count <= 0)
        {
            for (int i = 0; i < bossPos.Length; i++)
                positionList.Add(i);
        }

        int randIndex = Random.Range(0, positionList.Count);
        transform.position = bossPos[positionList[randIndex]].position;
        positionList.RemoveAt(randIndex);

        anim.SetTrigger("ReturnIdle");
        while (alpha < 1f)
        {
            alpha += Time.deltaTime * 5f;
            yield return new WaitForSeconds(Time.deltaTime);
        }

        hitEffect = false;
    }

}
