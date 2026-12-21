[System.Serializable]
public class IntStat : Stat<int, IntStat>
{
    public IntStat(int newInitialValue, int newMinValue, int newMaxValue) : base(newInitialValue, newMinValue, newMaxValue, IntStatOperator.Instance)
    {

    }

    /// <summary>
    /// 초기값만 지정하는 편의 생성자. 최솟값은 0, 최댓값은 100으로 설정한다.
    /// 범위가 0~100이 아닌 스탯은 최솟값·최댓값을 받는 생성자를 사용한다
    /// </summary>
    /// <param name="newInitialValue">초기값</param>
    public IntStat(int newInitialValue) : this(newInitialValue, 0, 100)
    {

    }
}
