# WeeklyWorkReminder (ScheduleReminder)

요일을 지정해두면 PC(앱)가 시작될 때 오늘이 그 요일인지 확인해서 업무 알림 팝업을 띄워주는 Windows 트레이 상주 앱입니다.

## 주요 기능

- 요일(복수 선택) + 시간 + 메시지로 업무 등록
- PC 부팅 시 자동 실행되어 트레이 아이콘으로 상주
- 트레이 아이콘 더블클릭 시 업무 목록/설정 창 표시
- 업무 추가 / 리스트에서 항목 선택 후 편집·삭제
- 알림 판단은 하루 종일 폴링하지 않고 **앱 시작 시 1회**만 오늘 요일을 체크
- **반복 여부 설정**: "매주 반복" 체크 시 선택한 요일마다 앱을 시작할 때마다 알림, 체크 해제 시 최초 1회만 알림
- 모던 오피스 스타일 UI (내부 요소는 둥근 모서리, 창 외곽은 각진 테두리, 알림 팝업은 화면 우측/하단에 여백 없이 표시)

## 기술 스택

- .NET 9 / WPF (`net9.0-windows`)
- MVVM: `CommunityToolkit.Mvvm`
- 트레이 아이콘: `Hardcodet.NotifyIcon.Wpf`
- 데이터 저장: JSON (`%AppData%\WeeklyWorkReminder\tasks.json`)

## 프로젝트 구조

```
Models/
  ReminderTask.cs              업무 데이터 (요일 목록, 시간, 메시지, IsRecurring, LastFiredDate), 팝업 문구 생성
  DayOption.cs                  요일 체크박스 바인딩용 보조 모델
Services/
  ReminderStorageService.cs     JSON 로드/저장
  StartupReminderChecker.cs     오늘 요일에 해당하는 업무 목록 계산 (앱 시작 시 1회 호출)
  StartupRegistrationService.cs Windows 시작프로그램(레지스트리 Run 키) 자동 등록
  WindowChromeHelper.cs         DWM API로 창 외곽 모서리 각짐 처리
ViewModels/
  MainViewModel.cs               업무 리스트, 추가/편집/삭제 커맨드, 1회성 알림 발사 기록
  TaskEditViewModel.cs           업무 입력 폼 (요일/시간/메시지/반복 여부), 유효성 검사
Views/
  TaskEditWindow.xaml(.cs)       업무 추가/편집 창 (반복 체크박스 포함)
  ReminderPopupWindow.xaml(.cs)  알림 팝업 (화면 우하단, 여러 개면 틈 없이 쌓임)
App.xaml / App.xaml.cs          전역 스타일, 트레이 아이콘, 시작 시 오늘의 알림 체크
MainWindow.xaml(.cs)            메인 창 (업무 리스트, X 버튼은 숨김만 처리)
Assets/tray.ico                 트레이 아이콘
```

## 동작 방식 요약

- **알림 판단 시점**: 앱 시작 시 1회만 오늘 요일을 확인해 팝업 표시 (정확한 시각까지 대기하지는 않음)
- **반복(`IsRecurring`) / 1회성**: 반복 체크 시 오늘 요일이 맞으면 실행할 때마다 팝업, 해제 시 `LastFiredDate`가 이미 있으면 다시 뜨지 않음
- **자동 시작**: 실행할 때마다 자신의 실행 경로를 `HKCU\Software\Microsoft\Windows\CurrentVersion\Run`에 등록/갱신
- **창 닫기**: 메인 창 X 버튼은 숨김 처리만 하며, 완전 종료는 트레이 아이콘 우클릭 → "종료" 메뉴로만 가능

## 빌드 / 실행

개발 실행:
```
dotnet run
```

배포용 빌드 (다른 PC로 폴더째 옮겨서 실행 가능, .NET 런타임 포함):
```
dotnet publish -c Release -r win-x64 --self-contained true -o Reminder
```
`Reminder\WeeklyWorkReminder.exe`를 더블클릭하면 실행됩니다. (`Reminder/`는 빌드 산출물이므로 git에서 제외됨)

## 알려진 제한사항

- 앱이 꺼져 있던 요일의 알림은 소급해서 뜨지 않음
- 정확한 시각(예: 매주 수요일 15:00 정각)에 맞춰 띄우는 기능은 없음 (항상 "PC 켤 때" 기준)
- 자동 시작 on/off를 끄는 UI가 없음 (레지스트리 값을 수동으로 지우거나 Windows 설정에서 꺼야 함)
- 트레이 아이콘은 임시 아이콘 사용 중
- 업무 데이터에 별도 마이그레이션 로직은 없음 (새 필드 추가 시 기존 `tasks.json`과의 호환성 확인 필요)

자세한 개발 이력과 트러블슈팅 메모는 [NOTE.md](./NOTE.md) 참고.
