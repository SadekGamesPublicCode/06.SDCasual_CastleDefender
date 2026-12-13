using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class PlayerInforSC : MonoBehaviour
{
    [SerializeField] Text pName, pTotalBattle, pTotalMoney, pClanName, pStoryLevel;
    [HideInInspector] DataSC data;
    private void Awake()
    {
        data = GameObject.Find("GeneralControlMN").GetComponent<DataSC>();
    }
    private void OnEnable()
    {
        pName.text = data.pName;
        pTotalMoney.text = data.pTotalScore.ToString();
        pStoryLevel.text = data.pStoryLvl.ToString();
        pTotalBattle.text = data.pBattled.ToString();
        if (data.pClanName == "")
        {
            pClanName.text = "Unknow Clan";
        }
        else pClanName.text = data.pClanName;
    }
    public void OnEditPlayerName()
    {

    }
    public void ClearPlayerPrefs() => data.DataDelete();
    public void OnToAccountManager()
    {

    }
    public void OnUploadPlayerInfor()
    {

    }
}
