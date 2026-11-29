using System;
using System.Collections;
using TMPro;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.Localization.Settings;
using UnityEngine.UI;

public class TalkManager : MonoBehaviour
{
    [Header("# Dialogue Settings")]
    public TMP_FontAsset[] charFonts;
    public TextTable textTables;
    //public DialogueTable dialogueTable;

    [Header("# Dialogue UI")]
    public GameObject dialogue;
    public Image[] charBackground;
    public Image[] charImages;
    public TextMeshProUGUI textName;
    public TextMeshProUGUI textTalk;
    public Image background;
    public Image talkUI;
    public Image nameUI;
    public GameObject flashBack;

    public int startTalk = -1;
    public int mapCode = 0;
    public int index = 0;
    public int select = 0;
    public EventSystem nextEvent = null;
    public bool textSpell = false;
    public bool isTutorial = false;
    public bool isTalkOnly = false;

    public float sizeNormal = 0.6f;
    public float sizeSmall = 0.5f;

    public void Talk(int ind, int num)
    {
        int nameLoc = -1;
        if (TableManager.inst.dialogueTables[mapCode].datas[ind].talkMode[num] == TalkMode.Flashback)
        {
            /*flashBack.SetActive(true);
            talkUI.color = new Color(1f, 1f, 1f, 1f);
            nameLoc = 0;*/
            GameManager.Inst.uiManager.FlashbackVPSetup();
        }
        else
        {
            //flashBack.SetActive(false);
            GameManager.Inst.uiManager.VPReset();

            if (TableManager.inst.dialogueTables[mapCode].datas[ind].talkMode[num] == TalkMode.None)
            {
                talkUI.color = new Color(0f, 0f, 0f, 0.7f);
            }
            else if (TableManager.inst.dialogueTables[mapCode].datas[ind].talkMode[num] == TalkMode.Normal)
            {
                talkUI.color = new Color(1f, 1f, 1f, 1f);
                nameLoc = 0;
            }
            else if (TableManager.inst.dialogueTables[mapCode].datas[ind].talkMode[num] == TalkMode.Think)
            {
                talkUI.color = Color.cyan;
                nameLoc = 0;
            }
        }

        if (TableManager.inst.dialogueTables[mapCode].datas[ind].background[num] == "")
        {
            GameManager.Inst.uiManager.voidParticle.SetActive(false);
            background.sprite = null;
            background.color = new Color(0f, 0f, 0f, 0.5f);
        }
        else if (TableManager.inst.dialogueTables[mapCode].datas[ind].background[num] == "none")
        {
            GameManager.Inst.uiManager.voidParticle.SetActive(false);
            background.sprite = null;
            background.color = new Color(0f, 0f, 0f, 1f);
        }
        else if (TableManager.inst.dialogueTables[mapCode].datas[ind].background[num] == "void")
        {
            GameManager.Inst.uiManager.VoidVPSetup();
            GameManager.Inst.uiManager.voidParticle.SetActive(true);
            background.sprite = null;
            background.color = new Color(0.1f, 0.1f, 0.1f, 1f);
        }
        else
        {
            GameManager.Inst.uiManager.voidParticle.SetActive(false);
            background.sprite = Resources.Load<Sprite>(TableManager.inst.dialogueTables[mapCode].datas[ind].background[num]);
            background.color = new Color(1f, 1f, 1f, 1f);
        }

        for (int i = 0; i < 3; i++)
        {
            if (TableManager.inst.dialogueTables[mapCode].datas[ind].portraitData[num].portraitTypes[i] == PortraitType.None)
            {
                charBackground[i].gameObject.SetActive(false);
                charImages[i].gameObject.SetActive(false);
            }
            else if (TableManager.inst.dialogueTables[mapCode].datas[ind].portraitData[num].portraitTypes[i] == PortraitType.Active)
            {
                if (TableManager.inst.dialogueTables[mapCode].datas[ind].portraitData[num].portraits[i] != null)
                {
                    charBackground[i].gameObject.SetActive(true);
                    charImages[i].gameObject.SetActive(true);
                    CharacterImage(TableManager.inst.dialogueTables[mapCode].datas[ind].portraitData[num].portraits[i].name, i);
                    charImages[i].sprite = TableManager.inst.dialogueTables[mapCode].datas[ind].portraitData[num].portraits[i];
                    charBackground[i].GetComponent<RectTransform>().localScale = new Vector3(sizeNormal, sizeNormal, sizeNormal);
                }
                charBackground[i].color = Color.white;
                charImages[i].color = Color.white;
                if (nameLoc == 0) { nameLoc = i; }
            }
            else if (TableManager.inst.dialogueTables[mapCode].datas[ind].portraitData[num].portraitTypes[i] == PortraitType.Deactive)
            {
                if (TableManager.inst.dialogueTables[mapCode].datas[ind].portraitData[num].portraits[i] != null)
                {
                    charBackground[i].gameObject.SetActive(true);
                    charImages[i].gameObject.SetActive(true);
                    CharacterImage(TableManager.inst.dialogueTables[mapCode].datas[ind].portraitData[num].portraits[i].name, i);
                    charImages[i].sprite = TableManager.inst.dialogueTables[mapCode].datas[ind].portraitData[num].portraits[i];
                    charBackground[i].GetComponent<RectTransform>().localScale = new Vector3(sizeSmall, sizeSmall, sizeSmall);
                }
                charBackground[i].color = Color.gray;
                charImages[i].color = Color.gray;
            }
            else if (TableManager.inst.dialogueTables[mapCode].datas[ind].portraitData[num].portraitTypes[i] == PortraitType.Think)
            {
                if (TableManager.inst.dialogueTables[mapCode].datas[ind].portraitData[num].portraits[i] != null)
                {
                    charBackground[i].gameObject.SetActive(true);
                    charImages[i].gameObject.SetActive(true);
                    CharacterImage(TableManager.inst.dialogueTables[mapCode].datas[ind].portraitData[num].portraits[i].name, i);
                    charImages[i].sprite = TableManager.inst.dialogueTables[mapCode].datas[ind].portraitData[num].portraits[i];
                    charBackground[i].GetComponent<RectTransform>().localScale = new Vector3(sizeSmall, sizeSmall, sizeSmall);
                }
                charBackground[i].color = new Color(0f, 1f, 1f, 0.7f);
                charImages[i].color = new Color(0f, 1f, 1f, 0.7f);
            }
        }

        if (nameLoc == 0) 
        {
            nameUI.GetComponent<RectTransform>().anchorMin = new Vector2(0f, 1f);
            nameUI.GetComponent<RectTransform>().anchorMax = new Vector2(0f, 1f);
            nameUI.GetComponent<RectTransform>().pivot = new Vector2(0f, 1f);
            nameUI.GetComponent<RectTransform>().anchoredPosition = new Vector3(0, 52f, 0); 
        }
        else if (nameLoc == 1)
        {
            nameUI.GetComponent<RectTransform>().anchorMin = new Vector2(1f, 1f);
            nameUI.GetComponent<RectTransform>().anchorMax = new Vector2(1f, 1f);
            nameUI.GetComponent<RectTransform>().pivot = new Vector2(1f, 1f);
            nameUI.GetComponent<RectTransform>().anchoredPosition = new Vector3(0, 52f, 0);
        }
        else if (nameLoc == 2)
        {
            nameUI.GetComponent<RectTransform>().anchorMin = new Vector2(0.5f, 1f);
            nameUI.GetComponent<RectTransform>().anchorMax = new Vector2(0.5f, 1f);
            nameUI.GetComponent<RectTransform>().pivot = new Vector2(0.5f, 1f);
            nameUI.GetComponent<RectTransform>().anchoredPosition = new Vector3(0, 52f, 0);
        }

        switch (LocalizationSettings.SelectedLocale)
        {
            case var _ when LocalizationSettings.SelectedLocale.Identifier.Code == "ko":
                StartCoroutine(TextSpellCoroutine(TableManager.inst.dialogueTables[mapCode].datas[ind].text_kr[num]));
                break;
            case var _ when LocalizationSettings.SelectedLocale.Identifier.Code == "en":
                StartCoroutine(TextSpellCoroutine(TableManager.inst.dialogueTables[mapCode].datas[ind].text_en[num]));
                break;
        }

    }

    public void TalkStart(int ind)
    {
        GameManager.Inst.uiManager.PlayCurser.SetActive(false);
        GameManager.Inst.uiManager.TalkCurser.SetActive(true);

        dialogue.SetActive(true);
        GameManager.Inst.isTalk = true;

        select = ind;
        int nameInd = TableManager.inst.dialogueTables[mapCode].datas[ind].nameNumber[0];

        if (TableManager.inst.dialogueTables[mapCode].datas[ind].nameNumber[0] == -1)
        { nameUI.gameObject.SetActive(false); }
        else
        { 
            nameUI.gameObject.SetActive(true);
            switch (LocalizationSettings.SelectedLocale)
            {
                case var _ when LocalizationSettings.SelectedLocale.Identifier.Code == "ko":
                    textName.text = textTables.data[0].lang_kr[nameInd];
                    break;
                case var _ when LocalizationSettings.SelectedLocale.Identifier.Code == "en":
                    textName.text = textTables.data[0].lang_en[nameInd];
                    break;
            }
        }

        Talk(ind, 0);
    }

    void CharacterImage(string name, int i)
    {
        if (name.Contains("Rose"))
        {
            charBackground[i].sprite = Resources.Load<Sprite>("Rose_base");
        }
        else if (name.Contains("nero"))
        {
            charBackground[i].sprite = Resources.Load<Sprite>("nero_base");
        }
        else if (name.Contains("alfredo"))
        {
            charBackground[i].sprite = Resources.Load<Sprite>("alfredo_base");
        }
        else if (name.Contains("Puttanesca"))
        {
            charBackground[i].sprite = Resources.Load<Sprite>("Puttanesca_base");
        }
        else if (name.Contains("Macaroni"))
        {
            charBackground[i].sprite = Resources.Load<Sprite>("Macaroni_base");
        }
        else
        {
            charBackground[i].sprite = Resources.Load<Sprite>("mystery");
        }
    }

    public void StopTalkSpell()
    {
        StopAllCoroutines();

        switch (LocalizationSettings.SelectedLocale)
        {
            case var _ when LocalizationSettings.SelectedLocale.Identifier.Code == "ko":
                textTalk.text = TableManager.inst.dialogueTables[mapCode].datas[select].text_kr[index];
                break;
            case var _ when LocalizationSettings.SelectedLocale.Identifier.Code == "en":
                textTalk.text = TableManager.inst.dialogueTables[mapCode].datas[select].text_en[index];
                break;
        }
        //textTalk.text = TableManager.inst.dialogueTables[mapCode].datas[select].text_kr[index];
        textSpell = false;
    }

    IEnumerator TextSpellCoroutine(string text)
    {
        textSpell = true;
        textTalk.text = string.Empty;

        if (GameSetting.Inst.settingVariable.isTalkStatic == false)
        {
            yield return null;
            textTalk.text = text;
        }
        else
        {
            foreach (char letter in text)
            {
                textTalk.text += letter;
                yield return new WaitForSeconds(0.05f); // Adjust the speed of the text appearing
            }
        }

        textSpell = false;
        if (GameSetting.Inst.settingVariable.isTalkAuto)
        {
            yield return new WaitForSeconds(0.5f);
            TalkNext();
        }
    }

    public void TalkNext()
    {
        index += 1;
        switch (LocalizationSettings.SelectedLocale)
        {
            case var _ when LocalizationSettings.SelectedLocale.Identifier.Code == "ko":
                if (TableManager.inst.dialogueTables[mapCode].datas[select].text_kr.Count <= index)
                {
                    TalkEnd();
                    return;
                }
                break;
            case var _ when LocalizationSettings.SelectedLocale.Identifier.Code == "en":
                if (TableManager.inst.dialogueTables[mapCode].datas[select].text_en.Count <= index)
                {
                    TalkEnd();
                    return;
                }
                break;
        }

        int nameInd = TableManager.inst.dialogueTables[mapCode].datas[select].nameNumber[index];

        if (TableManager.inst.dialogueTables[mapCode].datas[select].nameNumber[index] == -1)
        { nameUI.gameObject.SetActive(false); }
        else 
        { 
            nameUI.gameObject.SetActive(true);
            switch (LocalizationSettings.SelectedLocale)
            {
                case var _ when LocalizationSettings.SelectedLocale.Identifier.Code == "ko":
                    textName.text = textTables.data[0].lang_kr[nameInd];
                    break;
                case var _ when LocalizationSettings.SelectedLocale.Identifier.Code == "en":
                    textName.text = textTables.data[0].lang_en[nameInd];
                    break;
            }
        }

        Talk(select, index);
    }

    public void TalkSkip()
    {
        StopAllCoroutines();
        TalkEnd();
    }

    public void TalkEnd()
    {
        GameManager.Inst.uiManager.PlayCurser.SetActive(true);
        GameManager.Inst.uiManager.TalkCurser.SetActive(false);

        select = 0;
        index = 0;

        if (startTalk != -1)
        {
            startTalk = -1;
        }

        if (isTalkOnly == false)
        {
            GameManager.Inst.uiManager.VPReset();
            dialogue.SetActive(false);
            GameManager.Inst.isTalk = false;
        }

        if (isTutorial) { GameManager.Inst.uiManager.NoticeOpen(0); }

        if (nextEvent != null)
        {
            Debug.Log("Next Event Triggered");
            nextEvent.EventAction(nextEvent);
            return;
        }
        else
        {
            if (isTalkOnly == true)
            {
                return;
            }
        }
    }
}
