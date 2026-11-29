## 🃏 Card Crusaders

+ 2025년 1월 출시한 카드 크루세이더즈에서 작업한 코드들입니다
+ 장르 : 덱빌딩 로그라이크
+ 다운로드(Google Play) : https://play.google.com/store/apps/details?id=com.SweetsBucket.CardCrusaders&pcampaignid=web_share
+ 플레이 영상 : https://youtu.be/rSx99-TmYeE?si=xE6cHmYa_VXZ-eMw
+ 주요 담당 업무
    + 선택지 - 상점 - 필드준비 - 전투 단계별 턴제 시스템에 대한 아키텍쳐 설계 및 제작
    + DOTWEEN과 UGUI를 사용한 UI/UX 구현
    + 1인 개발자로서 게임 제작의 모든 업무 담당

### 💾 주요 작업 스크립트
+ 프로젝트 폴더 내 Showcase 폴더에 들어있음
    + CardSystem.cs : 카드의 선택 및 사용, 카드별 스킬 효과와 전투 관련 기능을 담당하는 코드입니다
    + Deck.cs : 덱 구성 및 전투 시작/종료, 카드 효과와 플레이어 능력치 처리를 담당하는 코드입니다
    + RoundManager.cs : 라운드 진행, 적 생성, 카드 드로우 및 전투 결과 처리를 담당하는 코드입니다
    + ShopManager.cs : 상점의 카드 구매/판매, 카드 목록 관리 및 상점 갱신을 담당하는 코드입니다

---

### 그 외 담당 스크립트
+ 프로젝트 폴더 내 Scripts 폴더에 들어있음
    + AdsmobManager.cs : AdMob SDK를 연동하여 전면 광고를 불러오고 표시하는 기능을 담당하는 코드입니다
    + AudioManager.cs : 게임 내에서 사용하는 배경음 및 효과음 데이터를 관리하는 코드입니다
    + AudioPlayer.cs : 버튼 입력과 게임 상황에 따라 배경음 및 효과음을 재생하는 코드입니다
    + BuyCard.cs : 상점에서 카드를 구매하거나 보유 카드를 판매하는 UI 기능을 담당하는 코드입니다
    + CardDOT.cs : DOTween을 사용하여 카드의 뒤집기 및 전환 애니메이션을 구현한 코드입니다
    + CardIndex.cs : 카드 선택 및 선택 상태에 따른 UI 처리를 담당하는 코드입니다
    + CardList.cs : 보유 카드 목록을 표시하고 카드 선택 및 상세 정보 확인 기능을 담당하는 코드입니다
    + CardTable.cs : 카드의 등급, 스킬 유형 및 기본 데이터를 정의하는 ScriptableObject 코드입니다
    + Choice.cs : 게임 진행 중 선택지 표시 및 선택 결과 처리를 담당하는 코드입니다
    + EnemyUI.cs : 적 오브젝트에 발생하는 파티클 충돌 이벤트를 처리하는 코드입니다
    + ExtensionMethods.cs : 게임 내에서 공통으로 사용할 확장 메서드를 정의한 코드입니다
    + GPGSBinder.cs : Google Play Games Services를 연동하여 로그인, 클라우드 저장, 업적 및 랭킹 기능을 제공하는 코드입니다
    + GameManager.cs : 튜토리얼, 게임 재시작 및 종료 등 전반적인 게임 상태 관리를 담당하는 코드입니다
    + GameSetting.cs : 게임 데이터와 설정을 초기화하고 외부 테이블 데이터를 각 시스템에 연결하는 코드입니다
    + HUD.cs : 인게임에서 라운드, 덱, 재화, 체력 등 각종 정보를 화면에 표시하는 코드입니다
    + ItemManager.cs : 게임 내 아이템의 종류와 관련 데이터를 관리하는 코드입니다
    + LoadingSceneManager.cs : 씬 전환 시 로딩 화면을 표시하고 씬 이동을 처리하는 코드입니다
    + Lobby.cs : 로비 화면의 시작 UI 및 게임 시작 전 선택 기능을 담당하는 코드입니다
    + Notice.cs : 카드의 상세 정보 및 구매·판매 관련 안내 UI를 표시하는 코드입니다
    + Option.cs : 배경음, 효과음, 언어 등 게임 옵션 설정 기능을 담당하는 코드입니다
    + ParticleManager.cs : 게임 내에서 사용하는 파티클 효과를 관리하는 코드입니다
    + PauseUI.cs : 일시정지 화면과 게임 재시작 및 종료 관련 UI 기능을 담당하는 코드입니다
    + Rune.cs : 룬의 종류와 효과 데이터를 정의하는 ScriptableObject 코드입니다
    + RuneManager.cs : 게임 내 룬의 표시 및 관련 기능을 관리하는 코드입니다
    + RuneSlot.cs : 룬 슬롯의 표시 및 선택 기능을 담당하는 코드입니다
    + SaveGame.cs : 플레이어 데이터를 저장하고 Google Play Games Services의 클라우드 저장 기능을 사용하는 코드입니다
    + StartSelect.cs : 게임 시작 시 제공되는 시작 카드 및 효과 선택 기능을 담당하는 코드입니다
    + UIManager.cs : 게임 내 UI 표시와 화면 전환 관련 기능을 관리하는 코드입니다
    + WallpaperManager.cs : 배경 화면 목록 및 구매 기능을 관리하는 코드입니다
    + WallpaperSlot.cs : 배경 화면 목록의 개별 슬롯 표시 및 선택 기능을 담당하는 코드입니다
    + WallpaperTable.cs : 배경 화면의 종류와 데이터를 정의하는 ScriptableObject 코드입니다
