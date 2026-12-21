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
/// UIPanel이 게임 쪽 정책(입력 우선권 해제, 공통 클릭음 등)을 호출하기 위한 훅 인터페이스.
/// 패키지는 게임 타입(입력 핸들러, 사운드 매니저 등)을 알 수 없으므로, 게임이 구현해 <see cref="UIPanel.Hooks"/>에 한 번 등록한다.
/// 등록하지 않으면 훅은 호출되지 않는다
/// </summary>
public interface IUIPanelHooks
{
    /// <summary>
    /// 패널이 비활성 상태가 된 직후 호출된다. 닫기 요청 즉시와, 활성 상태로 파괴될 때 호출되며 닫기 연출보다 먼저 실행된다.
    /// 입력 우선권 해제처럼 연출을 기다리지 않고 바로 정리해야 하는 처리에 쓴다
    /// </summary>
    /// <param name="panel">비활성 상태가 된 패널</param>
    void OnPanelDeactivated(UIPanel panel);

    /// <summary>
    /// <see cref="UIPanel"/>의 BindOnClickButton으로 연결한 버튼이 눌린 뒤 호출된다. 패널이 지정한 클릭 동작 다음에 실행되며, 공통 클릭음 재생 등에 쓴다
    /// </summary>
    /// <param name="panel">버튼을 연결한 패널</param>
    void OnButtonClicked(UIPanel panel);
}

/// <summary>
/// UI 패널의 최상위 추상 클래스
/// </summary>
public abstract class UIPanel : MonoBehaviour, IUICommand
{
    /// <summary>
    /// 게임이 등록하는 정책 훅. 값을 대입만 하므로 같은 구현을 다시 등록해도 중복 실행되지 않는다
    /// </summary>
    public static IUIPanelHooks Hooks { get; set; }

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

    /// <summary>
    /// 열린 패널이 파괴될 때 비활성 상태로 바꾸고 <see cref="Hooks"/>에 알린 뒤 패널별 종료 처리를 실행한다.
    /// 파괴된 뒤에도 <see cref="IsActivated"/>가 true로 남지 않게 하고, 게임이 입력 우선권 등을 해제할 수 있게 한다
    /// </summary>
    private void OnDestroy()
    {
        // 활성화 상태라면 파괴되었을 때 닫기 시퀀스 실행 (씬 이동)
        if (IsActivated)
        {
            IsActivated = false;
            Hooks?.OnPanelDeactivated(this);
            PlayCloseSequence(null);
        }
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
    /// 패널 비활성화 시퀀스. 비활성 상태를 즉시 반영하고 <see cref="Hooks"/>에 알린 뒤, 같은 닫기 요청의 연출이 끝나면 패널을 숨긴다.
    /// 연출 도중 패널이 파괴됐다면 완료 콜백은 아무 것도 하지 않는다
    /// </summary>
    void IUICommand.OnClose()
    {
        if (IsActivated == false)
            return;

        // 닫기 시퀀스의 트윈으로 인해 콜백이 작동 안할 수도 있기 때문에, 여기서 비활성화
        IsActivated = false;
        Hooks?.OnPanelDeactivated(this);

        // 이 닫기 요청의 번호. 연출 중 다시 열리거나 다시 닫히면 번호가 달라져 이 콜백은 무시된다
        _sequenceVersion += 1;
        int closeVersion = _sequenceVersion;

        PlayCloseSequence(() =>
        {
            // 연출 도중 패널이 파괴되었으면 gameObject에 접근하지 않는다
            if (this == null || closeVersion != _sequenceVersion)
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
    /// 버튼 클릭 뒤 <see cref="Hooks"/>에 알리는 콜백. 패널마다 한 번만 만들어 버튼을 연결할 때마다 할당하지 않는다
    /// </summary>
    private UnityAction _notifyButtonClicked;

    /// <summary>
    /// 버튼 클릭 이벤트 초기화. 기존 리스너를 모두 지우고 <paramref name="clickAction"/>을 연결한 뒤,
    /// 그 다음 순서로 <see cref="IUIPanelHooks.OnButtonClicked"/>가 호출되도록 연결한다
    /// </summary>
    protected void BindOnClickButton(Button btn, UnityAction clickAction)
    {
        btn.onClick.RemoveAllListeners();
        btn.onClick.AddListener(clickAction);

        if (_notifyButtonClicked == null)
            _notifyButtonClicked = NotifyButtonClicked;

        btn.onClick.AddListener(_notifyButtonClicked);
    }

    /// <summary>
    /// 연결된 버튼이 눌렸음을 <see cref="Hooks"/>에 알린다
    /// </summary>
    private void NotifyButtonClicked()
    {
        Hooks?.OnButtonClicked(this);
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
