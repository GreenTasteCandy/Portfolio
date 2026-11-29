using System.Collections;
using UnityEngine;
using UnityEngine.Rendering.Universal;

public class Monster : MonoBehaviour
{
    public enum MonsterType { None = 0, Melee, Range, Turret, Boss }
    public enum MoveType { StandBy = 0, Patrol, Targetting, Attack }

    public int health = 1;
    public int dmg = 1;
    public MonsterType monsterType;
    public float patrolSpeed = 1f;
    public float targettingSpeed = 2f;
    public float chaseRange = 3f;
    public float attackRange = 1f;
    public float attackDelay = 1f;

    public MoveType moveType;

    public ParticleSystem hitParticle;
    public Light2D aura;
    public bool isDead;

    Vector2 location;
    Vector2 moveDir;
    Animator anim;
    Rigidbody2D rigid;
    SpriteRenderer renderer;
    Collider2D col;
    int groundMask;

    private void Awake()
    {
        anim = GetComponent<Animator>();
        rigid = GetComponent<Rigidbody2D>();
        renderer = GetComponent<SpriteRenderer>();
        col = GetComponent<Collider2D>();
        groundMask = LayerMask.GetMask("Ground");
    }

    private void Start()
    {
        location = transform.position;
        PatrolSetting();
    }

    private void Update()
    {
        if (health <= 0 && isDead == false)
        {
            aura.enabled = false;
            GetComponent<Collider2D>().isTrigger = true;
            rigid.gravityScale = 0f;
            rigid.linearVelocity = Vector3.zero;
            StopAllCoroutines();
            StartCoroutine(Dead());
        }

        if (transform.position.y <= -15)
        {
            transform.position = location;
            rigid.linearVelocity = Vector3.zero;
        }
    }

    public void Hit(int damage)
    {
        SoundManager.inst.PlaySFX(SoundManager.SFXType.Hit, transform);
        health -= damage;
        hitParticle.Play();
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (GameManager.Inst.player.invincible && collision.gameObject.CompareTag("Player"))
        {
            GameManager.Inst.player.skillSystem.SkillReset();
            Hit(1);
        }
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.gameObject.CompareTag("Attack"))
        {
            GameManager.Inst.player.skillSystem.SkillReset();
            Hit(1);
        }
        else if (collision.gameObject.CompareTag("Explosion"))
        {
            Hit(5);
        }
    }

    void PatrolSetting()
    {
        int rand = Random.Range(0, 5);

        if (monsterType == MonsterType.Turret)
        { ChangeState(MoveType.StandBy); }
        else
        { 
            if (rand == 0) { ChangeState(MoveType.StandBy); }
            else { ChangeState(MoveType.Patrol); }
        }
    }

    void ChangeState(MoveType state)
    {
        StopCoroutine(moveType.ToString());
        moveType = state;
        StartCoroutine(moveType.ToString());
    }

    IEnumerator Dead()
    {
        isDead = true;
        anim.SetTrigger("Dead");

        yield return new WaitForSeconds(1.5f);

        gameObject.SetActive(false);
    }

    IEnumerator StandBy()
    {
        float delay = Random.Range(3.5f, 5f);
        bool isCheck = false;
        while (delay > 0f)
        {
            RaycastHit2D checkPlayer = Physics2D.CircleCast(rigid.position, chaseRange, Vector2.zero, 0f, LayerMask.GetMask("Player"));

            if (checkPlayer.collider != null)
            {
                isCheck = true;
                break;
            }

            delay -= Time.deltaTime;
            yield return new WaitForSeconds(Time.deltaTime);
        }


        if (isCheck) { ChangeState(MoveType.Targetting); }
        else { PatrolSetting(); }
    }

    bool IsGrounded()
    {
        Bounds bounds = col.bounds;
        Vector2 origin = new Vector2(bounds.center.x, bounds.min.y);
        return Physics2D.Raycast(origin, Vector2.down, 0.15f, groundMask).collider != null;
    }

    bool HasGroundAhead(float horizontalDir)
    {
        if (Mathf.Approximately(horizontalDir, 0f)) return true;

        Bounds bounds = col.bounds;
        float aheadX = bounds.center.x + Mathf.Sign(horizontalDir) * (bounds.extents.x + 0.1f);
        Vector2 origin = new Vector2(aheadX, bounds.min.y);

        return Physics2D.Raycast(origin, Vector2.down, 1.5f, groundMask).collider != null;
    }

    bool CanMoveHorizontally(Vector2 direction)
    {
        if (Mathf.Approximately(direction.x, 0f)) return false;
        if (IsGrounded() == false) return false;
        return HasGroundAhead(Mathf.Sign(direction.x));
    }

    void FlipDirection()
    {
        if (renderer.flipX)
        {
            aura.transform.rotation = Quaternion.Euler(0, 0, 0);
            renderer.flipX = false;
            moveDir = Vector2.right;
        }
        else
        {
            aura.transform.rotation = Quaternion.Euler(0, 180, 0);
            renderer.flipX = true;
            moveDir = Vector2.left;
        }
    }

    IEnumerator Targetting()
    {
        anim.SetBool("isMove", true);
        bool isAttack = false;
        RaycastHit2D checkPlayer = Physics2D.CircleCast(rigid.position, chaseRange, Vector2.zero, 0f, LayerMask.GetMask("Player"));

        while (checkPlayer.collider != null)
        {
            Vector2 chaseDir = (GameManager.Inst.player.transform.position - transform.position).normalized;
            moveDir = monsterType == MonsterType.Turret
                ? new Vector2(chaseDir.x, 0)
                : new Vector2(Mathf.Sign(chaseDir.x), 0);

            if (monsterType != MonsterType.Turret)
            {
                if (chaseDir.x >= 0)
                {
                    aura.transform.rotation = Quaternion.Euler(0, 0, 0);
                    renderer.flipX = false;
                }
                else
                {
                    aura.transform.rotation = Quaternion.Euler(0, 180, 0);
                    renderer.flipX = true;
                }
            }

            checkPlayer = Physics2D.CircleCast(rigid.position, chaseRange, Vector2.zero, 0f, LayerMask.GetMask("Player"));
            RaycastHit2D attackPlayer = Physics2D.CircleCast(rigid.position, attackRange, Vector2.zero, 0f, LayerMask.GetMask("Player"));

            if (attackPlayer.collider != null) 
            {
                isAttack = true;
                break;
            }

            if (CanMoveHorizontally(moveDir))
            {
                rigid.linearVelocity = new Vector2(moveDir.x * targettingSpeed, rigid.linearVelocity.y);
                anim.SetBool("isMove", true);
            }
            else
            {
                rigid.linearVelocity = new Vector2(0f, rigid.linearVelocity.y);
                anim.SetBool("isMove", false);
            }

            yield return new WaitForSeconds(Time.deltaTime);
        }

        moveDir = Vector2.zero;
        rigid.linearVelocity = new Vector2(0f, rigid.linearVelocity.y);

        anim.SetBool("isMove", false);

        yield return null;

        if (isAttack) { ChangeState(MoveType.Attack); }
        else { ChangeState(MoveType.StandBy); }
    }


    IEnumerator Attack()
    {
        anim.SetTrigger("Attack");

        switch (monsterType)
        {
            case MonsterType.Melee:
                if (GameManager.Inst.player.invincible == false) { GameManager.Inst.HitDamage(dmg); }
                break;

            case MonsterType.Range:
                Vector3 dir = (GameManager.Inst.player.transform.position - transform.position).normalized;
                Transform bullet = GameManager.Inst.poolManager.GetPool(0).transform;
                bullet.transform.position = transform.position + Vector3.up;
                bullet.GetComponent<AttackBullet>().FireBullet(11f, (Vector2)dir, 5f, false, dmg);
                break;

            case MonsterType.Turret:
                for (int i = 0; i < 6; i++)
                {
                    Vector2 dir_ = new Vector2(Mathf.Cos(Mathf.PI * 2 * i / 6), Mathf.Sin(Mathf.PI * 2 * i / 6));
                    Transform bullet_ = GameManager.Inst.poolManager.GetPool(0).transform;
                    bullet_.transform.position = transform.position;
                    bullet_.GetComponent<AttackBullet>().FireBullet(11f, dir_, 5f, false, dmg);
                }
                break;
        }

        yield return new WaitForSeconds(attackDelay);

        ChangeState(MoveType.StandBy);
    }

    IEnumerator Patrol()
    {
        anim.SetBool("isMove", true);

        float patrolDelay = Random.Range(0.2f, 1f);
        float delay = 0f;
        int rand = Random.Range(0, 2);
        bool isCheck = false;

        if (rand == 0)
        {
            renderer.flipX = true;
            moveDir = Vector2.left;
        }
        else
        {
            renderer.flipX = false;
            moveDir = Vector2.right;
        }

        while (delay < patrolDelay)
        {
            if (CanMoveHorizontally(moveDir) == false)
            {
                FlipDirection();
            }

            if (CanMoveHorizontally(moveDir))
            {
                rigid.linearVelocity = new Vector2(moveDir.x * patrolSpeed, rigid.linearVelocity.y);
            }
            else
            {
                rigid.linearVelocity = new Vector2(0f, rigid.linearVelocity.y);
            }
            RaycastHit2D checkPlayer = Physics2D.CircleCast(rigid.position, chaseRange, Vector2.zero, 0f, LayerMask.GetMask("Player"));

            if (checkPlayer.collider != null)
            {
                isCheck = true;
                break;
            }

            delay += Time.deltaTime;
            yield return new WaitForSeconds(Time.deltaTime);
        }

        moveDir = Vector2.zero;
        rigid.linearVelocity = new Vector2(0f, rigid.linearVelocity.y);

        anim.SetBool("isMove", false);
        PatrolSetting();
    }
}
