/// <summary>
/// Animator State를 식별하기 위한 enum Key.
/// AnimationStateEventDispatcher 배열 크기(MaxCount)와 AnimationStateEventBehaviour의 None 검사에 쓰이므로 두 값은 유지해야 한다.
/// </summary>
public enum EAnimationStateKey
{
    None = 0,
    //--------------------
    // 사용할 State Key를 이 영역에 추가
    //--------------------
    MaxCount
}
