using UnityEngine;
using UnityEngine.SceneManagement;

[DisallowMultipleComponent]
[RequireComponent(typeof(AudioSource))]
public class AudioManager : MonoBehaviour
{
    public AudioClip menuMusic;
    public AudioClip gameplayMusic;

    private AudioSource audioSource;
    private static AudioManager instance;

    void Awake()
    {
        // Pastikan cuma 1 AudioManager
        if (instance == null)
        {
            instance = this;

            // Pastikan ini root GameObject (syarat DontDestroyOnLoad)
            if (transform.parent != null)
            {
                transform.SetParent(null);
            }

            DontDestroyOnLoad(gameObject);

            // Ambil/siapkan AudioSource
            audioSource = GetComponent<AudioSource>();

            // Subscribe event load scene
            SceneManager.sceneLoaded += OnSceneLoaded;

            // Mulai musik untuk scene saat ini
            OnSceneLoaded(SceneManager.GetActiveScene(), LoadSceneMode.Single);
        }
        else
        {
            // Sudah ada instance lain yang aktif, hancurkan yang baru
            Destroy(gameObject);
            return;
        }
    }

    void OnDestroy()
    {
        // Lepas event agar instance yang dihancurkan tidak dipanggil lagi
        if (instance == this)
        {
            SceneManager.sceneLoaded -= OnSceneLoaded;
        }
    }

    void OnSceneLoaded(Scene scene, LoadSceneMode mode)
    {
        // Ganti musik sesuai scene
        if (scene.name == "MainMenu")
        {
            PlayMusic(menuMusic);
        }
        else
        {
            // Ganti nama berikut dengan nama scene gameplay kamu sebenarnya
            PlayMusic(gameplayMusic);
        }
    }

    void PlayMusic(AudioClip clip)
    {
        if (audioSource == null) return;

        // Jika clip null, hentikan musik
        if (clip == null)
        {
            if (audioSource.isPlaying) audioSource.Stop();
            audioSource.clip = null;
            return;
        }

        if (audioSource.clip == clip && audioSource.isPlaying)
        {
            return; // Jangan restart kalau sama dan sedang bermain
        }

        audioSource.clip = clip;
        audioSource.loop = true;
        audioSource.Play();
    }
}
