using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PausePanelSC : MonoBehaviour
{
    [HideInInspector] GeneralControlSC genControl;
    void Start()
    {
        genControl = GameObject.Find("GeneralControlMN").GetComponent<GeneralControlSC>();
    }

    public void OnResume()
    {
        genControl.OnShowPause(false);
        genControl.OnAssistGameResume();
    }
    public void OnSurrender()
    {
        genControl.ToHome();
        genControl.OnShowPause(false);
    }
}
