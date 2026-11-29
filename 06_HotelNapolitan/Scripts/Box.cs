using UnityEngine;

public class Box : MonoBehaviour
{
    Vector2 location;

    private void Start()
    {
        location = transform.position;
    }

    private void OnTriggerExit2D(Collider2D collision)
    {
        if (collision.transform.CompareTag("room"))
        {
            transform.position = location;
            GetComponent<Rigidbody2D>().linearVelocity = Vector2.zero;
        }
    }
}
