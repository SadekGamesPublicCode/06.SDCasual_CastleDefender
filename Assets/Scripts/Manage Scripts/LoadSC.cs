using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;

public class LoadSC : MonoBehaviour
{
    [SerializeField] GeneralControlSC genCtr;
    [SerializeField] Text versionTxt, tipTxt;
    [SerializeField] Slider loadSlide;
    private float loadSpd2;
    private int curLoadCOunt;
    void Start()
    {
        versionTxt.text = Application.version;
        curLoadCOunt = 0;
        loadSlide.maxValue = 1;
        loadSlide.minValue = loadSlide.value = 0;
        loadSpd2 = 0;
        StartCoroutine(RunLoadGameLogo());
        InvokeRepeating(nameof(OnUpdateTips), 0f, 3f);
    }

    IEnumerator RunLoadGameLogo()
    {
        loadSpd2 = Random.Range(0.01f, 0.5f);
        loadSlide.value += loadSpd2;
        if (loadSlide.value >= 1)
        {
            StopCoroutine(RunLoadGameLogo());
            SceneManager.LoadScene("02_MenuScene");
        }
        yield return new WaitForSeconds(0.5f);
        StartCoroutine(RunLoadGameLogo());
    }
    void OnUpdateTips()
    {
        curLoadCOunt++;
        switch (curLoadCOunt)
        {
            case 0:
                tipTxt.text = "Loading...";
                break;
            case 1:
                tipTxt.text = "Use your resource correctly";
                break;
            case 2:
                tipTxt.text = "Destroy enemy castle!";
                break;
            case 3:
                tipTxt.text = "Invasion of Mushroom";
                break;
            case 4:
                tipTxt.text = "Loading.";
                break;
            case 5:
                tipTxt.text = "Loading..";
                curLoadCOunt = 0;
                break;
        }
    }
}
