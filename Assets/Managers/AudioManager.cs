using UnityEngine;

// Música y efectos de sonido desde un único sitio
public class AudioManager : MonoBehaviour
{
    public static AudioManager Instance { get; private set; }

    [Header("Sources")]
    // UE: AudioSource ≈ Audio Component
    [SerializeField] private AudioSource musicSource;
    [SerializeField] private AudioSource sfxSource;

    [Space]
    [Header("Clips")]
    // UE: AudioClip ≈ Sound Wave
    [SerializeField] private AudioClip shotClip;
    [SerializeField] private AudioClip explosionClip;
    [SerializeField] private AudioClip playerHitClip;
    [SerializeField] private AudioClip gameOverClip;
    [SerializeField] private AudioClip victoryClip;
    [SerializeField] private AudioClip bossMusic;
    [SerializeField] private AudioClip powerUpClip;
    [SerializeField] private AudioClip bombClip;
    [SerializeField] private AudioClip enemyShotClip;
    [SerializeField] private AudioClip bossShotClip;
    [SerializeField, Range(0f, 1f)] private float enemyShotVolume = 0.4f;

    [Space]
    [Header("Variation")]
    // Cambio aleatorio de tono para que no suene siempre igual
    [SerializeField] private float pitchVariation = 0.1f;

    private void Awake()
    {
        Instance = this;
    }

    public void PlayShot()
    {
        PlaySfx(shotClip);
    }
    public void PlayEnemyShot()
    {
        PlaySfx(enemyShotClip, enemyShotVolume);
    }

    public void PlayBossShot()
    {
        PlaySfx(bossShotClip, enemyShotVolume);
    }

    public void PlayExplosion()
    {
        PlaySfx(explosionClip);
    }

    public void PlayPlayerHit()
    {
        PlaySfx(playerHitClip);
    }
    public void PlayPowerUp()
    {
        PlaySfx(powerUpClip);
    }

    public void PlayBomb()
    {
        PlaySfx(bombClip);
    }
    public void PlayBossMusic()
    {
        musicSource.clip = bossMusic;
        musicSource.Play();
    }

    public void PauseMusic()
    {
        musicSource.Pause();
    }

    public void ResumeMusic()
    {
        musicSource.UnPause();
    }
    public void PlayGameOver()
    {
        musicSource.Stop();
        PlaySfx(gameOverClip);
    }

    public void PlayVictory()
    {
        musicSource.Stop();
        PlaySfx(victoryClip);
    }

    private void PlaySfx(AudioClip clip, float volume = 1f)
    {
        if (clip == null)
        {
            return;
        }
        sfxSource.pitch = Random.Range(1f - pitchVariation, 1f + pitchVariation);
        sfxSource.PlayOneShot(clip, volume);
    }
}