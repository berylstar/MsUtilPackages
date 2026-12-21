using System;
using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// 풀링 리소스 한 건. 풀링 타입과 프리팹을 묶는다. 필드 이름과 형식은 프로젝트에 맞게 바꿔도 된다
/// </summary>
[Serializable]
public struct PoolableResource
{
    /// <summary>
    /// 풀링 타입
    /// </summary>
    public EPoolableType poolableType;

    /// <summary>
    /// 풀링할 프리팹
    /// </summary>
    public GameObject poolableObject;
}

/// <summary>
/// 풀링 리소스 목록을 담는 ScriptableObject 샘플. <see cref="ObjectPoolManager.Initialize(IPoolableResourceSource)"/>에 넘긴다.
/// 클래스 이름, 필드 이름, 에셋 위치는 프로젝트가 정한다. 이미 저장한 에셋이 있으면 그 필드 이름과 .meta GUID를 그대로 쓴다
/// </summary>
[CreateAssetMenu(fileName = "PoolableResourcesData", menuName = "Scriptable Object/Resource Data/Poolable Resources Data")]
public class PoolableResourcesData : ScriptableObject, IPoolableResourceSource
{
    /// <summary>
    /// 풀링 리소스 목록
    /// </summary>
    public List<PoolableResource> poolableResourceList = new List<PoolableResource>();

    /// <summary>
    /// 등록할 풀링 리소스 개수
    /// </summary>
    public int ResourceCount => poolableResourceList.Count;

    /// <summary>
    /// index번째 풀링 리소스의 풀링 타입과 프리팹을 돌려준다
    /// </summary>
    /// <param name="index">0 이상 <see cref="ResourceCount"/> 미만의 위치</param>
    /// <param name="poolableType">풀링 타입</param>
    /// <param name="prefab">풀링할 프리팹</param>
    public void GetResource(int index, out EPoolableType poolableType, out GameObject prefab)
    {
        PoolableResource resource = poolableResourceList[index];
        poolableType = resource.poolableType;
        prefab = resource.poolableObject;
    }
}
