using Unity.VisualScripting;
using UnityEngine;

public class AudioManager : MonoBehaviour
{
    public static AudioManager instance;
    public AudioSource musicAudioSource;
    public AudioSource sFXAudioSource;
    public Sound[] sounds;
    // Start is called once before the first execution of Update after the MonoBehaviour is created

    private void Awake()
    {
        if (instance == null)
        {
            instance = this;
        }
        else
        {
            Destroy(gameObject);
        }
        DontDestroyOnLoad(gameObject);


    }
    void Start()
    {

    }

    // Update is called once per frame
    void Update()
    {

    }

    public void PlayMusic(string musicName)
    {
        Sound s = System.Array.Find(sounds, sound => sound.audioName == musicName);

        if (s == null)
        {
            Debug.LogWarning("Music" + musicName + "name cannot be found");
        }
        musicAudioSource.clip = s.audioClip;
        musicAudioSource.Play();
    }

    public void PlaySFX(string sFXName)
    {
        Sound s = System.Array.Find(sounds, sound => sound.audioName == sFXName);
        if (s == null)
        {
            Debug.LogWarning("SFX:" + sFXName + "name cannot be found");
        }
        sFXAudioSource.PlayOneShot(s.audioClip);
    }
}
