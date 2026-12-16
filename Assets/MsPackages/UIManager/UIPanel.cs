using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

/// <summary>
/// UIManager에서 실행할 수 있도록 하는 UI 명령 인터페이스
/// </summary>
public interface IUICommand
{
    void OnOpen();

    void OnClose();
}

/// <summary>
/// UI 패널의 최상위 추상 클래스
/// </summary>
public abstract class UIPanel : MonoBehaviour, IUICommand
{
    /// <summary>
    /// UI 패널 타입
    /// </summary>
    public abstract EUIType UIType { get; }

    /// <summary>
    /// 활성화 여부
    /// </summary>
    public bool IsActivated { get; private set; }

    /// <summary>
    /// 열기·닫기 요청마다 증가하는 번호.
    /// 닫기 완료 콜백이 자신이 요청된 이후 다시 열렸거나 다시 닫혔는지 구분해, 오래된 콜백이 패널을 끄지 않게 한다
    /// </summary>
    private int _sequenceVersion;

    private RectTransform _rectTransform;
    protected RectTransform RectTransform
    {
        get
        {
            if (_rectTransform == null)
            {
                _rectTransform = GetComponent<RectTransform>();
            }

            return _rectTransform;
        }
    }

    private void OnDestroy()
    {
        // 활성화 상태라면 파괴되었을 때 닫기 시퀀스 실행 (씬 이동)
        if (IsActivated)
            PlayCloseSequence(null);
    }

    /// <summary>
    /// 패널 비활성화
    /// </summary>
    public void CloseThis()
    {
        UIManager.Close(UIType);
    }

    #region IUICommand

    /// <summary>
    /// 활성화 시퀀스. 닫기 연출 도중에 다시 열면 진행 중이던 닫기 연출을 취소하고 대기 중인 닫기 완료 콜백을 무효화한다
    /// </summary>
    void IUICommand.OnOpen()
    {
        if (IsActivated)
            return;

        IsActivated = true;

        // 이미 요청된 닫기 완료 콜백이 나중에 호출되어도 패널을 끄지 못하도록 무효화
        _sequenceVersion += 1;
        CancelCloseSequence();

        this.gameObject.SetActive(true);

        InitializeRectTransform();

        PlayOpenSequence();
    }

    /// <summary>
    /// 패널 비활성화 시퀀스
    /// </summary>
    void IUICommand.OnClose()
    {
        if (IsActivated == false)
            return;

        // 닫기 시퀀스의 트윈으로 인해 콜백이 작동 안할 수도 있기 때문에, 여기서 비활성화
        IsActivated = false;

        // 이 닫기 요청의 번호. 연출 중 다시 열리거나 다시 닫히면 번호가 달라져 이 콜백은 무시된다
        _sequenceVersion += 1;
        int closeVersion = _sequenceVersion;

        PlayCloseSequence(() =>
        {
            if (closeVersion != _sequenceVersion)
                return;

            this.gameObject.SetActive(false);
        });
    }

    /// <summary>
    /// UI가 열린 이후 처리
    /// </summary>
    protected virtual void PlayOpenSequence()
    {

    }

    /// <summary>
    /// UI가 닫히기 이전 처리
    /// </summary>
    protected virtual void PlayCloseSequence(Action onFinished)
    {
        onFinished?.Invoke();
    }

    /// <summary>
    /// 닫기 연출이 진행 중일 때 다시 열리면 호출되어, 진행 중인 닫기 연출(코루틴·트윈)을 중단한다.
    /// 닫기 연출이 시간이 걸리는 패널은 PlayCloseSequence에서 시작한 연출을 여기서 중단해야 한다.
    /// 기본 구현은 아무 것도 하지 않는다
    /// </summary>
    protected virtual void CancelCloseSequence()
    {

    }
    #endregion

    /// <summary>
    /// RectTransform 초기화
    /// </summary>
    private void InitializeRectTransform()
    {
        RectTransform.anchoredPosition = Vector2.zero;
        RectTransform.sizeDelta = Vector2.zero;
        RectTransform.localScale = Vector3.one;
    }

    #region UI Element Binding
    /// <summary>
    /// 버튼 클릭 이벤트 초기화
    /// </summary>
    protected void BindOnClickButton(Button btn, UnityAction clickAction)
    {
        btn.onClick.RemoveAllListeners();
        btn.onClick.AddListener(clickAction);
    }

    /// <summary>
    /// 토글 변화 이벤트 초기화
    /// </summary>
    protected void BindOnChangeToggle(Toggle toggle, UnityAction<bool> changeAction)
    {
        toggle.onValueChanged.RemoveAllListeners();
        toggle.onValueChanged.AddListener(changeAction);
    }
    #endregion
}
