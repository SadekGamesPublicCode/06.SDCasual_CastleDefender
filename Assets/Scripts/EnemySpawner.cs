using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class EnemySpawner : MonoBehaviour
{
    GameObject prefEnemyMelee, prefEnemyBulwark, prefEnemyCavalry, prefEnemyCommado;
    [HideInInspector]GeneralControlSC genControl;
    [SerializeField] List<GameObject> unitEnemyIList = new List<GameObject>();
    private int clanIDEnemy, pClanID;
    private int enemyMoney;
    private int gameMode;
    public int unitSpawnLimitPerWave, unitSpawnCountPerWave;
    private int delayOnSpawn;
    private bool isPause;

    private int battleDuration;

    Vector3 spawnPos;
    void Start()
    {
        genControl = GameObject.Find("GeneralControlMN").GetComponent<GeneralControlSC>();
        gameMode = genControl.gamemodeControl;
        if(gameMode != 3)
        {
            unitSpawnLimitPerWave = 0;
        }
        spawnPos.x = gameObject.transform.position.x - 1.75f;
        spawnPos.y = spawnPos.z = 0;
        isPause = false;
        unitSpawnCountPerWave = 0;
        delayOnSpawn = 8;
        InvokeRepeating(nameof(IncreaseBattleDuration), 0f, 1f);
        InvokeRepeating(nameof(SpawnOrx), 5f, delayOnSpawn);
    }
    private void SpawnOrx() 
    {
        if(isPause == false)
        {
            int tempRandOrx;
            if (battleDuration <= 50)
            {
                Instantiate(unitEnemyIList[0], spawnPos, Quaternion.identity);
            }
            else if (battleDuration <= 100)
            {

                tempRandOrx = Random.Range(0, 2);
                switch (tempRandOrx)
                {
                    case 0:
                        Instantiate(unitEnemyIList[0], spawnPos, Quaternion.identity);
                        break;
                    case 1:
                        Instantiate(unitEnemyIList[1], spawnPos, Quaternion.identity);
                        break;
                }
            }
            else if (battleDuration <= 200)
            {
                tempRandOrx = Random.Range(0, 2);
                switch (tempRandOrx)
                {
                    case 0:
                        Instantiate(unitEnemyIList[0], spawnPos, Quaternion.identity);
                        break;
                    case 1:
                        Instantiate(unitEnemyIList[1], spawnPos, Quaternion.identity);
                        break;
                    case 2:
                        Instantiate(unitEnemyIList[2], new Vector3(spawnPos.x - 0.25f, spawnPos.y, spawnPos.z), Quaternion.identity);
                        break;
                }
            }
            else if (battleDuration > 200)
            {
                tempRandOrx = Random.Range(0, 4);
                switch (tempRandOrx)
                {
                    case 0:
                        Instantiate(unitEnemyIList[0], spawnPos, Quaternion.identity);
                        break;
                    case 1:
                        Instantiate(unitEnemyIList[1], spawnPos, Quaternion.identity);
                        break;
                    case 2:
                        Instantiate(unitEnemyIList[2], new Vector3(spawnPos.x - 0.25f, spawnPos.y, spawnPos.z), Quaternion.identity);
                        break;
                    case 3:
                        Instantiate(unitEnemyIList[3], spawnPos, Quaternion.identity);
                        break;
                }
            }
        }
    }
    public void OnPauseSpawner(bool pause) => isPause = pause;
    public void OnCaculateWaveLimit(int value)
    {
        unitSpawnLimitPerWave = (value * 10);
        unitSpawnCountPerWave = 0;
        if(value < 10)
        {
            //Only spawn melee
        }
    }
    private void IncreaseBattleDuration() { battleDuration++; }
}
