using System;
using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// UI 리소스 한 건. UI 타입과 프리팹을 묶는다. 필드 이름과 형식은 프로젝트에 맞게 바꿔도 된다
/// </summary>
[Serializable]
public struct UIResource
{
    /// <summary>
    /// UI 타입. 프리팹에 붙은 UIPanel의 UIType과 같아야 한다
    /// </summary>
    public EUIType uiType;

    /// <summary>
    /// UIPanel을 가진 UI 프리팹
    /// </summary>
    public GameObject uiObject;
}

/// <summary>
/// UI 리소스 목록을 담는 ScriptableObject 샘플. <see cref="UIManager.RegisterResources(IUIResourceSource)"/>에 넘긴다.
/// 클래스 이름, 필드 이름, 에셋 위치는 프로젝트가 정한다. 이미 저장한 에셋이 있으면 그 필드 이름과 .meta GUID를 그대로 쓴다
/// </summary>
[CreateAssetMenu(fileName = "UIResourcesData", menuName = "Scriptable Object/Resource Data/UI Resources Data")]
public class UIResourcesData : ScriptableObject, IUIResourceSource
{
    /// <summary>
    /// UI 리소스 목록
    /// </summary>
    public List<UIResource> uiResourceList = new List<UIResource>();

    /// <summary>
    /// 등록할 UI 리소스 개수
    /// </summary>
    public int ResourceCount => uiResourceList.Count;

    /// <summary>
    /// index번째 UI 리소스의 UI 타입과 프리팹을 돌려준다
    /// </summary>
    /// <param name="index">0 이상 <see cref="ResourceCount"/> 미만의 위치</param>
    /// <param name="uiType">UI 타입</param>
    /// <param name="prefab">UI 프리팹</param>
    public void GetResource(int index, out EUIType uiType, out GameObject prefab)
    {
        UIResource resource = uiResourceList[index];
        uiType = resource.uiType;
        prefab = resource.uiObject;
    }
}
