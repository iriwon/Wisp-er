using UnityEngine;

/// <summary>
/// 퍼즐 문 (나무 문 등)
/// Open() 호출 시 애니메이션 재생 후 사라짐
/// </summary>
[RequireComponent(typeof(Collider2D))]
public class PuzzleDoor : MonoBehaviour
{
    [Header("설정")]
    [Tooltip("문이 열릴 때 사라지는 시간")]
    public float openDuration = 1.5f;

    private SpriteRenderer spriteRenderer;
    private Collider2D col;
    private bool isOpen = false;

    void Awake()
    {
        spriteRenderer = GetComponent<SpriteRenderer>();
        col = GetComponent<Collider2D>();
    }

    /// <summary>
    /// 문 열기 (외부 이벤트에서 호출)
    /// </summary>
    public void Open()
    {
        if (isOpen) return;
        isOpen = true;

        Debug.Log($"문({name})이 열립니다.");

        // 문 열림 효과 (코루틴 실행)
        StartCoroutine(OpenRoutine());
    }

    private System.Collections.IEnumerator OpenRoutine()
    {
        // 1. 먼저 콜라이더 비활성화 (지나갈 수 있게)
        if (col != null) col.enabled = false;

        // 2. 서서히 투명해지기
        if (spriteRenderer != null)
        {
            float elapsed = 0f;
            Color startColor = spriteRenderer.color;

            while (elapsed < openDuration)
            {
                elapsed += Time.deltaTime;
                float alpha = Mathf.Lerp(1f, 0f, elapsed / openDuration);
                
                startColor.a = alpha;
                spriteRenderer.color = startColor;
                
                yield return null;
            }
        }
        else
        {
            yield return new WaitForSeconds(openDuration);
        }

        // 3. 오브젝트 제거
        Destroy(gameObject);
    }
}
