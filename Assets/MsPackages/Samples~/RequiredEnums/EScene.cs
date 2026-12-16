/// <summary>
/// MultiSceneManager가 구분하는 Scene 종류.
/// 각 값은 Build Settings의 Scene Index와 같아야 하며, MultiSceneManager가 None을 "씬 없음"으로 검사하므로 None = -1은 유지해야 한다.
/// </summary>
public enum EScene
{
    None = -1,

    // Build Settings 순서대로 추가 (예: Core = 0,)
}
