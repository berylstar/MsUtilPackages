using System;
using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// UIPanel 프리팹을 UIRoot 캔버스 아래에 열고 닫는 관리자.
/// 프리팹은 두 경로로 찾는다. 프로젝트가 <see cref="RegisterResources(IUIResourceSource)"/>로 등록한 UI는 등록된 프리팹을 쓰고(클래스·프리팹 이름 규칙이 필요 없다),
/// 등록하지 않은 UI는 클래스 이름과 같은 enum 값 이름의 Resources/UIPrefabs 프리팹을 쓴다
/// </summary>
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
    /// <see cref="RegisterResources(IUIResourceSource)"/>로 등록한 UI 타입별 프리팹. 등록하지 않은 UI는 Resources/UIPrefabs에서 찾는다
    /// </summary>
    private static readonly Dictionary<EUIType, GameObject> _registeredPrefabs = new Dictionary<EUIType, GameObject>();

    /// <summary>
    /// <see cref="RegisterResources(IUIResourceSource)"/>로 등록한 UIPanel 클래스와 UI 타입의 짝.
    /// 클래스 이름이 enum 값 이름과 달라도 UI 타입을 찾을 수 있다. 이름으로 찾는 <see cref="_typeCache"/>와 섞지 않는다
    /// </summary>
    private static readonly Dictionary<Type, EUIType> _registeredTypes = new Dictionary<Type, EUIType>();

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
    /// 프로젝트가 넘긴 UI 리소스 목록을 검증하고 등록한다. 데이터 클래스와 로드 경로는 프로젝트가 정하므로 패키지는 특정 데이터 타입이나 에셋 경로에 의존하지 않는다.
    /// 등록한 UI는 클래스 이름과 프리팹 이름이 enum 값 이름과 달라도 <see cref="Open{T}"/>·<see cref="Close{T}"/>로 다룰 수 있다.
    /// 캔버스를 찾지 않으므로 UIRoot가 생기기 전에도 부를 수 있다. 다시 부르면 이전 등록을 지우고 새로 등록하며,
    /// 하나라도 잘못되면 이전 등록을 그대로 두고 예외를 던진다
    /// </summary>
    /// <param name="source">UI 타입과 프리팹을 제공하는 데이터</param>
    /// <exception cref="ArgumentNullException"><paramref name="source"/>가 null일 때</exception>
    /// <exception cref="InvalidOperationException">프리팹에 UIPanel이 없거나, <see cref="UIPanel.UIType"/>이 목록의 UI 타입과 다르거나, 같은 UIPanel 클래스나 UI 타입이 중복될 때</exception>
    public static void RegisterResources(IUIResourceSource source)
    {
        if (source == null)
        {
            throw new ArgumentNullException(nameof(source));
        }

        // 검증이 끝나기 전에는 기존 등록을 건드리지 않도록 임시 딕셔너리에 모은다
        Dictionary<EUIType, GameObject> prefabs = new Dictionary<EUIType, GameObject>();
        Dictionary<Type, EUIType> types = new Dictionary<Type, EUIType>();

        for (int i = 0; i < source.ResourceCount; i++)
        {
            source.GetResource(i, out EUIType uiType, out GameObject prefab);

            // 비어 있는 항목은 건너뛴다
            if (prefab == null)
                continue;

            if (prefab.TryGetComponent(out UIPanel panel) == false)
            {
                throw new InvalidOperationException($"[UIManager] UIPanel component not found on prefab: {prefab.name}");
            }

            Type panelType = panel.GetType();

            if (panel.UIType != uiType)
            {
                throw new InvalidOperationException($"[UIManager] UIType mismatch: resource '{uiType}', panel '{panel.UIType}' ({panelType.Name})");
            }

            if (types.ContainsKey(panelType))
            {
                throw new InvalidOperationException($"[UIManager] Duplicate UIPanel type: {panelType.Name}");
            }

            if (prefabs.ContainsKey(uiType))
            {
                throw new InvalidOperationException($"[UIManager] Duplicate UIType: {uiType}");
            }

            prefabs.Add(uiType, prefab);
            types.Add(panelType, uiType);
        }

        // 모두 검증된 뒤에만 이전 등록을 지우고 바꾼다. Domain Reload를 끈 Play Mode에서 다시 불러도 중복 예외가 나지 않는다
        _registeredPrefabs.Clear();
        _registeredTypes.Clear();

        foreach (KeyValuePair<EUIType, GameObject> pair in prefabs)
        {
            _registeredPrefabs.Add(pair.Key, pair.Value);
        }

        foreach (KeyValuePair<Type, EUIType> pair in types)
        {
            _registeredTypes.Add(pair.Key, pair.Value);
        }
    }

    /// <summary>
    /// UI 패널 활성화. 이미 생성되어 있다면 OnOpen 시퀀스만 실행하고, 처음이면 <see cref="UIRoot"/> 캔버스 아래에 만든다.
    /// 캔버스가 없으면 패널이 화면 밖에 만들어지지 않도록 예외를 던진다.
    /// 프리팹은 <see cref="RegisterResources(IUIResourceSource)"/>로 등록한 것을 먼저 쓰고, 등록하지 않았으면 Resources/UIPrefabs에서 찾는다
    /// </summary>
    /// <typeparam name="T">UIPanel을 상속받은 클래스</typeparam>
    /// <returns>생성 또는 활성화된 UI 패널</returns>
    public static T Open<T>() where T : UIPanel
    {
        EUIType uiType = GetUIType<T>();

        // UI 최초 생성시
        if (TryGet(uiType, out UIPanel panel) == false)
        {
            // 등록한 UI는 등록된 프리팹을, 등록하지 않은 UI는 Resources/UIPrefabs의 프리팹을 쓴다
            if (_registeredPrefabs.TryGetValue(uiType, out GameObject uiResource) == false)
            {
                uiResource = Resources.Load<GameObject>($"{PATH_UIPREFAB}{uiType}");
            }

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
    /// 등록한 UIPanel 클래스는 등록된 UI 타입을 돌려주고, 등록하지 않았으면 클래스 이름과 동일한 Enum 값을 리플렉션으로 찾아 캐싱.
    /// <see cref="Open{T}"/>와 <see cref="Close{T}"/>가 모두 이 메서드로 UI 타입을 정하므로 두 경로가 같은 규칙을 따른다
    /// </summary>
    private static EUIType GetUIType<T>() where T : UIPanel
    {
        // 등록한 UI는 클래스 이름과 상관없이 등록된 UI 타입을 쓴다
        if (_registeredTypes.TryGetValue(typeof(T), out EUIType registeredUIType))
        {
            return registeredUIType;
        }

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