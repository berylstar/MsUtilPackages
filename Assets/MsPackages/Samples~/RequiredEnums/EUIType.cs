/// <summary>
/// UIManager가 구분하는 UI 패널 종류.
/// 값의 이름은 Resources/UIPrefabs 아래 프리팹 이름과 같아야 하고, 값의 순서는 소트오더로 쓰인다.
/// UIManager가 MaxCount로 반복하므로 MaxCount는 유지해야 한다.
/// </summary>
public enum EUIType
{
    // 사용할 UI 패널을 이 영역에 추가 (예: UIPanel_Inventory,)

    //--------------------
    MaxCount
}
