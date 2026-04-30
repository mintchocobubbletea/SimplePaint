# SimplePaint
# (C# 코딩) 그림판 앱
## 개요
- C# 프로그래밍 학습
- 1줄 소개: 직선, 사각형, 원을 그릴 수 있는 그림판 프로그램을 만들기 
- 핵심기능: 마우스 드래그를 통해 그림을 그리고 여러 확장자로 그림을 파일로 저장하며 외부 그림 위에 그림을 그리기는 기능 구현
- 화면구성: Label, Button, ComboBox, TrackBar, GroupBox
- 사용한 플랫폼: 
	- C#, .NET Windows Forms, Visual Studio, GitHub
- 사용한 컨트롤:
	- Label, Button, ComboBox, TrackBar, GroupBox
- 사용한 기술과 구현한 기능:
	- Visual Studio를 이용하여 UI 디자인

## 실행 화면 (과제1)
- 코드의 실행 스크린샷과 구현 내용 설명
![실행화면](img/screenshot1.png)

- 구현한 내용(위 그림 참조)
	- UI 구성을 위한 GUI 설계 및 컨트롤 배치
	- 색 선택: ComboBox를 이용하여 색상을 선택할 수 있도록 구현
	- 도형선택: button을 이용하여 직선, 사각형, 원을 선택할 수 있도록 구현
	- 선 굻기 조절: TrackBar를 이용하여 선의 굵기를 조절할 수 있도록 구현
	- 도형 그리기: 마우스 드래그 이벤트를 이용하여 선택한 도형을 그릴 수 있도록 구현