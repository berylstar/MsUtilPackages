using System;
using System.Collections.Generic;
using UnityEngine;

public static class UIManager
{
    private const string TAG_UIROOT = "UIRoot";
    private const string PATH_UIPREFAB = "UIPrefabs/";

    /// <summary>
    /// 생성된 UI 패널 딕셔너리
    /// </summary>
    private static readonly Dictionary<EUIType, UIPanel> _activeUIs = new Dictionary<EUIType, UIPanel>();

    /// <summary>
    /// Generic 타입으로 Enum 찾기 위한 성능 최적화용 캐시 딕셔너리
    /// </summary>
    private static readonly Dictionary<Type, EUIType> _typeCache = new Dictionary<Type, EUIType>();

    /// <summary>
    /// 찾아 둔 캔버스. 파괴되면(Unity null) <see cref="UIRoot"/>가 다음 접근 때 다시 찾는다
    /// </summary>
    private static Transform _uiRoot;

    /// <summary>
    /// 씬에 배치되는 캔버스. 처음 접근할 때와 캐시한 캔버스가 파괴된 뒤 접근할 때 <c>UIRoot</c> 태그 오브젝트를 찾는다.
    /// <see cref="Initialize"/>를 호출하지 않아도 <see cref="Open{T}"/>가 패널을 캔버스 아래에 만들도록, 값을 읽는 시점에 찾는다.
    /// 태그 오브젝트가 씬에 없으면 null이다
    /// </summary>
    public static Transform UIRoot
    {
        get
        {
            if (_uiRoot == null)
            {
                GameObject rootObject = GameObject.FindWithTag(TAG_UIROOT);

                if (rootObject != null)
                {
                    _uiRoot = rootObject.transform;
                }
            }

            return _uiRoot;
        }
    }

    /// <summary>
    /// 캔버스의 ScaleFactor
    /// </summary>
    public static float ScaleFactor { get; private set; }

    /// <summary>
    /// 초기화. 캔버스를 찾아 ScaleFactor를 읽는다. 캔버스는 <see cref="UIRoot"/>가 필요할 때 스스로 찾으므로 패널을 여는 데는 꼭 필요하지 않고,
    /// ScaleFactor가 필요할 때 호출한다. <c>UIRoot</c> 태그 오브젝트가 없으면 예외가 난다
    /// </summary>
    public static void Initialize()
    {
        ScaleFactor = UIRoot.GetComponent<Canvas>().scaleFactor;
    }

    /// <summary>
    /// UI 패널 활성화. 이미 생성되어 있다면 OnOpen 시퀀스만 실행하고, 처음이면 <see cref="UIRoot"/> 캔버스 아래에 만든다.
    /// 캔버스가 없으면 패널이 화면 밖에 만들어지지 않도록 예외를 던진다
    /// </summary>
    /// <typeparam name="T">UIPanel을 상속받은 클래스</typeparam>
    /// <returns>생성 또는 활성화된 UI 패널</returns>
    public static T Open<T>() where T : UIPanel
    {
        EUIType uiType = GetUIType<T>();

        // UI 최초 생성시
        if (TryGet(uiType, out UIPanel panel) == false)
        {
            GameObject uiResource = Resources.Load<GameObject>($"{PATH_UIPREFAB}{uiType}");

            if (uiResource == null)
            {
                throw new Exception($"[UIManager] NOT EXISTED PREFAB : {uiType}");
            }

            // 캔버스가 없으면 패널이 캔버스 밖(씬 루트)에 만들어져 화면에 보이지 않으므로 만들기 전에 알린다
            Transform uiRoot = UIRoot;

            if (uiRoot == null)
            {
                throw new Exception($"[UIManager] NOT EXISTED UIROOT : '{TAG_UIROOT}' 태그를 가진 캔버스가 없습니다. 패널 : {uiType}");
            }

            GameObject uiObject = GameObject.Instantiate(uiResource, uiRoot);

            panel = uiObject.GetComponent<UIPanel>();

            _activeUIs.Add(uiType, panel);

            // 신규 생성 시에만 정렬
            SortByType();
        }

        if (panel is IUICommand uiCommand)
        {
            uiCommand.OnOpen();
        }

        return panel as T;
    }

    /// <summary>
    /// UI 패널 비활성화
    /// </summary>
    public static void Close<T>() where T : UIPanel
    {
        Close(GetUIType<T>());
    }

    /// <summary>
    /// UI 패널 비활성화
    /// </summary>
    public static void Close(EUIType uiType)
    {
        if (TryGet(uiType, out UIPanel uiPanel))
        {
            if (uiPanel is IUICommand uiCommand)
            {
                uiCommand.OnClose();
            }
        }
    }

    /// <summary>
    /// 활성화된 모든 UI 패널 비활성화
    /// 씬 이동 등으로 파괴된 패널은 Close 내부의 TryGet이 딕셔너리에서 제거하므로,
    /// 딕셔너리 열거 중 수정으로 예외가 나지 않도록 EUIType 값을 순회한다
    /// </summary>
    public static void CloseAll()
    {
        for (int i = 0; i < (int)EUIType.MaxCount; i++)
        {
            Close((EUIType)i);
        }
    }

    /// <summary>
    /// 활성화된 모든 UI 패널 제거
    /// </summary>
    public static void ClearAll()
    {
        foreach (UIPanel panel in _activeUIs.Values)
        {
            if (panel != null)
            {
                GameObject.Destroy(panel.gameObject);
            }
        }

        _activeUIs.Clear();
    }

    /// <summary>
    /// 클래스 이름과 동일한 Enum 값을 리플렉션으로 찾아 캐싱
    /// </summary>
    private static EUIType GetUIType<T>() where T : UIPanel
    {
        if (_typeCache.TryGetValue(typeof(T), out EUIType uiType) == false)
        {
            if (Enum.TryParse(typeof(T).Name, out EUIType parsedUIType) == false)
            {
                throw new Exception($"[UIManager] Enum matching failed for type: {typeof(T).Name}");
            }

            uiType = parsedUIType;

            _typeCache.Add(typeof(T), uiType);
        }

        return uiType;
    }

    /// <summary>
    /// 활성화된 UI 패널 반환
    /// </summary>
    public static bool TryGet<T>(EUIType uiType, out T uiReturn) where T : UIPanel
    {
        if (_activeUIs.TryGetValue(uiType, out UIPanel uiPanel))
        {
            if (uiPanel == null)
            {
                _activeUIs.Remove(uiType);

                uiReturn = null;
                return false;
            }
            else
            {
                uiReturn = uiPanel as T;
                return true;
            }
        }
        else
        {
            uiReturn = null;
            return false;
        }
    }

    /// <summary>
    /// EUIType 열거형 값에 따라 우선순위 소팅
    /// </summary>
    private static void SortByType()
    {
        for (int i = 0; i < (int)EUIType.MaxCount; i++)
        {
            EUIType uiType = (EUIType)i;

            if (TryGet(uiType, out UIPanel uiPanel))
            {
                // Hierarchy 아래 있을 수록 앞에 보인다
                uiPanel.transform.SetAsLastSibling();
            }
        }
    }
}