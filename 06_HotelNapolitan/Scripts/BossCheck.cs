using UnityEngine;

public class BossCheck : MonoBehaviour
{
    public EventSystem nextEvent;

    bool isCheck;

    private void Update()
    {
        if (isCheck) return;

        if (GameManager.Inst.uiManager.isBoss)
        {
            if (GameManager.Inst.uiManager.bossNow.health <= 0)
            {
                nextEvent.EventAction(nextEvent);
            }
        }
    }
}
