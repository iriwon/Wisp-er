using UnityEngine;

/// <summary>
/// 배경 음악(BGM) 관리자
/// 씬 전환 시에도 음악이 끊기지 않고 계속 재생됩니다.
/// </summary>
public class BGMManager : MonoBehaviour
{
    public static BGMManager Instance { get; private set; }

    [Header("BGM")]
    [Tooltip("게임플레이 BGM")]
    public AudioClip gameplayBGM;

    [Tooltip("볼륨")]
    [Range(0f, 1f)]
    public float volume = 0.5f;

    [Tooltip("페이드 시간")]
    public float fadeDuration = 1f;

    private AudioSource audioSource;
    private Coroutine fadeCoroutine;

    void Awake()
    {
        // 싱글톤 패턴 (씬 전환에도 유지)
        if (Instance == null)
        {
            Instance = this;
            transform.SetParent(null);
            DontDestroyOnLoad(gameObject);
            
            SetupAudioSource();
        }
        else
        {
            Destroy(gameObject);
            return;
        }
    }

    void Start()
    {
        // 게임 시작 시 BGM 재생
        if (gameplayBGM != null)
        {
            PlayBGM(gameplayBGM);
        }
    }

    private void SetupAudioSource()
    {
        audioSource = GetComponent<AudioSource>();
        if (audioSource == null)
        {
            audioSource = gameObject.AddComponent<AudioSource>();
        }

        audioSource.loop = true;
        audioSource.playOnAwake = false;
        audioSource.volume = volume;
    }

    /// <summary>
    /// BGM 재생 (즉시)
    /// </summary>
    public void PlayBGM(AudioClip clip)
    {
        if (audioSource.clip == clip && audioSource.isPlaying) return;

        audioSource.clip = clip;
        audioSource.volume = volume;
        audioSource.Play();
    }

    /// <summary>
    /// BGM 페이드 인 재생
    /// </summary>
    public void PlayBGMWithFade(AudioClip clip)
    {
        if (fadeCoroutine != null) StopCoroutine(fadeCoroutine);
        fadeCoroutine = StartCoroutine(FadeInBGM(clip));
    }

    /// <summary>
    /// BGM 중지 (페이드 아웃)
    /// </summary>
    public void StopBGM()
    {
        if (fadeCoroutine != null) StopCoroutine(fadeCoroutine);
        fadeCoroutine = StartCoroutine(FadeOutBGM());
    }

    /// <summary>
    /// 볼륨 설정
    /// </summary>
    public void SetVolume(float newVolume)
    {
        volume = Mathf.Clamp01(newVolume);
        if (audioSource != null)
        {
            audioSource.volume = volume;
        }
    }

    private System.Collections.IEnumerator FadeInBGM(AudioClip clip)
    {
        // 기존 BGM 페이드 아웃
        if (audioSource.isPlaying)
        {
            yield return FadeOutBGM();
        }

        // 새 BGM 시작
        audioSource.clip = clip;
        audioSource.volume = 0f;
        audioSource.Play();

        // 페이드 인
        float elapsed = 0f;
        while (elapsed < fadeDuration)
        {
            elapsed += Time.deltaTime;
            audioSource.volume = Mathf.Lerp(0f, volume, elapsed / fadeDuration);
            yield return null;
        }

        audioSource.volume = volume;
    }

    private System.Collections.IEnumerator FadeOutBGM()
    {
        float startVolume = audioSource.volume;
        float elapsed = 0f;

        while (elapsed < fadeDuration)
        {
            elapsed += Time.deltaTime;
            audioSource.volume = Mathf.Lerp(startVolume, 0f, elapsed / fadeDuration);
            yield return null;
        }

        audioSource.Stop();
        audioSource.volume = 0f;
    }
}
