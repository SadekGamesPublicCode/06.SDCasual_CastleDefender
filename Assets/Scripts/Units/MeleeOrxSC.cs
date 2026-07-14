using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class MeleeOrxSC : OrxSC
{
    int baseHP, baseAtk;
    protected override void Start()
    {
        base.Start();
        baseHP = 50;
        mana = 0;
        moveSpd = 2f;
        baseAtk = 5;
        unitTypeID = 1;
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
