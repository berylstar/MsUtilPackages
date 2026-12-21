using System;
using UnityEngine;

/// <summary>
/// Animation의 StateEventBehaviour에 콜백을 등록받고, 콜백 이벤트를 분배하는 클래스
/// </summary>
[RequireComponent(typeof(Animator))]
public class AnimationStateEventDispatcher : MonoBehaviour
{
    /// <summary>
    /// AnimationState 이벤트 콜백 컨테이너
    /// </summary>
    private sealed class StateEventCallbacks
    {
        public event Action OnEnter;
        public event Action OnExit;

        public void InvokeOnEnter()
        {
            OnEnter?.Invoke();
        }

        public void InvokeOnExit()
        {
            OnExit?.Invoke();
        }

        public void Clear()
        {
            OnEnter = null;
            OnExit = null;
        }
    }

    /// <summary>
    /// 애니매이션 Key별 콜백 배열
    /// </summary>
    private readonly StateEventCallbacks[] _stateEventCallbacks = new StateEventCallbacks[(int)EAnimationStateKey.MaxCount];

    /// <summary>
    /// Dispatcher 제거 시 등록된 객체 참조 해제
    /// </summary>
    private void OnDestroy()
    {
        ClearAllCallbacks();
    }

    /// <summary>
    /// 콜백 배열에서 사용할 수 있는 Key인지 확인한다.
    /// 0 이상 MaxCount 미만만 유효하므로, 값을 음수(예: -1)로 둔 None이나 MaxCount 이상의 값은 콜백 대상이 아니다.
    /// 이미 저장된 에셋의 Key 값을 바꾸지 않으려고 None을 0이 아닌 값으로 두는 프로젝트에서도 배열 범위를 벗어나지 않게 한다
    /// </summary>
    private static bool IsValidKey(EAnimationStateKey key)
    {
        int stateIndex = (int)key;

        return stateIndex >= 0 && stateIndex < (int)EAnimationStateKey.MaxCount;
    }

    /// <summary>
    /// Key로 Callbacks 반환. 사용할 수 없는 Key면 null
    /// </summary>
    private StateEventCallbacks GetOrCreateCallbacks(EAnimationStateKey key)
    {
        if (IsValidKey(key) == false)
        {
            Debug.LogWarning($"{nameof(EAnimationStateKey)}.{key}는 콜백을 등록할 수 없는 Key입니다.", this);

            return null;
        }

        int stateIndex = (int)key;

        if (_stateEventCallbacks[stateIndex] == null)
        {
            _stateEventCallbacks[stateIndex] = new StateEventCallbacks();
        }

        return _stateEventCallbacks[stateIndex];
    }

    /// <summary>
    /// 상태 진입시 콜백 추가
    /// </summary>
    public void RegisterOnStateEnter(EAnimationStateKey key, Action callback)
    {
        if (callback == null)
            return;

        StateEventCallbacks callbacks = GetOrCreateCallbacks(key);

        if (callbacks != null)
        {
            callbacks.OnEnter += callback;
        }
    }

    /// <summary>
    /// 상태 탈출시 콜백 추가
    /// </summary>
    public void RegisterOnStateExit(EAnimationStateKey key, Action callback)
    {
        if (callback == null)
            return;

        StateEventCallbacks callbacks = GetOrCreateCallbacks(key);

        if (callbacks != null)
        {
            callbacks.OnExit += callback;
        }
    }

    /// <summary>
    /// 상태 진입 콜백 제거
    /// </summary>
    public void UnregisterOnStateEnter(EAnimationStateKey key, Action callback)
    {
        if (callback == null || IsValidKey(key) == false)
            return;

        int stateIndex = (int)key;

        if (_stateEventCallbacks[stateIndex] != null)
        {
            _stateEventCallbacks[stateIndex].OnEnter -= callback;
        }
    }

    /// <summary>
    /// 상태 탈출 콜백 제거
    /// </summary>
    public void UnregisterOnStateExit(EAnimationStateKey key, Action callback)
    {
        if (callback == null || IsValidKey(key) == false)
            return;

        int stateIndex = (int)key;

        if (_stateEventCallbacks[stateIndex] != null)
        {
            _stateEventCallbacks[stateIndex].OnExit -= callback;
        }
    }

    /// <summary>
    /// 콜백 전부 제거
    /// </summary>
    public void ClearAllCallbacks()
    {
        for (int i = 0; i < (int)EAnimationStateKey.MaxCount; i++)
        {
            _stateEventCallbacks[i]?.Clear();
        }
    }

    /// <summary>
    /// 상태 진입 콜백 실행. AnimationStateEventBehaviour에서 실행
    /// </summary>
    internal void DispatchStateEnter(EAnimationStateKey key)
    {
        if (IsValidKey(key) == false)
            return;

        int stateIndex = (int)key;

        _stateEventCallbacks[stateIndex]?.InvokeOnEnter();
    }

    /// <summary>
    /// 상태 탈출 콜백 실행. AnimationStateEventBehaviour에서 실행
    /// </summary>
    internal void DispatchStateExit(EAnimationStateKey key)
    {
        if (IsValidKey(key) == false)
            return;

        int stateIndex = (int)key;

        _stateEventCallbacks[stateIndex]?.InvokeOnExit();
    }
}
