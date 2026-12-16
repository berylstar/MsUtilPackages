using System;
using System.Collections;
using UnityEngine;
using UnityEngine.UI;

public class UIPanel_TesterOne : UIPanel
{
    public override EUIType UIType => EUIType.UIPanel_TesterOne;

    [SerializeField] private Button logButton;
    [SerializeField] private Button plusButton;
    [SerializeField] private Text countText;

    private int count;

    /// <summary>
    /// 진행 중인 닫기 연출 코루틴. 닫기 도중 다시 열릴 때 중단하기 위해 보관
    /// </summary>
    private Coroutine _closeRoutine;

    private void Start()
    {
        BindOnClickButton(logButton, ClickLogButton);
        BindOnClickButton(plusButton, ClickPlusButton);
    }

    public void Initialize()
    {
        count = 0;
        countText.text = "0";
    }

    protected override void PlayCloseSequence(Action onFinished)
    {
        _closeRoutine = StartCoroutine(CoScale(onFinished));
    }

    /// <summary>
    /// 닫기 연출 도중 다시 열릴 때 크기를 줄이던 코루틴을 중단
    /// </summary>
    protected override void CancelCloseSequence()
    {
        if (_closeRoutine == null)
            return;

        StopCoroutine(_closeRoutine);
        _closeRoutine = null;
    }

    private IEnumerator CoScale(Action onFinished)
    {
        float time = 1f;

        while (time > 0)
        {
            time -= Time.deltaTime;

            yield return null;

            RectTransform.localScale = Vector3.one * time;
        }

        RectTransform.localScale = Vector3.zero;
        onFinished?.Invoke();
    }

    private void ClickLogButton()
    {
        Debug.Log(count);
    }

    private void ClickPlusButton()
    {
        count += 1;

        countText.text = $"{count}";
    }
}
