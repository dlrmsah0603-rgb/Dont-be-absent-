# Don't be absent! 복구 및 개선 로드맵

## 기준 메타데이터

- **대상 저장소:** `dlrmsah0603-rgb/Dont-be-absent-` (원본 미러: `dlrmsah0603-rgb/sw_team3`)
- **기준 브랜치 / 커밋:** `develop` @ `95183af` (최종 발표 머지 `4645a8a` / 태그 `v1.0` 기반)
- **작성일:** 2026-12-22
- **분석 범위:** 게임 C# 스크립트 75개, Unity 씬·프리팹·애니메이터·ScriptableObject, Git 병합 이력
- **검증 상태:** 정적 분석 완료 (Unity 에디터 실행 및 Standalone 플레이어 빌드 검증은 각 Phase 게이트에서 수행)

---

## 우선순위 및 심각도 기준

- **P0 (Critical):** Standalone 빌드 실패, 런타임 크래시(NRE), 핵심 승패 조건 붕괴
- **P1 (High):** 보스전/전투 핵심 결함, 진행 데이터(젬·스테이지) 손실/오작동, 심각한 메모리 누수
- **P2 (Medium):** 조작감, 스킬트리/튜토리얼 엣지 케이스, DNA Lab 반영 누락, 엔딩/연출 결함
- **P3 (Low):** 머지 과정에서 유실되거나 비활성화된 기능의 복원 여부 결정, 미사용 코드/에셋 정리

> **작업 원칙:** 한 번에 전체 항목을 수정하지 않고, **Phase 단위 수정 → Unity 빌드/플레이 회귀 검증 → 커밋** 순으로 진행합니다.

---

## Phase 0 (P0): 빌드 가능 상태 확보 & 크래시/승패 조건 복구

**목표:** Standalone 빌드가 성공하고, 기본 전투·승패 루프에서 크래시가 발생하지 않는 상태 확보

- [x] **0-1. 빌드 실패 컴파일 에러 제거**
  - 대상: `Assets/UI/Scripts/PauseManager.cs`, `Assets/UI/Scripts/QuitGame.cs`
  - 내용: 런타임 스크립트 상단의 `using UnityEditor;` 제거 (필요 시 `#if UNITY_EDITOR` 가드)
- [x] **0-2. 아군 타워 패배 조건 복구**
  - 대상: `Assets/Scenes/GameStageScene.unity`
  - 내용: `tower_ally` 오브젝트의 `UnitStats.IsTower`를 `0` → `1`로 복구하여 타워 파괴 시 `PlayerStats.Instance.Die()`가 정상 호출되도록 수정
- [x] **0-3. 스킬 슬롯 참조 복사 버그 수정**
  - 대상: `Assets/Scripts/GameManager.cs` (`Enqueue`)
  - 내용: 4번째 스킬 획득 시 정방향 참조 대입으로 3슬롯이 동일 `SkillData` 인스턴스를 공유하는 문제 수정 (역방향 시프트 + 독립 인스턴스 할당)
- [x] **0-4. 액티브 스킬의 일반 적 NRE 및 중첩 데미지 수정**
  - 대상: `Assets/Scripts/GameManager.cs` (`ExecuteSkill`), `Assets/Scripts/AmmoCycle.cs`
  - 내용:
    - `Shockwave_Slash`, `Parry_Chain_Breaker`에서 `StrongEnemyAI` null 체크 추가 및 일반 적(`UnitStats`) 피격 처리
    - `AmmoCycle`에서도 일반 적(`UnitStats`) 데미지 처리
    - `Crimson_Cataclysm`의 이중 `foreach` 제거 (범위 내 적 수만큼 중첩 피격되는 버그 수정)

### Phase 0 검증 게이트
- [ ] Windows Standalone 빌드 성공 (컴파일 에러 0건)
- [ ] Stage 1 진입 후 일반 적에게 스킬 4종 사용 시 Console 예외 0건
- [ ] 4번째 스킬 획득 시 Q/W/E 슬롯 3개가 서로 다른 스킬로 유지됨
- [ ] 아군 타워 HP 0 도달 시 Game Over 패널 정상 출력

---

## Phase 1 (P1): 보스전 · 진행/저장 시스템 · 메모리 누수 수정

**목표:** 스테이지 1~5 전체를 정상적으로 클리어·저장할 수 있고, 성능 저하가 없는 상태 확보

- [x] **1-1. 보스 프리팹 태그 누락 수정**
  - 대상: `Assets/Sprites/BOSS/KingSkeleton/KingSkeleton.prefab`, `Assets/Sprites/BOSS/NIghtBorne/NightBornePrefab.prefab`
  - 내용: Collider2D가 부착된 보스 오브젝트 태그를 `Untagged` → `Enemy`로 지정하여 액티브 스킬 4종 판정 정상화
- [x] **1-2. 젬(Gem) 저장 누락 방지**
  - 대상: `Assets/Scripts/GameManager.cs` (`AddGem`), `Assets/Scripts/Enemy/enemy_strong/StrongEnemyAI.cs` (`Die`), `Assets/UI/Scripts/MoveScene.cs`
  - 내용: 보스 처치(`IsGameCleared = true`) 시점 및 클리어 후 씬 이동 시점에 누적 `gem`이 반드시 `ProgramStarter.Instance.SaveGemData(gem)`로 저장되도록 보강 (보스 드랍 젬을 추가로 줍지 않아도 기존 획득 젬 유지)
- [x] **1-3. 스테이지 중복 해금 버그 수정**
  - 대상: `Assets/Scripts/StoryManager.cs`, `Assets/UI/Scripts/MoveScene.cs`
  - 내용: 이미 클리어한 스테이지를 재도전해도 `UnlockedStage`가 증가하지 않도록 `MoveScene.currentStage == UnlockedStage` 조건 검증 및 현재 클리어 스테이지 기준 스토리 재생
- [x] **1-4. 보스 패턴 핵심 결함 수정**
  - **Betrayer (Stage 3):** `Assets/Sprites/BOSS/Betrayer/ChargeProjectile.cs`, `Assets/Sprites/BOSS/Betrayer/BetrayerPatterns.cs`, `Assets/Scenes/GameStageScene.unity`
    - `ChargeProjectile.Initialize`의 `-1.0f` 방향 반전 정리 (유성우가 위로 날아가는 버그 수정)
    - `forwardFirePoint`가 프리팹 에셋 Transform이 아닌 런타임 `bossTR` 좌표를 사용하도록 수정
    - `Pattern_MeteorShower`의 `animMagicSphere` → `animAttack2` 사이 대기 시간 확보
  - **Bringer of Death (Stage 2):** `Assets/Sprites/BOSS/Bringer/BringerPatterns.cs`
    - `Patterns()`의 무한 `while (true)` 제거하여 패턴 1회 실행 후 `StrongEnemyAI`의 거리/상태 판단으로 복귀
    - `ChoosePattern`의 `Random.Range(1, 4)` → `Random.Range(1, 5)`로 수정하여 `case 4` (`Pattern_Summon`) 도달 가능화
  - **King Skeleton (Stage 1):** `Assets/Sprites/BOSS/KingSkeleton/KingSkeletonPatterns.cs`
    - `Random.Range(1, 3)` → `Random.Range(0, 3)`(근접 사거리 조건 포함)로 수정하여 `case 0` (`Pattern_RoyalBladework`) 도달 가능화
  - **NightBorne (Stage 4):** `Assets/Sprites/BOSS/NIghtBorne/NightBornePatterns.cs`, `Assets/Sprites/BOSS/NIghtBorne/LightningProjectile.cs`
    - `Random.Range(0, 2)` → `Random.Range(0, 3)`로 수정하여 `case 2` (`Pattern_ThunderBolt`) 도달 가능화
    - `ToggleBossVisibility`가 매니저가 아닌 런타임 `bossTR`의 `SpriteRenderer`/`Collider2D`를 제어하고, 낙하 등장 시 반드시 `true`로 복구하도록 수정
    - `LightningProjectile`의 충돌 판정을 레이어/진영 기준으로 정리 (적 유닛·적 타워 오폭 방지)
  - **Evil Wizard (Stage 5):** `Assets/Sprites/BOSS/EvilWizard/EvilWizardAnimator.controller`, `Assets/Sprites/BOSS/EvilWizard/EvilWizardBoss.cs`, `Assets/Sprites/BOSS/EvilWizard/Shockwave.cs`, `Assets/Sprites/BOSS/EvilWizard/ShockWavePrefab.prefab`
    - Animator 파라미터 `Die` ↔ 코드 `"die"` 대소문자 일치
    - `Shockwave.Update()`를 `Space.World` 이동 + 양수 `speed`로 통일 (좌우 어느 방향이든 플레이어 방향으로 발사)
    - `JumpSmashPattern`의 `playerTR` null 체크 추가 및 파일명/클래스명 불일치(`EvilWizardBoss.cs` ↔ `EvilWizardPatterns`) 정리
- [x] **1-5. 강화 적 패턴 복구**
  - 대상: `Assets/Sprites/StrongEnemy/Werewolf/WerewolfPatterns.cs`, `Assets/Sprites/StrongEnemy/Gorgon/PoisonProjectile.cs`
  - 내용: Werewolf `JumpAssault` 도약 구간 동안 `Kinematic` 고정 해제, `PoisonProjectile`에 실제 투사체 이동 로직 추가
- [x] **1-6. 스킬트리 Material 메모리 누수 제거**
  - 대상: `Assets/Scripts/GradientAnimator.cs`, `Assets/Scripts/MaterialInstanceUtility.cs`
  - 내용: `Update()`에서 매 프레임 `new Material(...)`을 호출하는 구조 제거 — `Start()`에서 1회 생성한 Material 인스턴스를 재사용하고, 상태(`visit`)가 바뀔 때만 셰이더 프로퍼티 갱신
- [x] **1-7. 스킬 데미지·방어력 공식 정상화**
  - 대상: `Assets/Scripts/GameManager.cs` (`CalcDamage`, `IRPhase`), `Assets/Scripts/Player/PlayerStats.cs` (`TakeDamage`)
  - 내용:
    - `CalcDamage`에서 `atk`와 `parryComboCount`가 곱해져 한쪽이 0이면 보너스가 0이 되는 문제 분리
    - `IRPhase`의 `def == 0` 무효화 및 중복 발동 시 영구 증가 버그 수정
    - `PlayerStats.TakeDamage()`에 `playerSkillStat.def` 방어력 감소를 통합 적용 (일반 적 공격에도 반영)

### Phase 1 검증 게이트
- [ ] Stage 1~5 보스 전부 조우·전 패턴 발동·처치·사망 연출 확인
- [ ] Stage 1 재클리어 시 Stage 2 이상 추가 해금이 발생하지 않음
- [ ] 보스 드랍 젬을 줍지 않고 클리어해도 스테이지 도중 모은 젬이 DNA Lab에 유지됨
- [ ] 스킬트리(Tab) 30초 이상 개방 상태에서 Unity Profiler 기준 Material 인스턴스 수 증가 0 확인

---

## Phase 2 (P2): 전투 완성도 · UI/연출 · 튜토리얼 · DNA Lab 안정화

**목표:** 플레이 중 체감되는 잔버그, 엣지 케이스 예외, 미연결 연출을 모두 정리

- [ ] **2-1. 스킬트리 리프 노드·툴팁·토글 안정화**
  - 대상: `Assets/Scripts/BSP.cs`, `Assets/Scripts/UIHoverSpawner.cs`, `Assets/Scripts/SkillTreeButtonEvent.cs`, `Assets/Scenes/GameStageScene.unity`
  - 내용:
    - `BSP.SearchAndCheckVisit`에서 `node.one == null` / `node.two == null` 가드 추가
    - `UIHoverSpawner`에서 노드 A → 노드 B 직접 이동 시 툴팁 텍스트 갱신
    - `GameStageScene`에 중복 부착된 `SkillTreeButtonEvent`를 1개로 통합하고, 버튼 클릭(`ClickEvent`)·`PauseManager`·히트스톱 간 `Time.timeScale` 관리 일원화
- [ ] **2-2. 패링·히트스톱·스턴·카메라 안정화**
  - 대상: `Assets/Scripts/Player/PlayerParry.cs`, `Assets/Scripts/Player/PlayerAttack.cs`, `Assets/Scripts/Enemy/enemy_strong/StrongEnemyAI.cs`, `Assets/Scripts/Camera/CameraShake.cs`
  - 내용:
    - 패링 시 `rb.linearVelocity = Vector2.zero` 처리로 미끄러짐 방지
    - `PerformAttack()` 호출 전 `SetAttackDirection()` 반영 및 패링 시 이중 피격(`TakeDamage(100)` + `PerformAttack(100)`) 의도 정리
    - `StrongEnemyAI.TakeDamage()`에서 `StopAllCoroutines()` 호출 시 `Time.timeScale = 1f` 안전 복구 + `Mathf.Max(0, damage - defence)` 클램프
    - `StrongAttackPattern_Player()`의 `targetTR` null 체크 보강
    - `isStunned`가 실제 이동/공격 패턴을 일시 정지하도록 수정
    - `CameraShake`에 `Time.unscaledDeltaTime` 적용 및 `CameraFollow`와의 위치 충돌 해소
- [ ] **2-3. 적 스폰 가속 시스템 실제 반영**
  - 대상: `Assets/Scripts/Enemy/EnemySpawner.cs`, `Assets/Scripts/UnitStats.cs`, `Assets/Scripts/GameTimerManager.cs`
  - 내용: `InvokeRepeating` 고정 주기 대신 코루틴 또는 간격 변경 시 `CancelInvoke` 후 재등록(최소 간격 하한선 포함)으로 전환하여 타워 HP 2/3 이하·90초 경과 가속이 실제로 동작하게 수정
- [ ] **2-4. DNA Lab & 아군/적 유닛 보정**
  - 대상: `Assets/Scripts/Ally/PhysicsUnit/PhysicsUnitAttack.cs`, `Assets/Scripts/Ally/MusicUnit/MusicUnitAttack.cs`, `Assets/Scripts/DNALab/CharacterSelectionUI.cs`, `Assets/Sprites/Enemy_unit/Enemy_prefab/FlyingEye.prefab`, `Assets/Scripts/AmmoCycle.cs`
  - 내용:
    - `PhysicsUnitAttack`에서 생성한 `Apple`에 `this.attackDamage` 전달 (Mage 업그레이드 반영)
    - `PhysicsUnitAttack`·`MusicUnitAttack`의 `AttackRoutine()`에 공격/걷기 애니메이션 트리거 복원
    - `CharacterSelectionUI`에서 최대 레벨(`level >= 5`) 시 `"최대 레벨입니다."` 경고 분기 추가
    - `FlyingEye.prefab` 사망 시 빈 부모 오브젝트 누수 제거 및 `gemPrefab` 연결
    - `AmmoCycle`에 자동 소멸 수명(`Destroy(gameObject, 5f)`) 및 플레이어 바라보는 방향 반영
- [ ] **2-5. 엔딩 크레딧 · 튜토리얼 · 싱글톤 정리**
  - 대상: `Assets/Scenes/CreditScene.unity`, `Assets/Tutorial/TutorialManager.cs`, `Assets/Tutorial/Enemy Prefab.prefab`, `Assets/Scripts/ProgramStarter.cs`
  - 내용:
    - `CreditScene.unity`의 `CreditScroller.creditText` 연결 (`{0}`, `{1}`, `{2}` 통계 정상 치환)
    - `TutorialManager`의 `TabOpen` 구간 Tab 중복 입력 소프트락 방지 및 `tutorialPanel` 제어 정리
    - `Tutorial/Enemy Prefab.prefab`의 `myData`(`soldier.asset`) 연결 해제
    - `ProgramStarter.Awake()`에 `else { Destroy(gameObject); }` 추가

### Phase 2 검증 게이트
- [ ] 튜토리얼 처음부터 끝까지 소프트락 없이 완주
- [ ] DNA Lab에서 Mage 강화 후 사과 데미지 증가 확인 및 5레벨 경고 문구 확인
- [ ] 스테이지 90초 경과 / 타워 HP 2/3 이하 시 적 스폰 속도 실제 증가 확인
- [ ] 엔딩 크레딧에서 Total Deaths / Successful Parries / Failed Parries 숫자가 정상 표시됨

---

## Phase 3 (P3): 유실·미구현 기능 복원 여부 결정 & 프로젝트 정리

**목표:** 기획 의도에 따라 살릴 기능은 복원하고, 사용하지 않을 코드·씬·에셋을 정리해 유지보수성 확보

### 3-1. 복원 여부 결정이 필요한 기능 (기획 선택)
- [ ] **패링 콤보 숫자 팝업 (`ComboDigits` + `EmptyCanvas`):**
  - `StrongEnemyAI.cs:273` 조건 오류(`gameObject.GetComponent<ComboObject>()`) 수정 + `4645a8a` 머지에서 유실된 `EmptyCanvas` 복원 여부 결정
- [ ] **플레이어 패링 애니메이션 (`PlayerParryAniamaion`):**
  - `4645a8a` 머지에서 `walking_red_left.controller`로부터 삭제된 `doParry` 상태 복구 + `PlayerParry.cs` 트리거 호출 추가 여부 결정
- [ ] **버섯 광역 포자 공격 (`MushroomUnitAttack.cs`):**
  - `AttackRoutine()` 종료 복구 코드(`isEngaged = false` 등) 및 `sporeEffectPrefab` 보완 후 `Mushroom_mob.prefab`에 재부착할지, 스크립트를 삭제할지 결정
- [ ] **플레이어 스탯 영구 저장 (`ProgramStarter.SavePlayerData`):**
  - 스테이지 간 유지할지, 스테이지별 로그라이트 초기화로 유지하고 미사용 저장 코드를 정리할지 결정
- [ ] **플레이어 일반/점프 공격 (`PlayerAttack.cs` `if (false)`):**
  - 패링 전용 전투 콘셉트를 유지한다면 비활성화 코드·에셋 정리, 복원한다면 데미지/밸런스 재설계
- [ ] **BSP 스킬트리 가로 분할 (`BSP.cs` `node.type`):**
  - 의도된 수직 분할만 쓸지, `!node.type` 교차 분할로 변경할지 결정

### 3-2. 데드코드 · 구버전 에셋 · 문서 정리
- [ ] 미사용 스크립트/스텁 정리: `Assets/Scripts/TowerStats.cs`, `Assets/UI/Scripts/UIManager.cs`, `BSP.cs`의 `ESRepeat`, `PauseManager.GoToOptions()` 스텁, `SceneNameDisplay` 디버그 오브젝트
- [ ] 미사용/백업 씬 정리: `GameStageSceneOLD.unity`, `OldCreditsScene.unity`, `LoadingScene.unity`, `SampleScene.unity`, `TestScene.unity`, `Skill_Tree.unity`(미사용 시 `EditorBuildSettings`에서도 제외), `Assets/_Recovery/*.unity`
- [ ] `README.md`의 반영 브랜치 설명 현행화 및 빌드/실행 가이드 추가
