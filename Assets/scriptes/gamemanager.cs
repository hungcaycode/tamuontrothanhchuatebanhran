using UnityEngine;
using UnityEngine.SocialPlatforms.Impl;
using TMPro;
using UnityEditor.Rendering;
using UnityEngine.SceneManagement;

public class gamemanager : MonoBehaviour
{
    private int core = 0;
    [SerializeField] private TextMeshProUGUI scoretext;
    [SerializeField] private GameObject gameoverui;
    [SerializeField] private GameObject gamewinui;

    private bool isgameover=false;
    private bool isgamewin = false;
    

    void Start()
    {
        updatescore();
        gameoverui.SetActive(false);
        gamewinui.SetActive(false);
    }


    void Update()
    {
        
    }
    public void addcore (int points)
    { if (!isgameover&&!isgamewin)
        {
            core += points;
            updatescore();
        }
    }
    private void updatescore()
    {
        scoretext.text= core.ToString();
    }
    public void gameover()
    {
        isgameover = true;
        core = 0;
        Time.timeScale = 0;
        gameoverui.SetActive(true);
    }
    public void gamewin()
    {
        isgamewin = true;
        core = 0;
        Time.timeScale = 0;
        gamewinui.SetActive(true);
    }
    public void restargame()
    {
        Debug.Log("RESTART BUTTON PRESSED");    
        isgameover = false;
        core = 0;
        updatescore();
        Time.timeScale = 1;
        SceneManager.LoadScene("game");
    }
    public void gotomenu()
    {
      
        SceneManager.LoadScene("menu");
        Time.timeScale= 1;
    }
    public bool Isgameover()
    {
        return isgameover;
    }
    public bool Isgamewin()
    {
        return isgamewin;
    }
}
