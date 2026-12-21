/// <summary>
/// UIManager가 구분하는 UI 패널 종류.
/// Resources/UIPrefabs에서 프리팹을 찾는 UI는 값의 이름이 UIPanel 클래스 이름 및 프리팹 이름과 같아야 한다.
/// UIManager.RegisterResources로 등록한 UI는 이 이름 규칙이 필요 없다. 값의 순서는 소트오더로 쓰인다.
/// UIManager가 MaxCount로 반복하므로 MaxCount는 유지해야 한다.
/// </summary>
public enum EUIType
{
    // 사용할 UI 패널을 이 영역에 추가 (예: UIPanel_Inventory,)

    //--------------------
    MaxCount
}
