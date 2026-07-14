using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
public class CastleSC : MonoBehaviour
{
    [HideInInspector] internal GamesSceneMN gameCtr;

    [HideInInspector] internal GeneralControlSC genCtr;

    [SerializeField] internal Slider hpBar;
    internal int curGamemode;
    internal float dmgTakenDelay;
    internal float baseCastleHP, castleHP;
    internal bool isContact;
    internal int clanID;
    internal int curAge;
    internal OrxSC curColObj01;
    internal virtual void Start()
    {
        genCtr = GameObject.Find("GeneralControlMN").GetComponent<GeneralControlSC>();

        if (genCtr.gamemodeControl == 1)
        {
            //Story
            gameCtr = GameObject.Find("SkirmishMN").GetComponent<GamesSceneMN>();
            curGamemode = 1;
        }

        baseCastleHP = 100;

        curAge = 1;
        SettingCastleHP();
    }
    internal virtual void Update()
    {
        if (isContact == true)
        {
            OnNormalAtk();
        }
    }
    internal void OnNormalAtk()
    {
        //Do slashing animation
        //Logic: minus enemy overtime
        //Increase mana each time attack, if fit codition, call OnSpecialAtk() then assit the variable back to 0
        dmgTakenDelay++;
        if (dmgTakenDelay == 100)
        {
            dmgTakenDelay = 0;
            castleHP -= curColObj01.atkPoint;
            hpBar.value = castleHP;
        }
    }
    internal void OnTriggerEnter2D(Collider2D collision)
    {
        if(collision.gameObject.tag == "MushA" || collision.gameObject.tag == "MushB" || collision.gameObject.tag == "MushC" || collision.gameObject.tag == "MushD")
        {
            isContact = true;
            curColObj01 = collision.gameObject.GetComponent<OrxSC>();
        }
    }
    internal void OnTriggerExit2D(Collider2D collision)
    {
        if (collision.gameObject.tag == "MushA" || collision.gameObject.tag == "MushB" || collision.gameObject.tag == "MushC" || collision.gameObject.tag == "MushD")
        {
            isContact = false;
            curColObj01 = null;
        }
    }

    public void SettingCastleHP()
    {        
        castleHP = baseCastleHP * curAge;
        hpBar.maxValue = castleHP;
        hpBar.minValue = 0;
        hpBar.value = castleHP;
    }
}
