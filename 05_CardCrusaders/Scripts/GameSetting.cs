using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Networking;
using TMPro;
using DG.Tweening;

#if UNITY_ANDROID
using GoogleMobileAds.Api;
using GooglePlayGames;
using GooglePlayGames.BasicApi;
#endif

using UnityEngine.Localization.Settings;

/// <summary>
/// GameSetting은 게임이 시작되었을 때 필요한 데이터들을 설정하는 클래스 입니다
/// </summary>
public class GameSetting : MonoBehaviour
{
    public static GameSetting instance;

    [Header("# Player")]
    public int gem = 100;
    public bool isTutorial;
    public int wallpaper = 0;
    public int rune = 0;
    public int playerEffect = 0;
    public List<bool> runeUnlock = new List<bool>();
    public List<bool> wallpapers = new List<bool>();
    public List<int> records = new List<int>();

    [Header("# Tables")]
    public List<Card> cardTable;
    public List<Skills> skillTable;
    public List<Card> enemyTable;
    public List<CardPercent> percentTable;
    public List<RuneState> runeTable;
    public List<Item> itemTable;
    public WallpaperTable wallpaperTable;

    [Header("# Resources")]
    public Sprite[] sprites;
    public Sprite[] monsters;
    public Sprite[] walpaperSprite;

    [Header("# Option Value")]
    public int language = 0;
    public bool isBattle = false;
    public float bgmVolume = 1.0f;
    public float bgsVolume = 1.0f;
    public float sfxVolume = 1.0f;

    [Header("# Others")]
    public CanvasGroup fadeout;
    public GameObject titleLogo;
    public TextMeshProUGUI textLoading;
    public AudioPlayer audio;
    public bool isBuild = true; //빌드 버전이냐 테스트 버전이냐의 차이
    public bool isDemo = false; //데모버전이냐 아니냐의 차이
    public TextAsset[] csvTables;
    public bool isGuest;
    public string userName;

    public List<List<string>> cardName = new List<List<string>>();
    public List<List<string>> monsterName = new List<List<string>>();
    public List<List<string>> noticeName = new List<List<string>>();
    public List<List<string>> wordName = new List<List<string>>();
    public List<List<string>> tutorialString = new List<List<string>>();

    public List<List<string>> starterName = new List<List<string>>();
    public List<List<string>> starterDesc = new List<List<string>>();

    public List<List<string>> playerEffectName = new List<List<string>>();
    public List<List<string>> playerEffectDesc = new List<List<string>>();
    public List<float> playerEffectValue = new List<float>();
    public List<BossEffects> bossEffects = new List<BossEffects>();

    public List<Choose> chooseTable = new List<Choose>();

    private bool[] isLoading = new bool[17];
    private bool isLogin = false;

    /*
     * 1.카드 (파티원)
     * 2.카드 효과
     * 3.적 캐릭터
     * 4.드로우 확률
     * 5.카드 이름
     * 6.적캐릭터 이름
     * 7.카드효과 설명
     * 8.추가 단어
     * 9.튜토리얼
     */

    const string T_Cards = "https://docs.google.com/spreadsheets/d/16jStmSCw5fhq2BKqk-i_YistLTzylcUBfCAlNDzJsXI/export?format=csv&gid=607085117&range=A2:M145";
    const string T_Skills = "https://docs.google.com/spreadsheets/d/16jStmSCw5fhq2BKqk-i_YistLTzylcUBfCAlNDzJsXI/export?format=csv&gid=1082917696&range=A2:H149";
    const string T_Monster = "https://docs.google.com/spreadsheets/d/16jStmSCw5fhq2BKqk-i_YistLTzylcUBfCAlNDzJsXI/export?format=csv&gid=1558329712&range=A2:H56"; 
    const string T_DrawPercent = "https://docs.google.com/spreadsheets/d/16jStmSCw5fhq2BKqk-i_YistLTzylcUBfCAlNDzJsXI/export?format=csv&gid=479009129&range=A2:H51";
    const string T_CardName = "https://docs.google.com/spreadsheets/d/16jStmSCw5fhq2BKqk-i_YistLTzylcUBfCAlNDzJsXI/export?format=csv&gid=380396214&range=A2:C145";
    const string T_MonsterName = "https://docs.google.com/spreadsheets/d/16jStmSCw5fhq2BKqk-i_YistLTzylcUBfCAlNDzJsXI/export?format=csv&gid=2038762166&range=A2:C56";
    const string T_SkillsDesc = "https://docs.google.com/spreadsheets/d/16jStmSCw5fhq2BKqk-i_YistLTzylcUBfCAlNDzJsXI/export?format=csv&gid=194045402&range=A2:C145";
    const string T_Words = "https://docs.google.com/spreadsheets/d/16jStmSCw5fhq2BKqk-i_YistLTzylcUBfCAlNDzJsXI/export?format=csv&gid=800745195&range=A2:C42";
    const string T_Tutorial = "https://docs.google.com/spreadsheets/d/16jStmSCw5fhq2BKqk-i_YistLTzylcUBfCAlNDzJsXI/export?format=csv&gid=786515426&range=A2:C32";
    const string T_Starter = "https://docs.google.com/spreadsheets/d/16jStmSCw5fhq2BKqk-i_YistLTzylcUBfCAlNDzJsXI/export?format=csv&gid=1624239599&range=A2:I18";
    const string T_StarterName = "https://docs.google.com/spreadsheets/d/16jStmSCw5fhq2BKqk-i_YistLTzylcUBfCAlNDzJsXI/export?format=csv&gid=1331325903&range=A2:C18";
    const string T_StarterDesc = "https://docs.google.com/spreadsheets/d/16jStmSCw5fhq2BKqk-i_YistLTzylcUBfCAlNDzJsXI/export?format=csv&gid=1829938568&range=A2:C18";
    const string T_PlayerEffect = "https://docs.google.com/spreadsheets/d/16jStmSCw5fhq2BKqk-i_YistLTzylcUBfCAlNDzJsXI/export?format=csv&gid=2048181482&range=A2:F9";
    const string T_PlayerEffectName = "https://docs.google.com/spreadsheets/d/16jStmSCw5fhq2BKqk-i_YistLTzylcUBfCAlNDzJsXI/export?format=csv&gid=304471550&range=A2:C9";
    const string T_PlayerEffectDesc = "https://docs.google.com/spreadsheets/d/16jStmSCw5fhq2BKqk-i_YistLTzylcUBfCAlNDzJsXI/export?format=csv&gid=216630805&range=A2:C9";
    const string T_BossEffect = "https://docs.google.com/spreadsheets/d/16jStmSCw5fhq2BKqk-i_YistLTzylcUBfCAlNDzJsXI/export?format=csv&gid=193925997&range=A2:F11";
    const string T_Choose = "https://docs.google.com/spreadsheets/d/16jStmSCw5fhq2BKqk-i_YistLTzylcUBfCAlNDzJsXI/export?format=csv&gid=907895077&range=A2:H28";
    private void Awake()
    {
        instance = this; 

        for (int i = 0; i < 50; i++)
        {
            wallpapers.Add(false);
            runeUnlock.Add(false);
            records.Add(0);
        }

        wallpapers[0] = true;

        for (int i = 0; i < 2; i++)
        {
            cardName.Add(new List<string>());
            monsterName.Add(new List<string>());
            noticeName.Add(new List<string>());
            wordName.Add(new List<string>());
            tutorialString.Add(new List<string>());

            starterName.Add(new List<string>());
            starterDesc.Add(new List<string>());

            playerEffectName.Add(new List<string>());
            playerEffectDesc.Add(new List<string>());
        }
    }

    private void Start()
    {
#if UNITY_ANDROID

        PlayGamesPlatform.Activate();
        PlayGamesPlatform.Instance.Authenticate((status) =>
        {
            bool isSave = false;

            if (status == SignInStatus.Success)
            {
                GPGSBinder.Inst.LoadCloud("UserData", (success, data) =>
                {
                    if (success)
                    {
                        PlayerData player = JsonUtility.FromJson<PlayerData>(data);

                        gem = player.gem;
                        isTutorial = player.isTutorial;
                        wallpaper = player.wallpaper;
                        rune = player.rune;

                        language = player.language;
                        isBattle = player.isBattle;
                        bgmVolume = player.bgmVolume;
                        bgsVolume = player.bgsVolume;
                        sfxVolume = player.sfxVolume;

                        for (int i = 0; i < player.wallpapers.Length; i++)
                        {
                            wallpapers[i] = player.wallpapers[i];
                        }
                        for (int i = 0; i < player.records.Length; i++)
                        {
                            records[i] = player.records[i];
                        }
                        for (int i = 0; i < player.records.Length; i++)
                        {
                            runeUnlock[i] = player.runeUnlock[i];
                        }

                        isSave = true;
                    }
                });

                isGuest = false;
                isLogin = true;
            }
            else
            {
                isGuest = true;
                isLogin = true;
            }

            if (isSave == false)
            {
                if (Application.systemLanguage != SystemLanguage.Korean)
                {
                    language = 1;
                }
                else
                {
                    language = 0;
                }
            }

            LocalizationSettings.SelectedLocale = LocalizationSettings.AvailableLocales.Locales[language];
        });
#else
        if (Application.systemLanguage != SystemLanguage.Korean)
        {
            language = 1;
        }
        else
        {
            language = 0;
        }

        LocalizationSettings.SelectedLocale = LocalizationSettings.AvailableLocales.Locales[language];

        isGuest = true;
        isLogin = true;

#endif

        if (isBuild)
        {
            for (int i = 0; i < csvTables.Length; i++)
            {
                SetTables(csvTables[i].ToString(), i);
            }
        }
        else
        {
            if (Application.internetReachability != NetworkReachability.NotReachable)
            {
                StartCoroutine(DownloadTable(T_Words, 7));

                StartCoroutine(DownloadTable(T_Cards, 0));
                StartCoroutine(DownloadTable(T_Skills, 1));
                StartCoroutine(DownloadTable(T_Monster, 2));
                StartCoroutine(DownloadTable(T_DrawPercent, 3));
                StartCoroutine(DownloadTable(T_CardName, 4));
                StartCoroutine(DownloadTable(T_MonsterName, 5));
                StartCoroutine(DownloadTable(T_SkillsDesc, 6));
                StartCoroutine(DownloadTable(T_Tutorial, 8));
                StartCoroutine(DownloadTable(T_Starter, 9));
                StartCoroutine(DownloadTable(T_StarterName, 10));
                StartCoroutine(DownloadTable(T_StarterDesc, 11));

                StartCoroutine(DownloadTable(T_PlayerEffectName, 12));
                StartCoroutine(DownloadTable(T_PlayerEffectDesc, 13));
                StartCoroutine(DownloadTable(T_PlayerEffect, 14));

                StartCoroutine(DownloadTable(T_BossEffect, 15));
                StartCoroutine(DownloadTable(T_Choose, 16));
            }
            else
            {
                for (int i = 0; i < csvTables.Length; i++)
                {
                    SetTables(csvTables[i].text, i);
                }
            }
        }

        StartCoroutine(Logo());
    }

    IEnumerator Logo()
    {
        yield return new WaitForSeconds(Time.deltaTime);

        CanvasGroup canvasGroup = titleLogo.GetComponent<CanvasGroup>();
        canvasGroup.DOFade(1, 1.5f).SetEase(Ease.InOutQuad);
    }

    private void LateUpdate()
    {
        int check = 0;

        for (int i = 0; i < isLoading.Length; i++)
        {
            if (isLoading[i] == true)
                check += 1;
        }

        if (check == isLoading.Length)
        {
            textLoading.text = wordName[language][8];
        }
        else
        {
            textLoading.text = "Loading...";
        }
    }

    public void StartGame()
    {
        int check = 0;

        for (int i = 0; i < isLoading.Length; i++)
        {
            if (isLoading[i] == true)
                check += 1;
        }

        if (check == isLoading.Length && isLogin == true)
        {
            StartCoroutine(MoveLobby());
        }
    }

    IEnumerator MoveLobby()
    {
        fadeout.DOFade(1, 0.5f).SetEase(Ease.InOutQuad);

        yield return new WaitForSeconds(0.5f);

        if (isTutorial)
        {
            LoadingSceneManager.MoveScene("Lobby", false);
        }
        else
        {
            LoadingSceneManager.MoveScene("Ingame", false);
        }
    }

    IEnumerator DownloadTable(string url, int num)
    {
        UnityWebRequest www = UnityWebRequest.Get(url);
        yield return www.SendWebRequest();
        SetTables(www.downloadHandler.text, num);
    }

    void SetTables(string tsv, int num)
    {
        string[] row = tsv.Split('\n');
        int rowSize = row.Length;
        int columnSize = row[0].Split(',').Length;

        for (int i = 0; i < rowSize; i++)
        {
            if (isBuild && i == 0)
            {
                continue;
            }
            string[] column = row[i].Split(',');

            if (num == 0)
            {
                LinkedTableCards(column, i);
            }
            else if (num == 1)
            {
                LinkedTableSkills(column, i);
            }
            else if (num == 2)
            {
                LinkedTableEnemy(column, i);
            }
            else if (num == 3)
            {
                LinkedTablePercent(column, i);
            }
            else if (num == 4)
            {
                LinkedTableCardName(column, i);
            }
            else if (num == 5)
            {
                LinkedTableMonsterName(column, i);
            }
            else if (num == 6)
            {
                LinkedTableNoticeName(column, i);
            }
            else if (num == 7)
            {
                LinkedTableWordName(column, i);
            }
            else if (num == 8)
            {
                LinkedTableTutorial(column, i);
            }
            else if (num == 9)
            {
                LinkedTableRune(column, i);
            }
            else if (num == 10)
            {
                LinkedTableStarterName(column, i);
            }
            else if (num == 11)
            {
                LinkedTableStarterDesc(column, i);
            }
            else if (num == 12)
            {
                LinkedTablePlayerEffectName(column, i);
            }
            else if (num == 13)
            {
                LinkedTablePlayerEffectDesc(column, i);
            }
            else if (num == 14)
            {
                LinkedTablePlayerEffectValue(column, i);
            }
            else if (num == 15)
            {
                LinkedTableBossEffect(column, i);
            }
            else if (num == 16)
            {
                LinkedTableChoose(column, i);
            }
        }

        isLoading[num] = true;
        Debug.Log($"테이블 불러오기 완료 :{num}");
    }

    public void LinkedTableCards(string[] column, int i)
    {
        Card card = new Card(null);

        card.id = int.Parse(column[0]);
        card.name = column[1];
        card.rank = column[2].ToEnum<CardRank>();
        card.sprite = sprites[card.id];
        card.hp = float.Parse(column[3]);
        card.atk = float.Parse(column[4]);
        card.def = float.Parse(column[5]);
        card.mAtk = float.Parse(column[6]);
        card.mDef = float.Parse(column[7]);

        card.skillNum[0] = int.Parse(column[8]);
        card.skillNum[1] = int.Parse(column[9]);
        card.skillNum[2] = int.Parse(column[10]);

        card.docs = column[12];
        cardTable.Add(card);
    }

    public void LinkedTableSkills(string[] column, int i)
    {
        Skills skill = new Skills();

        skill.num = int.Parse(column[0]);

        if (column[1] != "")
        {
            skill.skillType = column[1].ToEnum<SkillType>();

            if (column[2] != "")
                skill.skillValue[0] = int.Parse(column[2]);
            if (column[3] != "")
                skill.skillValue[1] = int.Parse(column[3]);
            if (column[4] != "")
                skill.skillValue[2] = int.Parse(column[4]);
            if (column[5] != "")
                skill.skillValue[3] = int.Parse(column[5]);
            if (column[6] != "")
                skill.skillValue[4] = int.Parse(column[6]);
            if (column[7] != "")
                skill.skillChecker = column[7];
        }

        skillTable.Add(skill);
    }

    public void LinkedTableEnemy(string[] column, int i)
    {
        Card enemy = new Card(0, 0, 0, 0, 0, 0);

        enemy.id = int.Parse(column[0]);
        enemy.name = column[1];
        enemy.rank = column[2].ToEnum<CardRank>();
        enemy.hp = float.Parse(column[3]); 
        enemy.atk = float.Parse(column[4]);
        enemy.def = float.Parse(column[5]);
        enemy.mAtk = float.Parse(column[6]);
        enemy.mDef = float.Parse(column[7]);

        enemyTable.Add(enemy);
    }

    public void LinkedTablePercent(string[] column, int i)
    {
        CardPercent draw = new CardPercent();

        draw.drawNormal = int.Parse(column[1]);
        draw.drawRare = int.Parse(column[2]);
        draw.drawElite = int.Parse(column[3]);
        draw.drawHero = int.Parse(column[4]);
        draw.drawImmortal = int.Parse(column[5]);
        draw.drawCursed = int.Parse(column[6]);

        draw.delectCard = int.Parse(column[7]);

        percentTable.Add(draw);
    }

    public void LinkedTableCardName(string[] column, int i)
    {
        cardName[0].Add(column[1]);
        cardName[1].Add(column[2]);
    }
    public void LinkedTableMonsterName(string[] column, int i)
    {
        monsterName[0].Add(column[1]);
        monsterName[1].Add(column[2]);
    }
    public void LinkedTableNoticeName(string[] column, int i)
    {
        noticeName[0].Add(column[1]);
        string notice = column[2].Replace('>', ',');
        noticeName[1].Add(notice);
    }
    public void LinkedTableWordName(string[] column, int i)
    {
        wordName[0].Add(column[1]);
        wordName[1].Add(column[2]);
    }

    public void LinkedTableTutorial(string[] column, int i)
    {
        string notice = column[1].Replace('>', ',');
        string notice_ = column[2].Replace('>', ',');

        tutorialString[0].Add(notice);
        tutorialString[1].Add(notice_);
    }

    public void LinkedTableRune(string[] column, int i)
    {
        RuneState rune = new RuneState();
        string notice_ = column[2].Replace('>', ',');

        rune.num = i;
        rune.name = column[1];
        rune.desc = notice_;
        rune.value[0] = int.Parse(column[3]);
        rune.value[1] = int.Parse(column[4]);
        rune.value[2] = int.Parse(column[5]);
        rune.value[3] = int.Parse(column[6]);
        rune.value[4] = int.Parse(column[7]);
        rune.isRandom = bool.Parse(column[8]);

        runeTable.Add(rune);
    }

    public void LinkedTableStarterName(string[] column, int i)
    {
        starterName[0].Add(column[1]);
        starterName[1].Add(column[2]);
    }

    public void LinkedTableStarterDesc(string[] column, int i)
    {
        string notice = column[1].Replace('>', ',');
        string notice_ = column[2].Replace('>', ',');

        starterDesc[0].Add(notice);
        starterDesc[1].Add(notice_);
    }

    public void LinkedTablePlayerEffectName(string[] column, int i)
    {
        playerEffectName[0].Add(column[1]);
        playerEffectName[1].Add(column[2]);
    }

    public void LinkedTablePlayerEffectDesc(string[] column, int i)
    {
        string notice = column[1].Replace('>', ',');
        string notice_ = column[2].Replace('>', ',');

        playerEffectDesc[0].Add(notice);
        playerEffectDesc[1].Add(notice_);
    }
    
    public void LinkedTablePlayerEffectValue(string[] column, int i)
    {
        float num = float.Parse(column[3]);

        playerEffectValue.Add(num);
    }

    public void LinkedTableBossEffect(string[] column, int i)
    {
        BossEffects effect = new BossEffects();

        effect.value = float.Parse(column[1]);
        effect.desc_kr = column[4];
        effect.desc_en = column[5];

        bossEffects.Add(effect);
    }

    public void LinkedTableChoose(string[] column, int i)
    {
        Choose choose = new Choose();

        choose.value1 = int.Parse(column[1]);
        choose.value2 = int.Parse(column[2]);
        choose.value3 = int.Parse(column[3]);

        choose.cost = column[4].ToEnum<ChooseType>();
        choose.gain = column[5].ToEnum<ChooseType>();

        choose.desc_kr = column[6];
        choose.desc_en = column[7];

        chooseTable.Add(choose);
    }

    public void SwapLang()
    {
        if (language == 0)
        {
            language = 1;
        }
        else if (language == 1)
        {
            language = 0;
        }
    }
}

[System.Serializable]
public class CardPercent
{
    public int drawNormal;
    public int drawRare;
    public int drawElite;
    public int drawHero;
    public int drawImmortal;
    public int drawCursed;

    public int delectCard;
}

[System.Serializable]
public class ChoiceData
{
    public int docs;
    public int choice1;
    public int choice2;
    public int choice3;

    public int answer1;
    public int answer2;
    public int answer3;
}

[System.Serializable]
public class BossEffects
{
    public string desc_kr;
    public string desc_en;

    public float value;
}

public enum ChooseType { None, health, gold, cards, P_ATK, P_DEF, M_ATK, M_DEF, ALLSTATS };

[System.Serializable]
public class Choose
{
    public int value1;
    public int value2;
    public int value3;

    public ChooseType cost;
    public ChooseType gain;

    public string desc_kr;
    public string desc_en;
}