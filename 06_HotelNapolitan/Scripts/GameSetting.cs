using DG.Tweening;
using System.IO;
using TMPro;
using UnityEngine;
using UnityEngine.Localization.Settings;
using UnityEngine.Rendering;
using UnityEngine.UI;
using System.Collections;
using System;
using Unity.VisualScripting;

public class GameSetting : MonoBehaviour
{
    public static GameSetting Inst;

    public PlayerData playerData;
    public SettingVariable settingVariable;
    public VolumeProfile[] postProcessProfile;

    public GameObject curser;
    public TextMeshProUGUI textNotice;
    public GameObject screenTouch;
    public GameObject buttonList;
    public RectTransform book;
    public Image titleLogo;
    public RectTransform backgroundUI;
    public Image fadeIn;
    public Image fadeOut;

    public string path;
    public string newGameScene;
    public string saveDataKey;
    public bool isLoaded = false;

    bool isOptionLoaded = false;
    bool isTitleLoaded = false;

    private void Awake() // 게임 설정과 저장 경로 초기화, 싱글톤 인스턴스 설정 등을 처리하는 메서드
    {
        Inst = this;

        string text = Application.persistentDataPath + "/Data/";
        if (Directory.Exists(text) == false)
        {
            Directory.CreateDirectory(text);
        }
        path = Path.Combine(text, "data.json");
    }

    private void Start()
    {
        StartCoroutine(SetupGame()); // 게임 설정과 테이블 로드, 옵션 로드 등을 순차적으로 처리하는 코루틴 시작
    }

    IEnumerator SetLocal() // 시스템 언어에 맞는 로케일을 설정하는 코루틴
    {
        // 로컬라이제이션 시스템 초기화 대기
        yield return LocalizationSettings.InitializationOperation;

        // 시스템 언어와 일치하는 로케일 찾기
        var systemLocale = LocalizationSettings.AvailableLocales.Locales.Find(
            locale => locale.Identifier.Code == Application.systemLanguage.ToString()
        );

        // 일치하는 언어가 있으면 설정, 없으면 기본값 유지
        if (systemLocale != null)
        {
            LocalizationSettings.SelectedLocale = systemLocale;
        }
        else
        {
            // 기본값 설정 (예: 영어)
            LocalizationSettings.SelectedLocale = LocalizationSettings.AvailableLocales.Locales[1];
            settingVariable.language = 1; // 영어로 설정된 인덱스
        }
    }

    public void SetupOption() // 옵션 설정을 적용하는 메서드
    {
        SoundManager.inst.VolumeSet();
        LocalizationSettings.SelectedLocale = LocalizationSettings.AvailableLocales.Locales[settingVariable.language];

        switch (settingVariable.screenMode)
        {
            case 0:
                Screen.fullScreenMode = FullScreenMode.ExclusiveFullScreen;
                break;

            case 1:
                Screen.fullScreenMode = FullScreenMode.MaximizedWindow;
                break;

            case 2:
                Screen.fullScreenMode = FullScreenMode.FullScreenWindow;
                break;

            case 3:
                Screen.fullScreenMode = FullScreenMode.Windowed;
                break;
        }
        QualitySettings.SetQualityLevel(settingVariable.qualityLevel);
        Screen.SetResolution(settingVariable.screenWidth, settingVariable.screenHeight, Screen.fullScreenMode);

        Cursor.visible = !settingVariable.isCurserSet;
    }

    IEnumerator SetupGame() // 게임 설정과 테이블 로드, 옵션 로드 등을 순차적으로 처리하는 코루틴
    {
        yield return StartCoroutine(TableManager.inst.TableLoad());

        isOptionLoaded = OptionLoad();

        yield return null; // 옵션 로드가 완료될 때까지 대기

        if (isOptionLoaded)
        {
            SetupOption();
        }
        else
        {
            yield return StartCoroutine(SetLocal());
        }

        yield return null;

        StartGame();
    }


    private void LateUpdate() // 매 프레임마다 커서를 활성화하고 위치를 업데이트하는 메서드
    {
        curser.gameObject.SetActive(settingVariable.isCurserSet);
        curser.transform.position = Input.mousePosition;
    }

    public void StartLoad() // 타이틀 화면의 로고와 텍스트를 페이드 인하는 메서드
    {
        titleLogo.DOFade(1f, 1f).OnComplete(() => {
            textNotice.DOFade(1f, 1f).SetEase(Ease.InOutSine).OnComplete(() => {
                isTitleLoaded = true;
            });
        });
    }

    public void StartGame() // 타이틀 화면에서 게임 시작 시 배경 UI와 페이드 인 효과를 적용하는 메서드
    {
        if (TableManager.inst.isTableLoaded == false)
        { return; }

        if (isTitleLoaded == false)
        {
            titleLogo.DOKill();
            textNotice.DOKill();

            titleLogo.DOFade(1f, Time.deltaTime);
            textNotice.DOFade(1f, Time.deltaTime);
            
            isTitleLoaded = true;
        }
        else
        {
            textNotice.gameObject.SetActive(false);

            backgroundUI.DOAnchorPosY(-80f, 0.75f).SetEase(Ease.OutSine);
            backgroundUI.DOScale(1.7f, 0.75f).SetEase(Ease.InCubic);
            fadeIn.DOFade(1f, 0.75f).SetEase(Ease.InCubic).OnComplete(() =>
            {
                buttonList.SetActive(true);
                fadeIn.DOFade(0f, 1.2f).SetEase(Ease.InSine).OnComplete(() =>
                {
                    book.DOAnchorPosY(32f, 0.5f);
                });
            });

            screenTouch.SetActive(false);
        }
    }

    public void NewGame() // 새 게임을 시작할 때 페이드 아웃 효과를 적용하고 씬을 이동하는 메서드
    {
        fadeOut.DOFade(1f, 1f).SetEase(Ease.InOutSine).OnComplete(() =>
        {
            LoadingSystem.MoveScene(newGameScene);
        });
    }

    public void LoadGame() // 저장된 게임 데이터를 불러와서 씬을 이동하는 메서드
    {
        if (File.Exists(path))
        {
            string json = File.ReadAllText(path);
            SaveData saveData = JsonUtility.FromJson<SaveData>(json);
            newGameScene = saveData.sceneName;

            isLoaded = true;

            fadeOut.DOFade(1f, 1f).SetEase(Ease.InOutSine).OnComplete(() =>
            {
                LoadingSystem.MoveScene(newGameScene);
            });
        }
    }

    public void ExitGame() // 게임 종료 시 페이드 아웃 효과를 적용하고 애플리케이션을 종료하는 메서드
    {
        book.DOAnchorPosY(640f, 0.5f).OnComplete(() =>
        {
            fadeOut.DOFade(1f, 0.5f).SetEase(Ease.InOutSine).OnComplete(() =>
            {
                OptionSave();
#if UNITY_EDITOR
                UnityEditor.EditorApplication.isPlaying = false;
#elif UNITY_STANDALONE
                Application.Quit();
#endif
            });
        });
    }

    public void OptionSave() // 옵션 설정을 JSON 형식으로 저장하는 메서드
    {
        string json = JsonUtility.ToJson(settingVariable, true);

        File.WriteAllText(Path.Combine(Application.persistentDataPath + "/Data/", "setting.json"), json);
    }

    public bool OptionLoad() // 옵션 설정을 JSON 형식으로 불러오는 메서드, 파일이 존재하면 설정을 로드하고 true를 반환, 그렇지 않으면 false를 반환
    {
        string filePath = Path.Combine(Application.persistentDataPath + "/Data/", "setting.json");

        if (File.Exists(filePath))
        {
            string json = File.ReadAllText(filePath);
            settingVariable = JsonUtility.FromJson<SettingVariable>(json);
            return true;
        }

        return false;
    }

}

[System.Serializable]
public class PlayerData // 플레이어의 게임 모드, 캐릭터 번호, 난이도, 체력, 맵 코드 등을 저장하는 클래스
{
    public int gameMode = 0;
    public int charNum = 0;
    public int difficult = 0;
    public int maxHealth = 5;
    public int health = 5;

    public int mapCode = 0;
}

[System.Serializable]
public class SettingVariable // 게임의 사운드 볼륨, 화면 설정, 언어 설정, 대화 자동 진행 여부, 커서 표시 여부 등을 저장하는 클래스
{
    public float masterSound = 1f;
    public float bgmSound = 1f;
    public float sfxSound = 1f;
    public float uiSfxSound = 1f;
    public float footstepSound = 1f;

    public int screenWidth = 1920;
    public int screenHeight = 1080;
    public int screenSize = 4;
    public int screenMode = 0;
    public int qualityLevel = 0;

    public int language = 0;
    public bool isTalkAuto = false;
    public bool isTalkStatic = true;
    public bool isCurserSet = true;
}

[System.Serializable]
public class PlayData // 플레이어의 에피소드 잠금 상태를 저장하는 클래스
{
    public bool[] episodeUnlock;

}
