using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class MushroomSC : MonoBehaviour
{
    [SerializeField] GamesSceneMN game;
    internal CastleSC curContactCastle;
    internal OrxSC curColObj01, curColObj02;
    internal float dmgTakenDelay;
    public int hp; //health point

    public bool isContact;

    void Start()
    {
        hp = 100;
        game = GameObject.Find("SkirmishMN").GetComponent<GamesSceneMN>();
    }

    void Update()
    {
        if (isContact == false)
        {
            MoveForward();
        }
        else if (isContact == true)
        {
            if (curContactCastle == null)
            {
                print("in normal atk");
                OnNormalAtk();
            }
        }
    }
    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.gameObject.tag == "Archer" || collision.gameObject.tag == "Knight" || collision.gameObject.tag == "Militia" || collision.gameObject.tag == "Paladin")
        {
            isContact = true;
            if (curColObj01 == null)
            {
                curColObj01 = collision.gameObject.GetComponent<OrxSC>();
            }
            else if (curColObj01 != null)
            {
                curColObj02 = collision.gameObject.GetComponent<OrxSC>();
            }
        }
        else if (collision.gameObject.tag == "Castle")
        {
            isContact = true;
            if (curContactCastle == null)
            {
                curContactCastle = collision.gameObject.GetComponent<CastleSC>();
            }
        }
    }
    private void OnTriggerExit2D(Collider2D collision)
    {
        if (collision.gameObject.tag == "Archer" || collision.gameObject.tag == "Knight" || collision.gameObject.tag == "Militia" || collision.gameObject.tag == "Paladin")
        {
            isContact = false;
            curColObj01 = null;
        }
    }
    void MoveForward() 
    {
        transform.position += Vector3.left * 3f * Time.deltaTime;
    }
    void OnNormalAtk()
    {
        dmgTakenDelay++;
        if (dmgTakenDelay == 50)
        {
            dmgTakenDelay = 0;
            int tempHP;
            tempHP = hp - 10;
            hp = tempHP;
            //hpBar.value = hp;
            //hpTxt.text = hp.ToString();

            if (hp <= 0)
            {
                OnDead();
            }        }
    }
    public void OnDead()
    {
        if (hp <= 0)
        {
            //Do dead anim
            Destroy(gameObject);
            game.curKils += 1;
            game.OnCheckWin();
        }
    }
}
