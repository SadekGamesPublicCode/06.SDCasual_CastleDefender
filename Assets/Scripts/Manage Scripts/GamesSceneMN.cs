using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class GamesSceneMN : MonoBehaviour
{
    //Prefabs
    [SerializeField] List<OrxSC> units = new List<OrxSC>();
    [SerializeField] List<GameObject> turret = new List<GameObject>();
    [HideInInspector] DataSC dataCtr;
    [HideInInspector] CastleSC allyCastle, enemyCastle;

    //Struct
    [SerializeField] GameObject defStruct, ecoStruct;

    public int targetKills, targetDuration, curKils, marchDuration;

    #region variable Declair
    private bool allowToPlay;
    public int curAgeLevel, gamemode;
    GeneralControlSC genControl;
    UnitSpawnerSC playerSpawner;

    [SerializeField] GameObject fortressHPBar;
    [SerializeField] GameObject panelBottom;
    [SerializeField] GameObject panelControl;
    [SerializeField] GameObject panelStatus;
    [HideInInspector] EnemySpawner enemSpawner;
    [SerializeField] Text coinTxt, upAgePriceTxt, winConditionTxt, curCountTargetTxt;
    #endregion

    #region Gameplay variables
    [HideInInspector] int economyPoint;
    [HideInInspector] int meleePrice, bulwarkPrice, cavalryPrice, commandoPrice, economicStructPrice, defStructPrice, baseUpAgePrice;
    [HideInInspector] int defStructCurrent, economicStructCurrent, structCap;
    [HideInInspector] public int econimocBoost, dmgBoost;
    [HideInInspector] bool isSlot01Occupied, isSlot02Occupied, isSlot03Occupied, isSlot04Occupied;
    #endregion
    void Start()
    {
        genControl = GameObject.Find("GeneralControlMN").GetComponent<GeneralControlSC>();
        dataCtr = GameObject.Find("GeneralControlMN").GetComponent<DataSC>();
        playerSpawner = GameObject.Find("OBJ_PlayerSpawner").GetComponent<UnitSpawnerSC>();
        enemSpawner = GameObject.Find("OBJ_EnemySpawner").GetComponent<EnemySpawner>();
        gamemode = 2;
        curAgeLevel = 1;
        allowToPlay = false;
        //clanID = genControl.playerClanIDSkirmish;

        econimocBoost = 1;
        economyPoint = 0;

        isSlot01Occupied = false;
        isSlot02Occupied = false;
        isSlot03Occupied = false;
        isSlot04Occupied = false;

        meleePrice = 5;
        bulwarkPrice = 10;
        cavalryPrice = 15;
        commandoPrice = 20;
        economicStructPrice = 30;
        defStructPrice = 20;
        baseUpAgePrice = 100;

        defStructCurrent = 0;
        economicStructCurrent = 0;
        structCap = 4;
        dmgBoost = 1;

        print("Player Cur Level: " + dataCtr.pStoryLvl);

        OnOverridePriceUpAge(baseUpAgePrice);
        DecideTarget();
        DisableTurretOnScreen();
        RevealUIs();
        InvokeRepeating(nameof(OnAddCoinFrequently), 0, 1f);
        OnResume();

        //curCountTargetTxt.text = "";
    }
    void Update() { }

    private void RevealUIs()
    {
        panelStatus.gameObject.SetActive(true);
        fortressHPBar.gameObject.SetActive(true);
        panelBottom.gameObject.SetActive(true);
        panelControl.gameObject.SetActive(true);
    }
    private void UnShowUIs()
    {
        //panelStatus.gameObject.SetActive(false);
        fortressHPBar.gameObject.SetActive(false);
        panelBottom.gameObject.SetActive(false);
        panelControl.gameObject.SetActive(false);
    }

    private void DecideTarget()
    {
        int tempOrder = Random.Range(0, 10);
        if (tempOrder > 5)
        {
            //Win by kills, count by wave
            targetKills = dataCtr.pStoryLvl * 10; //10 is wave
            targetDuration = 0;

            winConditionTxt.text = "KILL " + targetKills + " MUSHROOM";
        }
        else if (tempOrder <= 5)
        {
            //Win by survive time
            targetDuration = dataCtr.pStoryLvl * 60; //60 is second
            targetKills = 0;
            winConditionTxt.text = "SURVIVE " + targetDuration + " SEDONDS";
        }
    }
    private void DisableTurretOnScreen()
    {
        for (int i = 0; i <turret.Count; i++)
        {
            turret[i].gameObject.SetActive(false);
        }
    }

    #region Spawn Objects
    public void OnBuildDefendTowerUnit()
    {
        //Show each-by-each turret here
        if (IsAllowBuild() == true)
        {
            if (IsAllowBuy(defStructPrice) == true)
            {
                //Build
                if (isSlot01Occupied == true)
                {
                    if (isSlot02Occupied == true)
                    {
                        if (isSlot03Occupied == true)
                        {
                            if (isSlot04Occupied == true)
                            {
                                //Do nothing
                            }
                            else if (isSlot04Occupied == false)
                            {
                                //Build
                                OnMinusCoinOnBuy(defStructPrice);
                                OnSpawnDefStruct(turret[3].transform.position);
                                defStructCurrent++;
                                isSlot04Occupied = true;
                                dmgBoost = 5;
                            }
                        }
                        else if (isSlot03Occupied == false)
                        {
                            //Build
                            OnMinusCoinOnBuy(defStructPrice);
                            OnSpawnDefStruct(turret[2].transform.position);
                            defStructCurrent++;
                            isSlot03Occupied = true;
                            dmgBoost = 4;

                        }
                    }
                    else if (isSlot02Occupied == false)
                    {
                        //Build
                        OnMinusCoinOnBuy(defStructPrice);
                        OnSpawnDefStruct(turret[1].transform.position);
                        defStructCurrent++;
                        isSlot02Occupied = true;
                        dmgBoost = 3;
               }
                }
                else if (isSlot01Occupied == false)
                {
                    //Build
                    OnMinusCoinOnBuy(defStructPrice);
                    OnSpawnDefStruct(turret[0].transform.position);
                    defStructCurrent++;
                    dmgBoost = 2;
                    isSlot01Occupied = true;
                }
            }
            else
            {

            }
        }
    }
    public void OnBuildCommerceUnit()
    {
        //Check current money
        //Show each-by-each turret here
        if (IsAllowBuild() == true)
        {
            if (IsAllowBuy(economicStructPrice) == true)
            {
                if (isSlot01Occupied == true)
                {
                    if(isSlot02Occupied == true)
                    {
                        if(isSlot03Occupied == true)
                        {
                            if(isSlot04Occupied == true)
                            {
                                //Do nothing
                            }else if(isSlot04Occupied == false)
                            {
                                //Build
                                OnMinusCoinOnBuy(economicStructPrice);
                                OnSpawnEcoStruct(turret[3].transform.position);
                                economicStructCurrent++;
                                econimocBoost = 16;
                                isSlot04Occupied = true;
                            }
                        }else if(isSlot03Occupied == false)
                        {
                            //Build
                            OnMinusCoinOnBuy(economicStructPrice);
                            OnSpawnEcoStruct(turret[3].transform.position);
                            economicStructCurrent++;
                            econimocBoost = 8;
                            isSlot03Occupied = true;
                        }
                    }else if(isSlot02Occupied == false)
                    {
                        //Build
                        OnMinusCoinOnBuy(economicStructPrice);
                        OnSpawnEcoStruct(turret[2].transform.position);
                        economicStructCurrent++;
                        econimocBoost = 4;
                        isSlot02Occupied = true;
                    }
                }else if(isSlot01Occupied == false)
                {
                    //Build
                    OnMinusCoinOnBuy(economicStructPrice);
                    OnSpawnEcoStruct(turret[0].transform.position);
                    economicStructCurrent++;
                    econimocBoost = 2;
                    isSlot01Occupied = true;
                }
            }
        }
    }
    
    private void OnSpawnDefStruct(Vector3 posPos)
    {
        Instantiate(defStruct, posPos, Quaternion.identity);
    }
    private void OnSpawnEcoStruct(Vector3 posPos)
    {
        Instantiate(ecoStruct, posPos, Quaternion.identity);
    }
    public void OnSpawnMeleeUnit()
    {
        if(IsAllowBuy(meleePrice) == true)
        {
            playerSpawner.OnSpawnMelee();
            OnMinusCoinOnBuy(meleePrice);
        }
    }

    public void OnSpawnRangedUnit()
    {
        if (IsAllowBuy(bulwarkPrice) == true)
        {
            playerSpawner.OnSpawnBulwark();
            OnMinusCoinOnBuy(bulwarkPrice);
        }
    }

    public void OnSpawnCavalryUnit()
    {
        if (IsAllowBuy(cavalryPrice) == true)
        {
            playerSpawner.OnSpawnCavalry();
            OnMinusCoinOnBuy(cavalryPrice);
        }
    }

    public void OnSpawnSpecialUnit()
    {
        if (IsAllowBuy(commandoPrice) == true)
        {
            playerSpawner.OnSpawnCommado();
            OnMinusCoinOnBuy(commandoPrice);
        }
    }
    #endregion

    private void OnOverridePriceUpAge(int value) => upAgePriceTxt.text = value.ToString();

    public void OnPause()
    {
        genControl.OnShowPause(true);
        enemSpawner.OnPauseSpawner(false);
        //Set game pause
    }
    public void OnResume()
    {
        enemSpawner.OnPauseSpawner(true);
    }
    public void OnAddCoinFrequently()
    {
        int tempCoin;
        tempCoin = economyPoint++ + econimocBoost;
        economyPoint = tempCoin;
        UpdateCoinText(economyPoint);

        marchDuration++; //Use this for check survive
        OnCheckWin();
    }
    public void OnMinusCoinOnBuy(int cointToMinus)
    {
        int tempCoin;
        tempCoin = economyPoint - cointToMinus;
        economyPoint = tempCoin;
        UpdateCoinText(economyPoint);
    }

    private void UpdateCoinText(int coin) => coinTxt.text = coin.ToString();
    private bool IsAllowBuy(int unitPrice)
    {
        if (unitPrice < economyPoint)
        {
            return true;
        }
        else return false;
    }
    private bool IsAllowBuild()
    {
        int currentBuilding;
        currentBuilding = defStructCurrent + economicStructCurrent;
        if (currentBuilding <= structCap)
        {
            return true;
        }return false;
    }
    public void OnCheckWin()
    {
        if(targetDuration != 0)
        {
            if(targetDuration < marchDuration) {
                genControl.OnShowMissionPassed(true, marchDuration);
            }
        }else if(targetKills != 0)
        {
            if(curKils > targetKills)
            {
                genControl.OnShowMissionPassed(true, marchDuration);
            }
        }
    }
} 
