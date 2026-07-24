# WeeklyWorkReminder 작업 노트

## 앱 개요
요일을 지정해두면, PC(앱)가 시작될 때 오늘이 그 요일인지 확인해서 업무 알림 팝업을 띄워주는 Windows 트레이 상주 앱.

## 요구사항 요약
1. 요일 + 시간 + 메시지로 업무를 등록
2. PC가 켜지면 자동 실행되어 트레이 아이콘으로 상주
3. 트레이 아이콘 더블클릭 → 업무 목록/설정 UI
4. 첫 화면: 등록된 업무 리스트
5. 업무 추가 버튼 / 리스트에서 항목 선택 시 편집·삭제 버튼
6. 업무가 없으면 업무 추가 버튼으로 입력 페이지 진입
7. 입력 페이지: 요일(복수 선택), 시간, 메시지 입력
8. 팝업 메시지에 설정한 시간 표시 (예: "15시에 회의 예정입니다.")
9. (중간 변경) 알림 판단은 하루 종일 폴링하지 않고, **앱 시작 시 1회**만 오늘 요일을 체크해서 팝업 여부 결정
10. **반복 여부 체크박스**: 업무 입력 화면에서 "매주 반복" 체크 시 선택한 요일마다 PC를 켤 때(=앱 시작 시)마다 알림 반복. 체크 해제 시 최초 1회만 알림 후 다시 뜨지 않음
11. UI를 모던 오피스 스타일로 개편 (버튼/칩/카드 등 내부 요소는 둥글게, 창 외곽 테두리는 각지게, 알림 팝업은 화면 우측/아래 여백 없이 각지게 표시)

## 기술 스택
- .NET 9 / WPF (`net9.0-windows`)
- MVVM: `CommunityToolkit.Mvvm`
- 트레이 아이콘: `Hardcodet.NotifyIcon.Wpf`
- 데이터 저장: JSON (`%AppData%\WeeklyWorkReminder\tasks.json`)

## 프로젝트 구조
```
Models/
  ReminderTask.cs         업무 데이터 (요일 목록, 시간, 메시지, IsRecurring, LastFiredDate), 팝업 문구 생성
  DayOption.cs             요일 체크박스 바인딩용 보조 모델
Services/
  ReminderStorageService.cs   JSON 로드/저장
  StartupReminderChecker.cs   오늘 요일에 해당하는 업무 목록 계산 (앱 시작 시 1회 호출)
  StartupRegistrationService.cs  Windows 시작프로그램(레지스트리 Run 키) 자동 등록
  WindowChromeHelper.cs   DWM API로 창 외곽 모서리 각짐 처리 (MainWindow, TaskEditWindow에 적용)
ViewModels/
  MainViewModel.cs         업무 리스트, 추가/편집/삭제 커맨드, MarkFired(1회성 알림 발사 기록)
  TaskEditViewModel.cs      업무 입력 폼 (요일/시간/메시지/반복 여부), 유효성 검사
Views/
  TaskEditWindow.xaml(.cs)     업무 추가/편집 창 (반복 체크박스 포함)
  ReminderPopupWindow.xaml(.cs) 알림 팝업 (화면 우하단, 여백 없이 붙어서 표시, 여러 개면 틈 없이 쌓임)
App.xaml                   전역 스타일(모던 오피스 톤 — 버튼/칩/카드/텍스트박스/콤보박스 커스텀 템플릿)
App.xaml.cs                트레이 아이콘 설정, 시작 시 오늘의 알림 체크, 창 숨김/종료 처리
MainWindow.xaml(.cs)       메인 창 (업무 리스트, X 누르면 숨김만 됨)
Assets/tray.ico            트레이 아이콘 (Windows 기본 애플리케이션 아이콘을 임시로 사용 중 — 추후 교체 가능)
```

## 동작 방식 메모
- **알림 판단 시점**: **앱 시작 시 1회만** 오늘 요일에 해당하는 업무를 확인해서 팝업을 띄움 (하루 종일 폴링하지 않음). 팝업 문구에는 등록된 시간이 텍스트로만 표시되고, 그 시각까지 기다렸다가 뜨는 것은 아님.
  - 한때 20초 주기 `DispatcherTimer`로 계속 시각을 감시해 정확한 시간에 반복 알림을 띄우는 방식(`ReminderSchedulerService`)을 만들었었는데, 실제 요구사항은 "PC를 켤 때마다(=앱 시작 시) 알림"이었음이 확인되어 되돌리고 삭제함. 비슷한 요청이 다시 나오면 타이머 방식부터 시도하지 말 것 — 먼저 "정확한 시각에" 인지 "PC 켤 때마다" 인지 확인.
- **반복(`IsRecurring`) / 1회성 알림**: `ReminderTask.IsRecurring`(기본 true)과 `LastFiredDate`(nullable)로 구분.
  - 반복 체크: 오늘 요일이 맞으면 앱을 시작할 때마다 매번 팝업.
  - 반복 해제: 오늘 요일이 맞아도 `LastFiredDate`가 이미 있으면(=한 번이라도 뜬 적 있으면) 다시 안 띄움. 처음 뜬 시점에 `MainViewModel.MarkFired()`가 `LastFiredDate`를 오늘 날짜로 저장(`tasks.json`에 영속화).
  - 기존(필드 추가 전) `tasks.json`을 로드해도 `IsRecurring`은 기본값 `true`, `LastFiredDate`는 `null`로 채워져서 예전처럼 매번 반복 알림이 뜨는 쪽으로 하위 호환됨.
- **자동 시작**: 앱이 실행될 때마다 `Environment.ProcessPath`를 읽어 `HKCU\Software\Microsoft\Windows\CurrentVersion\Run`에 자기 자신을 등록/갱신함. `dotnet run`으로 개발 중 실행하면 dotnet.exe가 아닌 apphost(WeeklyWorkReminder.exe) 경로가 잡히므로, 개발 중에도 레지스트리에 등록될 수 있음 — 실제 배포 전까지는 개발자가 직접 정리 필요.
- **창 닫기 동작**: 메인 창은 X 버튼을 눌러도 종료되지 않고 `Hide()`만 됨. 완전 종료는 트레이 아이콘 우클릭 → "종료" 메뉴로만 가능 (`App.IsExiting` 플래그로 구분).
- **App.xaml 관련 버그 회피**: `<Application.Resources>`에 `BooleanToVisibilityConverter`를 직접 넣으면 WPF 마크업 컴파일러가 빌드는 성공했다고 표시하면서 실제로는 `InitializeComponent()`를 생성하지 않는 문제가 있었음(원인 불명의 컴파일러 버그로 추정). 그래서 해당 컨버터는 `MainWindow.xaml`의 로컬 `Window.Resources`로 옮겨서 회피함.

## UI 디자인 변경 이력 (모던 오피스 스타일)
- `App.xaml`에 팔레트(Office 블루 계열 액센트)와 공용 스타일(`PrimaryButton`, `SecondaryButton`, `DangerButton`, `DayChip`, `Card`, `TextBox`, `ComboBox`, `ListBoxItem` 등)을 정의해서 전체 톤을 통일함.
- **처음엔 `ThemeMode="Light"`(.NET 9 WPF Fluent 테마)를 썼는데, 이 개발 환경(가상 디스플레이/DWM 컴포지션 제약 추정)에서 메인 창이 "존재는 하는데 화면에 그려지지 않는" 현상이 있었음.** 원격 데스크톱·VM·구형 GPU 드라이버 환경에서도 재현될 수 있는 리스크라 판단해서 `ThemeMode="None"`으로 되돌리고, 버튼/체크박스/리스트뿐 아니라 텍스트박스·콤보박스까지 전부 커스텀 `ControlTemplate`으로 직접 구현함. (Fluent 테마를 다시 켜고 싶다면 이 이슈부터 재현되는지 확인할 것.)
- **모서리 규칙**: 버튼/요일 칩/리스트 카드/텍스트박스/콤보박스 등 **창 내부 UI 요소는 둥근 모서리**(주로 `CornerRadius="4~8"`), **창(Window) 자체의 외곽 테두리는 각짐**. 외곽을 각지게 만드는 건 XAML만으로는 안 되고(Windows 11이 자동으로 창 모서리를 둥글림), `Services/WindowChromeHelper.cs`에서 `DwmSetWindowAttribute(DWMWA_WINDOW_CORNER_PREFERENCE = DWMWCP_DONOTROUND)`를 호출해서 처리함. `MainWindow`, `TaskEditWindow` 생성자에서 `WindowChromeHelper.UseSquareCorners(this)` 호출.
- **알림 팝업(`ReminderPopupWindow`)**: 카드 모서리도 각지게, 내부 여백(예전엔 그림자용 `Margin="14"`) 제거해서 창 크기와 카드 크기가 완전히 같음. 화면 배치도 우측 끝(`workArea.Right - Width`)과 아래쪽(`workArea.Bottom - ActualHeight`)에 여백 없이 붙고, 여러 개 쌓일 때도 틈 없이 붙어서 쌓임(`stackIndex * ActualHeight`, 기존엔 `+12` 간격이 있었음).
- 이 환경에서 UI를 눈으로 검증할 때: 스크린샷 도구가 따로 없어서 PowerShell(`System.Drawing` 화면 캡처 + `user32.dll` P/Invoke로 창 핸들/좌표 찾기)로 직접 캡처해서 확인함. 멀티 모니터 환경이라 캡처 전에 `[System.Windows.Forms.Screen]::AllScreens`로 대상 모니터를 먼저 확인해야 함. 다른 창에 가려질 때는 해당 창만 잠깐 `SetWindowPos`로 topmost 처리했다가 원복하는 방식을 씀 (사용자의 다른 창을 건드리지 않기 위해 `SetForegroundWindow`보다 이 방법을 선호).

## 빌드 / 실행 / 배포
- 개발 실행: `dotnet run`
- 배포용 빌드 (다른 PC로 폴더째 옮겨서 실행 가능):
  ```
  dotnet publish -c Release -r win-x64 --self-contained true -o Reminder
  ```
  - `Reminder` 폴더에 `.NET` 런타임이 통째로 포함되어 생성됨 (약 170MB, 대상 PC에 .NET 설치 불필요)
  - `Reminder\WeeklyWorkReminder.exe` 더블클릭으로 실행
  - `Reminder/`는 빌드 산출물이라 `.gitignore`에 등록해 git 추적 제외
  - 이 폴더 경로가 실제로 Windows 시작프로그램에 등록되어 있는 "설치된" 버전이라, 코드 변경 후에는 위 명령으로 다시 publish 해줘야 실제 실행되는 앱에 반영됨 (마지막 갱신: 오피스 스타일 UI 개편 + 반복 알림 기능 반영, 2026-07-22).

## 알려진 제한사항 / 추후 고려사항
- 앱이 꺼져 있는 동안(=PC가 꺼져있던 요일)은 그날 알림을 놓침. 반복 업무는 다음 실행 시 "오늘" 기준으로 다시 판단되지만, 놓친 그날 알림 자체를 소급해서 띄워주지는 않음. 1회성(반복 해제) 업무는 애초에 "언젠가 한 번 뜨면 끝"이라 이 문제와 무관.
- 정확한 시각(예: 매주 수요일 15:00 정각)에 맞춰 띄우는 기능은 없음 — 항상 "PC 켤 때(앱 시작 시)" 기준. 필요해지면 `App.xaml.cs`의 `ShowTodaysReminders()`를 참고해서 시간 비교 로직을 추가하면 됨.
- 자동 시작 on/off를 끄는 UI는 없음 (레지스트리 값을 수동으로 지우거나 Windows 설정 > 앱 > 시작프로그램에서 꺼야 함).
- 트레이 아이콘은 임시 아이콘 사용 중.
- 업무 데이터에 별도 마이그레이션 로직 없음. 지금까지는 `System.Text.Json`이 없는 필드를 타입 기본값(`IsRecurring=true`, `LastFiredDate=null`)으로 채워줘서 자연스럽게 하위 호환됐지만, 앞으로 필드를 더 추가/변경할 때도 기존 `tasks.json`과의 호환성은 매번 확인 필요.
