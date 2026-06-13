# 스마트 주문 체결 시스템 (Smart Trading System)

群益證券(Capital Securities) API 기반의 증권 자동매매 시스템입니다.
실시간 시세에 반응하여 **조건이 충족되면 자동으로 주문을 생성하는 조건부 스마트 주문 엔진**을 중심으로 구성되어 있습니다.

> 🏆 담강대학교(淡江大學) 정보공학과 「群益證券 금융시스템 개발실무」 소조전제경진 **第一名(1위)** 수상작
> (2026.05, 群益金鼎證券 주최 · 7인 팀 프로젝트)

---

## 👤 담당 영역

본 저장소는 7인 팀 공동 프로젝트입니다. 모듈은 시세 수신 · 차트/기술지표 · 주문 전송 · UI · 스마트 주문 엔진으로 분담했으며,
제가 담당한 부분은 **`SampleCodeTKU/SmartOrder/` — 실시간 시세에 반응하는 조건부 주문(스마트 주문) 엔진**입니다.

핵심 기여:
- 생산자–소비자 패턴 기반 이벤트 주문 엔진 설계 (`SmartOrderEngine`)
- 추상 클래스 기반 주문 유형 확장 구조 (`ConditionalOrderBase`)
- 촉가단(MIT) · 이동손절(Trailing Stop) · 당일매매(Day Trade) 세 가지 주문 유형 구현
- **ATR 변동성 기반 동적 이동손절** — 시장 변동성에 따라 추적 거리를 자동 조정

---

## 🏗️ 스마트 주문 엔진 아키텍처

### 이벤트 기반 엔진 (생산자–소비자 패턴)

실시간 시세(MarketTick)는 수시로 들어오며, 매 시세마다 등록된 모든 조건부 주문의 트리거 조건을 검사합니다.

| 구성 요소 | 역할 | 사용 기술 |
|-----------|------|-----------|
| 시세 큐 | 시세 모듈(생산자)이 틱을 넣고 엔진(소비자)이 소비. 큐가 비면 자동 대기 | `BlockingCollection<MarketTick>` |
| 활성 주문 저장소 | 다른 스레드의 주문 등록/해제에도 안전 | `ConcurrentDictionary` |
| 백그라운드 워커 | 시세 워커 / 회보 워커 분리 운영, 안전한 정지 제어 | `Task.Run` + `CancellationToken` |
| 느슨한 결합 | 조건 충족 시 `OnOrderRequest` 이벤트 발행 → 주문 전송 모듈이 구독 | C# `event` |

테스트 단계에서는 `MockBroker`로 주문 전송 모듈을 대체하여 의존성을 격리했습니다.

### 추상 클래스 기반 확장 설계

`ConditionalOrderBase` 추상 클래스로 서로 다른 주문 유형을 통일했습니다.
엔진은 구체 타입을 몰라도 `OnTick(tick)` 인터페이스만 호출하면 되므로, 새 주문 유형 추가 시 엔진 코드는 수정되지 않습니다.

```
ConditionalOrderBase (abstract)
├── TouchPriceOrder    촉가단 (MIT) — 트리거 가격 도달 시 주문
├── TrailingStopOrder  이동손절 — 시세 추적, ATR 동적 거리 지원
└── DayTradeOrder      당일매매 — 진입→체결확인→출구감시→청산 상태머신
```

### ATR 동적 이동손절

이동손절의 추적 거리를 고정값이 아니라 **시장 변동성(ATR, Average True Range)에 따라 자동 조정**합니다.

- 변동성이 클 때 → 추적 거리 확대 → 조기 청산(whipsaw) 방지
- 변동성이 안정될 때 → 추적 거리 축소 → 이익 확정 강화
- 동적 거리 = `ATR(period) × multiplier`, 시세가 충분히 쌓이기 전에는 고정 틱으로 fallback

---

## 🛠️ 기술 스택

- **언어/런타임:** C# / .NET Framework 4.7.2 (WinForms)
- **외부 API:** 群益 Capital API (`SKCOMLib` COM 참조)
- **동시성:** TPL(Task), `BlockingCollection`, `ConcurrentDictionary`, `CancellationToken`

---

## ⚙️ 빌드 / 실행

> ⚠️ 본 프로젝트는 **群益證券 Capital API SDK**가 설치된 환경에서만 빌드됩니다.
> SDK 바이너리(`Interop.SKCOMLib.dll` 등)와 실거래 통신 로그(`CapitalLog/`)는
> 라이선스 및 보안상 저장소에 포함하지 않았습니다.

1. 群益 Capital API SDK 설치 (COM 등록)
2. Visual Studio에서 `SampleCodeTKU.sln` 열기
3. `SKCOMLib` COM 참조가 정상 연결되는지 확인
4. 빌드 후 실행, 로그인 화면에서 群益 계정으로 로그인

---

## 📁 디렉터리 구조

```
SampleCodeTKU/
├── SmartOrder/          ← 스마트 주문 엔진 (담당 영역)
│   ├── SmartOrderEngine.cs      엔진 본체 (생산자-소비자, 동시성)
│   ├── ConditionalOrderBase.cs  주문 추상 베이스
│   ├── TouchPriceOrder.cs       촉가단
│   ├── TrailingStopOrder.cs     이동손절 (ATR 동적)
│   ├── DayTradeOrder.cs         당일매매 (상태머신)
│   ├── MockBroker.cs            테스트용 모의 브로커
│   ├── Models.cs                주문/시세/회보 모델
│   ├── indicators.cs            기술지표 (ATR 등)
│   └── SmartOrderDemo.cs        데모 시나리오
├── Backtest/            백테스트
├── Form1.cs             메인 UI / API 연동
└── MovingAverage.cs     이동평균 지표
```

---

## ⚠️ 보안 안내

- 群益 API **로그인 ID/비밀번호는 코드에 하드코딩되어 있지 않으며**, 실행 시 UI에서 입력받습니다.
- 실거래 통신 로그(`CapitalLog/`)는 세션 정보를 포함할 수 있어 `.gitignore`로 제외했습니다.
