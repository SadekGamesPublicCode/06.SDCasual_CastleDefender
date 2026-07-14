using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class WinPanelSC : MonoBehaviour
{
    [HideInInspector] GeneralControlSC genControl;
    int rewardWin;
    void Start()
    {
        genControl = GameObject.Find("GeneralControlMN").GetComponent<GeneralControlSC>();
        rewardWin = 0;
    }
    public void OnAcceptWinNewBattle()
    {
        OnCaculateWin();
        genControl.OnSendInforAfterBattle(rewardWin, 1);
        genControl.ToHome();
        rewardWin = 0;
        gameObject.SetActive(false);
    }
    public void OnAcceptWinToHome()
    {
        OnCaculateWin();
        genControl.OnSendInforAfterBattle(rewardWin, 1);
        genControl.ToLevel(true);
        rewardWin = 0;
        gameObject.SetActive(false);
    }
    private void OnCaculateWin()
    {
        rewardWin = (genControl.currentStory * 10) * genControl.marchDuration;
    }
}
