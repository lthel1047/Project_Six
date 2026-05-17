# 3-SECOND SOUL — 프로토타입 진행현황 체크리스트
> 기준일: 2026-04-26  |  브랜치: master (fd319c8)

---

## 1. 핵심 게임루프 (Core Loop)

| 항목 | 상태 | 비고 |
|------|------|------|
| 3초 타이머 (PlayerCombo) | ✅ 완료 | GodMode 프로퍼티 포함 |
| 아이템 픽업 → 무기 장착 | ✅ 완료 | PlayerController → WeaponComboTable.Resolve() |
| 타이머 만료 → 무기 해제 | ✅ 완료 | PlayerCombo.HandleComboTimer() |
| 콤보 카운트 (SOUL CHAIN) | ✅ 완료 | ComboCount 증가, IsComboActive |
| 층 이동 중 타이머 유지 | ⚠️ 미검증 | 계단 오브젝트 미구현 |
| 플레이어 피격 → 콤보 감소 | ✅ 완료 | Boss.OnTriggerEnter → DecrementCombo() |

---

## 2. 무기 시스템 (Weapon System)

| 항목 | 상태 | 비고 |
|------|------|------|
| WeaponType enum (Dagger/Sword/Spear/Magic) | ✅ 완료 | |
| ElementType enum (None/Fire/Lightning/Ice) | ✅ 완료 | 향후 사용 예정 |
| WeaponComboTable (10종 기본 조합) | ✅ 완료 | Inspector 조정 가능 |
| PlayerAttack.EquipWeapon() 오버로드 | ✅ 완료 | dmgMult / radiusMult / rateMult |
| 속성 무기 실제 효과 (ElementType) | ❌ 미구현 | 기획 단계 |
| 무기 VFX / 이펙트 | ❌ 미구현 | |

---

## 3. 적 / 보스 시스템 (Enemy & Boss)

| 항목 | 상태 | 비고 |
|------|------|------|
| EnemyBase (HP/데미지/사망/드랍) | ✅ 완료 | hpMult / speedMult 파라미터 추가 |
| Monster (추적+분리 AI) | ✅ 완료 | |
| Boss abstract (패턴 사이클 + 주기적 드랍) | ✅ 완료 | |
| ChaseBoss (Chase → Charge 사이클) | ✅ 완료 | |
| EnemySpawner (킬 카운트 → 보스 페이즈) | ✅ 완료 | ForceBossPhase() 포함 |
| BossSpawner | ✅ 완료 | OnBossPhaseStart 구독 |
| 보스 Bullet-hell 아이템 드랍 | ⚠️ 부분 | 주기적 드랍은 됨, 탄막 패턴 없음 |
| 새 보스 패턴 추가 구조 (Strategy) | ✅ 완료 | BossPattern 상속으로 확장 가능 |

---

## 4. 층별 레벨 디자인 (Floor Manager)

| 항목 | 상태 | 비고 |
|------|------|------|
| FloorManager (싱글턴, 10 티어 config) | ✅ 완료 | |
| FloorConfig struct (HP/속도 배율 + 드랍 테이블) | ✅ 완료 | |
| WeaponDropEntry 가중치 랜덤 | ✅ 완료 | PickMonsterDrop() / PickBossDrop() |
| EnemySpawner 동적 스폰 간격 (층 연동) | ✅ 완료 | Update-based 타이머 |
| 계단 생성 오브젝트 | ❌ 미구현 | 킬 목표 달성 시 계단 스폰 |
| 층 이동 씬 전환 or 맵 리셋 | ❌ 미구현 | |
| 100층 클리어 조건 | ❌ 미구현 | |

---

## 5. UI (HUD)

| 항목 | 상태 | 비고 |
|------|------|------|
| 3초 타이머 바 (상단 중앙) | ✅ 완료 | 펄스 / GodMode 금색 |
| SOUL CHAIN 콤보 (하단 좌) | ✅ 완료 | |
| 현재 무기 표시 | ✅ 완료 | |
| 킬 진행도 / 보스 페이즈 (하단 우) | ✅ 완료 | |
| 보스 경고 (중앙 블링크) | ✅ 완료 | |
| 디버그 오버레이 (11시 방향) | ✅ 완료 | Floor/Chain/Weapon/Drop/FPS |
| 치트 힌트 패널 | ✅ 완료 | F1~F7 키 가이드 |
| 콤보 조합 연출 ("CONNECTED!") | ❌ 미구현 | GDD 핵심 주스 |
| 0.5초 경고 연출 (심장박동 / 글리치) | ❌ 미구현 | GDD 핵심 주스 |
| 층 이동 UI / 연출 | ❌ 미구현 | |
| Echo 고스트 UI | ❌ 미구현 | |

---

## 6. 씬 구성 (Scene Setup)

| 항목 | 상태 | 비고 |
|------|------|------|
| Title 씬 | ✅ 완료 | TitleScene.cs |
| Loading 씬 (PlayFab 로그인) | ✅ 완료 | 3초 bypass 가능 |
| MainMenu 씬 | ✅ 완료 | 1920×1080 좌우 분할 레이아웃 |
| Ingame 씬 기본 구성 | ✅ 완료 | IngameScene.cs |
| Build Settings 4개 씬 등록 | ⚠️ 확인 필요 | |

---

## 7. 에디터 / 개발 편의 도구

| 항목 | 상태 | 비고 |
|------|------|------|
| SceneShortcuts (Ctrl+Alt+F1~F4) | ✅ 완료 | 씬 즉시 전환 |
| DebugCheats F1~F7 (에디터 전용) | ✅ 완료 | 자동 빌드 제외 |
| GameManager AutoCreate (BeforeSceneLoad) | ✅ 완료 | 씬 Awake 전 생성 보장 |
| ProtoUI EventSystem 자동 생성 | ✅ 완료 | |

---

## 8. Inspector 연결 (Unity Editor 필수 작업)

> 코드는 완성됐으나 Unity Editor에서 직접 연결해야 하는 항목

| 작업 | 씬 / 오브젝트 | 연결할 필드 |
|------|--------------|-----------|
| ✅ EnemySpawner → MonsterPool 연결 | Ingame | m_MonsterPool |
| ✅ EnemySpawner → ItemPool 연결 | Ingame | m_ItemPool |
| EnemySpawner → PlayerTransform 연결 | Ingame | m_PlayerTransform |
| EnemySpawner → SpawnPoints[] 연결 | Ingame | m_SpawnPoints |
| BossSpawner → BossPool 연결 | Ingame | m_BossPool |
| FloorManager → Ingame 씬에 GameObject 추가 | Ingame | — |
| WeaponComboTable → Player에 컴포넌트 추가 | Ingame | — |
| PlayerController → WeaponComboTable 연결 | Ingame | m_ComboTable |
| ChaseBoss 프리팹 → Trigger Collider 확인 | Prefabs | — |
| Build Settings 4개 씬 등록 확인 | Editor | — |

---

## 9. 미구현 (다음 단계 우선순위)

```
P1 — 계단 생성 & 층 이동 (게임 진행의 핵심 루프)
P2 — 콤보 조합 연출 "CONNECTED!" + 화면 플래시
P3 — 0.5초 경고 연출 (화면 글리치 / 심장박동)
P4 — ElementType 속성 효과 실구현
P5 — Echo 시스템 (비동기 멀티플레이어 고스트)
P6 — 100층 클리어 조건 + 엔딩
```

---

## 10. 알려진 이슈

| 이슈 | 내용 | 해결방법 |
|------|------|---------|
| PlayFab 로그인 실패 | "Player creations have been disabled" | PlayFab 대시보드 → Settings → API Features → Allow client player creation 활성화 |
| New Input System EventSystem | StandaloneInputModule → InputSystemUIInputModule 교체 필요 | Package Manager → Input System 설치 후 자동 프롬프트 수락 |
| ObjectPool prefab null | Inspector에 프리팹 미연결 시 ArgumentException | MonsterPool / BossPool / ItemPool Inspector 연결 |
