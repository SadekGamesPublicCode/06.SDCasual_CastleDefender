using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class DataSC : MonoBehaviour
{
    [HideInInspector] PlayerInforSC infor;
    public string deviceID;
    public bool isFirstPlay;

    //Player's data variables
    public string pName, pClanName;
    public int pTotalScore, pStoryLvl, pGems;
    public int pBattled, pBattleWin, pLongestPlaytime, pHighestArcadeWave, pHighestUnitBought, pHighestEnemyKilled;
    public int pSFX, pTheme;
    public int pAllowClaimDaily, pDailyStreak;
    public string pLastDailyClaim;
    private void Awake()
    {
        DontDestroyOnLoad(this);
        //PlayerPrefs.DeleteAll();
        SettingStart();
    }

    #region Local Handle
    private void SettingStart()
    {
        deviceID = SystemInfo.deviceUniqueIdentifier;
        if (CheckFirstPlay() == true)
        {
            SetNewPlayer();
        }
        else if (CheckFirstPlay() == false)
        {
            LoadOldPlayer();
        }
        infor = GameObject.Find("GeneralControlMN").GetComponent<PlayerInforSC>();
    }

    #endregion

    #region Player Data Handle
    private void SetNewPlayer()
    {
        Debug.Log("in new layer");
        string subStringID = deviceID.Substring(8, 12).ToString();
        string nameFistPlay = "Guest" + subStringID;
        PlayerPrefs.SetInt("HasPlayed", 1);
        PlayerPrefs.SetString("PlayerName", nameFistPlay);

        PlayerPrefs.SetInt("Highscore", 0); //For total overview, leaderboard
        PlayerPrefs.SetInt("Totalscore", 0); //Actual player in-game currency
        PlayerPrefs.SetInt("TotalGems", 0); //Player's PIA currency

        PlayerPrefs.SetInt("soundState", 1);
        PlayerPrefs.SetInt("sfxState", 1);

        //Patrol Reward
        PlayerPrefs.SetInt("AllowClaimDaily", 0);
        PlayerPrefs.SetString("LastPatrolDailyTime", "");
        PlayerPrefs.SetInt("PatrolDailyStreak", 0);

        //Gameplay
        PlayerPrefs.SetInt("TotalBattleFight", 0);
        PlayerPrefs.SetInt("TotalBattleWin", 0);
        PlayerPrefs.SetInt("LongestMatch", 0);
        PlayerPrefs.SetInt("HigestArcadeWave", 0);
        PlayerPrefs.SetInt("HighestUnitBought", 0);
        PlayerPrefs.SetInt("HighestEnemyKilled", 0);

        PlayerPrefs.SetInt("CurrentStoryLevel", 1);

        Invoke("LoadOldPlayer", 3f); //De tam thoi
    }
    private void LoadOldPlayer()
    {
        pName = PlayerPrefs.GetString("PlayerName");
        pTotalScore = PlayerPrefs.GetInt("Totalscore");
        pGems = PlayerPrefs.GetInt("TotalGems");
        pTheme = PlayerPrefs.GetInt("soundState");
        pSFX = PlayerPrefs.GetInt("sfxState");

        //Patrol Reward
        pLastDailyClaim = PlayerPrefs.GetString("LastPatrolDailyTime");
        pAllowClaimDaily = PlayerPrefs.GetInt("AllowClaimDaily");
        pDailyStreak = PlayerPrefs.GetInt("PatrolDailyStreak");

        //Gameplay
        pClanName = PlayerPrefs.GetString("ClanName");
        pBattled = PlayerPrefs.GetInt("TotalBattleFight");
        pStoryLvl = PlayerPrefs.GetInt("CurrentStoryLevel");
        pBattleWin = PlayerPrefs.GetInt("TotalBattleWin");
        pLongestPlaytime = PlayerPrefs.GetInt("LongestMatch");
        pHighestArcadeWave = PlayerPrefs.GetInt("HigestArcadeWave");
        pHighestUnitBought = PlayerPrefs.GetInt("HighestUnitBought");
        pHighestEnemyKilled = PlayerPrefs.GetInt("HighestEnemyKilled");
    }
    public void DataDelete()
    {
        PlayerPrefs.DeleteAll();
        SetNewPlayer();
        //infor.GetPlayerData();
    }
    public void UploadPlayerData()
    {
        //Sent core data to Server
    }
    #endregion

    #region Data Update
    public void UpdatePlayerName(string name)
    {
        PlayerPrefs.SetString("PlayerName", name);
        pName = PlayerPrefs.GetString("PlayerName");
    }
    public void UpdateTotalBattle()
    {
        int tempBattleTotal;
        tempBattleTotal = pBattled++;
        PlayerPrefs.SetInt("TotalBattleFight", tempBattleTotal);
        pBattled = PlayerPrefs.GetInt("TotalBattleFight");
    }
    public void UpdateStoryLv(int curStoryLv)
    {
        PlayerPrefs.SetInt("CurrentStoryLevel", curStoryLv);
        pStoryLvl = PlayerPrefs.GetInt("CurrentStoryLevel");
    }
    public void UpdateTotalScore(int currencyToPlus)
    {
        int tempTotalScore;
        tempTotalScore = pTotalScore + currencyToPlus;
        PlayerPrefs.SetInt("Totalscore", tempTotalScore);
        pTotalScore = PlayerPrefs.GetInt("Totalscore");
    }

    public void UpdateSoundState(int type, int value)
    {
        switch (type)
        {
            case 0:
                //Theme
                PlayerPrefs.SetInt("soundState", value);
                pTheme = PlayerPrefs.GetInt("soundState");
                break;
                case 1:
                //SFX
                PlayerPrefs.SetInt("sfxState", value);
                pSFX = PlayerPrefs.GetInt("sfxState");
                break;
        }
    }
    public void UpdateTotalGem(int gems)
    {
        PlayerPrefs.SetInt("TotalGems", gems);
        pGems = PlayerPrefs.GetInt("TotalGems");
    }
    public void UpdatePatrolDailyReward(string lastPatrolDaily)
    {
        PlayerPrefs.SetString("LastPatrolDailyTime", lastPatrolDaily);
        pLastDailyClaim = PlayerPrefs.GetString("LastPatrolDailyTime");
    }
    public void UpdateAllowClaimDaily(int state)
    {
        PlayerPrefs.SetInt("AllowClaimDaily", state);
        pAllowClaimDaily = PlayerPrefs.GetInt("AllowClaimDaily");
    }
    public void UpdateStreak(int value)
    {
        PlayerPrefs.SetInt("PatrolDailyStreak", value);
        pDailyStreak = PlayerPrefs.GetInt("PatrolDailyStreak");
    }
    public void UpdateClanName(string a)
    {
        PlayerPrefs.SetString("ClanName", a);
        pClanName = PlayerPrefs.GetString("ClanName");
    }
    public void UpdateBattleWon(int value)
    {
        PlayerPrefs.SetInt("TotalBattleWin", value);
        pBattleWin = PlayerPrefs.GetInt("TotalBattleWin");
    }
    public void UpdateLongestMatch(int value)
    {
        PlayerPrefs.SetInt("LongestMatch", value);
        pLongestPlaytime = PlayerPrefs.GetInt("LongestMatch");
    }
    public void UpdateArcadeWave(int value)
    {
        PlayerPrefs.SetInt("HigestArcadeWave", value);
        pHighestArcadeWave = PlayerPrefs.GetInt("HigestArcadeWave");
    }
    public void UpdateHighestUnitBought(int value)
    {
        PlayerPrefs.SetInt("HighestUnitBought", value);
        pHighestUnitBought = PlayerPrefs.GetInt("HighestUnitBought");
    }
    public void UpdateHighestEnemyKilled(int value)
    {
        PlayerPrefs.SetInt("HighestEnemyKilled", value);
        pHighestEnemyKilled = PlayerPrefs.GetInt("HighestEnemyKilled");
    }
    #endregion

    #region Checking Zone
    private bool CheckFirstPlay()
    {
        //print("FirstPlay: " + PlayerPrefs.GetInt("HasPlayed"));
        if (PlayerPrefs.GetInt("HasPlayed") == 1)
        {
            return isFirstPlay = false;
        }
        else return true;
    }
    #endregion
}
