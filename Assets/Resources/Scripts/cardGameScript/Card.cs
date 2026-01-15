using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UIElements;
using System;

public class Card: MonoBehaviour
{
    public CardState cardState;
    public CardPattern cardPattern;

    public GameManager gameManager;

    void Start()
    {
        gameManager = GameObject.Find("GameManager").GetComponent<GameManager>();
    }


    private void OnMouseUp() 
    {
        if (cardState.Equals(CardState.已翻牌))
        {
            return;
        }
        if (gameManager.ReadyToCompareCard)
        {
            return;
        }
        OpenCard();
    }


    public void OpenCard() //Done!
    {
        transform.GetChild(2).gameObject.SetActive(false);
        transform.eulerAngles = new Vector3(0, 180, 0);
        cardState = CardState.已翻牌;
        transform.position = new Vector3(transform.position.x, transform.position.y,0);

        gameManager.AddCardInComparison(this);
        gameManager.CompareCardInList();
    }

}



    public enum  CardState
    {
        未翻牌, 已翻牌, 配對成功
    }

    public enum CardPattern
    {
        one ,two, three, four, five, six, seven, eight, nine, ten
    }