using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class UnitSpawnerSC : MonoBehaviour
{
    [SerializeField] CastleAllySC theCastle;
    [SerializeField] List<GameObject> unitIList = new List<GameObject>(); 
    private int clanID;
    Vector3 spawnPos;
    void Start()
    {
        theCastle = GameObject.Find("OBJ_PlayerSpawner").GetComponent<CastleAllySC>();
        spawnPos.x = gameObject.transform.position.x + 1.75f;
        spawnPos.y = spawnPos.z = 0;
    }

    public void OnSpawnMelee()
    {
        Instantiate(unitIList[0], spawnPos, Quaternion.identity);
    }
    public void OnSpawnBulwark()
    {
        Instantiate(unitIList[1], spawnPos, Quaternion.identity);
    }
    public void OnSpawnCavalry()
    {
        Instantiate(unitIList[2], new Vector3(spawnPos.x +0.25f, spawnPos.y, spawnPos.z), Quaternion.identity);
    }
    public void OnSpawnCommado()
    {
        Instantiate(unitIList[3], spawnPos, Quaternion.identity);
    }
}
