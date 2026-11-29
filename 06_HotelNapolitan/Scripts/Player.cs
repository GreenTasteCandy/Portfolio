using NUnit.Framework;
using System.Collections;
using Unity.VisualScripting;
using UnityEditor;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.Rendering.Universal;
using UnityEngine.UI;
using UnityEngine.XR;

public class Player : MonoBehaviour
{
    public float speed = 5f;
    public float sprint = 8f;
    public float jumpForce = 12f;
    public float fallMultiplier = 2.5f;
    public float lowJumpMultiplier = 2f;
    public bool invincible = false;
    public ParticleSystem hitParticle;
    
    public float coyoteTime = 0.2f;
    public float jumpBufferTime = 0.2f;

    float coyoteTimer;
    float jumpBufferTimer;

    public GameObject cube;
    Animator anim;
    SpriteRenderer spriteRenderer;
    Rigidbody2D rigid;
    Vector3 LookVec;
    Vector2 moveVec;
    Vector2 throwVec;

    public SkillSystem skillSystem;
    public Light2D playerLight;
    public bool isMove = false;
    public bool isFlashing = false;
    public bool isShooting = false;
    public bool StopMoving = false;

    bool isSprinting = false;
    bool isjumping = false;
    
    Bullet platform = null;

    private void Start()
    {
        GameSetting.Inst.playerData.health = GameSetting.Inst.playerData.maxHealth;

        anim = GetComponent<Animator>();
        rigid = GetComponent<Rigidbody2D>();
        spriteRenderer = GetComponent<SpriteRenderer>();
        skillSystem = GetComponent<SkillSystem>();
    }

    private void Update()
    {
        if (GameManager.Inst.pauseSystem.isPause) { return; }
        if (GameManager.Inst.isTalk) { return; }
        if (GameManager.Inst.isDelay) { return; }

        if (StopMoving)
        {
            transform.Translate(throwVec * Time.deltaTime);
        }
        else
        { transform.Translate(moveVec * Time.deltaTime * sprint); }

        if (platform != null)
        {
            rigid.position += (Vector2)platform.DeltaMovement;
        }

        RaycastHit2D rayhit = Physics2D.Raycast(transform.position, Vector2.down, 0.05f, LayerMask.GetMask("Ground"));

        if (rayhit == true)
        {
            coyoteTimer = coyoteTime;

            if (isjumping == true)
            {
                anim.SetBool("isJump", false);
                rigid.linearVelocity = new Vector2(moveVec.x * Time.deltaTime * sprint, rigid.linearVelocity.y);
                isjumping = false;
            }
        }

        if (rayhit == false)
        {
            coyoteTimer -= Time.deltaTime;

            if (isjumping == false)
            {
                anim.SetBool("isJump", true);
                isjumping = true;
            }
        }

        if (jumpBufferTimer > 0f)
            jumpBufferTimer -= Time.deltaTime;
    }

    private void FixedUpdate()
    {
        if (StopMoving) { return; }

        if (coyoteTimer > 0f && jumpBufferTimer > 0f)
        {
            rigid.linearVelocity = new Vector2(0f, 0f);
            rigid.linearVelocity = new Vector2(0f, jumpForce);

            jumpBufferTimer = 0f;
            coyoteTimer = 0f;
        }

        if (rigid.linearVelocity.y < 0)
        {
            rigid.gravityScale = fallMultiplier;
        }
        else if (rigid.linearVelocity.y > 0)
        {
            rigid.gravityScale = lowJumpMultiplier;
        }
        else
        {
            rigid.gravityScale = 1;
        }
    }

    public void PlayerFootsteps() { SoundManager.inst.PlayFootsteps(); }
    public void OnPause(InputAction.CallbackContext context)
    {
        if (context.performed)
        {
            GameManager.Inst.pauseSystem.Pause();
        }
    }

    public void RotationFreeze() => rigid.constraints = RigidbodyConstraints2D.FreezeRotation;
    public void PositionFreeze() => rigid.constraints = RigidbodyConstraints2D.FreezePositionX | RigidbodyConstraints2D.FreezeRotation;

    public void OnMove(InputAction.CallbackContext context)
    {
        if (GameManager.Inst.pauseSystem.isPause) { return; }
        if (GameManager.Inst.isTalk || GameManager.Inst.isDelay || StopMoving) 
        { return; }

        if (context.performed)
        {
            isMove = true;
            RotationFreeze();
        }
        else if (context.canceled)
        {
            isMove = false;
            PositionFreeze();
        }

        moveVec = context.ReadValue<Vector2>();

        if (moveVec.x > 0)
        {
            spriteRenderer.flipX = false;
        }
        else if (moveVec.x < 0)
        {
            spriteRenderer.flipX = true;
        }

        if (moveVec != Vector2.zero)
        {
            anim.SetBool("isMove", true);
        }
        else
        {
            anim.SetBool("isMove", false);
        }
    }

    public void OnSprint(InputAction.CallbackContext context)
    {
        if (GameManager.Inst.pauseSystem.isPause) { return; }
        if (GameManager.Inst.isTalk) { return; }
        if (GameManager.Inst.isDelay) { return; }

        if (context.performed) { isSprinting = true; }
        else if (context.canceled) { isSprinting = false; }

        anim.SetBool("isSprint", isSprinting);
    }

    public void OnJump(InputAction.CallbackContext context)
    {
        if (GameManager.Inst.pauseSystem.isPause) { return; }
        if (GameManager.Inst.isDelay || StopMoving) { return; }

        if (GameManager.Inst.isTalk)
        {
            if (context.performed)
            {
                if (GameManager.Inst.talkManager.textSpell) { GameManager.Inst.talkManager.StopTalkSpell(); }
                else { GameManager.Inst.talkManager.TalkNext(); }
            }
        }
        else
        {
            jumpBufferTimer = jumpBufferTime;
            /*if (context.performed && isjumping == false)
            {
                rigid.linearVelocity = new Vector2(0f, jumpForce);
            }*/
        }
    }
    public void OnLook(InputAction.CallbackContext context)
    {
        /*Vector2 vec = Mouse.current.position.ReadValue();
        LookVec = Camera.main.ScreenToWorldPoint(new Vector3(vec.x, vec.y, 0));
        LookVec.z = 0;*/
    }

    public void OnFlash(InputAction.CallbackContext context)
    {
        if (GameManager.Inst.pauseSystem.isPause) { return; }
        if (GameManager.Inst.isTalk || GameManager.Inst.isDelay || StopMoving) 
        { return; }

        if (skillSystem.skillLocked[0]) { return; }
        if (skillSystem.skillCoolDown[0]) { return; }

        if (context.started)
        {
            GameManager.Inst.uiManager.SandevistanVP();
            Time.timeScale = 0.25f;
            isFlashing = true;
            skillSystem.Rose_Flash();
        }
        else if (context.canceled)
        {
            GameManager.Inst.uiManager.VPReset();
            Time.timeScale = 1f;
            isFlashing = false;
        }
    }

    public void OnAttack(InputAction.CallbackContext context)
    {
        if (GameManager.Inst.pauseSystem.isPause) { return; }
        if (GameManager.Inst.isDelay) { return; }
        if (GameManager.Inst.isTalk) 
        {
            if (context.performed) 
            {
                if (GameManager.Inst.uiManager.isNotice) 
                {
                    SoundManager.inst.PlayUISFX(SoundManager.UISFXType.UIClick);
                    GameManager.Inst.uiManager.NoticeClose(); 
                }
                else
                {
                    if (GameManager.Inst.talkManager.textSpell) 
                    { 
                        GameManager.Inst.talkManager.StopTalkSpell(); 
                    }
                    else 
                    {
                        SoundManager.inst.PlayUISFX(SoundManager.UISFXType.UIClick);
                        GameManager.Inst.talkManager.TalkNext(); 
                    }
                }
            }
        }

        else
        {
            if (context.performed)
            {
                skillSystem.Rose_Wall();
            }
        }
    }

    public void HitAttack()
    {
        hitParticle.transform.rotation = Quaternion.Euler(0f, 0f, Random.Range(0f, 360f));
        hitParticle.Play();
        StartCoroutine(HitEffect());
    }

    IEnumerator HitEffect()
    {
        spriteRenderer.color = Color.red;
        yield return new WaitForSeconds(0.15f);
        spriteRenderer.color = Color.white;
        yield return new WaitForSeconds(0.15f);
        spriteRenderer.color = Color.red;
        yield return new WaitForSeconds(0.15f);
        spriteRenderer.color = Color.white;
        yield return new WaitForSeconds(0.15f);
        spriteRenderer.color = Color.red;
        yield return new WaitForSeconds(0.15f);
        spriteRenderer.color = Color.white;
        yield return new WaitForSeconds(0.15f);
        spriteRenderer.color = Color.red;
        yield return new WaitForSeconds(0.15f);
        spriteRenderer.color = Color.white;
    }

    public void StopMoveing()
    {
        moveVec = new Vector2(0f, moveVec.y);
        anim.SetBool("isMove", false);
        anim.SetBool("isJump", false);
        isjumping = false;
    }

    IEnumerator LightOut()
    {
        float delay = 0f;
        while (delay < 1f)
        {
            playerLight.pointLightInnerRadius = 1f * delay;
            playerLight.pointLightOuterRadius = 2.5f * delay;
            delay += Time.deltaTime;
            yield return new WaitForSeconds(Time.deltaTime);
        }

        yield return new WaitForSeconds(5f);

        delay = 0f;
        while (delay < 1f)
        {
            playerLight.pointLightInnerRadius = 1.8f * delay;
            playerLight.pointLightOuterRadius = 5f * delay;
            delay += Time.deltaTime;
            yield return new WaitForSeconds(Time.deltaTime);
        }
    }

    public void ThrowPlayer(float dir, float speed)
    {
        skillSystem.skills[0].color = Color.gray;
        skillSystem.skillLocked[0] = true;

        StopMoving = true;
        rigid.gravityScale = 0f;
        float angle = dir * Mathf.Deg2Rad;
        throwVec = new Vector2(Mathf.Cos(angle), Mathf.Sin(angle)) * speed;
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (StopMoving)
        {
            if (collision.gameObject.CompareTag("Platform") || collision.gameObject.CompareTag("Ground") || collision.gameObject.CompareTag("Dimension"))
            {
                rigid.linearVelocity = Vector2.zero;
                rigid.gravityScale = 1f;

                StopMoving = false;

                skillSystem.skills[0].color = Color.white;
                skillSystem.skillLocked[0] = false;
            }
        }

        if (collision.gameObject.CompareTag("Platform"))
        {
            platform = collision.gameObject.GetComponent<Bullet>();
        }
    }

    private void OnCollisionExit2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag("Platform"))
        {
            platform = null;
        }
    }

}
