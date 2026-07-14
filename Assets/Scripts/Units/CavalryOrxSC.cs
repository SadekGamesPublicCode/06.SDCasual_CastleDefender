using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CavalryOrxSC : OrxSC
{
    int baseHP, baseAtk;

    protected override void Start()
    {
        base.Start();
        baseHP = 80;
        mana = 0;
        moveSpd = 4f;
        baseAtk = 15;
        unitTypeID = 3;
        OnAssignStats();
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
