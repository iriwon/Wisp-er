using UnityEngine;
using TMPro;
using System.Collections;

/// <summary>
/// 튜토리얼 텍스트 매니저
/// 특정 텍스트를 페이드 인/아웃으로 표시/숨김
/// </summary>
public class TutorialManager : MonoBehaviour
{
    public static TutorialManager Instance { get; private set; }

    [Header("설정")]
    [Tooltip("페이드 인/아웃 시간")]
    public float fadeDuration = 0.5f;

    [Tooltip("텍스트 표시 유지 시간")]
    public float displayDuration = 5f;

    private Coroutine currentTutorialCoroutine;

    void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
        }
        else
        {
            Destroy(gameObject);
        }
    }

    /// <summary>
    /// 특정 튜토리얼 텍스트를 페이드 인 -> 유지 -> 페이드 아웃
    /// </summary>
    /// <param name="tutorialText">표시할 TextMeshProUGUI</param>
    public void ShowTutorial(TextMeshProUGUI tutorialText)
    {
        if (tutorialText == null) return;

        // 기존 코루틴 중단 (다른 튜토리얼이 실행 중이면)
        if (currentTutorialCoroutine != null)
        {
            StopCoroutine(currentTutorialCoroutine);
        }

        currentTutorialCoroutine = StartCoroutine(TutorialSequence(tutorialText));
    }

    /// <summary>
    /// 특정 튜토리얼 텍스트를 커스텀 시간으로 표시
    /// </summary>
    public void ShowTutorial(TextMeshProUGUI tutorialText, float customDisplayDuration)
    {
        if (tutorialText == null) return;

        if (currentTutorialCoroutine != null)
        {
            StopCoroutine(currentTutorialCoroutine);
        }

        currentTutorialCoroutine = StartCoroutine(TutorialSequence(tutorialText, customDisplayDuration));
    }

    private IEnumerator TutorialSequence(TextMeshProUGUI text, float? customDuration = null)
    {
        float duration = customDuration ?? displayDuration;

        // 초기 상태: 투명
        text.gameObject.SetActive(true);
        Color color = text.color;
        color.a = 0f;
        text.color = color;

        // 페이드 인
        float elapsed = 0f;
        while (elapsed < fadeDuration)
        {
            elapsed += Time.deltaTime;
            color.a = Mathf.Lerp(0f, 1f, elapsed / fadeDuration);
            text.color = color;
            yield return null;
        }
        color.a = 1f;
        text.color = color;

        // 유지
        yield return new WaitForSeconds(duration);

        // 페이드 아웃
        elapsed = 0f;
        while (elapsed < fadeDuration)
        {
            elapsed += Time.deltaTime;
            color.a = Mathf.Lerp(1f, 0f, elapsed / fadeDuration);
            text.color = color;
            yield return null;
        }
        color.a = 0f;
        text.color = color;

        text.gameObject.SetActive(false);
        currentTutorialCoroutine = null;
    }

    /// <summary>
    /// 현재 표시중인 튜토리얼 즉시 숨기기
    /// </summary>
    public void HideCurrentTutorial()
    {
        if (currentTutorialCoroutine != null)
        {
            StopCoroutine(currentTutorialCoroutine);
            currentTutorialCoroutine = null;
        }
    }
}
