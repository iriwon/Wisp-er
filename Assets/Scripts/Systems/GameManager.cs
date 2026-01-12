using UnityEngine;
using UnityEngine.SceneManagement;

/// <summary>
/// 게임 전체 상태를 관리하는 싱글톤 매니저
/// </summary>
public class GameManager : MonoBehaviour
{
    public static GameManager Instance { get; private set; }

    [Header("게임 상태")]
    public bool isGamePaused = false;
    public bool isPlayerDead = false;

    [Header("통계")]
    public int totalDeaths = 0;
    public int currentLevelDeaths = 0;

    [Header("설정")]
    [Tooltip("사망 후 리스폰까지의 딜레이")]
    public float respawnDelay = 0.5f;

    // 이벤트 (다른 시스템에서 구독 가능)
    public delegate void GameEvent();
    public event GameEvent OnPlayerDeath;
    public event GameEvent OnPlayerRespawn;
    public event GameEvent OnGamePause;
    public event GameEvent OnGameResume;

    void Awake()
    {
        // 싱글톤 패턴
        if (Instance == null)
        {
            Instance = this;
            // Root로 이동 후 DontDestroyOnLoad 호출
            transform.SetParent(null);
            DontDestroyOnLoad(gameObject);
        }
        else
        {
            Destroy(gameObject);
            return;
        }
    }

    void Update()
    {
        // ESC 키로 일시정지 토글
        if (Input.GetKeyDown(KeyCode.Escape))
        {
            TogglePause();
        }

        // R 키로 빠른 리스타트
        if (Input.GetKeyDown(KeyCode.R))
        {
            RestartLevel();
        }
    }

    /// <summary>
    /// 플레이어 사망 이벤트 발생
    /// </summary>
    public void PlayerDied()
    {
        totalDeaths++;
        currentLevelDeaths++;
        isPlayerDead = true;

        OnPlayerDeath?.Invoke();

        Debug.Log($"플레이어 사망! 총 사망 횟수: {totalDeaths}");
    }

    /// <summary>
    /// 플레이어 리스폰 이벤트 발생
    /// </summary>
    public void PlayerRespawned()
    {
        isPlayerDead = false;
        OnPlayerRespawn?.Invoke();
    }

    /// <summary>
    /// 게임 일시정지 토글
    /// </summary>
    public void TogglePause()
    {
        if (isGamePaused)
        {
            ResumeGame();
        }
        else
        {
            PauseGame();
        }
    }

    /// <summary>
    /// 게임 일시정지
    /// </summary>
    public void PauseGame()
    {
        isGamePaused = true;
        Time.timeScale = 0f;
        OnGamePause?.Invoke();
    }

    /// <summary>
    /// 게임 재개
    /// </summary>
    public void ResumeGame()
    {
        isGamePaused = false;
        Time.timeScale = 1f;
        OnGameResume?.Invoke();
    }

    /// <summary>
    /// 현재 레벨 재시작
    /// </summary>
    public void RestartLevel()
    {
        Time.timeScale = 1f;
        currentLevelDeaths = 0;
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }

    /// <summary>
    /// 특정 씬으로 이동
    /// </summary>
    public void LoadScene(string sceneName)
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene(sceneName);
    }

    /// <summary>
    /// 게임 종료
    /// </summary>
    public void QuitGame()
    {
        #if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;
        #else
        Application.Quit();
        #endif
    }

    [Header("잔상 통계")]
    public int totalGhostsCreated = 0;
    public int currentStageGhostsCreated = 0;

    /// <summary>
    /// 잔상 생성 카운트 증가 (Shift 키 사용 시)
    /// </summary>
    public void IncrementGhostCount()
    {
        totalGhostsCreated++;
        currentStageGhostsCreated++;
    }

    /// <summary>
    /// 현재 스테이지 잔상 카운트 초기화
    /// </summary>
    public void ResetCurrentStageGhostCount()
    {
        currentStageGhostsCreated = 0;
    }
}
