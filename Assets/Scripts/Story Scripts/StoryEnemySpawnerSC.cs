using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class StoryEnemySpawnerSC : MonoBehaviour
{
    [SerializeField] List<GameObject> enemyToSpawn = new List<GameObject>();
    [SerializeField] List<GameObject> greenOrxToSpawn = new List<GameObject>();
    [SerializeField] List<GameObject> redOrxToSpawn = new List<GameObject>();
    [SerializeField] List<GameObject> ebonyOrxToSpawn = new List<GameObject>();
    [SerializeField] List<GameObject> paleOrxToSpawn = new List<GameObject>();
    [SerializeField] List<GameObject> morpinosToSpawn = new List<GameObject>();
    [HideInInspector] GeneralControlSC genControl;
    private int delayOnSpawn, battleDuration;
    private bool isPause;
    private int curLevel;
    Vector3 spawnPos;
    void Start()
    {
        genControl = GameObject.Find("GeneralControlMN").GetComponent<GeneralControlSC>();
        curLevel = genControl.currentStory; 
        spawnPos.x = gameObject.transform.position.x - 1.75f;
        spawnPos.y = spawnPos.z = 0;
        isPause = true;
        OnSelectEnemyToSpawn();
    }
    private void OnSelectEnemyToSpawn()
    {
        if(curLevel != 0 && curLevel != 17)
        {
            if(curLevel >= 1 && curLevel < 4)
            {
                //Green Orx
                enemyToSpawn[0] = greenOrxToSpawn[0];
                enemyToSpawn[1] = greenOrxToSpawn[1];
                enemyToSpawn[2] = greenOrxToSpawn[0];
                enemyToSpawn[3] = greenOrxToSpawn[1];
            }
            else if(curLevel >= 4 && curLevel < 7)
            {
                //Pale Pale orx
                enemyToSpawn[0] = paleOrxToSpawn[0];
                enemyToSpawn[1] = paleOrxToSpawn[1];
                enemyToSpawn[2] = paleOrxToSpawn[2];
                enemyToSpawn[3] = paleOrxToSpawn[1];
            }
            else if(curLevel >= 7 && curLevel < 10)
            {
                //Ebony orx
                enemyToSpawn[0] = ebonyOrxToSpawn[0];
                enemyToSpawn[1] = ebonyOrxToSpawn[1];
                enemyToSpawn[2] = ebonyOrxToSpawn[2];
                enemyToSpawn[3] = ebonyOrxToSpawn[3];
            }
            else if(curLevel >= 10 && curLevel < 13)
            {
                //Red orx
                enemyToSpawn[0] = redOrxToSpawn[0];
                enemyToSpawn[1] = redOrxToSpawn[1];
                enemyToSpawn[2] = redOrxToSpawn[2];
                enemyToSpawn[3] = redOrxToSpawn[3];
            }
            else if(curLevel >= 13 && curLevel <= 17)
            {
                //Morpinos
                enemyToSpawn[0] = morpinosToSpawn[0];
                enemyToSpawn[1] = morpinosToSpawn[1];
                enemyToSpawn[2] = morpinosToSpawn[2];
                enemyToSpawn[3] = morpinosToSpawn[3];
            }
        }
    }
    private void SpawnOrxStory()
    {
            int tempEnemyToSpawn;
            tempEnemyToSpawn = Random.Range(0, 4);
            Instantiate(enemyToSpawn[tempEnemyToSpawn], spawnPos, Quaternion.identity);
    }
    public void OnPauseSpawnerStory(bool pause)
    {
        isPause = pause;
        if(isPause == true)
        {
            CancelInvoke(nameof(SpawnOrxStory));
        }
        else
        {
            InvokeRepeating(nameof(SpawnOrxStory), 5f, 10f);
        }
    }
    public void IncreaseBattleDuration() { battleDuration++; }
}
