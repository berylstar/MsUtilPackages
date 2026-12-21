/// <summary>
/// UIManager.RegisterResources 등록 방식 확인용 패널.
/// 클래스 이름(RegisteredTesterView)이 enum 값 이름(TesterRegistered)과 다르고 프리팹도 Resources 밖에 있어서,
/// 이름 규칙 없이 등록만으로 열리고 닫히는지 확인한다
/// </summary>
public class RegisteredTesterView : UIPanel
{
    /// <summary>
    /// 등록 데이터의 UI 타입과 같아야 한다
    /// </summary>
    public override EUIType UIType => EUIType.TesterRegistered;
}
