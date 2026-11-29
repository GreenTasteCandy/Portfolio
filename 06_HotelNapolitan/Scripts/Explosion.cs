using UnityEngine;

public class Explosion : MonoBehaviour
{
    public void ExplosionEnd()
    {
        gameObject.SetActive(false);
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        EventSystem events = collision.GetComponent<EventSystem>();

        if (events != null)
        {
            if (events.type == EventType.Breakwall || events.type == EventType.Bullet)
            {
                collision.gameObject.SetActive(false);
            }
        }
    }
}
