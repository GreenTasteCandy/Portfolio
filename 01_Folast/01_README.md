## 🌳 Folast

+ 2022년 12월 Google Play에 출시된 포라스트에서 작업한 코드들입니다
+ 장르 : 디펜스 + 오펜스
+ 다운로드(Google Play) : https://play.google.com/store/apps/details?id=duj.teamDuj.Folast&hl=ko
+ 플레이 영상 : https://www.youtube.com/watch?v=oztcVhuSyEs
+ 주요 담당 업무
    + 타워 건설 및 몬스터 웨이브, 적과 아군 AI를 통해 설계된 디펜스 시스템과 오펜스 시스템
    + 라운드 종료 시 보상 형태로 선택 가능하여 추가 능력치를 획득할 수 있는 아이템 시스템
    + 그 외 게임 내 등장하는 모든 시스템 제작

### 💾 주요 작업 스크립트
+ 프로젝트 폴더 내 Showcase 폴더에 들어있음
    + DefenceTemplate.cs : 스크립터블오브젝트를 통해 디펜스 시 등장하는 적 오브젝트의 생성 패턴을 설정하는 코드입니다
    + Enemy.cs : 오브젝트를 경로에 맞게 이동시키는 코드입니다
    + EnemySpawn.cs : 적 오브젝트를 레벨디자인에 맞게 생성시키고 라운드를 진행시키는 코드입니다
    + OffenceTemplate.cs : 스크립터블오브젝트를 통해 오펜스 시 등장하는 적 오브젝트의 생성 패턴을 설정하는 코드입니다
    + OffenceWayCheck.cs : 오펜스에서 아군 오브젝트들의 생성 경로를 나타내는 코드입니다
    + ItemSpawn.cs : 아이템 랜덤 생성,아이템 재배열,아이템 선택,인벤토리창 on/off와 같은 아이템 및 인벤토리 기능을 담당하는 코드입니다
    
---

### 그 외 담당 스크립트
+ 프로젝트 폴더 내 Scripts 폴더에 들어있음
    + BuildTowerImage.cs : 인게임에서 유닛이나 영웅 버튼의 ui 표시 및 기능을 담당하는 코드입니다
    + CloudSave.cs : PGS(Play Games Service)에서 제공되는 기능을 통해 클라우드 저장을 사용하는 코드입니다
    + EnemyHP.cs : 오브젝트의 체력과 체력의 증감 기능을 담당하는 코드입니다
    + EnemyHPViewer.cs : 오브젝트의 체력 표시를 담당하는 코드입니다
    + FadeScreen.cs : 게임 오버 시 실행되는 페이드인/페이드아웃 연출을 담당하는 코드입니다
    + GameEndView.cs : 게임 종료 시 등장하는 화면의 UI와 실행되는 업적 해금/랭킹 등록 기능을 담당하는 코드입니다
    + GameManager.cs : 인게임에서 사용되는 코드들을 관리하는 싱글톤 패턴의 코드입니다
    + GameSpeed.cs : 게임의 배속 기능을 담당하는 코드입니다
    + InvenSlotView.cs : 아이템 선택지 화면에서 현재 보유중인 아이템을 확인할 수 있는 인벤토리를 표시하는 코드입니다
    + InvenStatusText.cs : 현재 확인중인 아이템의 능력치를 표시하는 코드입니다
    + InventorySet.cs : 인벤토리 화면에서 아이템 능력치를 슬롯별로 받아 와 사용하는 코드입니다
    + InventoryView.cs : 인벤토리 화면 UI를 표시하는 코드입니다
    + ItemSelectViewer.cs : 아이템 선택 화면을 표시하는 코드입니다
    + ItemTemplate.cs : 스크립터블오브젝트를 통해 아이템의 능력치를 설정하는 코드입니다
    + LoadingSceneManager.cs : 로딩 화면을 구현한 코드입니다
    + Lobby.cs : 로비 씬에서 각 버튼들 기능,재화 UI 출력을 담당하는 코드입니다
    + MapTemplate.cs : 스크립터블오브젝트를 통해 필드의 맵 구조를 설정하는 코드입니다
    + Movement2D.cs : 2D 좌표평면에서 오브젝트를 이동시키는 코드입니다
    + ObjectDetector.cs : 인게임에서 타일 터치 기능을 구현한 코드입니다
    + OptionMenu.cs : 옵션창의 배경음 설정,효과음 설정,로비로 돌아가기와 같은 기능을 구현한 코드입니다
    + PlayerGold.cs : 인게임에서의 재화 기능을 담당하는 코드입니다
    + PlayerHP.cs : 인게임에서의 생명력 기능 및 게임 종료 시 페이드인/아웃 연출을 담당하는 코드입니다
    + Projectile.cs : 발사체의 발사 및 충돌 기능을 담당하는 코드입니다
    + RewardButton.cs : Admob의 보상형광고 기능을 유니티에서 사용 가능하도록 제작한 코드입니다
    + ScoreBoard.cs : 게임 종료 화면에서 점수,최고점수,획득한 재화량을 표시하는데 필요한 코드입니다
    + SettingVariable.cs : 게임을 시작할 때 최초로 게임 내에서 필요한 변수를 선언하고 PGS의 로그인과 데이터 불러오기 기능들을 실행시키는 코드입니다
    + SkillSpawner.cs : 영웅 유닛의 스킬을 사용할 시 작동하는 코드입니다
    + SliderPositionAutoSetter.cs : 오브젝트의 체력바 위치를 자동으로 위치시키는 코드입니다
    + SquadSetting.cs : 부대 편성 시 각 항목별로 보유한 영웅과 유닛을 표시하는 코드입니다
    + SquadShow.cs : 현재 편성된 영웅과 유닛을 보여주고 유닛과 영웅의 편성을 변경하는 기능을 담당하는 코드입니다
    + StartGame.cs : 타이틀 화면에서 게임 시작 시 페이드인/아웃 연출을 담당하는 코드입니다
    + SystemTextViewer.cs : 인게임에서 화면에 표시되는 시스템 메세지를 출력하는 코드입니다
    + TextTMPViewer.cs : 인게임에서 화면에 표시되는 텍스트 UI들을 출력하는 코드입니다
    + TileCheck.cs : 타일의 현재 체크상태를 확인하고 상황에 맞게 표시 연출을 출력하는 코드입니다
    + TMPAlpha.cs : 시스템 메세지의 텍스트 효과를 담당하는 코드입니다
    + TowerAttackRange.cs : 타워의 공격 범위를 시각적으로 보여주는 코드입니다
    + TowerDataViewer.cs : 타워 선택 시 표시되는 정보창 UI를 출력하고 타워 업그레이드 기능과 타워 판매 기능을 담당하는 코드입니다
    + TowerSpawner.cs : 타워 설치,타워 준비,설치 취소,설치시 체력바 생성과 같은 기능들을 담당하는 코드입니다
    + TowerTemplate.cs : 스크립터블오브젝트를 통해 영웅,유닛과 같은 타워 오브젝트의 능력치를 설정하는 코드입니다
    + TowerWeapon.cs : FSM 구조로 오브젝트의 탐지 및 공격 시스템을 제작한 코드입니다
    + UnitSquad.cs : 유닛과 영웅의 부대 편성 화면에서 해당 유닛과 영웅의 슬롯을 표시하고 터치시 선택하는 기능을 담당하는 코드입니다
    + WaveImage.cs : 인게임에서 현재 라운드 상태에 따라 디펜스/오펜스 이미지 UI를 표시하는 코드입니다
    + WaveSystem.cs : 라운드마다 디펜스와 오펜스 라운드를 실행시키는 코드입니다