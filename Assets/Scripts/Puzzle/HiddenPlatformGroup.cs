using UnityEngine;
using System.Collections;

/// <summary>
/// 숨겨진 발판들을 관리하는 그룹
/// Sensor의 신호에 따라 발판을 부드럽게 보이게 하거나 숨깁니다.
/// </summary>
public class HiddenPlatformGroup : MonoBehaviour
{
    [Header("설정")]
    [Tooltip("기본적으로 숨겨져 있는지 여부")]
    public bool startHidden = true;

    [Tooltip("나타날 때 걸리는 시간 (페이드 인)")]
    public float fadeDuration = 0.5f;

    [Tooltip("활성화 시 최종 투명도 (0~1)")]
    public float activeAlpha = 1.0f;

    [Tooltip("비활성화 시 투명도 (완전 안 보이게 하려면 0)")]
    public float inactiveAlpha = 0.0f; 

    private SpriteRenderer[] childRenderers;
    private Collider2D[] childColliders;
    private Coroutine fadeCoroutine;

    void Awake()
    {
        // 자식 오브젝트들의 컴포넌트 캐싱
        childRenderers = GetComponentsInChildren<SpriteRenderer>();
        childColliders = GetComponentsInChildren<Collider2D>();

        // 초기 상태 설정 (즉시 적용)
        ApplyState(startHidden ? false : true, true);
    }

    /// <summary>
    /// 발판 보이기/숨기기 토글
    /// Sensor 이벤트 연결용
    /// </summary>
    public void SetVisible(bool isVisible)
    {
        // Collider는 즉시 켜거나 끔 (반응성 위해)
        foreach (var col in childColliders)
        {
            col.enabled = isVisible;
        }

        // 시각적 효과는 부드럽게 (페이드)
        if (fadeCoroutine != null) StopCoroutine(fadeCoroutine);
        fadeCoroutine = StartCoroutine(FadeRoutine(isVisible));
        
        Debug.Log($"[HiddenPlatform] 상태 변경: {(isVisible ? "보임" : "숨김")}");
    }

    private void ApplyState(bool isVisible, bool immediate)
    {
        float targetAlpha = isVisible ? activeAlpha : inactiveAlpha;
        
        foreach (var sr in childRenderers)
        {
            Color c = sr.color; // 기존 색상 유지
            c.a = immediate ? targetAlpha : sr.color.a; 
            sr.color = c;
        }

        foreach (var col in childColliders)
        {
            col.enabled = isVisible;
        }
    }

    private IEnumerator FadeRoutine(bool isVisible)
    {
        float targetAlpha = isVisible ? activeAlpha : inactiveAlpha;
        
        // 모든 렌더러의 현재 알파값 중 첫 번째를 기준으로 페이드 시작
        float startAlpha = (childRenderers.Length > 0) ? childRenderers[0].color.a : 0f;
        float elapsed = 0f;

        while (elapsed < fadeDuration)
        {
            elapsed += Time.deltaTime;
            float t = elapsed / fadeDuration;
            float currentAlpha = Mathf.Lerp(startAlpha, targetAlpha, t);

            foreach (var sr in childRenderers)
            {
                Color c = sr.color; // 기존 색상 유지
                c.a = currentAlpha;
                sr.color = c;
            }

            yield return null;
        }

        // 최종 값 적용
        foreach (var sr in childRenderers)
        {
            Color c = sr.color;
            c.a = targetAlpha;
            sr.color = c;
        }
    }
}
