using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Serialization;

[Serializable]
public struct PoolableResource
{
    public EPoolableType poolableType;

    /// <summary>
    /// 풀링할 프리팹. 이전 필드 이름(poolable)으로 저장된 에셋도 읽을 수 있도록 FormerlySerializedAs를 둔다
    /// </summary>
    [FormerlySerializedAs("poolable")]
    public GameObject poolableObject;
}

[CreateAssetMenu(fileName = "PoolableResourcesData", menuName = "Scriptable Object/Resource Data/Poolable Resources Data")]
public class PoolableResourcesData : ScriptableObject
{
    /// <summary>
    /// 풀링 리소스 목록. 이전 필드 이름(equipmentDataList)으로 저장된 에셋도 읽을 수 있도록 FormerlySerializedAs를 둔다.
    /// 에셋을 다시 저장하면 새 이름으로 기록된다
    /// </summary>
    [FormerlySerializedAs("equipmentDataList")]
    public List<PoolableResource> poolableResourceList = new List<PoolableResource>();
}