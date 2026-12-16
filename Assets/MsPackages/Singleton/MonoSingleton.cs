using UnityEngine;

/// <summary>
/// 싱글톤 패턴을 위한 클래스
/// </summary>
public class MonoSingleton<T> : MonoBehaviour where T : MonoBehaviour
{
    private static T _instance;

    public static T Instance
    {
        get
        {
            if (_instance == null)
            {
                // 씬에 배치된 인스턴스 탐색
                //var obj = FindObjectsOfType<T>();
                var findObject = FindFirstObjectByType<T>();

                if (findObject == null)
                {
                    // 새로 생성
                    var singletonObject = new GameObject(typeof(T).Name).AddComponent<T>();
                    _instance = singletonObject;
                }
                else
                {
                    _instance = findObject;
                }
            }

            return _instance;
        }
    }

    /// <summary>
    /// 인스턴스 등록. 다른 인스턴스가 이미 있으면 자신을 파괴하고, 그 외에는 항상 씬 전환 시 유지되도록 등록한다.
    /// Instance 접근으로 _instance가 Awake보다 먼저 채워진 경우에도 DontDestroyOnLoad가 누락되지 않게 한다.
    /// </summary>
    protected virtual void Awake()
    {
        // 이미 다른 인스턴스가 있으면 기존 인스턴스를 사용하고 자신은 파괴
        if (_instance != null && _instance != this)
        {
            Destroy(base.gameObject);
            return;
        }

        // 인스턴스가 없거나 Instance 접근으로 이미 자신이 등록된 경우에도 씬 전환 시 유지
        _instance = this as T;
        DontDestroyOnLoad(base.gameObject);
    }

    protected virtual void OnDestroy()
    {
        if (_instance == this)
        {
            _instance = null;
        }
    }
}