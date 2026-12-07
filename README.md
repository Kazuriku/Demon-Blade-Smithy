# 요도 대장간 (Demon Blade Smithy)

> **200년 전 봉인된 대요괴 쿠로가네의 복수, 요도를 벼리는 대장장이와 신사 무녀 '츠무미'의 동양풍 다크 판타지 방치형 RPG**

![Unity](https://img.shields.io/badge/Unity-6000.3.5f1-000000?logo=unity&logoColor=white)
![C#](https://img.shields.io/badge/C%23-Scripting-239120?logo=csharp&logoColor=white)
![Platform](https://img.shields.io/badge/Platform-Android%20(IL2CPP%20ARM64)-3DDC84?logo=android&logoColor=white)
![Render Pipeline](https://img.shields.io/badge/Render%20Pipeline-URP%202D-blueviolet)

---

## 1. 프로젝트 개요 (Overview)

**요도 대장간 (Demon Blade Smithy)**은 방치형 RPG의 핵심 순환 구조(자동 전투 → 재화 획득 → 확률형 무기 단조 → 장비 장착·분해 → 영구 성장 → 50스테이지 보스 공략 및 엔딩)를 **1인 개발 + AI 협업 워크플로우**로 끝까지 완성한 모바일 포트폴리오 프로젝트입니다.

- **개발 인원**: 1인 개발 (Director: **Naimoru**)
- **개발 도구**: Unity 6 (`6000.3.5f1`), C#, URP, TextMeshPro, Unity New Input System
- **타겟 플랫폼**: Android (세로 9:16 고정, IL2CPP / ARM64, Min SDK 25)
- **AI 협업 도구**: Gemini, ChatGPT (기획 보조, 코드 구현·디버깅, 리소스 제작)

---

## 2. 스크린샷 (Screenshots)

| 타이틀 화면 | 전투 & 단조 | 장비 & 인벤토리 | 스토리 다이얼로그 | 최종 보스 (쿠로가네) |
| :---: | :---: | :---: | :---: | :---: |
| ![타이틀 화면](docs/images/title.png) | ![전투 및 단조](docs/images/craft.png) | ![장비 및 인벤토리](docs/images/equip.png) | ![스토리 다이얼로그](docs/images/story.png) | ![최종 보스 쿠로가네](docs/images/boss.png) |

---

## 3. 핵심 기능 (Key Features)

### ⚔️ 자동 전투 & 50스테이지 보스 러시
- **고유 몬스터 구성**: 24종의 미니 요괴와 **50종 전원 고유 보스 몬스터** (최종 보스: 흑철의 대요괴 쿠로가네)
- **전투 편의성**: 보스 자동 도전 ON/OFF, 보스전 패배 시 반복 파밍 모드 자동 전환, 이전/다음 해금 스테이지 자유 이동, 패배 시 휴식 회복 루프 및 보상 절반 지급

### 🔥 단조(Forge) & 7등급 28종 카타나 시스템
- **7단계 등급 체계**: `일반 → 고급 → 희귀 → 영웅 → 전설 → 신화 → 요도` 총 28종 카타나
- **동적 확률 테이블**: 진행 챕터(1~5장)와 화로 레벨(Lv.0~50)에 따라 상위 등급이 해금되고 확률이 변화
- **편의 기능**: **1회 / 10회 연속 단조**, 최근 단조 프리뷰 카드, 첫 무기 자동 장착, 상위 무기 보유 시 `장비` 탭 알림(`N`) 배지, **최강 무기 장착** 및 **하위 무기 일괄 분해**

### 📈 성장(Growth) 시스템
- **화로 강화 (골드)**: 상위 등급 카타나 등장 확률 및 해금 구간 확장
- **신체 단련 (골드)**: 공격력 증가 + 지수 곡선 기반 최대 체력 성장
- **요도 공명 (파편)**: 무기 분해 및 보스 처치로 얻는 파편으로 최종 피해 배율 강화

### 📜 12막 풀 스토리 & 회상(Story Log)
- **5스테이지 간격 서사 전개**: 튜토리얼식 설명을 배제하고, Stage 1~50에 걸쳐 12막(총 114대사) 분량의 반전 서사 구현
- **스토리 회상**: 환경 설정에서 해금된 막을 언제든 다시 감상 가능
- **엔딩 크레딧**: 최종 보스 격파 후 에필로그 → 빨리 감기(터치 홀드) 지원 엔딩 크레딧 → 타이틀 복귀

---

## 4. 기술적 구현 포인트 (Technical Highlights)

### 1) ScriptableObject 기반 데이터 드리븐 & 커스텀 에디터 자동화
- `KatanaData`, `MonsterData`, `StageData`, `UpgradeData`를 `ScriptableObject`로 분리하여 밸런스 수치와 리소스를 코드 수정 없이 관리
- 반복 에셋 생성을 자동화하는 Unity Editor 툴 구현:
  - `DataSetupEditor`: 7등급 28종 카타나 에셋 일괄 생성·갱신
  - `StageBuilderEditor`: 50스테이지 몬스터·보스 스탯 곡선 및 스프라이트 자동 매핑
  - `MonsterSpriteAutoSlicer`: 멀티 스프라이트 시트 자동 슬라이싱
  - `MobileBuildSetupEditor`: 전 캔버스 `SafeAreaFitter` 부착, 세로 고정, Android IL2CPP/ARM64 빌드 설정 일괄 구성

### 2) AES-256 암호화 로컬 세이브/로드 (`DataManager`)
- JSON 직렬화 후 **AES-256 암호화**하여 `Application.persistentDataPath/save.dat`에 저장
- 재화, 업그레이드 레벨, 스테이지 진행도, 스토리 열람 기록, **보유 카타나 목록 및 장착 무기 ID**까지 전체 영속화
- `IsDataLoaded` 세션 가드를 두어 타이틀 화면에서 앱 일시정지/종료 시 기존 세이브가 빈 데이터로 덮어씌워지는 현상을 원천 차단

### 3) 모바일 UI 최적화 및 해상도 대응
- **GC 할당 최소화**: `UIManager.Update()`에서 매 프레임 발생하던 텍스트 보간 문자열 할당을 **변경 감지(Dirty-Check) 캐싱**으로 전환해 정상 상태(steady-state) GC 할당 제거
- **렌더링/컴포넌트 캐싱**: 전투 루프 내 `GameObject.Find` 반복 호출 및 과도한 `Debug.Log` 제거
- **노치 & 다양한 비율 대응**: `CanvasScaler (1080×1920, Match 0.5)` + `SafeAreaFitter` + 타이틀 배경 `AspectRatioFitter (EnvelopeParent)` 적용

---

## 5. 트러블슈팅 사례 (Troubleshooting)

| 문제 현상 | 원인 분석 | 해결 방법 |
| :--- | :--- | :--- |
| **앱 재실행 시 보유/장착 무기 유실 및 타이틀 덮어쓰기** | `SaveData`에 인벤토리 필드가 누락되었고, 인스펙터 직렬화로 초기 `CurrentData`가 `null`이 아니어서 타이틀 화면 `OnApplicationPause` 시 빈 데이터가 저장됨 | `SaveData`에 `ownedKatanas` / `equippedKatanaId` 추가 및 `IsDataLoaded` 가드 도입, `ResourceManager` null 안전 처리 |
| **10연속 단조 버튼 클릭 시 미작동** | `ForgeButton`을 `Instantiate`로 복제할 때 인스펙터에 등록된 영구 리스너(`persistentListeners`)가 `RemoveAllListeners()`로 지워지지 않아 1회 단조가 먼저 실행되고 쿨타임 가드에 걸림 | `forge10Button.onClick = new Button.ButtonClickedEvent()`로 영구 리스너 완전 초기화 및 1회/10회 쿨타임 분리 |
| **공격 속도 스탯 체감 저하 및 후반 보스 원샷** | 공격 루프 끝의 고정 1초 대기 때문에 무기 공속 보정이 무력화되었고, 후반 무기 공격력 곡선이 보스 HP 대비 과도하게 높았음 | 고정 대기 제거 및 공격 포즈 시간 비례 조정, 28종 무기 공격력·단조 골드 소모량(`5 × 1.12^(Lv-1)`)·최종 보스 HP 재밸런싱 |
| **엔딩 크레딧 종료 후 `타이틀로` 버튼 미작동** | 크레딧 `TextMeshProUGUI`의 `raycastTarget` 간섭 및 `SceneManager.LoadScene` 호출 시 `DontDestroyOnLoad` 싱글톤 상태 불일치 | 텍스트 `raycastTarget = false`, 버튼 최상단 배치, `EndingCanvas` 비활성화 → `CombatManager.StopCombat()` → `TitleUIManager.ReturnToTitle()` 안전 복귀 플로우로 전환 |

---

## 6. 프로젝트 구조 (Project Structure)

```text
Demon Blade Smithy Project/
└── Assets/
    ├── Audio/              # BGM (Momiziba) & SFX
    ├── Prefabs/            # KatanaSlot 등 UI 프리팹
    ├── Scenes/             # MainScene.unity
    ├── ScriptableObjects/  # Katanas (28), Monsters (100), Stages (50), Upgrades (3)
    ├── Scripts/
    │   ├── Data/           # ScriptableObject 정의 및 데이터/스프라이트 에디터 툴
    │   ├── Gameplay/       # CombatManager, CraftingManager, InventoryManager, EffectManager
    │   ├── Managers/       # GameManager, DataManager(AES-256), ResourceManager, UpgradeManager, SoundManager
    │   └── UI/             # UIManager, DialogManager, InventoryUIManager, GrowthUIManager, EndingUIManager 등
    └── Sprites/            # 캐릭터, 50종 보스, 24종 미니 요괴, 다크 오리엔탈 UI 스킨
```

---

## 7. 실행 및 다운로드 (How to Play)

### Android APK 설치
- GitHub **Releases** 페이지에서 최신 `DemonBladeSmithy.apk`를 다운로드해 Android 기기(Android 7.1 이상, ARM64)에 설치하여 실행할 수 있습니다.

### Unity Editor 실행
1. Unity Hub에서 **Unity `6000.3.5f1`** 이상 버전으로 `Demon Blade Smithy Project` 폴더를 엽니다.
2. `Assets/Scenes/MainScene.unity` 씬을 열고 Game 뷰 비율을 **9:16 (Portrait)**로 설정한 뒤 Play 버튼을 누릅니다.

---

## 8. 크레딧 및 라이선스 (Credits & Licenses)

- **Director & Developer**: Naimoru
- **AI Assistance**: Gemini, ChatGPT
- **Music & BGM**: Composed by **Momiziba (Momizizm Music)** — Free BGM, Licensed under **CC BY 4.0**
- **Font**: Copyright (c) 2022, SUNN (http://sun.fo/suit), with Reserved Font Name SUIT.
