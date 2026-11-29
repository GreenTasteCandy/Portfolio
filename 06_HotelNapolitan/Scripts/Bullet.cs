using UnityEngine;

public class Bullet : MonoBehaviour
{
    public float value;
    public float speed = 6f;

    public bool isUnstoppable = false;
    public bool isVertical;
    public bool isFreeze = false;
    public Vector3 moveDir;

    Vector3 vec;
    Vector3 moveVec;
    bool isReturn;
    Vector3 lastPos;

    private void Start()
    {
        vec = transform.position;

        if (isVertical) { moveVec = new Vector3(transform.position.x, transform.position.y + value, 0); }
        else { moveVec = new Vector3(transform.position.x + value, transform.position.y, 1); }
    }

    public Vector3 DeltaMovement { get; private set; }

    private void Update()
    {
        RaycastHit2D hit = Physics2D.Raycast(transform.position, Vector2.zero, 1f, LayerMask.GetMask("Ground"));

        if (!isFreeze)
        {
            Vector3 target = isReturn ? vec : moveVec;
            transform.position = Vector3.MoveTowards(transform.position, target, Time.deltaTime * speed);

            if (transform.position == target) { isReturn = !isReturn; }

            DeltaMovement = transform.position - lastPos;
            lastPos = transform.position;

            if (!isUnstoppable)
            {
                if (hit.collider != null)
                {
                    if (hit.collider.gameObject.tag == "Dimension")
                    {
                        GameManager.Inst.player.skillSystem.explosionGauge += 1;
                        gameObject.SetActive(false);
                        //isFreeze = true;
                    }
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

}
