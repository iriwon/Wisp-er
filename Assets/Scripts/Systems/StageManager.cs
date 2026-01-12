using UnityEngine;
using System.Collections.Generic;

/// <summary>
/// 월드 내의 스테이지들을 관리하는 매니저
/// 한 씬 안에서 여러 스테이지를 카메라 이동으로 전환
/// </summary>
public class StageManager : MonoBehaviour
{
    public static StageManager Instance { get; private set; }

    [Header("스테이지 설정")]
    [Tooltip("현재 월드의 스테이지 리스트 (순서대로)")]
    public List<StageData> stages = new List<StageData>();

    [Tooltip("현재 스테이지 인덱스")]
    public int currentStageIndex = 0;

    [Header("전환 설정")]
    [Tooltip("스테이지 전환 시 페이드 시간")]
    public float fadeTransitionDuration = 0.3f;

    [Header("참조")]
    [Tooltip("플레이어 Transform")]
    public Transform player;

    [Header("디버그")]
    [SerializeField] private string currentStageName = "";

    [System.Serializable]
    public class StageData
    {
        public string stageName = "1-1";
        public Transform spawnPoint;  // 플레이어 시작 위치 (카메라도 이 위치 기준으로 이동)
    }

    void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
        }
        else
        {
            Destroy(gameObject);
            return;
        }
    }

    void Start()
    {
        // 플레이어 자동 참조
        if (player == null)
        {
            GameObject playerObj = GameObject.FindGameObjectWithTag("Player");
            if (playerObj != null)
            {
                player = playerObj.transform;
            }
        }

        // 첫 번째 스테이지로 초기화
        if (stages.Count > 0)
        {
            LoadStage(0, false);
        }
    }

    /// <summary>
    /// 다음 스테이지로 이동
    /// </summary>
    public void GoToNextStage()
    {
        if (currentStageIndex < stages.Count - 1)
        {
            LoadStage(currentStageIndex + 1, true);
        }
        else
        {
            // 마지막 스테이지 클리어 = 다음 월드로
            Debug.Log("월드 클리어! 다음 씬으로 이동");
            OnWorldComplete();
        }
    }

    /// <summary>
    /// 특정 스테이지 로드
    /// </summary>
    public void LoadStage(int stageIndex, bool withTransition)
    {
        if (stageIndex < 0 || stageIndex >= stages.Count)
        {
            Debug.LogError($"잘못된 스테이지 인덱스: {stageIndex}");
            return;
        }

        currentStageIndex = stageIndex;
        StageData stage = stages[stageIndex];
        currentStageName = stage.stageName;

        if (withTransition)
        {
            StartCoroutine(TransitionToStage(stage));
        }
        else
        {
            // 즉시 이동 (게임 시작 시)
            SetPlayerPosition(stage.spawnPoint.position);
            
            // 체크포인트 설정
            if (CheckpointManager.Instance != null)
            {
                CheckpointManager.Instance.SetCheckpointPosition(stage.spawnPoint.position);
            }
        }

        Debug.Log($"스테이지 로드: {stage.stageName}");
    }

    /// <summary>
    /// 스테이지 전환 코루틴 (페이드 + 이동)
    /// </summary>
    private System.Collections.IEnumerator TransitionToStage(StageData stage)
    {
        // 페이드 아웃
        if (SceneTransitionManager.Instance != null)
        {
            yield return SceneTransitionManager.Instance.FadeOut(fadeTransitionDuration);
        }

        // 스테이지 이름이 셋팅된 직후 UI 업데이트 호출
        currentStageName = stage.stageName;
        FindObjectOfType<StageDisplayUI>()?.UpdateStageDisplay();

        // 중앙 알림 배너 실행
        FindObjectOfType<StageNotifyUI>()?.ShowStageBanner(stage.stageName);

        // 플레이어 위치 이동
        SetPlayerPosition(stage.spawnPoint.position);

        // 체크포인트 설정
        if (CheckpointManager.Instance != null)
        {
            CheckpointManager.Instance.SetCheckpointPosition(stage.spawnPoint.position);
        }

        // 잔상 초기화 (모든 잔상 제거 및 UI 갱신)
        if (GhostManager.Instance != null)
        {
            GhostManager.Instance.ClearAllGhosts();
        }

        // 스테이지별 잔상 카운트 초기화
        if (GameManager.Instance != null)
        {
            GameManager.Instance.ResetCurrentStageGhostCount();
        }

        // 잠시 대기
        yield return new WaitForSeconds(0.1f);

        // 페이드 인
        if (SceneTransitionManager.Instance != null)
        {
            yield return SceneTransitionManager.Instance.FadeIn(fadeTransitionDuration);
        }

        Debug.Log($"스테이지 전환 완료: {stage.stageName}");
    }

    /// <summary>
    /// 플레이어 위치 설정
    /// </summary>
    private void SetPlayerPosition(Vector3 position)
    {
        if (player != null)
        {
            player.position = position;
            
            // 속도 초기화
            Rigidbody2D rb = player.GetComponent<Rigidbody2D>();
            if (rb != null)
            {
                rb.linearVelocity = Vector2.zero;
            }
        }
    }

    /// <summary>
    /// 월드 클리어 시 호출
    /// </summary>
    protected virtual void OnWorldComplete()
    {
        if (SceneTransitionManager.Instance != null)
        {
            SceneTransitionManager.Instance.LoadNextWorld();
        }
    }

    /// <summary>
    /// 현재 스테이지 이름 반환
    /// </summary>
    public string GetCurrentStageName()
    {
        return currentStageName;
    }

    /// <summary>
    /// 현재 스테이지 데이터 반환
    /// </summary>
    public StageData GetCurrentStage()
    {
        if (currentStageIndex >= 0 && currentStageIndex < stages.Count)
        {
            return stages[currentStageIndex];
        }
        return null;
    }
}
