using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class MenuMangerSC : MonoBehaviour
{
    [HideInInspector] GeneralControlSC genControl;
    [HideInInspector] DataSC dataPref;
    [SerializeField] GameObject setingPnl, awardPnl, achievementPnl, shopPnl, creditPnl, promotionPnl, readmePnl, leaderboardPnl, playerInforPnl;

    [SerializeField] Text pCoinTxt, pGemTxt;
    [SerializeField] Text levelText;
    public int gameMode;
    private int pCoin;
    void Start()
    {
        gameMode = 0;
        genControl = GameObject.Find("GeneralControlMN").GetComponent<GeneralControlSC>();
        dataPref = GameObject.Find("GeneralControlMN").GetComponent<DataSC>();
        UpdateUI();
        DisableAllPanels();
        OnSetHomeLevel();
    }

    #region Handle Buttons
    public void OnEnterGame()
    {
        gameMode = 1;
        genControl.gamemodeControl = 1;
        genControl.OnChangeScene(2);
    }
    #endregion

    #region Handle UI texs
    public void UpdateUI()
    {
        pCoinTxt.text = dataPref.pTotalScore.ToString();
        pGemTxt.text = dataPref.pGems.ToString();
    }
    private void DisableAllPanels()
    {
        setingPnl.SetActive(false);
        awardPnl.SetActive(false);
        achievementPnl.SetActive(false);
        shopPnl.SetActive(false);
        creditPnl.SetActive(false);
        promotionPnl.SetActive(false);
        readmePnl.SetActive(false);
        leaderboardPnl.SetActive(false);
        playerInforPnl.SetActive(false);
    }
    private void OnSetHomeLevel()
    {
        levelText.text = "LEVEL " + dataPref.pStoryLvl.ToString();
    }
    #endregion
}
