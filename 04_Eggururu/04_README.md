## 🥚 Eggururu

+ 2024년 6월 출시한 에구루루에서 작업한 코드들입니다
+ 장르 : 캐주얼 러닝
+ 다운로드(Google Play) : https://play.google.com/store/apps/details?id=duj.teamDUJ.projectEggururu&hl=ko
+ 플레이 영상 : https://www.youtube.com/watch?v=zo9afTK6v6M
+ 주요 담당 업무
  + Firebase를 사용한 로그인 및 유저 데이터 저장, 유저 랭킹, 퀘스트 시스템
  + 상점을 포함한 로비 화면의 UI/UX 제작

### 💾 주요 작업 스크립트
+ 프로젝트 폴더 내 Showcase 폴더에 들어있음
    + FirebaseAuthManager.cs : Google Firebase에서 제공되는 인증 기능을 유니티에서 사용 가능하도록 제작한 싱글톤 패턴의 코드입니다
    + FirestoreManager.cs : Google Firebase의 Firestore Database를 통해 유저 데이터를 저장/불러오기 기능을 사용하는 싱글톤 패턴의 코드입니다
    + Lobby.cs : 로비 씬에서 UI 출력 및 각 버튼들의 기능을 담당하는 코드입니다

---

### 그 외 담당 스크립트
+ 프로젝트 폴더 내 Scripts 폴더에 들어있음
    + AbilityShop.cs : 상점에서 특성 구매 시 랜덤한 특성을 획득하는 기능을 담당하는 코드입니다
    + CamLocation.cs : 로비 씬에서 UI 화면 전환 시 카메라 위치를 변경하는 코드입니다
    + Capture.cs : 현재 카메라가 보는 화면을 png 파일로 만드는 코드입니다
    + DatabaseManager.cs : Google Firebase의 실시간 데이터베이스를 불러와서 Dictionary형 변수에 집어넣는 기능을 담당하는 싱글톤 패턴의 코드입니다
    + Datatable.cs : 구글 스프레드시트로 만든 데이터테이블들을 원하는 데이터에 파싱하는 기능을 담당하는 싱글톤 패턴의 코드입니다
    + Eggskins.cs : 플레이어 캐릭터의 스킨을 적용하는 코드입니다
    + GameMode.cs : 현재 게임의 게임모드를 설정하는 싱글톤 패턴의 코드입니다
    + LoadingSystem.cs : 로딩 화면을 구현한 코드입니다
    + LobbyRewardAds.cs : Admob의 보상형광고 기능을 유니티에서 사용 가능하도록 제작한 코드입니다
    + LoginSystem.cs : 게임 시작 시 타이틀 화면에서 로그인 기능 실행과 Admob 초기화,프레임 초기 설정을 담당하는 코드입니다
    + Option.cs : 옵션 화면 UI를 출력하고 해당 화면의 버튼들 기능을 담당하는 코드입니다
    + PostProcesing.cs : 시간 정지 아이템 발동 시 등장하는 연출 효과를 담당하는 코드입니다
    + QuestManager.cs : 퀘스트 시스템의 퀘스트 초기화,퀘스트 완료,퀘스트 진행 기능을 담당하는 싱글톤 패턴의 코드입니다
    + QuestShow.cs : 퀘스트 화면의 퀘스트 슬롯 UI를 출력하는 코드입니다
    + QuestSystem.cs : 퀘스트 화면의 진행 게이지 UI와 퀘스트 슬롯을 생성하는 코드입니다
    + RankingList.cs : 랭킹 화면의 순위 슬롯 UI를 출력하는 코드입니다
    + RankShow.cs : 클래식모드와 캐주얼모드,개인기록 랭킹 화면의 UI를 출력하는 코드입니다
    + SelectGameMode.cs : 게임 시작 진행 시 등장하는 팝업 화면의 UI를 출력하는 코드입니다
    + Shop.cs : 상점 화면의 전체적인 UI/UX 기능을 담당하는 코드입니다
    + ShopSlotList.cs : 상점 화면에서 스킨 상점 UI/UX를 담당하는 코드입니다
    + SkinShop.cs : 스킨 상점의 스킨 슬롯 UI/UX를 담당하는 코드입니다
    + SoundManager.cs : 배경음,효과음 기능을 담당하는 코드입니다
    + TitleCamera.cs : 타이틀 화면의 카메라 기능을 담당하는 코드입니다
    + UserData.cs : 플레이어의 게임 데이터를 담당하는 싱글톤 패턴의 코드입니다
