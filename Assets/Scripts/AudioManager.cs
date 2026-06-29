using UnityEngine;

public class AudioManager : MonoBehaviour
{
    public static AudioManager instance;

    public AudioSource audioSource;

    public AudioClip salto;
    public AudioClip moneda;
    public AudioClip danio;
    public AudioClip enemigo;
    public AudioClip powerup;

    void Awake()
    {
        if (instance == null)
        {
            instance = this;
            DontDestroyOnLoad(gameObject); // opcional (mantiene audio entre escenas)
        }
        else
        {
            Destroy(gameObject);
        }
    }

    public void PlaySound(AudioClip clip)
    {
        // 🔴 Evita error si falta AudioSource
        if (audioSource == null)
        {
            Debug.LogWarning("AudioSource NO asignado en AudioManager");
            return;
        }

        // 🔴 Evita error si falta sonido
        if (clip == null)
        {
            Debug.LogWarning("AudioClip es NULL (no asignaste sonido)");
            return;
        }

        audioSource.PlayOneShot(clip);
    }
}