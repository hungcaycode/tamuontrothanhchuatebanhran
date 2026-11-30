using UnityEngine;

public class audiomanager : MonoBehaviour
{
    [SerializeField] private AudioSource backgroundaudio;
    [SerializeField] private AudioSource effectaudio;
    [SerializeField] private AudioClip backgroundclip;
    [SerializeField] private AudioClip jumpclip;
    [SerializeField] private AudioClip coinclip;

    void Start()
    {
        playbackgroundmusic();
    }

    // Update is called once per frame
    void Update()
    {
        
    }
    private void playbackgroundmusic()
    {
        backgroundaudio.clip = backgroundclip;
        backgroundaudio.Play();

    }
}
