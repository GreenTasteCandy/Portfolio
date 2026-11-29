using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using DG.Tweening;
using UnityEngine.UI;
using TMPro;

/// <summary>
/// CardDOT는 DOTWEEN을 사용하여 카드의 효과를 작동시키는 클래스 입니다.
/// </summary>
public class CardDOT : MonoBehaviour
{
    public GameObject cardFrame;
    public Material[] rankMat;

    public Image icon;
    public GameObject notice;

    public Sprite cardBack;
    public Sprite cardFront;

    public ParticleSystem particle;

    /// <summary>
    /// 카드를 뒤집는 메소드 입니다. 실제론 코루틴으로 작동되나 외부 참조를 위해 메소드 화 하였음.
    /// </summary>
    /// <param name="card"> 뒤집으려는 카드 </param>
    /// <param name="isReverse"> 카드를 열 건지(false), 다시 엎을건지(true) </param>
    /// <param name="num"> 현재 뒤집으려는 카드의 실제 덱의 번호 </param>
    public void FlipCards(Card card, bool isReverse, int num, int fieldNum)
    {
        StartCoroutine(FlipCard(card, isReverse, num, fieldNum));
    }

    /// <summary>
    /// 카드를 뒤집는 효과의 코루틴
    /// </summary>
    /// <param name="card"> 뒤집으려는 카드 </param>
    /// <param name="isReverse"> 카드를 열 건지(false), 다시 엎을건지(true) </param>
    /// <param name="num"> 현재 뒤집으려는 카드의 실제 덱의 번호 </param>
    /// <returns></returns>
    IEnumerator FlipCard(Card card, bool isReverse, int num, int fieldNum)
    {
        if (isReverse == false)
        {
            GetComponent<CardSystem>().StartCard(num, fieldNum);
        }
        else
        {
            GetComponent<CardSystem>().EndCard();
        }


        Vector3 flip = Vector3.zero;
        if (isReverse)
            flip = new Vector3(0, 180, 0);

        RectTransform rectTransform = GetComponent<RectTransform>();
        Image image = GetComponent<Image>();

        Tween tween = rectTransform.DORotate(new Vector3(0, 90, 0), 0.15f);
        yield return new WaitForSeconds(0.15f);

        icon.sprite = card.sprite;

        if (isReverse)
            image.sprite = cardBack;
        else
            image.sprite = cardFront;

        notice.SetActive(isReverse == false);

        if (isReverse == false)
        {
            cardFrame.SetActive(true);

            Image[] images = cardFrame.GetComponentsInChildren<Image>();
            for (int i = 0; i < images.Length; i++)
            {
                images[i].material = rankMat[(int)card.rank];
            }
        }
        else
        {
            cardFrame.SetActive(false);
        }

        tween = rectTransform.DORotate(flip, 0.15f);
        yield return new WaitForSeconds(0.15f);

        if (num == -100)
        {
            yield return null;

            for (int i = 0; i < 3; i++)
            {
                if (GameManager.Instance.playerDeck.fieldCard[fieldNum].skillNum[i] != 0)
                {
                    GetComponent<CardSystem>().isActive = false;

                    yield return null;

                    GetComponent<CardSystem>().ActiveSkill(GameManager.Instance.playerDeck.fieldCard[fieldNum].skillNum[i]);
                }
            }

            GameManager.Instance.playerDeck.activeCard += 1;
            GameManager.Instance.playerDeck.ReadyBattle();
        }

        tween.Kill();
    }

}
