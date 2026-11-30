using UnityEngine;

public class playercollision : MonoBehaviour
{
    private gamemanager gamemanager;
    private void Awake()
    {
        gamemanager = FindAnyObjectByType<gamemanager>();
    }
    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("coin"))
        {
            Destroy(collision.gameObject);
            gamemanager.addcore(1);
        }
        else if(collision.CompareTag("trap"))
        {
            gamemanager.gameover();
        }
        else if (collision.CompareTag("enemy"))
        {
            gamemanager.gameover();
        }
        
        else if (collision.CompareTag("key"))
        {
            Destroy(collision.gameObject);
            gamemanager.gamewin();
        }
    }

}
