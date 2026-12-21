using System;
using System.Collections.Generic;
using UnityEngine;

[Serializable]
public struct PoolableResource
{
    public EPoolableType poolableType;

    /// <summary>
    /// 풀링할 프리팹
    /// </summary>
    public GameObject poolableObject;
}

[CreateAssetMenu(fileName = "PoolableResourcesData", menuName = "Scriptable Object/Resource Data/Poolable Resources Data")]
public class PoolableResourcesData : ScriptableObject
{
    /// <summary>
    /// 풀링 리소스 목록. ObjectPoolManager.Initialize가 읽어 풀링 타입별 프리팹 딕셔너리를 만든다
    /// </summary>
    public List<PoolableResource> poolableResourceList = new List<PoolableResource>();
}