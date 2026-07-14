using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class SceneSC : Singleton<SceneSC>
{
    [SerializeField] List<Scene> sceneList;
    private void Start()
    {
        
    }
    public void LoadScene(int sceneOder, bool isLoad)
    {
        switch (sceneOder)
        {
            case 0:
                SceneManager.LoadScene("01_LoadScene");
                break;
            case 1:
                SceneManager.LoadScene("02_MenuScene");
                break;
            case 2:
                SceneManager.LoadScene("04_SkirmishScene");
                break;
        }
    }
}
