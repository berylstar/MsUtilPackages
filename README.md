Unity Util Packages Made By Minsang Kim

# 설치

> Unity 6000.3 이상. Package Manager의 Git URL로 설치하며, 의존 패키지(`com.unity.ugui`, `com.unity.2d.sprite`, `com.unity.collections`)는 함께 설치된다

## 설치 방법

1. `Packages/manifest.json`의 `dependencies`에 추가
   ```json
   "com.berylstar.mspackages": "https://github.com/berylstar/MsUtilPackages.git?path=/Assets/MsPackages#v1.0.0"
   ```
   Package Manager의 `+` > `Install package from git URL`에 같은 주소를 넣어도 된다
2. Package Manager에서 `Ms Util Packages` > `Samples` > `Required Enums` > `Import`
3. 가져온 `Required Enums` 폴더를 `MsPackages.Config.asmdef`까지 통째로 프로젝트 폴더로 옮기고 enum 값을 채운다. asmdef 없이 enum만 옮기면 컴파일 오류가 난다

## Required Enums

| enum | 유지해야 하는 값 | 용도 |
| --- | --- | --- |
| `EAnimationStateKey` | `None`, `MaxCount` | Animator State Key |
| `EScene` | `None = -1` | Build Settings Scene Index |
| `EPoolableType` | `None` | 풀링 대상 종류 |
| `EUIType` | `MaxCount` | UI 패널 종류 (프리팹 이름과 동일) |

## 기존 프로젝트 전환 (`Assets/MsPackages`를 복사해 쓰던 경우)

1. 프로젝트의 enum 4개를 `MsPackages.Config.asmdef`가 있는 폴더로 옮긴다 (샘플의 asmdef를 복사해도 된다)
2. 기존 `Assets/MsPackages` 폴더를 삭제한다. 패키지와 같은 스크립트가 중복되기 때문이다
3. `manifest.json`에 패키지를 추가한다
## 주의사항

- Required Enums를 가져오기 전에는 패키지 코드가 컴파일되지 않는다
- 패키지는 `MsPackages.Runtime`과 Editor용 asmdef 5개로 컴파일되고, 샘플의 enum은 `MsPackages.Config`로 컴파일된다. 패키지는 `Assembly-CSharp`의 enum을 볼 수 없으므로 enum은 반드시 `MsPackages.Config` 안에 둔다
- 프로젝트에 asmdef가 있으면 그 asmdef가 `MsPackages.Runtime`과 `MsPackages.Config`를 참조해야 한다. asmdef가 없는 `Assembly-CSharp` 코드는 자동으로 참조한다
- `com.unity.collections`는 `EnumArrayMap`이 쓰는 `Unsafe` 때문에 필요하다
- 샘플은 한 번만 가져온다. 업그레이드 후 다시 가져오면 enum이 중복 정의되어 컴파일 오류가 난다
- 업데이트는 URL의 `#v1.0.0`을 새 태그로 바꾼다. 브랜치나 태그를 쓰면 `packages-lock.json`의 커밋 해시가 고정되어 자동으로 갱신되지 않는다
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

# Object Pool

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
| 로그 | 세이브 내용 로그는 에디터와 개발 빌드에서만 남는다 |

## 이전 형식 세이브

- 이전 버전은 기기 ID로 키를 만들어, 기기가 바뀌거나 Android 서명 키가 달라지면 읽을 수 없었다
- 이전 형식 파일은 로드할 때 새 형식으로 자동 변환하며, 원본은 `.bak`에 남는다
- 이미 읽을 수 없게 된 세이브는 복구할 수 없다

## 주의사항

- 키가 클라이언트에 포함되므로 변조 방지가 아니라 난독화 수준이다. 세이브 파일을 다른 기기로 복사해도 읽힌다
- 새 형식 세이브는 이전 버전의 게임에서 읽을 수 없다. 롤백이 필요하면 `.bak`(이전 형식)을 복원한다
- 시드 상수(`SEED_V2`)를 바꾸면 이미 저장된 새 형식 세이브를 읽을 수 없다
- 종료 직전처럼 저장 완료를 기다려야 하면 `SaveAll()` 대신 `await SaveAllAsync()`를 사용한다
- `File.Replace`로 교체하며 실패하면 덮어쓰기로 대체한다. Android·iOS 실기기에서는 확인하지 않았다

# Singleton

# Stat

# UI Manager

# Extensions.cs

# Utils.cs
