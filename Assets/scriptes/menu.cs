using UnityEngine;
using UnityEngine.SceneManagement;

public class menu : MonoBehaviour
{
    
   public void play()
    {
        SceneManager.LoadScene("game");
    }

    // Update is called once per frame
   public void exit()
    {
        Application.Quit();
    }
}
