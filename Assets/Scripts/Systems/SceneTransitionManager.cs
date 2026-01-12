using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

/// <summary>
/// 씬 전환 및 페이드 효과, 그리고 타격감용 플래시 효과를 분리 관리하는 매니저
/// </summary>
public class SceneTransitionManager : MonoBehaviour
{
    public static SceneTransitionManager Instance { get; private set; }

    [Header("페이드 설정 (Black)")]
    [Tooltip("씬 전환용 검정 이미지 패널")]
    public Image fadeImage;
    public Color fadeColor = Color.black;
    public float defaultFadeDuration = 0.5f;

    [Header("플래시 설정 (White)")]
    [Tooltip("잔상 생성 시 타격감용 흰색 이미지 패널")]
    public Image flashImage;

    [Header("씬 설정")]
    public string[] worldSceneNames = { "World_1", "World_2", "World_3" };
    public int currentWorldIndex = 0;

    [Header("로딩 화면 (선택)")]
    public GameObject loadingScreen;

    private bool isTransitioning = false;
    private Coroutine flashCoroutine;

    void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
            transform.SetParent(null);
            DontDestroyOnLoad(gameObject);
        }
        else
        {
            Destroy(gameObject);
            return;
        }

        // 초기 상태 설정
        InitPanel(fadeImage, fadeColor, 0f, false);
        InitPanel(flashImage, Color.white, 0f, false);
    }

    private void InitPanel(Image img, Color color, float alpha, bool active)
    {
        if (img != null)
        {
            img.color = new Color(color.r, color.g, color.b, alpha);
            img.raycastTarget = false; // 클릭 방해 방지
            img.gameObject.SetActive(active);
        }
    }

    /// <summary>
    /// 타격감을 위한 짧은 흰색 플래시 효과
    /// </summary>
    public void FlashScreen(float duration = 0.05f, float intensity = 0.5f)
    {
        if (flashImage == null) return;
        
        if (flashCoroutine != null) StopCoroutine(flashCoroutine);
        flashCoroutine = StartCoroutine(FlashCoroutine(duration, intensity));
    }

    private System.Collections.IEnumerator FlashCoroutine(float duration, float intensity)
    {
        flashImage.gameObject.SetActive(true);
        flashImage.color = new Color(1, 1, 1, intensity);
        
        yield return new WaitForSeconds(duration);

        flashImage.color = Color.clear;
        flashImage.gameObject.SetActive(false);
        flashCoroutine = null;
    }

    #region 페이드 로직 (Scene Loading)

    public void LoadScene(string sceneName)
    {
        if (isTransitioning) return;
        StartCoroutine(LoadSceneCoroutine(sceneName));
    }

    public void LoadNextWorld()
    {
        currentWorldIndex++;
        if (currentWorldIndex < worldSceneNames.Length)
            LoadScene(worldSceneNames[currentWorldIndex]);
        else
            Debug.Log("모든 월드 클리어!");
    }

    private System.Collections.IEnumerator LoadSceneCoroutine(string sceneName)
    {
        isTransitioning = true;
        yield return FadeOut(defaultFadeDuration);

        if (loadingScreen != null) loadingScreen.SetActive(true);

        AsyncOperation asyncLoad = SceneManager.LoadSceneAsync(sceneName);
        asyncLoad.allowSceneActivation = false;

        while (asyncLoad.progress < 0.9f) yield return null;
        asyncLoad.allowSceneActivation = true;
        while (!asyncLoad.isDone) yield return null;

        if (loadingScreen != null) loadingScreen.SetActive(false);
        yield return null;
        yield return FadeIn(defaultFadeDuration);
        isTransitioning = false;
    }

    public System.Collections.IEnumerator FadeOut(float duration)
    {
        if (fadeImage == null) yield break;
        fadeImage.gameObject.SetActive(true);
        fadeImage.raycastTarget = true; // 전환 중 클릭 방지

        float elapsed = 0f;
        while (elapsed < duration)
        {
            elapsed += Time.deltaTime;
            float alpha = Mathf.Clamp01(elapsed / duration);
            fadeImage.color = new Color(fadeColor.r, fadeColor.g, fadeColor.b, alpha);
            yield return null;
        }
        fadeImage.color = new Color(fadeColor.r, fadeColor.g, fadeColor.b, 1f);
    }

    public System.Collections.IEnumerator FadeIn(float duration)
    {
        if (fadeImage == null) yield break;
        
        float elapsed = 0f;
        while (elapsed < duration)
        {
            elapsed += Time.deltaTime;
            float alpha = Mathf.Clamp01(1f - (elapsed / duration));
            fadeImage.color = new Color(fadeColor.r, fadeColor.g, fadeColor.b, alpha);
            yield return null;
        }
        
        fadeImage.color = Color.clear;
        fadeImage.raycastTarget = false;
        fadeImage.gameObject.SetActive(false);
    }
    #endregion
}
