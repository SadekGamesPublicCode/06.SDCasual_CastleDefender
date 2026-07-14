using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class SpecialOrxSC : OrxSC
{
    int baseHP, baseAtk;
    protected override void Start()
    {
        base.Start();
        baseHP = 55;
        moveSpd = 3f;
        baseAtk = 10;
        unitTypeID = 4;
        OnAssignStats();

        hpBar.value = hp;
        hpTxt.text = hp.ToString();
    }
    void Update()
    {
        base.Update();
    }
    private void OnAssignStats()
    {
        hp = baseHP * ingameAgeLv;
        atkPoint = baseAtk * ingameAgeLv * atkBonus;

        hpBar.maxValue = hp;
        hpBar.minValue = 0;

        hpBar.value = hp;
        hpTxt.text = hp.ToString();
    }
}
