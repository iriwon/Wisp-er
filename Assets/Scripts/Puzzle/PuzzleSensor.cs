using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;

/// <summary>
/// 잔상(Ghost)을 감지하여 이벤트를 발생시키는 센서
/// 룬 문양 발광 및 사운드 재생 효과 포함
/// </summary>
[RequireComponent(typeof(BoxCollider2D))]
public class PuzzleSensor : MonoBehaviour
{
    [Header("설정")]
    [Tooltip("활성화에 필요한 잔상 개수")]
    public int requiredCount = 1;

    [Tooltip("센서 영역 색상 (Gizmos)")]
    public Color sensorColor = new Color(0, 1, 0, 0.3f);

    [Header("비주얼 설정")]
    [Tooltip("룬 문양 스프라이트")]
    public SpriteRenderer runeSprite;
    
    [Tooltip("감지 성공 시 재생할 사운드")]
    public AudioClip activationSound;

    [Tooltip("룬 활성화 알파값")]
    public float activeAlpha = 1.0f;
    [Tooltip("룬 비활성화 알파값")]
    public float inactiveAlpha = 0.3f;
    [Tooltip("페이드 시간")]
    public float fadeDuration = 0.5f;

    [Header("이벤트")]
    [Tooltip("조건 만족 시 발생")]
    public UnityEvent OnSatisfied;

    [Tooltip("조건 불만족 시 발생 (개수 부족 등)")]
    public UnityEvent OnUnsatisfied;

    // 내부 변수
    private List<Ghost> detectedGhosts = new List<Ghost>();
    private bool isSatisfied = false;
    private Coroutine fadeCoroutine;
    private AudioSource audioSource;

    void Start()
    {
        // Collider 설정
        BoxCollider2D col = GetComponent<BoxCollider2D>();
        if (col != null) col.isTrigger = true;

        // AudioSource 설정
        audioSource = GetComponent<AudioSource>();
        if (audioSource == null && activationSound != null)
        {
             audioSource = gameObject.AddComponent<AudioSource>();
        }

        // 비주얼 자동 할당
        if (runeSprite == null) runeSprite = GetComponent<SpriteRenderer>();
        if (runeSprite == null) runeSprite = GetComponentInChildren<SpriteRenderer>();
        
        // 초기 상태 적용 (비활성)
        if (runeSprite != null)
        {
            Color c = runeSprite.color;
            c.a = inactiveAlpha;
            runeSprite.color = c;
        }
    }

    void Update()
    {
        CleanupList();
        CheckCondition();
    }

    private void CleanupList()
    {
        int originalCount = detectedGhosts.Count;
        detectedGhosts.RemoveAll(g => g == null || g.gameObject == null);

        if (detectedGhosts.Count != originalCount)
        {
            CheckCondition();
        }
    }

    private void CheckCondition()
    {
        bool newSatisfied = detectedGhosts.Count >= requiredCount;

        if (newSatisfied != isSatisfied)
        {
            isSatisfied = newSatisfied;
            
            // 상태 변화 시 비주얼/오디오 업데이트
            UpdateVisuals(isSatisfied);

            if (isSatisfied)
            {
                OnSatisfied?.Invoke();
            }
            else
            {
                OnUnsatisfied?.Invoke();
            }
        }
    }

    private void UpdateVisuals(bool active)
    {
        // 사운드 재생 (활성화될 때만)
        if (active && activationSound != null && audioSource != null)
        {
            audioSource.PlayOneShot(activationSound);
        }

        // 룬 알파값 페이드
        if (fadeCoroutine != null) StopCoroutine(fadeCoroutine);
        fadeCoroutine = StartCoroutine(FadeRuneAlpha(active ? activeAlpha : inactiveAlpha));
    }

    private System.Collections.IEnumerator FadeRuneAlpha(float targetAlpha)
    {
        if (runeSprite == null) yield break;

        float startAlpha = runeSprite.color.a;
        float elapsed = 0f;

        while (elapsed < fadeDuration)
        {
            elapsed += Time.deltaTime;
            float t = elapsed / fadeDuration;
            // 부드러운 전환을 위한 Lerp
            float currentAlpha = Mathf.Lerp(startAlpha, targetAlpha, t);
            
            Color c = runeSprite.color;
            c.a = currentAlpha;
            runeSprite.color = c;
            
            yield return null;
        }

        Color finalColor = runeSprite.color;
        finalColor.a = targetAlpha;
        runeSprite.color = finalColor;
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        // Ghost 컴포넌트 감지
        Ghost ghost = other.GetComponent<Ghost>();
        if (ghost != null && !detectedGhosts.Contains(ghost))
        {
            detectedGhosts.Add(ghost);
        }
    }

    void OnTriggerExit2D(Collider2D other)
    {
        Ghost ghost = other.GetComponent<Ghost>();
        if (ghost != null && detectedGhosts.Contains(ghost))
        {
            detectedGhosts.Remove(ghost);
        }
    }

    void OnDrawGizmos()
    {
        Gizmos.color = sensorColor;
        BoxCollider2D box = GetComponent<BoxCollider2D>();
        if (box != null)
        {
            Gizmos.matrix = Matrix4x4.TRS(transform.position, transform.rotation, transform.localScale);
            Gizmos.DrawCube(box.offset, box.size);
            Gizmos.DrawWireCube(box.offset, box.size);
        }
    }
}
