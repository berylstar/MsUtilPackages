/// <summary>
/// Animator State를 식별하기 위한 enum Key.
/// AnimationStateEventDispatcher 배열 크기(MaxCount)와 AnimationStateEventBehaviour의 None 검사에 쓰이므로 두 값은 유지해야 한다.
/// Key 값은 0 이상 MaxCount 미만이어야 콜백을 등록할 수 있다. None은 이 범위 밖(예: -1)에 둬도 되며,
/// 이미 에셋에 저장된 Key 값을 바꾸지 않고 None을 추가해야 하는 기존 프로젝트는 None = -1로 두고 기존 Key는 0부터 그대로 유지한다.
/// </summary>
public enum EAnimationStateKey
{
    None = 0,
    //--------------------
    // 사용할 State Key를 이 영역에 추가
    //--------------------
    MaxCount
}
