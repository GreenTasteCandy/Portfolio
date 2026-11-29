using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using TMPro;

public class LoadingSystem : MonoBehaviour
{
    //변수 초기화 부분
    public static string nextScene;

    [SerializeField]
    RectTransform progressBar;
    [SerializeField]
    TextMeshProUGUI progressText;

    private void Start()
    {
        StopCoroutine(LoadSceneProgress());
        StartCoroutine(LoadSceneProgress());
    }

    public static void MoveScene(string sceneName)
    {
        nextScene = sceneName;
        SceneManager.LoadScene("Loading");
    }

    //로딩 처리 부분
    IEnumerator LoadSceneProgress()
    {
        yield return null;

        AsyncOperation op = SceneManager.LoadSceneAsync(nextScene);
        op.allowSceneActivation = false;

        float time = 0f;
        float percent = 0f;
        while (!op.isDone)
        {
            yield return null;
            time += Time.deltaTime;

            if (percent >= 90f)
            {
                percent = Mathf.Lerp(percent, 100f, time);

                if (percent >= 100f)
                { 
                    op.allowSceneActivation = true; 
                }

            }
            else
            {
                percent = Mathf.Lerp(percent, op.progress * 100f, time);
                if (percent >= 90f)
                    time = 0f;
            }

            progressText.text = ((int)percent).ToString() + "%";

        }

    }
}