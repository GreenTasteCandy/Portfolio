## 🚀 Astra

+ 2023년 12월 Google Play에 출시한 아스트라에서 작업한 코드들입니다
+ 장르 : TPS 액션 어드벤처
+ 다운로드(Google Play) : https://play.google.com/store/apps/details?id=gtc.gtcstudio.projectAstra&hl=ko
+ 플레이 영상 : https://www.youtube.com/watch?v=0CftThrA9TY
+ 주요 담당 업무
  + Terrain으로 제작한 필드 위에 원하는 오브젝트 생성하는 맵 제작 시스템
  + 플레이어 캐릭터의 채집/전투와 같은 활동 시스템 제작
  + 적 오브젝트의 AI 시스템 제작

### 💾 주요 작업 스크립트
+ 프로젝트 폴더 내 Showcase 폴더에 들어있음
    + EnemySystem.cs : FSM 구조로 동물 오브젝트의 이동 및 탐지,공격과 같은 AI 기능을 담당하는 코드입니다
    + playerActing.cs : 플레이어의 전투,채집,애니메이션 기능을 담당하는 코드입니다
    + PoolManager.cs : 씬에 존재하는 오브젝트들을 관리하는 오브젝트 풀링 코드입니다

---

### 그 외 담당 스크립트
+ 프로젝트 폴더 내 Scripts 폴더에 들어있음
    + AreaData.cs : 오브젝트가 생성될 구역의 오브젝트 번호와 생성 숫자를 설정하는 코드입니다
    + EnemyData.cs : 스크립터블오브젝트를 통해 동물 오브젝트의 능력치를 설정하는 코드입니다
    + ExtensionMethods.cs : string 데이터를 특정 Enum으로 형변환하는 코드입니다
    + GameManager.cs : 인게임에서 사용되는 코드를 관리하고 플레이어의 능력치와 UI들의 출력,카메라 설정을 담당하는 싱글톤 패턴의 코드입니다
    + GameSetting.cs : 게임 내에서 사용되는 다양한 변수들을 선언하고 구글 스프레드시트로 만든 데이터테이블을 파싱하는 기능과 PGS의 로그인 기능,데이터 불러오기 기능이 실행되는 싱글톤 패턴의 코드입니다
    + Gathering.cs : 채집 오브젝트에게 채집 시 아이템을 드랍시키는 기능을 담당하는 코드입니다
    + GatheringSystem.cs : 채집 시 오브젝트가 채집이 가능한 오브젝트인지 체크하는 기능을 담당하는 코드입니다
    + InvenSlotView.cs : 필드에서 인벤토리창을 실행시켰을 때 인벤토리 UI를 출력시키는 코드입니다
    + Inventory.cs : 필드에서 아이템 획득 시 인벤토리에 추가하는 기능과,게임 종료 시 인벤토리의 아이템을 창고로 이동시키는 기능이 있고,획득 안내 문구 UI를 출력시키는 코드입니다
    + InvenUI.cs : 인벤토리 창의 슬롯 UI의 초기값을 설정하는 코드입니다
    + ItemData.cs : 스크립터블오브젝트를 통해 아이템의 필요 설정값들을 설정하는 코드입니다
    + ItemSlotView.cs : 인벤토리 창의 슬롯 UI를 출력하는 코드입니다
    + LinkedTable.cs : 구글 스프레드시트로 만든 데이터테이블들을 원하는 데이터에 파싱하는 기능을 담당하는 코드입니다
    + LoadingSystem.cs : 로딩 화면을 구현한 코드입니다
    + OptionSystem.cs : 옵션 화면 UI를 출력하고 해당 화면의 버튼들 기능을 담당하는 코드입니다
    + SaveCloud.cs : PGS(Play Games Service)에서 제공되는 기능을 통해 클라우드 저장을 사용하는 코드입니다
    + TouchEffect.cs : 로비에서 화면 터치 시 발생되는 터치 이펙트를 표시하는 코드입니다
    + UserData.cs : 스크립터블오브젝트를 통해 플레이어의 능력치나 재화,보유 아이템 데이터를 설정하는 코드입니다
    + WaterViewChange.cs : 물속에 들어갔을 때 화면을 변경하는 코드입니다
    + WeaponData.cs : 스크립터블오브젝트를 통해 무기 능력치를 설정하는 코드입니다
