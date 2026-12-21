Unity Util Packages Made By Minsang Kim

# 설치

> Unity 6000.3 이상. Package Manager의 Git URL로 설치하며, 의존 패키지(`com.unity.ugui`, `com.unity.2d.sprite`, `com.unity.collections`)는 함께 설치된다

## 설치 방법

1. `Packages/manifest.json`의 `dependencies`에 추가
   ```json
   "com.berylstar.mspackages": "https://github.com/berylstar/MsUtilPackages.git?path=/Assets/MsPackages#v2.1.0"
   ```
   Package Manager의 `+` > `Install package from git URL`에 같은 주소를 넣어도 된다
2. Package Manager에서 `Ms Util Packages` > `Samples` > `Required Enums` > `Import`
3. 가져온 `Required Enums` 폴더를 `MsPackages.Config.asmdef`까지 통째로 프로젝트 폴더로 옮기고 enum 값을 채운다. asmdef 없이 enum만 옮기면 컴파일 오류가 난다
4. Object Pool을 쓰면 `Poolable Resources` 샘플도 가져와 프로젝트로 옮기고, 시작할 때 `ObjectPoolManager.Initialize`에 넘긴다 ([Object Pool](#object-pool) 참고)
5. UI를 클래스·프리팹 이름 규칙 없이 쓰려면 `UI Resources` 샘플도 가져와 프로젝트로 옮기고, 시작할 때 `UIManager.RegisterResources`에 넘긴다 ([UI Manager](#ui-manager) 참고). 등록하지 않으면 `Resources/UIPrefabs`의 이름 규칙으로 동작한다

## 설치 프롬프트

다른 프로젝트의 Claude Code 등에 붙여넣어 설치와 초기 설정을 맡기는 프롬프트다. 새 버전을 배포하면 URL의 `#v<버전>`도 함께 바꾼다.

````text
이 Unity 프로젝트에 내 유틸 패키지 `com.berylstar.mspackages` v2.1.0을 Git URL로 설치해줘. 커밋은 하지 말고 작업 트리 변경까지만 해줘.

[패키지 정보]
- Git URL: https://github.com/berylstar/MsUtilPackages.git?path=/Assets/MsPackages#v2.1.0
- 필요 Unity: 6000.3 이상. com.unity.ugui, com.unity.2d.sprite, com.unity.collections는 의존성으로 자동 설치됨
- 원본 README: https://github.com/berylstar/MsUtilPackages#readme

[1단계: 사전 확인 (읽기 전용)]
- ProjectSettings/ProjectVersion.txt가 6000.3 이상인지
- Packages/manifest.json에 com.berylstar.mspackages가 이미 있는지
- Assets/MsPackages 폴더가 있는지. 있으면 패키지를 복사해 쓰던 프로젝트이므로 여기서 멈추고 나에게 알려줘. README의 "기존 프로젝트 전환" 절차가 따로 있음
- git status로 기존 변경 확인
- 프로젝트에 asmdef가 있는지(없으면 Assembly-CSharp 사용)

[2단계: manifest 수정]
- Packages/manifest.json의 dependencies에 아래 한 줄을 추가해. 기존 항목, 들여쓰기, 줄바꿈(CRLF/LF)은 그대로 유지
  "com.berylstar.mspackages": "https://github.com/berylstar/MsUtilPackages.git?path=/Assets/MsPackages#v2.1.0"
- packages-lock.json, Library/ 는 직접 수정하지 마
- 수정 후 Unity 에디터가 패키지를 받아올 때까지 기다려야 하니, 에디터에 포커스를 주고 해석이 끝나면 알려달라고 나에게 요청해

[3단계: Required Enums 샘플 가져오기]
- 이 샘플을 가져오기 전에는 패키지 코드가 컴파일되지 않으므로 이 단계 전의 컴파일 오류는 정상임
- 내가 Package Manager > Ms Util Packages > Samples > Required Enums > Import 를 누를 수 있게 안내해줘. 내가 하라고 하면 대신 Library/PackageCache/com.berylstar.mspackages@*/Samples~/RequiredEnums 의 파일을 읽기 전용 원본으로 삼아 Assets/<이 프로젝트의 적절한 폴더>/Enums/ 로 복사해줘. 복사할 때 MsPackages.Config.asmdef까지 통째로 가져가고 .meta는 Unity가 만들게 둬
- 샘플은 한 번만 가져와야 함. 두 번 가져오면 enum이 중복 정의되어 컴파일 오류가 남

[4단계: enum 값 채우기]
이 프로젝트를 살펴보고 값을 채워줘. 모르거나 추측해야 하는 값은 임의로 만들지 말고 나에게 물어봐.
| enum | 반드시 유지할 값 | 채울 내용 |
| EAnimationStateKey | None, MaxCount | Animator State Key. None과 MaxCount 사이에 추가 |
| EScene | None = -1 | 값이 Build Settings의 Scene Index와 같아야 함 |
| EPoolableType | None | 풀링할 오브젝트 종류 |
| EUIType | MaxCount | Resources/UIPrefabs에서 프리팹을 찾는 UI는 값 이름이 UIPanel 클래스·프리팹 이름과 같아야 함. `UIManager.RegisterResources`로 등록하면 이름 규칙이 필요 없음. 순서는 소트오더로 쓰임 |
- enum은 반드시 MsPackages.Config.asmdef가 있는 폴더 안에 둬. Assembly-CSharp에 두면 패키지가 볼 수 없음
- C# 파일은 UTF-8로 두고 기존 줄바꿈을 유지해줘

[5단계: asmdef 참조]
- 이 프로젝트에 자체 asmdef가 있으면 MsPackages.Runtime과 MsPackages.Config를 references에 추가해줘 (asmdef가 없으면 자동 참조되므로 할 일 없음)

[6단계: Object Pool을 쓰는 경우만]
- Poolable Resources 샘플도 같은 방식으로 가져와 프로젝트 폴더로 옮기고, 게임 시작 시 ObjectPoolManager.Initialize(Utils.Load<PoolableResourcesData>("경로"))를 호출해줘. 호출 위치와 에셋 경로는 나에게 확인하고 정해

[완료 확인]
- Unity 컴파일 오류 0, Package Manager에 Ms Util Packages 2.1.0 표시
- 변경/추가한 파일 목록, 확인한 것, 확인하지 못한 것(예: 에디터에서 직접 못 본 항목)을 구분해서 보고
````

## Required Enums

| enum | 유지해야 하는 값 | 용도 |
| --- | --- | --- |
| `EAnimationStateKey` | `None`(0 또는 -1), `MaxCount` | Animator State Key |
| `EScene` | `None = -1` | Build Settings Scene Index |
| `EPoolableType` | `None` | 풀링 대상 종류 |
| `EUIType` | `MaxCount` | UI 패널 종류 (Resources 방식은 프리팹 이름과 동일, 등록 방식은 이름 규칙 없음) |

## 기존 프로젝트 전환 (`Assets/MsPackages`를 복사해 쓰던 경우)

1. `Application.persistentDataPath/SaveData` 폴더를 다른 위치에 백업한다. 세이브 형식이 바뀌고, 변환된 파일은 이전 게임 빌드에서 읽을 수 없다. `.bak`은 마지막 저장 직전 상태라 다음 저장 때 새 형식 사본으로 덮이므로 원본 보존 수단이 아니다
2. 프로젝트의 enum 4개를 `MsPackages.Config.asmdef`가 있는 폴더로 옮긴다 (샘플의 asmdef를 복사해도 된다). 이전 `EAnimationStateEventKey`는 `EAnimationStateKey`로 이름을 바꾸고 값은 그대로 둔다. `None = -1`로 두면 Animator 에셋에 저장된 키 값(0부터)을 고치지 않아도 된다
3. `Assets/MsPackages` 안에 있던 프로젝트 전용 스크립트(예: `UIItem_PickerButton`)는 `.meta`와 함께 다른 폴더로 옮긴다. `.meta`를 함께 옮겨야 프리팹 참조가 유지된다
4. 기존 `Assets/MsPackages` 폴더를 삭제한다. 패키지와 같은 스크립트가 중복되기 때문이다. 이 저장소의 `.meta` GUID를 그대로 복사해 쓰던 스크립트는 패키지에서도 GUID가 같아 씬·프리팹 참조가 유지된다
5. `manifest.json`에 패키지를 추가한다
6. 컴파일 오류가 나는 이름을 아래 표대로 고친다
7. 입력 해제·클릭음처럼 `UIPanel`에 직접 넣어 쓰던 게임 정책이 있으면 `IUIPanelHooks`로 옮긴다 ([UI Manager](#ui-manager) 참고)

| 이전 복사본 | 현재 |
| --- | --- |
| `EAnimationStateEventKey` / `AnimationStateEventHandler` / `RegisterEnterCallback` | `EAnimationStateKey` / `AnimationStateEventDispatcher` / `RegisterOnStateEnter` |
| `PoolableBehaviour.UseVersion` / `IsUsing` | `SpawnVersion` / `IsSpawned` |
| `RegisterOnComplete` (Multi Scene 전환) | `RegisterOnCompleted` |
| `RegisterListenerWithoutInvoke(listener)` | `RegisterListener(listener, isInvoke: false)` |
| `ObjectPoolManager.Initialize()` / `PoolableResourcesData` | `Initialize(IPoolableResourceSource)` / 프로젝트가 가진 데이터 클래스 ([Object Pool](#object-pool) 참고) |

`Google Sheets → CSV` 도구의 시트 ID와 GID를 코드 기본값으로 쓰던 프로젝트는 `ProjectSettings/LocalizationSheetSettings.json`으로 옮긴다 ([Localization](#localization) 참고).

## 1.x에서 2.0으로 올리기

`PoolableResourcesData`·`PoolableResource`가 패키지에서 빠졌고 `ObjectPoolManager.Initialize()`는 `Initialize(IPoolableResourceSource)`로 바뀌었다. 데이터 클래스, 필드 이름, 에셋 위치를 프로젝트가 정한다.

1. 이미 저장한 풀링 에셋이 있으면 그 에셋이 쓰는 필드 이름과 스크립트 GUID를 그대로 가진 클래스를 만든다. 1.x 패키지의 GUID는 `24eecaa36a200644f8907a2f3b62a457`이고, 필드 이름은 에셋에 저장된 것(`poolableResourceList`·`poolableObject`, 복사본 시절 이름은 `equipmentDataList`·`poolable`)이다. 클래스는 `IPoolableResourceSource`를 구현한다
2. `manifest.json`을 `#v2.0.0`으로 올리고 패키지 해석이 끝난 뒤에 1번의 클래스와 `.meta`를 프로젝트에 추가한다. 1.x 패키지가 같은 GUID를 쥔 채로 추가하면 Unity가 프로젝트 쪽 `.meta`의 GUID를 다른 값으로 바꿔, 에셋이 가리키는 GUID와 어긋난다
3. 호출부를 `ObjectPoolManager.Initialize(Utils.Load<클래스>("경로"))`로 바꾼다

## 2.0에서 2.1로 올리기

`UIManager.RegisterResources(IUIResourceSource)`와 `UI Resources` 샘플이 추가됐다. 기존 `Resources/UIPrefabs` 이름 규칙은 그대로 동작하므로 올리기만 하면 되고, 코드 수정은 필요 없다. 등록 방식으로 옮기려면 [UI Manager](#ui-manager)의 "프리팹 찾는 방법"을 본다.

## 주의사항

- Required Enums를 가져오기 전에는 패키지 코드가 컴파일되지 않는다
- 패키지는 `MsPackages.Runtime`과 Editor용 asmdef 5개로 컴파일되고, 샘플의 enum은 `MsPackages.Config`로 컴파일된다. 패키지는 `Assembly-CSharp`의 enum을 볼 수 없으므로 enum은 반드시 `MsPackages.Config` 안에 둔다
- 프로젝트에 asmdef가 있으면 그 asmdef가 `MsPackages.Runtime`과 `MsPackages.Config`를 참조해야 한다. asmdef가 없는 `Assembly-CSharp` 코드는 자동으로 참조한다
- `com.unity.collections`는 `EnumArrayMap`이 쓰는 `Unsafe` 때문에 필요하다
- 샘플은 한 번만 가져온다. 업그레이드 후 다시 가져오면 enum이 중복 정의되어 컴파일 오류가 난다
- 업데이트는 URL의 `#v<버전>`을 새 태그로 바꾼다. 브랜치나 태그를 쓰면 `packages-lock.json`의 커밋 해시가 고정되어 자동으로 갱신되지 않는다
- 비공개 저장소는 Git credential helper나 SSH 키가 필요하다

## 배포 (작성자용)

1. `Assets/MsPackages/package.json`의 `version`을 올린다
2. 커밋·푸시 후 `v<version>` 태그를 만들어 푸시한다
# Animation State Event Dispatcher

> Animator State의 진입·종료 시점을 enum Key 기반의 `Action` 콜백으로 전달

## 관련 스크립트

| 스크립트 | 핵심 기능 |
| --- | --- |
| `EAnimationStateKey` | 콜백을 구분할 Animator State Key 정의 |
| `AnimationStateEventBehaviour` | State 진입·종료 시 Dispatcher에 Key 전달 |
| `AnimationStateEventDispatcher` | Key별 Enter·Exit 콜백 등록, 해제 및 실행 |

## 설정

1. `EAnimationStateKey`의 `None`과 `MaxCount` 사이에 사용할 State Key를 추가
2. `Animator`가 부착된 GameObject에 `AnimationStateEventDispatcher`를 추가
3. Animator State에 `AnimationStateEventBehaviour`를 추가하고 State Key 지정

## 사용 예시
```csharp
public enum EAnimationStateKey
{
    None = 0,
    //--------------------
    Attack,
    //--------------------
    MaxCount
}
```

```csharp
private void OnEnable()
{
    dispatcher.RegisterOnStateEnter(EAnimationStateKey.Attack, OnAttackEnter);
}

private void OnDisable()
{
    dispatcher.UnregisterOnStateEnter(EAnimationStateKey.Attack, OnAttackEnter);
}

private void OnAttackEnter() { }
```

## 주의사항
- `None`과 `MaxCount`를 선택할 수 없고, 새로운 Key는 둘 사이에 추가해야 한다
- Behaviour와 Dispatcher는 동일한 Animator GameObject를 기준으로 동작
- `layerIndex`를 사용하지 않으므로 레이어별 구분이 필요하면 서로 다른 Key를 지정

# Enum Array Map

> int 기반 enum 값을 배열 인덱스로 사용하여, 배열의 빠른 접근 성능과 딕셔너리 형태의 API를 제공하는 컬렉션

## 주요 기능

- 키 해싱 없이 배열 인덱스로 직접 접근
- 조회·추가·수정·삭제 O(1)
- enum 선언값을 기준으로 용량 자동 계산
    - 가장 큰 값 기준 + 1
- `default(TValue)`와 `null`을 정상적인 값으로 저장 가능
- `Count`, `Capacity`, `TryAdd`, `ContainsKey`, `TryGetValue` 제공
- `foreach` 열거 및 열거 중 컬렉션 수정 감지

## 사용 예시

```csharp
public enum EItemType
{
    Weapon = 0,
    Armor = 1,
    Potion = 2
}

var itemNames = new EnumArrayMap<EItemType, string>();

itemNames.Add(EItemType.Weapon, "검");
itemNames[EItemType.Armor] = "갑옷";

if (itemNames.TryGetValue(EItemType.Weapon, out string itemName))
{
    Debug.Log(itemName);
}

foreach (KeyValuePair<EItemType, string> pair in itemNames)
{
    Debug.Log($"{pair.Key}: {pair.Value}");
}
```

## 주요 API

| API | 설명 |
| --- | --- |
| `EnumArrayMap()` | enum 선언값으로 용량을 자동 계산 |
| `map[key]` | 값을 조회하거나 추가 또는 수정 |
| `Add(key, value)` | 값을 추가하며 중복이라면 예외가 발생 |
| `TryAdd(key, value)` | 값을 추가하며 중복아라면 값을 변경하지 않고 `false`를 반환 |
| `ContainsKey(key)` | 저장된 키인지 확인 |
| `TryGetValue(key, out value)` | 값 조회 시도 |
| `Remove(key)` | 키를 제거하고 성공 여부를 반환 |
| `Clear()` | 저장된 모든 값을 제거 |
| `Count` | 실제 저장된 데이터 갯수 |
| `Capacity` | 내부 배열의 전체 슬롯 갯수 |

## 주의사항

- 기반형이 `int`인 enum만 가능
- 음수 값이 있거나 `[Flags]`가 지정된 enum은 불가능
- enum 값이 0부터 조밀하게 배치되어 있을수록 효율적
- 값이 크거나 희소한 enum은 Dictionary 사용 권장
- 열거 순서는 enum의 숫자 값 순서이며, 열거 도중 맵을 수정하면 예외가 발생
- 스레드 안전 컬렉션 아님
- enum의 숫자 별칭은 같은 키로 취급

# Inspector Readonly

> Unity Inspector에서 직렬화된 필드를 읽기 전용으로 표시하는 Attribute

## 관련 스크립트

| 스크립트 | 핵심 기능 |
| --- | --- |
| `InspectorReadonlyAttribute` | 읽기 전용으로 표시할 직렬화 필드를 지정 |
| `InspectorReadonlyDrawer` | 지정된 필드를 비활성화 상태로 렌더링 |

## 사용 예시

`private` 필드는 Unity가 직렬화할 수 있도록 `SerializeField`를 함께 지정한다.

```csharp
public class Player : MonoBehaviour
{
    [SerializeField, InspectorReadonly]
    private int currentHealth;

    public int CurrentHealth => currentHealth;
}
```

Unity가 자동으로 직렬화하는 `public` 필드는 `SerializeField` 없이 사용할 수 있다.

```csharp
[InspectorReadonly]
public int currentHealth;
```

다만 외부 코드의 값 변경까지 제한하려면 `private` 필드와 읽기 전용 프로퍼티를 사용하는 방식을 권장한다.

## 동작 원리

1. Unity가 `InspectorReadonlyAttribute`가 적용된 직렬화 필드를 `SerializedProperty`로 생성
2. `CustomPropertyDrawer`를 통해 `InspectorReadonlyDrawer` 선택
3. `GetPropertyHeight`에서 자식 필드를 포함한 Inspector 높이 계산
4. `OnGUI`에서 `EditorGUI.DisabledScope(true)`로 GUI 입력 비활성화
5. Unity 기본 `PropertyField`를 사용해 필드와 자식 속성 렌더링

```csharp
using (new EditorGUI.DisabledScope(true))
{
    EditorGUI.PropertyField(
        position,
        property,
        label,
        includeChildren: true);
}
```

`DisabledScope`는 범위 안의 GUI를 비활성화하고, 범위를 벗어날 때 이전 `GUI.enabled` 상태를 자동으로 복원한다. `includeChildren: true`를 사용하므로 배열 원소와 직렬화된 복합 객체의 자식 필드도 함께 표시된다.

## 배열 및 List 동작

현재 Drawer는 배열/List를 별도로 처리하지 않고 Unity 기본 `PropertyField`에 렌더링을 위임한다. 따라서 원소 값은 비활성화되지만 Unity 버전과 기본 컬렉션 UI 동작에 따라 다음 구조 변경 기능은 계속 사용할 수 있다.

- 배열/List 크기 변경
- 원소 추가 및 제거
- 드래그를 통한 원소 순서 변경

이 기능까지 차단하려면 `property.isArray`를 기준으로 배열/List를 구분하고, 기본 컬렉션 UI 대신 Foldout, Size, 원소를 직접 렌더링해야 한다. Size와 원소만 비활성화하고 추가·삭제 버튼과 드래그 핸들을 렌더링하지 않는 방식으로 구현할 수 있다.

## 주의사항

- Inspector의 GUI 입력만 제한하며 런타임 코드나 다른 Editor 스크립트의 값 변경은 막지 않는다
- `InspectorReadonlyAttribute`만으로 `private` 필드를 직렬화할 수 없으므로 `SerializeField`가 필요하다
- `readonly List<T>`는 리스트 참조의 재할당만 막으며 원소 추가·삭제는 막지 않는다
- 코드 외부의 컬렉션 변경을 제한하려면 `IReadOnlyList<T>` 형태로 노출하는 방식을 권장한다
- 동일한 필드에 다른 `PropertyDrawer` 기반 Attribute를 함께 사용하면 Drawer 선택이 충돌할 수 있다
- Drawer는 `Editor` 폴더와 `UNITY_EDITOR` 전처리 조건으로 플레이어 빌드에서 제외된다

# Localization

> CSV(`Resources/Localization`)로 다국어 텍스트를 관리하고, Google Sheets에서 CSV를 내려받는 에디터 도구를 제공

## Google Sheets → CSV 도구

`Tools > Localization Google Sheets to CSV`에서 시트를 CSV로 내려받는다.

- 시트 헤더는 `KEY` 다음 열부터 `ELanguage` 이름(`KOR`, `ENG`)으로 구성한다. 언어 이름이 아닌 열(메모 등)은 무시하며 번역은 밀리지 않는다
- 설정(시트 ID, GID, 출력 폴더)은 `ProjectSettings/LocalizationSheetSettings.json`에 프로젝트별로 저장되며 git으로 공유된다
- 시트 ID 기본값은 비어 있다. 한 번 입력해야 미리보기와 다운로드가 활성화된다
- 이전 버전은 PC 전체가 공유하는 `EditorPrefs`에 저장해 프로젝트끼리 설정이 섞였다. 이전 값은 다른 프로젝트의 것일 수 있어 가져오지 않으므로 프로젝트마다 한 번 다시 입력한다

# Multi Scene

- `MultiSceneManager`는 `MonoSingleton`이라 씬에 배치하지 않아도 처음 `Instance`를 읽을 때 만들어진다
- `GetActiveScene()`은 `isActiveScene: true`로 로드한 슬롯의 씬을 돌려주고, 없으면 `EScene.None`이다
- 전환 빌더의 `UnloadActiveScene()`은 슬롯 이름을 몰라도 현재 활성 슬롯의 씬을 내린다
- `RegisterOnCompleted` 콜백은 전환이 끝나 `StartTransition`이 다시 가능한 상태에서 실행되므로, 콜백 안에서 새 전환을 시작할 수 있다

# Object Pool

- `ObjectPoolManager.Initialize(IPoolableResourceSource)`는 프로젝트가 넘긴 데이터로 풀링 타입별 프리팹 딕셔너리를 만든다. 데이터 클래스, 필드 이름, 에셋 위치는 프로젝트가 정하고, 패키지는 풀링 타입과 프리팹 쌍만 읽는다. 프리팹이 비었거나 같은 타입이 중복되면 앞의 것만 등록하고, 이미 초기화했으면 다시 불러도 아무 일도 하지 않는다
- `Poolable Resources` 샘플은 `IPoolableResourceSource`를 구현한 `ScriptableObject`다. 가져온 뒤 프로젝트로 옮기고 필드 이름은 바꿔도 된다
  ```csharp
  ObjectPoolManager.Initialize(Utils.Load<PoolableResourcesData>("ResourceData/PoolableResourcesData"));
  ```
- `ObjectPoolManager.GetFromPool(type, position)`은 꺼낸 `PoolableBehaviour`를 돌려주고, `ReturnAll()`은 꺼낸 객체를 모두 반환한다
- `PoolableBehaviour.SpawnVersion`은 꺼낼 때마다 1 늘어난다. 지연 반환처럼 "같은 꺼냄인지"를 확인할 때 `IsSpawned`와 함께 쓴다
- 1.1.0에서 `ObjectPool/Editor`의 자동 할당 도구(`ResourceDataAutoAssigner`)를 뺐다. 프리팹 경로가 고정되어 있어 프로젝트별 도구와 충돌했다. 필요하면 프로젝트에서 직접 만든다

# Pixel Sprite Setting Tool

# Saver Manager

> `Saver`를 상속한 데이터 클래스를 JSON으로 직렬화해 암호화하여 저장·로드

## 저장 방식

| 항목 | 내용 |
| --- | --- |
| 위치 | `Application.persistentDataPath/SaveData/{FileName}.txt` |
| 형식 | `MS2:` + Base64(무작위 IV + AES-CBC). 키는 기기와 무관한 고정 시드로 만든다 |
| 저장 | `.tmp`에 쓴 뒤 교체한다. 교체 직전 파일은 `.bak`으로 남고, 본 파일을 읽지 못하면 `.bak`에서 복구한다 |
| 삭제 | `DeleteFile`은 본 파일과 `.bak`, `.tmp`를 모두 지운다 |
| 쓰기 순서 | `SaveAsync`는 파일별로 쓰기를 순서대로 이어 붙인다. 같은 파일의 `HasSaved`·`TryLoad`·`DeleteFile`은 진행 중인 쓰기가 끝난 뒤 실행되어, 저장 직후 조회해도 방금 저장한 내용이 보인다 (WebGL은 동기 쓰기) |
| 로그 | 세이브 내용 로그는 에디터와 개발 빌드에서만 남는다 |

## 이전 형식 세이브

- 이전 버전은 기기 ID로 키를 만들어, 기기가 바뀌거나 Android 서명 키가 달라지면 읽을 수 없었다
- 이전 형식 파일은 로드할 때 새 형식으로 자동 변환하며, 원본은 `.bak`에 남는다. 다만 `.bak`은 마지막 저장 직전 상태라서 변환 뒤 다음 저장 때 새 형식 사본으로 덮인다. 원본이 필요하면 업그레이드 전에 SaveData 폴더를 따로 백업한다
- 이미 읽을 수 없게 된 세이브는 복구할 수 없다

## 주의사항

- 키가 클라이언트에 포함되므로 변조 방지가 아니라 난독화 수준이다. 세이브 파일을 다른 기기로 복사해도 읽힌다
- 새 형식 세이브는 이전 버전의 게임에서 읽을 수 없다. 롤백이 필요하면 업그레이드 전에 백업한 파일을 복원한다. `.bak`은 변환 직후 한 번만 이전 형식이다
- 시드 상수(`SEED_V2`)를 바꾸면 이미 저장된 새 형식 세이브를 읽을 수 없다
- 종료 직전처럼 저장 완료를 기다려야 하면 `SaveAll()` 대신 `await SaveAllAsync()`를 사용한다
- `File.Replace`로 교체하며 실패하면 덮어쓰기로 대체한다. Android·iOS 실기기에서는 확인하지 않았다

# Singleton

# Stat

# UI Manager

## 프리팹 찾는 방법

`UIManager.Open<T>()`와 `Close<T>()`는 UI 프리팹을 두 방법 중 하나로 찾는다. 등록한 UI가 우선하고, 등록하지 않은 UI는 `Resources` 방식으로 찾으므로 두 방법을 섞어 써도 된다.

| 방법 | 규칙 | 잘못된 설정이 드러나는 때 |
| --- | --- | --- |
| 등록 | 프로젝트가 `UIManager.RegisterResources(IUIResourceSource)`로 UI 타입과 프리팹을 넘긴다. `UIPanel` 클래스 이름, 프리팹 이름과 위치에 규칙이 없다 | 등록할 때(게임 시작 시) |
| `Resources` 이름 규칙 | `Resources/UIPrefabs/{EUIType 값 이름}` 프리팹을 쓰고, `UIPanel` 클래스 이름이 `EUIType` 값 이름과 같아야 한다 | 처음 `Open`할 때 |

- `UI Resources` 샘플은 `IUIResourceSource`를 구현한 `ScriptableObject`다. 가져온 뒤 프로젝트로 옮기고 필드 이름은 바꿔도 된다. 에셋의 목록에 `EUIType`과 프리팹을 채우고 게임 시작 시 한 번 넘긴다
  ```csharp
  UIManager.RegisterResources(Utils.Load<UIResourcesData>("ResourceData/UIResourcesData"));
  ```
- 등록할 때 다음이 하나라도 어긋나면 `InvalidOperationException`을 던진다. 프리팹이 `null`인 항목만 건너뛴다. 예외가 나면 이전 등록은 그대로 남는다
  - 프리팹에 `UIPanel`이 없다
  - 프리팹의 `UIPanel.UIType`이 목록의 UI 타입과 다르다
  - 같은 `UIPanel` 클래스 또는 같은 UI 타입을 두 번 등록했다
- 캔버스를 찾지 않으므로 `UIRoot`가 생기기 전에도 부를 수 있다. 다시 부르면 이전 등록을 지우고 새로 등록한다
- 등록한 프리팹은 데이터 에셋을 불러올 때 함께 메모리에 올라간다. `Resources` 방식은 처음 열 때 불러온다. UI가 많으면 이 차이를 고려한다
- 자동 할당 도구는 패키지에 없다. 프리팹 경로가 프로젝트마다 달라 [Object Pool](#object-pool)과 같은 이유로 뺐다. 필요하면 프로젝트에서 직접 만든다
- 화면을 View와 Presenter로 나누는 구조(MVP)를 쓰려면 View는 `UIPanel`을 상속해 위젯과 이벤트만 두고, Presenter는 프로젝트의 일반 C# 클래스로 둔다. 패키지는 Presenter를 요구하지 않는다

## 캔버스 (`UIRoot`)

- `UIManager.Open<T>()`는 처음 만드는 패널을 `UIRoot` 태그를 가진 캔버스 아래에 만든다. `UIManager.UIRoot`는 처음 읽을 때(또는 캐시한 캔버스가 파괴된 뒤 읽을 때) 그 태그 오브젝트를 찾으므로 `Initialize()`를 먼저 부르지 않아도 된다
- `Initialize()`는 `ScaleFactor`를 읽어야 할 때만 부른다
- 태그 오브젝트가 없으면 `Open`이 예외를 던진다. 패널이 캔버스 밖(씬 루트)에 만들어져 보이지 않는 채로 넘어가지 않게 하기 위해서다

## 게임 정책 훅

`UIPanel`은 입력 우선권 해제나 공통 클릭음처럼 게임에 속한 처리를 알지 못한다. 게임이 `IUIPanelHooks`를 구현해 `UIPanel.Hooks`에 한 번 등록한다. 값을 대입만 하므로 같은 구현을 다시 등록해도 중복 실행되지 않고, 등록하지 않으면 훅은 호출되지 않는다.

| 훅 | 호출 시점 |
| --- | --- |
| `OnPanelDeactivated(panel)` | 닫기 요청 직후, 그리고 열린 패널이 파괴될 때(닫기 연출보다 먼저) |
| `OnButtonClicked(panel)` | `BindOnClickButton`으로 연결한 버튼이 눌린 뒤(패널의 클릭 동작 다음) |

```csharp
public sealed class GameUIPanelHooks : IUIPanelHooks
{
    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
    private static void Install() { UIPanel.Hooks = new GameUIPanelHooks(); }

    public void OnPanelDeactivated(UIPanel panel) { /* 입력 우선권 해제 */ }
    public void OnButtonClicked(UIPanel panel) { /* 공통 클릭음 */ }
}
```

- 닫기 연출 도중 다시 열거나 다시 닫으면 이전 닫기 요청의 완료 콜백은 무시된다. 연출 중 패널이 파괴되어도 `gameObject`에 접근하지 않는다
- 파괴되는 패널의 `PlayCloseSequence`는 `onFinished`가 `null`로 호출된다. 재정의하는 쪽은 이때 새 트윈을 만들지 않아야 한다

# Extensions.cs

# Utils.cs
