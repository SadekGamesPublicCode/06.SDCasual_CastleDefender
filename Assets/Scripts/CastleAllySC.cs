using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class CastleAllySC : CastleSC
{
    void Start()
    {
        base.Start();
        if(genCtr.gamemodeControl == 1)
        {
            clanID = -1;
        }else        clanID = genCtr.playerClanIDSkirmish;
    }

    private void Update()
    {
        base.Update();
        if (castleHP <= 0)
        {
            if (curGamemode != 1)
            {
                genCtr.onShowLoose(true);
            }
        }
    }
}
