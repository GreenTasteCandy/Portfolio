using System.Collections;
using UnityEngine;
using UnityEngine.Rendering.Universal;

public class AttackBullet : MonoBehaviour
{
    public CircleCollider2D collider;
    public Animator anim;
    public AnimatorOverrideController[] animCon;
    public Light2D light2D;

    public bool isUnstoppable;
    public int dmg;
    float speed;
    bool isFreeze = false;

    public void FireBullet(float speed, Vector2 dir, float time, bool isStop, int dmg)
    {
        StopAllCoroutines();
        isUnstoppable = isStop;
        this.dmg = dmg;

        if (isUnstoppable == true)
        {
            anim.runtimeAnimatorController = animCon[1];
            light2D.color = new Color(1f, 0.4f, 1f);
        }
        else
        {
            //collider.radius = 0.25f;
            if (dmg == 1)
            {
                anim.runtimeAnimatorController = animCon[0];
                light2D.color = new Color(1f, 0.4f, 0.4f);
            }
            else
            {
                anim.runtimeAnimatorController = animCon[2];
                light2D.color = new Color(1f, 0.4f, 0.4f);
            }
        }

        light2D.lightCookieSprite = GetComponent<SpriteRenderer>().sprite;

        StartCoroutine(Shoot(speed, dir, time));
    }

    IEnumerator Shoot(float speed, Vector2 dir, float time)
    {
        float delay = 0f;

        while (delay < time)
        {
            if (!isUnstoppable)
            {
                RaycastHit2D hit = Physics2D.Raycast(transform.position, Vector2.zero, 1f, LayerMask.GetMask("Ground"));
                if (!isFreeze)
                {
                    transform.Translate(dir * speed * Time.deltaTime);
                    if (hit.collider != null)
                    {
                        if (hit.collider.gameObject.tag == "Dimension")
                        {
                            GameManager.Inst.player.skillSystem.explosionGauge += dmg;
                            break;
                            //isFreeze = true;
                        }
                    }
                }
                /*else
                {
                    if (hit.collider == null || hit.collider.gameObject.tag != "Dimension")
                    {
                        isFreeze = false;
                    }
                }*/
            }
            else
            {
                transform.Translate(dir * speed * Time.deltaTime);
            }
            
            delay += Time.deltaTime;
            yield return new WaitForSeconds(Time.deltaTime);
        }

        gameObject.SetActive(false);
    }
}
