using UnityEngine;

public class MonsterCheck : MonoBehaviour
{
    public Monster[] Monsters;
    public GameObject wall;
    public bool isSummon;

    bool isCheckStart;
    bool isCheckEnd;

    private void Update()
    {
        if (!isCheckStart) { return; }
        if (isCheckEnd) { return; }

        int check = 0;
        for (int i = 0; i < Monsters.Length; i++)
        {
            if (Monsters[i].isDead == true)
            {
                check += 1;
            }
        }

        if (check >= Monsters.Length)
        {
            wall.SetActive(false);
            isCheckEnd = true;
        }
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (isCheckStart) { return; }

        if (collision.gameObject.CompareTag("Player"))
        {
            isCheckStart = true;
        }
    }
}
