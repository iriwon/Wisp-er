using UnityEngine;

/// <summary>
/// 이 영역에 플레이어가 있으면 중력을 반전시킵니다.
/// 활성화/비활성화는 GameObject.SetActive 또는 Sensor 이벤트로 제어합니다.
/// </summary>
[RequireComponent(typeof(BoxCollider2D))]
public class GravityZone : MonoBehaviour
{
    [Header("시각 효과 (선택)")]
    private SpriteRenderer zoneVisual;

    void Awake()
    {
        zoneVisual = GetComponent<SpriteRenderer>();
        // Collider Trigger 확인
        GetComponent<Collider2D>().isTrigger = true;
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            PlayerController player = other.GetComponent<PlayerController>();
            if (player != null)
            {
                player.SetGravityInverted(true);
                Debug.Log("중력 반전 진입!");
            }
        }
    }

    void OnTriggerExit2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            PlayerController player = other.GetComponent<PlayerController>();
            if (player != null)
            {
                player.SetGravityInverted(false);
                Debug.Log("중력 정상화 (구역 이탈)");
            }
        }
    }
}
