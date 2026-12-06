## 백업 정보

- **한 줄 설명**: PC 전광판(LED 화면) 표출·제어 통합 시스템이에요. 전광판 화면 프로그램(Display), 여러 전광판을 원격으로 제어·감시하는 컨트롤러(Controller), DB 연동과 스케줄을 맡는 서버(Server)로 나뉘어요.
- **소속과 시기**: ㈜서경산업 R&D 부서 재직 중(2020–2024) 개발. 커밋 기간 2021-12-24 ~ 2024-07-08.
- **내 기여**: 전체 커밋 33개 중 33개(작성자 이름 `최성훈`, `shark667`, `shark667@ictsk.com`).
- **브랜치**: `main`(기본), `GS_MotorBike`(2023-05 로그인 암호화·비밀번호 변경·DB 연동 작업).
- 공개 전환(2026-12-06): 비밀번호·토큰 값은 ********로 가렸어요. 상위 1~5 폴더(문서·DB·이벤트·사진·프로토콜)는 이력 전체에서 뺐어요.

### 주요 구성

| 위치 | 하는 일 |
|---|---|
| `IctSKLEDDisplay/` | PC 전광판 화면 표출 프로그램 — 화면·이벤트 문구 편집과 표출 |
| `IctSKLEDController/` | PC 전광판과 문자열 전광판(애드트로닉·다빛·씨에프시스템) 제어, IP·포트 핑으로 상태 감시 |
| `IctSKLEDServer/` | 백그라운드 서버 — DB 연동, 사용자·전광판 목록 제공, 스케줄, 다른 프로그램과의 연계 |
| `IctSKLEDCommon/` | 세 프로그램이 같이 쓰는 공용 라이브러리(모델·뷰모델·리소스) |
| `SetupIctSKLED*/` | 프로그램별 설치 프로젝트(Visual Studio Installer, `.vdproj`) |
| `LEDTEST/` | Telerik Diagram 시험 프로젝트 |
| `1. Doc/` | 개발 계획(2022-02-24), 컨트롤러 매뉴얼, 전광판 DB 테이블 정의서, 통합 시스템 매뉴얼 |
| `2. DB/` | 기본 스키마, 현장 DB 백업 SQL(성동·송파), 송파 조회 도구(`GetQuery`) |
| `3. Event/` | 이벤트 화면 예시(DFS, 불법 주정차, 정지선, 양천구청) |
| `4. Picture/`, `Icon/` | 표출용 그림(날씨·미세먼지·얼굴 표정 등), 프로그램 아이콘 |
| `5. Protocol/` | PC 전광판 연동 프로토콜 문서 |

프로그램별 역할은 `1. Doc/개발 계획 정리.txt`(2022-02 개발 계획) 기준이에요.

### 기술

- C# / WPF, .NET Framework 4.7.1, Visual Studio 2017 솔루션
- Telerik UI for WPF(R2 2019), MahApps.Metro.IconPacks, OpenCvSharp, WatsonWebserver(내장 웹 서버), MySqlConnector(MySQL), Newtonsoft.Json, TaskScheduler

### 빌드 메모

- 프로그램마다 솔루션이 따로 있어요: `IctSKLEDDisplay/IctSKLEDDisplay.sln`, `IctSKLEDController/IctSKLEDController.sln`, `IctSKLEDServer/IctSKLEDServer.sln`
- 솔루션이 옆 저장소 `..\..\ictskcommon\IctSkCommon\IctSkCommon.csproj`를 참조해요. `ictskcommon` 저장소를 같은 상위 폴더에 받아 두면 돼요.
- Telerik UI for WPF R2 2019(상용)가 `C:\Program Files (x86)\Progress\` 아래에 설치돼 있어야 해요(csproj의 HintPath 기준).

### 백업 메모

- 원본 위치: Google Drive `내 드라이브/main_archive/2026-11-05/원본파일/ictsk/Main/Git/ictskled` (회사 Git 서버에서 받아 둔 작업 사본)
- 백업일: 2026-12-06 — 전체 커밋 이력을 그대로 옮겼어요. 원본 사본의 로컬 브랜치와 서버 추적 브랜치(`origin/*`)를 합쳐, 이름마다 더 앞선 쪽 커밋을 브랜치로 올렸어요(`main`은 서버 쪽이 4커밋 앞서 있어 서버 쪽 기준).
- 이력에서 뺀 파일: 없음. 50MB가 조금 넘는 `OpenCvSharp3-AnyCPU` NuGet 패키지 파일(50.6MB)은 이력에 그대로 있어요.
- 개인 보관용 비공개 저장소예요.

---

# IctSKLED

전광판 관련 프로젝트