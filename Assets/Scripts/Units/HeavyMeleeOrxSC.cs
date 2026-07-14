using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class HeavyMeleeOrxSC : OrxSC
{
    [SerializeField] GameObject weaponToAssign, shieldToAssign;
    int baseHP, baseAtk;
    protected override void Start()
    {
        base.Start();
        baseHP = 100;
        mana = 0;
        moveSpd = 2f;
        baseAtk = 5;
        unitTypeID = 2;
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
