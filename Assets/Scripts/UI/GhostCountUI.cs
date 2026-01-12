using UnityEngine;
using UnityEngine.UI;
using TMPro;

/// <summary>
/// 현재 활성화된 잔상 개수를 표시하는 UI 스크립트
/// </summary>
public class GhostCountUI : MonoBehaviour
{
    [Header("UI 참조")]
    [Tooltip("잔상 개수를 표시할 TextMeshPro 텍스트")]
    public TextMeshProUGUI ghostCountText;

    [Tooltip("잔상 개수를 표시할 Legacy Text (TMP가 없을 경우)")]
    public Text legacyGhostCountText;

    [Header("표시 형식")]
    [Tooltip("표시 형식 (예: 'Ghosts: {0}/{1}')")]
    public string displayFormat = "잔상: {0}/{1}";

    [Header("애니메이션")]
    [Tooltip("숫자 변경 시 펄스 효과")]
    public bool enablePulseEffect = true;
    public float pulseScale = 1.2f;
    public float pulseDuration = 0.2f;

    private GhostManager ghostManager;
    private int lastCount = -1;
    private Vector3 originalScale;

    void Start()
    {
        // GhostManager 찾기
        ghostManager = FindFirstObjectByType<GhostManager>();

        if (ghostManager == null)
        {
            Debug.LogWarning("GhostCountUI: GhostManager를 찾을 수 없습니다.");
        }

        // 원본 스케일 저장
        originalScale = transform.localScale;

        // 초기 업데이트
        UpdateUI();
    }

    void Update()
    {
        UpdateUI();
    }

    /// <summary>
    /// UI 텍스트를 업데이트합니다.
    /// </summary>
    private void UpdateUI()
    {
        if (ghostManager == null) return;

        int currentCount = ghostManager.GetGhostCount();
        int maxCount = ghostManager.maxGhostCount;

        // 텍스트 업데이트
        string displayText = string.Format(displayFormat, currentCount, maxCount);

        if (ghostCountText != null)
        {
            ghostCountText.text = displayText;
        }
        else if (legacyGhostCountText != null)
        {
            legacyGhostCountText.text = displayText;
        }

        // 숫자가 변경되었을 때 펄스 효과
        if (currentCount != lastCount && enablePulseEffect)
        {
            if (lastCount != -1) // 첫 프레임 제외
            {
                StopAllCoroutines();
                StartCoroutine(PulseEffect());
            }
            lastCount = currentCount;
        }
    }

    /// <summary>
    /// 펄스 애니메이션 효과
    /// </summary>
    private System.Collections.IEnumerator PulseEffect()
    {
        float elapsed = 0f;
        float halfDuration = pulseDuration / 2f;

        // 확대
        while (elapsed < halfDuration)
        {
            elapsed += Time.deltaTime;
            float t = elapsed / halfDuration;
            transform.localScale = Vector3.Lerp(originalScale, originalScale * pulseScale, t);
            yield return null;
        }

        elapsed = 0f;

        // 축소
        while (elapsed < halfDuration)
        {
            elapsed += Time.deltaTime;
            float t = elapsed / halfDuration;
            transform.localScale = Vector3.Lerp(originalScale * pulseScale, originalScale, t);
            yield return null;
        }

        transform.localScale = originalScale;
    }

    /// <summary>
    /// 잔상 개수에 따른 색상 변경 (선택적)
    /// </summary>
    public void SetColorByCount(int count, int max)
    {
        Color color;

        float ratio = (float)count / max;
        if (ratio >= 1f)
        {
            color = Color.red; // 최대 도달
        }
        else if (ratio >= 0.66f)
        {
            color = new Color(1f, 0.5f, 0f); // 주황색
        }
        else
        {
            color = Color.white; // 기본
        }

        if (ghostCountText != null)
        {
            ghostCountText.color = color;
        }
        else if (legacyGhostCountText != null)
        {
            legacyGhostCountText.color = color;
        }
    }
}
