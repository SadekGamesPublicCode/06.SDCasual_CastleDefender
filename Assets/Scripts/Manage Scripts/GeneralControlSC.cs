using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
public class GeneralControlSC : Singleton<GeneralControlSC>
{
    [SerializeField] SceneSC sceneCtr;
    [HideInInspector] DataSC data;
    [HideInInspector] SoundSC soundCtr;
    [SerializeField] GameObject loosePnl, missionPassedPnl, settingPnl, ratingPnl;

    //System variables
    [HideInInspector] public string today;
    [HideInInspector] public int deviceMode, gamemodeControl;
    [HideInInspector] public int playerClanIDSkirmish; //For skirmish
    [HideInInspector] public int playerClanIDArcade; //For Arcade

    [HideInInspector] public string playerClanName; //For story
    [HideInInspector] public string playerChefName; //For story
    [HideInInspector] public int marchDuration;

    [HideInInspector] AdsMN adsMN;
    [HideInInspector] GamesSceneMN skirmishMN;

    #region Story variables
    public int currentStory;
    #endregion

    #region Internal Variables
    private int ratePanelTimeCount;
    #endregion
    public int gameMode;
    private int interAdsCount, rewardAdsCount, targetInterAdsCount, targetRewardAdsCount;

    void Start()
    {
        sceneCtr = GameObject.Find("GeneralControlMN").GetComponent<SceneSC>();
        data = GameObject.Find("GeneralControlMN").GetComponent<DataSC>();
        soundCtr = GameObject.Find("GeneralControlMN").GetComponent<SoundSC>();
        adsMN = GameObject.Find("AdsMN").GetComponent<AdsMN>();
        gamemodeControl = 0;

        int tempDateTime;
        tempDateTime = DateTime.Today.Day;
        today = tempDateTime.ToString();

        ratePanelTimeCount = 0;
        playerClanIDSkirmish = -1;
        playerClanIDArcade = -1;

        marchDuration = 0;

        interAdsCount = 0;
        rewardAdsCount = 0;
        targetInterAdsCount = 3;
        targetRewardAdsCount = 2;

        OnGetStoryPlayerInfor();
        OnUnShowAll();
        Invoke(nameof(AssistAdsMn), 10f);
        Invoke(nameof(OnShowRatePanel), 1000f);
    }
    private void SyncPlayerInfo()
    {
        //this block will stream player infor to server which save for whole Universe Payer infors
        //Run automatically every 5 minutes, check local if change before update
    }

    #region Skirmish handler
    public void SetingPlayerclanSkirmish(int clanValue)
    {
        playerClanIDSkirmish = clanValue;
        gamemodeControl = 2;
        
    }
    #endregion

    #region Arcade hander
    public void SettingPlayerClanArcade(int clanValue)
    {
        playerClanIDArcade = clanValue;
        gamemodeControl = 3;
    }
    #endregion

    #region Stroy Handler
    public void SetingPlayerclanStory(int clanValue, string clanName, string chefName)
    {
        playerChefName = chefName;
        playerClanName = clanName;
        gamemodeControl = 1;

        data.UpdateClanName(clanName);
        data.UpdatePlayerName(chefName);
    }
    public void OnGetStoryPlayerInfor()
    {
        currentStory = data.pStoryLvl;
        playerClanName = data.pClanName;
        playerChefName = data.pName;
    }
    public void OnChangeScene(int order)
    {
        sceneCtr.LoadScene(order, true);
        if(order == 1)
        {
            soundCtr.OnAjustTheme();
            gameMode = order;
        }
    }
    #endregion

    #region Handle panel visibles
    private void OnUnShowAll()
    {
        onShowLoose(false);
        OnShowMissionPassed(false, 0);
        OnShowPause(false);
        OnShowRating(false);
    }
    public void onShowLoose(bool isShow)
    {
        loosePnl.gameObject.SetActive(isShow);
    }
    public void OnShowMissionPassed(bool isShow, int duration)
    {
        missionPassedPnl.gameObject.SetActive(isShow);
        marchDuration = duration;
    }
    public void OnShowPause(bool isShow)
    {
        settingPnl.gameObject.SetActive(isShow);
    }
    public void OnShowRating(bool isShow)
    {
        ratingPnl.gameObject.SetActive(isShow);
    }
   
    #endregion

    #region Handle Scoring
    public void OnSendInforAfterBattle(int reward, int winState)
    {
        data.UpdateTotalScore(reward);
        data.UpdateTotalBattle();
        int tempLevel;
        if (winState == 1)
        {
            tempLevel = data.pStoryLvl + 1;
            data.UpdateStoryLv(tempLevel);
        }
    }
    #endregion

    public void OnAssistGameResume()
    {
        skirmishMN.OnResume();
    }
    private void OnShowRatePanel()
    {
        OnShowRating(true);
        ratePanelTimeCount = 0;
    }
    private void AssistAdsMn()
    {
        adsMN = GameObject.Find("AdsMN").GetComponent<AdsMN>();
        if (adsMN == null) { print("adsMN null"); }
    }
    public void ToLevel(bool isReplay)
    {
        gameMode = 2;
        if (isReplay == true)
        {
            rewardAdsCount += 1;
            if (rewardAdsCount >= targetRewardAdsCount)
            {
                adsMN.ShowAds(2);
                OnChangeScene(1);
                rewardAdsCount = 0;
            }
            else if (rewardAdsCount < targetRewardAdsCount)
            {
                OnChangeScene(1);
            }
        }
        else if (isReplay == false)
        {
            OnChangeScene(1);
        }
    }
    public void ToArcade(bool isReplay)
    {
        gameMode = 1;
        if (isReplay == true)
        {
            rewardAdsCount += 1;
            if (rewardAdsCount >= targetRewardAdsCount)
            {
                adsMN.ShowAds(2);
                OnChangeScene(2);
                rewardAdsCount = 0;
            }
            else if (rewardAdsCount < targetRewardAdsCount)
            {
                OnChangeScene(2);
            }
        }
        else if (isReplay == false)
        {
            OnChangeScene(2);
        }
    }
    public void ToHome()
    {
        //update score
        //updtae high level
        gameMode = 0;
        interAdsCount += 1;
        //adsLoadChance = UnityEngine.Random.Range(0, 100);
        if (interAdsCount >= targetInterAdsCount)
        {
            adsMN.ShowAds(1);
            OnChangeScene(1);
            interAdsCount = 0;
        }
        else if (interAdsCount < targetInterAdsCount)
        {
            OnChangeScene(1);
        }

    }
}
