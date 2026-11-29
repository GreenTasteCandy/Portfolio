using System;
using System.Collections;
using System.Collections.Generic;
using UnityEditor;
using UnityEngine;
using UnityEngine.Networking;

public class TableManager : MonoBehaviour
{
    public static TableManager inst;

    const string TableURL = "https://docs.google.com/spreadsheets/d/1EoYvGhM7lUAsyTpdmN71yF7I-W4Sec7usliyW6LszoY/export?format=tsv&gid=883123734&range=A2:L103";
    const string TableURL2 = "https://docs.google.com/spreadsheets/d/1EoYvGhM7lUAsyTpdmN71yF7I-W4Sec7usliyW6LszoY/export?format=tsv&gid=2025333958&range=A2:L27";
    const string TableURL3 = "https://docs.google.com/spreadsheets/d/1EoYvGhM7lUAsyTpdmN71yF7I-W4Sec7usliyW6LszoY/export?format=tsv&gid=1830830785&range=A2:L162";
    const string TableURL4 = "https://docs.google.com/spreadsheets/d/1EoYvGhM7lUAsyTpdmN71yF7I-W4Sec7usliyW6LszoY/export?format=tsv&gid=38847993&range=A2:L28";

    public List<DialogueTable> dialogueTables;

    public TextAsset[] tables;
    public bool isTest;

    public bool isTableLoaded = false;

    private void Awake()
    {
        inst = this;

        dialogueTables = new List<DialogueTable>();
    }

    public IEnumerator TableLoad()
    {
        if (isTest)
        {
            yield return StartCoroutine(BuildTableLoad());
        }
        else
        {
            if (Application.internetReachability != NetworkReachability.NotReachable)
            {
                yield return StartCoroutine(TestTableLoad());
            }
        }
    }

    IEnumerator TestTableLoad()
    {
        StartCoroutine(DownloadTable(TableURL, 0));
        StartCoroutine(DownloadTable(TableURL2, 1));
        StartCoroutine(DownloadTable(TableURL3, 2));
        StartCoroutine(DownloadTable(TableURL4, 3));

        yield return new WaitForSeconds(1f);

        isTableLoaded = true;
    }

    IEnumerator BuildTableLoad()
    {
        for (int i = 0; i < tables.Length; i++)
        {
            SetTables(tables[i].text, i);
        }
        yield return null;

        isTableLoaded = true;
    }

    IEnumerator DownloadTable(string url, int num)
    {
        UnityWebRequest www = UnityWebRequest.Get(url);

        yield return www.SendWebRequest();
        
        SetTables(www.downloadHandler.text, num);

        yield return null;
    }

    void SetTables(string tsv, int num)
    {
        string[] row = tsv.Split('\n');
        int rowSize = row.Length;
        int columnSize = row[0].Split("\t").Length;

        for (int i = 0; i < rowSize; i++)
        {
            string[] column = row[i].Split("\t");
            ParsingDialogue(column, num);
        }
    }

    void ParsingDialogue(string[] column, int mapCode)
    {
        if (int.Parse(column[0]) == 0)
        {
            dialogueTables.Add(new DialogueTable());
            dialogueTables[^1].datas = new List<Dialogue>();
            dialogueTables[mapCode].datas.Add(new Dialogue());

            dialogueTables[mapCode].datas[^1].background = new List<string>();
            dialogueTables[mapCode].datas[^1].portraitData = new List<PortraitData>();
            dialogueTables[mapCode].datas[^1].talkMode = new List<TalkMode>();
            dialogueTables[mapCode].datas[^1].nameNumber = new List<int>();
            dialogueTables[mapCode].datas[^1].text_kr = new List<string>();
            dialogueTables[mapCode].datas[^1].text_en = new List<string>();
        }

        dialogueTables[mapCode].datas[^1].portraitData.Add(new PortraitData());
        dialogueTables[mapCode].datas[^1].portraitData[^1].portraits = new Sprite[3];
        dialogueTables[mapCode].datas[^1].portraitData[^1].portraitTypes = new PortraitType[3];

        if (column[1] != "") { dialogueTables[mapCode].datas[^1].portraitData[^1].portraits[0] = Resources.Load<Sprite>(column[1]); }
        if (column[2] != "") { dialogueTables[mapCode].datas[^1].portraitData[^1].portraits[1] = Resources.Load<Sprite>(column[2]); }
        if (column[3] != "") { dialogueTables[mapCode].datas[^1].portraitData[^1].portraits[2] = Resources.Load<Sprite>(column[3]); }
        dialogueTables[mapCode].datas[^1].background.Add(column[4]);
        dialogueTables[mapCode].datas[^1].portraitData[^1].portraitTypes[0] = (PortraitType)Enum.Parse(typeof(PortraitType), column[5]);
        dialogueTables[mapCode].datas[^1].portraitData[^1].portraitTypes[1] = (PortraitType)Enum.Parse(typeof(PortraitType), column[6]);
        dialogueTables[mapCode].datas[^1].portraitData[^1].portraitTypes[2] = (PortraitType)Enum.Parse(typeof(PortraitType), column[7]);
        dialogueTables[mapCode].datas[^1].talkMode.Add((TalkMode)Enum.Parse(typeof(TalkMode), column[8]));
        dialogueTables[mapCode].datas[^1].nameNumber.Add(int.Parse(column[9]));
        dialogueTables[mapCode].datas[^1].text_kr.Add(column[10]);
        dialogueTables[mapCode].datas[^1].text_en.Add(column[11]);

    }
}
