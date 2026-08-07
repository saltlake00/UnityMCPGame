# 떠도는 검 — 유니티 MCP 구현 기획안

> 상위 기획(세계관/성장/UI 전체 구성)은 [3D_뱀서라이크_검_기획안.md](./3D_뱀서라이크_검_기획안.md) 참조.
> 이 문서는 **Unity MCP 툴로 실제로 만들 때 기준이 되는 구현용 기획안**이며, 확정된 두 가지 핵심 메카닉을 기준으로 작성.

## 0. 확정 사항

- **기본 이동**: WASD (수평 평면 이동, 물리 기반 아님 — 직접 velocity 제어)
- **핵심 액션**: 좌클릭(또는 E) **홀드 = 차지**, **릴리즈 = 전방 관통 대시 공격**
- 그 외(자동사출 무기, 웨이브, 레벨업 등)는 프로토타입 이후 단계로, 이번 문서는 P0(움직이는 검 + 차지대시)에 집중

---

## 1. 씬/게임오브젝트 구조

```
Scene: PrototypeArena
├── Managers
│   ├── GameManager            (전역 상태, 없으면 싱글턴 최소화)
│   └── InputManager            (WASD, 마우스, 좌클릭 홀드/릴리즈 감지)
├── PlayerSword                 (플레이어 = 검 오브젝트, 루트)
│   ├── SwordMesh                (검 3D 모델 or 임시 Cube/Capsule)
│   ├── ChargeVFX                (홀드 중 재생되는 파티클/글로우)
│   ├── DashTrailVFX             (대시 중 재생되는 트레일)
│   └── HitDetector              (대시 판정용 콜라이더/트리거)
├── CameraRig
│   └── TPSCamera                (PlayerSword를 따라가는 3인칭 카메라, Cinemachine 권장)
├── Ground / Arena               (테스트용 바닥 + 벽)
└── Enemies (Pool)
    └── EnemyDummy (prefab)      (대시 판정 테스트용 더미 몹)
```

### PlayerSword 컴포넌트
| 컴포넌트 | 용도 |
|---|---|
| `Rigidbody` (Kinematic 또는 useGravity=false) | 이동/대시 물리 이동을 위한 최소 물리 존재 |
| `CapsuleCollider` (Trigger) | 적과의 접촉/피격 판정 |
| `SwordMovement.cs` | WASD 이동 처리 |
| `SwordChargeDash.cs` | 홀드-차지-릴리즈-대시 상태머신 |
| `Animator` (선택) | 부유/흔들림, 차지 진동, 대시 자세 |

---

## 2. 스크립트 설계

### 2.1 `SwordMovement.cs`
- Update에서 `Input.GetAxisRaw("Horizontal"/"Vertical")` 읽어 카메라 기준 평면 이동 벡터 계산.
- `moveSpeed` (기본값, 예: 6 m/s).
- **차지 중에는 이동속도 0 또는 대폭 감소** (`SwordChargeDash`의 상태를 참조해 이동 벡터에 배율 곱함).
- 대시 중에는 이 스크립트의 이동 입력을 무시(대시가 이동을 덮어씀).

### 2.2 `SwordChargeDash.cs` — 상태머신
상태: `Idle → Charging → Dashing → Recovery → Idle`

```
Idle:
  - 좌클릭(E) Down 감지 → Charging 진입, chargeTime = 0

Charging:
  - chargeTime += Time.deltaTime
  - chargeLevel = clamp(chargeTime / maxChargeTime, 0, 1)  // 0~1, 3단계로 스냅 가능
  - ChargeVFX 강도를 chargeLevel에 맞춰 갱신 (파티클 emission, 글로우 intensity)
  - 이동속도 배율 = 0 (또는 0.2)
  - 좌클릭(E) Up 감지 → Dashing 진입, dashDistance = lerp(minDash, maxDash, chargeLevel)

Dashing:
  - dashDuration(예: 0.15~0.25초) 동안 전방(카메라 forward, Y축 고정)으로 velocity 적용
  - 시작 시점에 HitDetector 콜라이더 크기/길이를 dashDistance에 맞춰 조정 (또는 CapsuleCast로 경로 판정)
  - 경로상 모든 Enemy 태그 오브젝트에 관통 피해 적용 (한 대상 중복 타격 방지용 HashSet)
  - dashDuration 종료 → Recovery 진입

Recovery:
  - 짧은 후딜(예: 0.1초, 슈퍼아머/무적 없음) → Idle 복귀
```

- 데미지 계산: `baseDamage * (1 + chargeLevel * critMultiplier)` — 풀차지일수록 강한 데미지.
- 관통 판정 구현 옵션(택1, MCP로 구현 난이도 낮은 순):
  1. `Physics.OverlapCapsule` 매 프레임 체크 (간단, 프로토타입 권장)
  2. `Physics.CapsuleCastAll` 한 번에 경로 판정 (정확하지만 세팅 필요)

### 2.3 `EnemyDummy.cs`
- 간단한 체력값 + `TakeDamage(float dmg)` + 피격 시 색 변경/파괴.
- 대시 테스트를 위해 정면으로 몰려오는 단순 이동 AI (NavMesh 없이 `transform.position`을 플레이어 쪽으로 Lerp) — P0에서는 이 정도로 충분.

### 2.4 `InputManager.cs` (선택적 분리)
- 신규 Input System 사용 시 `PlayerInputActions`(Move/Attack) 액션맵으로 대체 가능.
- 프로토타입 단계에서는 레거시 `Input` 클래스로 시작해도 무방 (MCP로 빠르게 세팅 가능).

---

## 3. 카메라

- Cinemachine `CinemachineVirtualCamera` (설치되어 있다면) 또는 단순 `LateUpdate`에서 `PlayerSword` 뒤/위 오프셋을 따라가는 커스텀 스크립트.
- 참조 이미지 구도: 검이 화면 하단 중앙에 위치 → 카메라 피벗을 검보다 약간 위/뒤에 두고 Look-at은 검보다 더 앞쪽(전방)을 보게 오프셋.

---

## 4. Unity MCP 빌드 순서 (실행 체크리스트)

1. **씬 준비**: `PrototypeArena` 씬 생성 또는 기존 씬에 바닥/벽 배치.
2. **PlayerSword 프리팹 생성**: 임시 메시(Cube/Capsule) + Rigidbody + CapsuleCollider(Trigger).
3. **스크립트 3종 생성**: `SwordMovement.cs`, `SwordChargeDash.cs`, `EnemyDummy.cs` (create_script).
4. **컴포넌트 부착 및 변수 연결**: PlayerSword에 이동/차지 스크립트 부착, 인스펙터 값(속도, 차지시간, 대시거리 등) 설정.
5. **카메라 리그 구성**: TPSCamera를 PlayerSword 추적하도록 설정.
6. **EnemyDummy 프리팹 생성 + 태그(`Enemy`) 지정**, 아레나에 몇 개 배치해 대시 관통 테스트.
7. **VFX 임시 처리**: 차지 중 파티클(색 강도 증가), 대시 중 트레일 렌더러 — 참조 이미지의 청록색 발광 유지.
8. **플레이 테스트**: WASD 이동 확인 → 좌클릭 홀드 시 정지+발광 확인 → 릴리즈 시 돌진+관통 피해 확인.
9. **수치 튜닝**: `maxChargeTime`, `minDash`/`maxDash`, `baseDamage`, `critMultiplier` 값 조정.

---

## 5. 확인이 필요한 세부 값 (기본값 제안)

| 파라미터 | 제안 기본값 | 비고 |
|---|---|---|
| 이동속도 | 6 m/s | WASD 평면 이동 |
| 최대 차지시간 | 1.0초 | 이 이상 홀드해도 차지량 고정 |
| 최소/최대 대시거리 | 3m / 10m | 차지량에 비례 |
| 대시 지속시간 | 0.2초 | 즉발감 있는 빠른 돌진 |
| 기본 피해량 | 20 | 풀차지 시 최대 2~3배 배율 |
| 차지 중 이동 배율 | 0 (완전 정지) | 리스크 강조, 필요시 0.2로 완화 가능 |

프로토타입 완성 후 위 수치는 실제 플레이 테스트로 조정 예정.
