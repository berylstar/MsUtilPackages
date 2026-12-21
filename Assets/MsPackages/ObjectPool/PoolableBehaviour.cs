using UnityEngine;

/// <summary>
/// ObjectPoolManager에서 실행할 수 있도록 하는 풀링 명령 인터페이스
/// </summary>
public interface IPoolableCommander
{
    /// <summary>
    /// 풀에서 꺼낼때 처리
    /// </summary>
    void SetUsed();

    /// <summary>
    /// 풀로 되돌릴때 처리
    /// </summary>
    void SetReleased();
}

public class PoolableBehaviour : MonoBehaviour, IPoolableCommander
{
    [Header("Poolable")]
    [SerializeField] private EPoolableType poolType;
    public EPoolableType PoolType => poolType;

    [SerializeField] private MonoBehaviour mainComponent;
    public MonoBehaviour MainComponent => mainComponent;

    /// <summary>
    /// 풀에서 꺼내 사용중인지 여부
    /// </summary>
    public bool IsSpawned { get; private set; }

    /// <summary>
    /// 풀에서 꺼낼 때마다 1씩 증가하는 번호. 지연 호출이 예약 시점과 같은 사용 회차인지 확인할 때 쓴다.
    /// 풀로 반환된 객체가 곧바로 다시 꺼내져도 <see cref="IsSpawned"/>만으로는 구분할 수 없으므로,
    /// 예약할 때 번호를 보관해 두고 실행할 때 같은 번호인지 비교한다. 패키지 밖의 게임 코드에서도 읽을 수 있도록 public이다
    /// </summary>
    public uint SpawnVersion { get; private set; }

    /// <summary>
    /// 풀에서 꺼낼때 처리
    /// </summary>
    void IPoolableCommander.SetUsed()
    {
        if (IsSpawned)
            return;

        IsSpawned = true;
        SpawnVersion += 1;

        this.gameObject.SetActive(true);
        (mainComponent as IPoolable)?.OnSpawned();
    }

    /// <summary>
    /// 풀로 되돌릴때 처리
    /// </summary>
    void IPoolableCommander.SetReleased()
    {
        if (IsSpawned == false)
            return;

        IsSpawned = false;

        (mainComponent as IPoolable)?.OnDespawned();
        this.gameObject.SetActive(false);
    }

    /// <summary>
    /// 이 오브젝트를 풀로 되돌린다
    /// </summary>
    public void ReturnToPool()
    {
        ObjectPoolManager.ReturnToPool(this);
    }
}
