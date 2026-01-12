using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// 사망 좌표를 기록하는 Analytics용 스크립트
/// Unity Analytics 연동을 위한 기반 구조
/// </summary>
public class DeathLogger : MonoBehaviour
{
    public static DeathLogger Instance { get; private set; }

    [Header("설정")]
    [Tooltip("콘솔에 로그 출력 여부")]
    public bool enableConsoleLogging = true;

    [Tooltip("파일에 로그 저장 여부")]
    public bool enableFileLogging = false;

    [Header("데이터")]
    [SerializeField] private List<DeathData> deathRecords = new List<DeathData>();

    // 사망 데이터 구조체
    [System.Serializable]
    public struct DeathData
    {
        public Vector2 position;
        public float timestamp;
        public string cause;
        public int deathIndex;

        public DeathData(Vector2 pos, string deathCause, int index)
        {
            position = pos;
            timestamp = Time.time;
            cause = deathCause;
            deathIndex = index;
        }

        public override string ToString()
        {
            return $"[Death #{deathIndex}] Position: {position}, Time: {timestamp:F2}s, Cause: {cause}";
        }
    }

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
    }

    /// <summary>
    /// 사망 좌표를 기록합니다.
    /// </summary>
    /// <param name="position">사망 위치</param>
    /// <param name="cause">사망 원인 (예: "Trap", "FallDeath")</param>
    public void LogDeath(Vector2 position, string cause = "Unknown")
    {
        int deathIndex = deathRecords.Count + 1;
        DeathData data = new DeathData(position, cause, deathIndex);
        deathRecords.Add(data);

        // 콘솔 로그
        if (enableConsoleLogging)
        {
            Debug.Log($"[DeathLogger] {data}");
        }

        // 파일 로그 (추후 구현)
        if (enableFileLogging)
        {
            SaveToFile(data);
        }

        // Unity Analytics 연동 (추후 구현)
        SendToAnalytics(data);
    }

    /// <summary>
    /// 간단한 오버로드: Vector3 버전
    /// </summary>
    public void LogDeath(Vector3 position, string cause = "Unknown")
    {
        LogDeath((Vector2)position, cause);
    }

    /// <summary>
    /// 모든 사망 기록을 반환합니다.
    /// </summary>
    public List<DeathData> GetAllDeathRecords()
    {
        return new List<DeathData>(deathRecords);
    }

    /// <summary>
    /// 사망 기록을 초기화합니다.
    /// </summary>
    public void ClearRecords()
    {
        deathRecords.Clear();
        Debug.Log("[DeathLogger] 모든 기록이 초기화되었습니다.");
    }

    /// <summary>
    /// 특정 영역 내의 사망 횟수를 반환합니다.
    /// </summary>
    /// <param name="center">영역 중심</param>
    /// <param name="radius">영역 반경</param>
    public int GetDeathCountInArea(Vector2 center, float radius)
    {
        int count = 0;
        foreach (var record in deathRecords)
        {
            if (Vector2.Distance(record.position, center) <= radius)
            {
                count++;
            }
        }
        return count;
    }

    /// <summary>
    /// 사망이 가장 많이 발생한 위치 반환 (히트맵용)
    /// </summary>
    public Vector2 GetDeathHotspot()
    {
        if (deathRecords.Count == 0)
        {
            return Vector2.zero;
        }

        // 간단한 평균 계산
        Vector2 sum = Vector2.zero;
        foreach (var record in deathRecords)
        {
            sum += record.position;
        }
        return sum / deathRecords.Count;
    }

    /// <summary>
    /// 파일에 로그 저장 (추후 구현용 스텁)
    /// </summary>
    private void SaveToFile(DeathData data)
    {
        // TODO: 파일 저장 로직 구현
        // string path = Application.persistentDataPath + "/death_log.json";
        // File.AppendAllText(path, JsonUtility.ToJson(data) + "\n");
    }

    /// <summary>
    /// Unity Analytics로 전송 (추후 구현용 스텁)
    /// </summary>
    private void SendToAnalytics(DeathData data)
    {
        // TODO: Unity Analytics 연동
        // Analytics.CustomEvent("player_death", new Dictionary<string, object>
        // {
        //     { "x", data.position.x },
        //     { "y", data.position.y },
        //     { "cause", data.cause },
        //     { "time", data.timestamp }
        // });
    }

    // 에디터에서 사망 위치 시각화
    void OnDrawGizmos()
    {
        Gizmos.color = new Color(1f, 0f, 0f, 0.5f);
        foreach (var record in deathRecords)
        {
            Gizmos.DrawSphere(record.position, 0.3f);
        }
    }
}
