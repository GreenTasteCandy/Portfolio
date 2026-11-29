using UnityEngine;
using UnityEngine.Rendering.Universal;

public class LightDistance : MonoBehaviour
{
    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.tag == "light")
        {
            collision.GetComponent<Light2D>().intensity = 1f;
        }
    }

    private void OnTriggerExit2D(Collider2D collision)
    {
        if (collision.tag == "light")
        {
            collision.GetComponent<Light2D>().intensity = 0f;
        }
    }
}
