using UnityEngine;
using TMPro;
using System.Collections;

public class StageNotifyUI : MonoBehaviour
{
    private TextMeshProUGUI stageNotifyText;
    // canvasGroup은 프로퍼티로 대체됨
    private RectTransform rectTransform; // 스케일 연출용

    [Header("시간 설정")]
    public float fadeDuration = 0.3f;
    public float displayDuration = 1.5f;

    // Lazy Loading 프로퍼티
    private CanvasGroup canvasGroup
    {
        get
        {
            if (_canvasGroup == null)
            {
                _canvasGroup = GetComponent<CanvasGroup>();
                if (_canvasGroup == null) _canvasGroup = gameObject.AddComponent<CanvasGroup>();
            }
            return _canvasGroup;
        }
    }
    private CanvasGroup _canvasGroup;

    void Awake()
    {
        stageNotifyText = GetComponent<TextMeshProUGUI>();
        rectTransform = GetComponent<RectTransform>();
    }

    void OnDisable()
    {
        // UI가 꺼질 때 플레이어 입력이 잠겨있다면 풀어줌
        PlayerController player = FindFirstObjectByType<PlayerController>();
        if (player != null) player.SetInputEnabled(true);
    }

    void Start()
    {
        // 초기 투명도 설정 (Lazy Loading 트리거)
        canvasGroup.alpha = 0f;

        // [수정] 시작하자마자 첫 스테이지를 띄우도록 대기 후 실행
        StartCoroutine(InitialNotifyCheck());
    }

    private IEnumerator InitialNotifyCheck()
    {
        // StageManager가 인스턴스화 될 때까지 대기
        while (StageManager.Instance == null) yield return null;
        
        // 데이터 세팅 대기 (안전하게 0.1초)
        yield return new WaitForSeconds(0.1f);
        
        // 혹시 아직도 이름이 없다면 조금 더 대기
        float timeout = 2f;
        while (string.IsNullOrEmpty(StageManager.Instance.GetCurrentStageName()) && timeout > 0)
        {
            timeout -= Time.deltaTime;
            yield return null;
        }

        string firstStage = StageManager.Instance.GetCurrentStageName();
        if (!string.IsNullOrEmpty(firstStage))
        {
            ShowStageBanner(firstStage);
        }
    }

    public void ShowStageBanner(string stageName)
    {
        stageNotifyText.text = $"{stageName}";
        StopAllCoroutines();
        StartCoroutine(BannerSequence());
    }

    private IEnumerator BannerSequence()
    {
        // 플레이어 입력 차단
        PlayerController player = FindFirstObjectByType<PlayerController>();
        if (player != null) player.SetInputEnabled(false);

        float elapsed = 0f;
        
        // 연출: 시작할 때 아주 살짝 작게 시작 (0.9 -> 1.0)
        rectTransform.localScale = Vector3.one * 0.9f;

        // 1. 페이드 인 + 스케일 업
        while (elapsed < fadeDuration)
        {
            elapsed += Time.deltaTime;
            float t = elapsed / fadeDuration;
            canvasGroup.alpha = t;
            rectTransform.localScale = Vector3.Lerp(Vector3.one * 0.9f, Vector3.one, t);
            yield return null;
        }
        canvasGroup.alpha = 1f;
        rectTransform.localScale = Vector3.one;

        yield return new WaitForSeconds(displayDuration);

        // 2. 페이드 아웃
        elapsed = 0f;
        while (elapsed < fadeDuration)
        {
            elapsed += Time.deltaTime;
            canvasGroup.alpha = 1f - (elapsed / fadeDuration);
            yield return null;
        }
        canvasGroup.alpha = 0f;

        // 플레이어 입력 재개
        if (player != null) player.SetInputEnabled(true);
    }
}