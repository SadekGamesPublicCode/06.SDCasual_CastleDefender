using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class OrxSC : MonoBehaviour
{
    [HideInInspector] internal GeneralControlSC genCtr;
    [HideInInspector] internal GamesSceneMN gameCtr;
    [HideInInspector] Animator animCtr;
    [SerializeField] internal Slider hpBar;
    [SerializeField] internal Text hpTxt;

    //Unit Properties
    public int hp; //health point
    internal int atkPoint, unitTypeID;
    internal int ingameAgeLv;
    public sbyte mana; //energy point
    public bool isDead; //detect unit dead
    public bool isAtk;
    [SerializeField] internal int clanID; //0 = null/1 = green/2 = red/3 = pale/4 = black
    internal float moveSpd;
    internal float dmgTakenDelay;
    internal int atkBonus;
    internal OrxSC curColObj01, curColObj02;
    internal CastleSC curContactCastle;
    internal int curGamemode;

    protected virtual void Start() 
    {
        genCtr = GameObject.Find("GeneralControlMN").GetComponent<GeneralControlSC>();
        gameCtr = GameObject.Find("SkirmishMN").GetComponent<GamesSceneMN>();
        animCtr = gameObject.GetComponent<Animator>();
        curGamemode = 2;

        ingameAgeLv = 1;
        atkBonus = 1;
        Invoke(nameof(EnableCollider), 1f);
        dmgTakenDelay = 0;
        isAtk = false;
    }
    protected virtual void Update()
    {
        print("cur state: " + isAtk);
        if (isAtk == false)
        {
            OnMoveForward();
            animCtr.SetBool("isAtk", false);
            
        } else if (isAtk == true)
        {
            OnNormalAtk();
            animCtr.SetBool("isAtk", true);
        }
    }
    public void OnNormalAtk() 
    {
        //Do slashing animation
        //Logic: minus enemy overtime
        //Increase mana each time attack, if fit codition, call OnSpecialAtk() then assit the variable back to 0

        dmgTakenDelay++;
        if (dmgTakenDelay == 50)
        {
            dmgTakenDelay = 0;
            int tempHP;
            tempHP = hp - 5;
            hp = tempHP;
            hpBar.value = hp;
            hpTxt.text = hp.ToString();

            if (hp <= 0)
            {
                OnDead();
            }
            mana++;
        }
    }

    public void OnMoveForward()
    {
        transform.position += Vector3.right * moveSpd * Time.deltaTime;
        if (gameObject.transform.position.x > 6) Destroy(gameObject);
    }

    public void OnDead()
    {
        if (hp <= 0)
        {
            //Do dead anim
            Destroy(gameObject);
        }
    }
    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.gameObject.tag == "Mush")
        {
            isAtk = true;
            if (curColObj01 == null)
            {
                curColObj01 = collision.gameObject.GetComponent<OrxSC>();
            }
            else if (curColObj01 != null)
            {
                curColObj02 = collision.gameObject.GetComponent<OrxSC>();
            }
        }
    }
    private void OnTriggerExit2D(Collider2D collision)
    {
        if (collision.gameObject.tag == "Mush")
        {
            isAtk = false;
            curColObj01 = null;
        }
    }
    private void EnableCollider() => gameObject.GetComponent<Collider2D>().enabled = true;
}
