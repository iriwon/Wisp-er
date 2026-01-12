using UnityEngine;
using TMPro;
using System.Collections;

public class StageDisplayUI : MonoBehaviour
{
    private TextMeshProUGUI stageText;

    void Awake()
    {
        stageText = GetComponent<TextMeshProUGUI>();
    }

    void OnEnable()
    {
        // 씬이 시작되거나 오브젝트가 활성화될 때 실행
        StopAllCoroutines();
        StartCoroutine(WaitForStageManager());
    }

    private IEnumerator WaitForStageManager()
    {
        // StageManager 인스턴스가 생성될 때까지 대기
        while (StageManager.Instance == null)
        {
            yield return null;
        }

        // 데이터가 유효해질 때까지 잠시 대기 (Execution Order 해결)
        yield return new WaitForEndOfFrame();
        UpdateStageDisplay();
    }

    public void UpdateStageDisplay()
    {
        if (StageManager.Instance != null)
        {
            string sName = StageManager.Instance.GetCurrentStageName();
            
            // 이름이 비어있으면(Start 실행 전이면) 기본값 처리
            if (string.IsNullOrEmpty(sName)) sName = "1-1"; 
            
            stageText.text = $"{sName}";
        }
    }
}