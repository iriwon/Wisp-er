using System.Collections.Generic;
using UnityEngine;
using Unity.Cinemachine;

/// <summary>
/// 잔상(Ghost) 생성 및 관리를 담당하는 매니저
/// Queue 기반으로 최대 개수를 관리합니다.
/// </summary>
public class GhostManager : MonoBehaviour
{
    public static GhostManager Instance { get; private set; }

    [Header("잔상 설정")]
    [Tooltip("잔상 프리팹")]
    public GameObject ghostPrefab;

    [Tooltip("잔상에 사용할 스프라이트 목록 (비어있으면 프리팹 기본값 사용)")]
    public Sprite[] ghostSprites;

    [Tooltip("최대 잔상 개수")]
    public int maxGhostCount = 3;

    [Header("효과")]
    [Tooltip("잔상 생성 시 효과음")]
    public AudioClip ghostSpawnSound;

    [Tooltip("잔상 삭제 시 페이드 아웃 효과 사용")]
    public bool useFadeOutOnRemove = true;

    [Header("카메라 흔들림 (Cinemachine Impulse)")]
    [Tooltip("잔상 생성 시 카메라 흔들림 사용")]
    public bool useScreenShake = true;

    [Tooltip("Cinemachine Impulse Source (없으면 자동 추가)")]
    public CinemachineImpulseSource impulseSource;

    [Tooltip("흔들림 강도 (Gain)")]
    [Range(0.1f, 5f)]
    public float shakeForce = 1.0f; // 기본값 상향

    [Tooltip("화면 깜빡임 효과 사용")]
    public bool useFlashEffect = true;

    [Header("이펙트")]
    [Tooltip("잔상 생성 시 터질 파티클 프리팹")]
    public GameObject ghostSpawnEffect;

    private Queue<GameObject> ghostQueue = new Queue<GameObject>();
    private AudioSource audioSource;

    void Awake()
    {
        // 싱글톤 패턴
        if (Instance == null)
        {
            Instance = this;
        }
        else
        {
            Destroy(gameObject);
            return;
        }

        // AudioSource 추가
        if (ghostSpawnSound != null)
        {
            audioSource = gameObject.AddComponent<AudioSource>();
            audioSource.playOnAwake = false;
        }

        // Cinemachine Impulse Source 설정
        SetupImpulseSource();
    }

    void Start()
    {
        // 카메라의 Impulse Listener 설정을 강제로 전역 진동으로 변경
        // (사용자가 설정을 찾지 못해도 작동하도록)
        var listener = FindFirstObjectByType<CinemachineImpulseListener>();
        if (listener != null)
        {
            listener.Use2DDistance = false;
            listener.UseCameraSpace = false;
            
            // Frequency Gain 증가 (Interpolate 때문에 뭉개지는 진동 복구)
            listener.ReactionSettings.FrequencyGain = 5.0f; // 매우 빠르게 떨리도록
            
            Debug.Log("GhostManager: 카메라의 Impulse Listener를 전역 진동 모드로 자동 설정했습니다.");
        }
    }

    /// <summary>
    /// Cinemachine Impulse Source 초기화
    /// </summary>
    private void SetupImpulseSource()
    {
        if (impulseSource == null)
        {
            impulseSource = GetComponent<CinemachineImpulseSource>();
        }

        if (impulseSource == null && useScreenShake)
        {
            impulseSource = gameObject.AddComponent<CinemachineImpulseSource>();
        }

        // 짧고 묵직한 진동 설정 (Legacy + High Frequency)
        if (impulseSource != null)
        {
            // Legacy 모드로 변경하여 더 거친 진동 유도
            impulseSource.ImpulseDefinition.ImpulseType = CinemachineImpulseDefinition.ImpulseTypes.Legacy;
            
            // 6D Shake 프로파일이 없어도 작동하도록 기본값 설정
            // (실제로는 GenerateImpulse에서 직접 벡터를 넣으므로 타입이 덜 중요할 수 있지만, Legacy가 반응성이 좋을 때가 있음)
            
            impulseSource.ImpulseDefinition.ImpulseDuration = 0.2f;

            // 감쇠 설정
            impulseSource.ImpulseDefinition.TimeEnvelope.AttackTime = 0.0f; // 즉발
            impulseSource.ImpulseDefinition.TimeEnvelope.SustainTime = 0.1f;
            impulseSource.ImpulseDefinition.TimeEnvelope.DecayTime = 0.1f;
        }
    }

    /// <summary>
    /// 플레이어가 사망했을 때 호출하는 함수
    /// </summary>
    /// <param name="deathPosition">사망 위치</param>
    public void CreateGhost(Vector3 deathPosition)
    {
        // 프리팹 체크
        if (ghostPrefab == null)
        {
            Debug.LogError("GhostManager: ghostPrefab이 할당되지 않았습니다!");
            return;
        }

        // 1. 최대 개수 도달 시 가장 오래된 잔상 제거
        if (ghostQueue.Count >= maxGhostCount)
        {
            RemoveOldestGhost();
        }

        // 2. 새 위치에 잔상 생성
        GameObject newGhost = Instantiate(ghostPrefab, deathPosition, Quaternion.identity);

        // 3. 잔상에 Ghost 컴포넌트가 없으면 추가
        if (newGhost.GetComponent<Ghost>() == null)
        {
            newGhost.AddComponent<Ghost>();
        }

        // 3-1. 랜덤 스프라이트 적용
        if (ghostSprites != null && ghostSprites.Length > 0)
        {
            SpriteRenderer sr = newGhost.GetComponent<SpriteRenderer>();
            if (sr != null)
            {
                int randomIndex = Random.Range(0, ghostSprites.Length);
                sr.sprite = ghostSprites[randomIndex];
            }
        }

        // 4. Queue에 추가
        ghostQueue.Enqueue(newGhost);

        // 5. 효과음 재생
        if (ghostSpawnSound != null && audioSource != null)
        {
            audioSource.PlayOneShot(ghostSpawnSound);
        }

        // 6. 카메라 흔들림 (잔상이 고정되는 순간의 타격감!)
        if (useScreenShake && impulseSource != null)
        {
            TriggerScreenShake(deathPosition);
        }

        // 7. 화면 깜빡임
        if (useFlashEffect && SceneTransitionManager.Instance != null)
        {
            SceneTransitionManager.Instance.FlashScreen(0.05f, 0.2f);
        }

        // 8. 파티클 이펙트 생성 (New)
        if (ghostSpawnEffect != null)
        {
            Instantiate(ghostSpawnEffect, deathPosition, Quaternion.identity);
        }

        Debug.Log($"잔상 생성! 현재 개수: {ghostQueue.Count}/{maxGhostCount}");
    }

    /// <summary>
    /// 카메라 흔들림 발생 (Cinemachine Impulse)
    /// </summary>
    /// <param name="position">진동 발생 위치</param>
    private void TriggerScreenShake(Vector3 position)
    {
        if (impulseSource == null) return;

        // Randomize: 매번 조금씩 다른 방향으로 튀어서 생동감 부여
        float randomAngle = Random.Range(0f, 360f);
        Vector3 direction = new Vector3(Mathf.Cos(randomAngle), Mathf.Sin(randomAngle), 0f);
        
        // 보간(Interpolate) 때문에 뭉개지는 것을 방지하기 위해 매우 강한 힘 적용
        // Random Range로 약간의 변동성 추가
        float finalForce = shakeForce * Random.Range(0.8f, 1.2f);
        
        Vector3 shakeVelocity = direction * finalForce;
        
        impulseSource.GenerateImpulse(shakeVelocity);
        
        Debug.Log($"화면 흔들림 발생! 위치: {position}, 강도: {finalForce}");
    }

    /// <summary>
    /// 가장 오래된 잔상을 제거합니다. (FIFO)
    /// </summary>
    public void RemoveOldestGhost()
    {
        if (ghostQueue.Count > 0)
        {
            GameObject oldestGhost = ghostQueue.Dequeue();

            if (oldestGhost != null)
            {
                // 페이드 아웃 효과 사용
                if (useFadeOutOnRemove)
                {
                    Ghost ghostComponent = oldestGhost.GetComponent<Ghost>();
                    if (ghostComponent != null)
                    {
                        ghostComponent.FadeOutAndDestroy(0.5f);
                    }
                    else
                    {
                        Destroy(oldestGhost);
                    }
                }
                else
                {
                    Destroy(oldestGhost);
                }
            }
        }
    }

    /// <summary>
    /// 현재 잔상 개수를 반환합니다.
    /// </summary>
    public int GetGhostCount()
    {
        return ghostQueue.Count;
    }

    /// <summary>
    /// 모든 잔상을 제거합니다.
    /// </summary>
    public void ClearAllGhosts()
    {
        while (ghostQueue.Count > 0)
        {
            GameObject ghost = ghostQueue.Dequeue();
            if (ghost != null)
            {
                Destroy(ghost);
            }
        }

        Debug.Log("모든 잔상이 제거되었습니다.");
    }

    /// <summary>
    /// 특정 위치 근처의 잔상을 제거합니다.
    /// </summary>
    /// <param name="position">위치</param>
    /// <param name="radius">반경</param>
    public void RemoveGhostsNear(Vector3 position, float radius)
    {
        List<GameObject> toRemove = new List<GameObject>();
        List<GameObject> ghostList = new List<GameObject>(ghostQueue);

        foreach (var ghost in ghostList)
        {
            if (ghost != null && Vector3.Distance(ghost.transform.position, position) <= radius)
            {
                toRemove.Add(ghost);
            }
        }

        // Queue 재구성
        ghostQueue.Clear();
        foreach (var ghost in ghostList)
        {
            if (!toRemove.Contains(ghost) && ghost != null)
            {
                ghostQueue.Enqueue(ghost);
            }
        }

        // 제거 대상 삭제
        foreach (var ghost in toRemove)
        {
            Destroy(ghost);
        }
    }

    /// <summary>
    /// 잔상이 최대 개수인지 확인합니다.
    /// </summary>
    public bool IsMaxGhostReached()
    {
        return ghostQueue.Count >= maxGhostCount;
    }
}