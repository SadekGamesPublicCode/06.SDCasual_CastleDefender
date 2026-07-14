using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class LoosePanelSC : MonoBehaviour
{
    [HideInInspector] GeneralControlSC genControl;
    void Start()
    {
        genControl = GameObject.Find("GeneralControlMN").GetComponent<GeneralControlSC>();
    }
    public void OnAcceptLoose()
    {
        genControl.OnSendInforAfterBattle(0, 0);
        //genControl.onShowLoose(false);
        genControl.ToHome();
        gameObject.SetActive(false);
    }
    public void OnReplay()
    {
        genControl.OnSendInforAfterBattle(0, 0);
        genControl.ToLevel(true);
        gameObject.SetActive(false);
    }
}
