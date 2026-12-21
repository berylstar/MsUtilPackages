using UnityEngine;

/// <summary>
/// UI 프리팹 목록을 <see cref="UIManager"/>에 넘기는 프로젝트 쪽 데이터 계약.
/// 데이터 클래스, 직렬화 필드 이름, 에셋 위치는 프로젝트가 정하고 패키지는 UI 타입과 프리팹 쌍만 읽는다.
/// ScriptableObject 같은 데이터 클래스가 구현해 <see cref="UIManager.RegisterResources(IUIResourceSource)"/>에 넘긴다
/// </summary>
public interface IUIResourceSource
{
    /// <summary>
    /// 등록할 UI 리소스 개수
    /// </summary>
    int ResourceCount { get; }

    /// <summary>
    /// index번째 UI 리소스의 UI 타입과 프리팹을 돌려준다. 호출 때마다 새 객체를 만들지 않도록 out 매개변수를 쓴다
    /// </summary>
    /// <param name="index">0 이상 <see cref="ResourceCount"/> 미만의 위치</param>
    /// <param name="uiType">UI 타입. 프리팹에 붙은 <see cref="UIPanel.UIType"/>과 같아야 한다</param>
    /// <param name="prefab">UIPanel을 가진 UI 프리팹. 비어 있으면 등록에서 건너뛴다</param>
    void GetResource(int index, out EUIType uiType, out GameObject prefab);
}
