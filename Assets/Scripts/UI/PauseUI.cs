using UnityEngine;
using UnityEngine.SceneManagement;

/// <summary>
/// 일시정지 메뉴 UI 제어
/// GameManager의 이벤트에 반응하여 패널 활성/비활성화
/// </summary>
public class PauseUI : MonoBehaviour
{
    [Header("UI 참조")]
    [Tooltip("일시정지 시 활성화될 전체 패널 (배경, 글자, 버튼 포함)")]
    public GameObject pausePanel;

    [Header("설정")]
    [Tooltip("타이틀 화면 씬 이름")]
    public string titleSceneName = "TitleScene";

    void Start()
    {
        // 시작 시 패널 숨김
        if (pausePanel != null)
        {
            pausePanel.SetActive(false);
        }

        // GameManager 연결
        if (GameManager.Instance != null)
        {
            GameManager.Instance.OnGamePause += ShowUI;
            GameManager.Instance.OnGameResume += HideUI;
        }

        // [중요] UI 클릭 안 됨 해결: Pause 메뉴를 화면 최상단으로 강제 이동
        // 독립적인 Canvas를 추가하여 Sorting Order를 높임
        Canvas cv = GetComponent<Canvas>();
        if (cv == null) cv = gameObject.AddComponent<Canvas>();
        cv.overrideSorting = true;
        cv.sortingOrder = 100; // 다른 UI보다 앞에 위치

        // 입력을 받기 위한 Raycaster 추가
        if (GetComponent<UnityEngine.UI.GraphicRaycaster>() == null)
        {
            gameObject.AddComponent<UnityEngine.UI.GraphicRaycaster>();
        }
    }

    void OnDestroy()
    {
        // 이벤트 해제 (메모리 누수 방지)
        if (GameManager.Instance != null)
        {
            GameManager.Instance.OnGamePause -= ShowUI;
            GameManager.Instance.OnGameResume -= HideUI;
        }
    }

    private void ShowUI()
    {
        if (pausePanel != null) pausePanel.SetActive(true);
    }

    private void HideUI()
    {
        if (pausePanel != null) pausePanel.SetActive(false);
    }

    /// <summary>
    /// [계속하기] 버튼 클릭 시 호출
    /// </summary>
    public void OnResumeClicked()
    {
        Debug.Log("[PauseUI] 계속하기 버튼 클릭됨!");
        if (GameManager.Instance == null)
        {
            Debug.LogError("[PauseUI] GameManager 인스턴스가 없습니다!");
            return;
        }
        GameManager.Instance.ResumeGame();
    }

    /// <summary>
    /// [처음으로] 버튼 클릭 시 호출
    /// </summary>
    public void OnTitleClicked()
    {
        Debug.Log("[PauseUI] 처음으로 버튼 클릭됨!");
        if (GameManager.Instance == null)
        {
            Debug.LogError("[PauseUI] GameManager 인스턴스가 없습니다!");
            return;
        }

        // 시간 정상화
        Time.timeScale = 1f;
        GameManager.Instance.isGamePaused = false;
        
        // 페이드 아웃 효과 사용
        if (SceneTransitionManager.Instance != null)
        {
            SceneTransitionManager.Instance.LoadScene(titleSceneName);
        }
        else
        {
            SceneManager.LoadScene(titleSceneName);
        }
    }
}
