using UnityEngine;

/// <summary>
/// 풀링 리소스 목록을 <see cref="ObjectPoolManager"/>에 넘기는 프로젝트 쪽 데이터 계약.
/// 데이터 클래스, 직렬화 필드 이름, 에셋 위치는 프로젝트가 정하고 패키지는 풀링 타입과 프리팹 쌍만 읽는다.
/// ScriptableObject 같은 데이터 클래스가 구현해 <see cref="ObjectPoolManager.Initialize(IPoolableResourceSource)"/>에 넘긴다
/// </summary>
public interface IPoolableResourceSource
{
    /// <summary>
    /// 등록할 풀링 리소스 개수
    /// </summary>
    int ResourceCount { get; }

    /// <summary>
    /// index번째 풀링 리소스의 풀링 타입과 프리팹을 돌려준다. 호출 때마다 새 객체를 만들지 않도록 out 매개변수를 쓴다
    /// </summary>
    /// <param name="index">0 이상 <see cref="ResourceCount"/> 미만의 위치</param>
    /// <param name="poolableType">풀링 타입</param>
    /// <param name="prefab">풀링할 프리팹. 비어 있으면 등록에서 건너뛴다</param>
    void GetResource(int index, out EPoolableType poolableType, out GameObject prefab);
}
