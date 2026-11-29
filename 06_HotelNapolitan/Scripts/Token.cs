using System.Collections;
using UnityEngine;
using UnityEngine.Rendering.Universal;
using UnityEngine.UI;

public class Token : MonoBehaviour
{
    public Light2D light;
    bool deactive = false;
    EventSystem eventSystem;
    public Animator animator;
    public ParticleSystem particle;

    private void Start()
    {
        eventSystem = GetComponent<EventSystem>();
    }

    public void DeactiveObject() { StartCoroutine(DeactiveToken()); }

    IEnumerator DeactiveToken()
    {
        animator.SetBool("isGet", true);
        deactive = true;

        yield return new WaitForSeconds(0.5f);

        particle.Stop();
        light.gameObject.SetActive(false);

        yield return new WaitForSeconds(2.5f);
        light.transform.localScale = Vector3.one;
        light.transform.rotation = Quaternion.identity;

        particle.Play();
        light.gameObject.SetActive(true);
        animator.SetBool("isGet", false);

        deactive = false;
        if (eventSystem.type == EventType.Skills)
        {
            eventSystem.isCheck = false;
        }
    }
}
