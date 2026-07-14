using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class AchievementSC : MonoBehaviour
{
    [HideInInspector] DataSC dataCtr;

    //Logic variables
    int curTotalWin, curBattled, curLongestPlaytime, curWithstandEnemyWave, curEnemyKill, curunitBought;
    private void Awake()
    {
        dataCtr = GameObject.Find("GeneralControlMN").GetComponent<DataSC>();
    }
    void Start()
    {
        curTotalWin = dataCtr.pBattleWin;
        curBattled = dataCtr.pBattled;
        curLongestPlaytime = dataCtr.pLongestPlaytime;
        curWithstandEnemyWave = dataCtr.pHighestEnemyKilled;
        curEnemyKill = dataCtr.pHighestEnemyKilled;
        curunitBought = dataCtr.pHighestUnitBought;
    }

    public void OnClaimTotalBattle(int targetValue)
    {
        if(curBattled >= targetValue && IsClaimed() == false)
        {
            OnClaim();
        }
    }
    public void OnClaimWin(int targetValue)
    {
        if (curTotalWin >= targetValue && IsClaimed() == false)
        {
            OnClaim();
        }
    }
    public void OnClaimDuration(int targetValue)
    {
        if (curLongestPlaytime >= targetValue && IsClaimed() == false)
        {
            OnClaim();
        }
    }
    public void OnClaimEnemyWave(int targetValue)
    {
        if (curWithstandEnemyWave >= targetValue && IsClaimed() == false)
        {
            OnClaim();
        }
    }
    public void OnClaimUnitBought(int targetValue)
    {
        if (curunitBought >= targetValue && IsClaimed() == false)
        {
            OnClaim();
        }
    }
    public void OnClaimEnemyKill(int targetValue)
    {
        if (curEnemyKill >= targetValue && IsClaimed() == false)
        {
            OnClaim();
        }
    }

    private void OnClaim()
    {

    }

    private bool IsClaimed()
    {
        return false;
    }
}
