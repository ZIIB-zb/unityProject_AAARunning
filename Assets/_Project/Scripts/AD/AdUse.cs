
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class AdUse : MonoBehaviour
{
    private float timer = 0f;
    private float interval = 15f;

    void Update()
    {
        timer += Time.deltaTime;
        if (timer >= interval)
        {
            timer = 0f;
           // ChaPing();
        }
    }

    public void YuanShen()
    {
        AdvertisingSystem.ADShowNative();
    }

    public void ChaPing()
    {
        AdvertisingSystem.ADShowPop();
    }

    public void AwardUnLock()
    {
        AdvertisingSystem.ADShowAward("UnLock");
    }
    public void AwardRep()
    {
        AdvertisingSystem.ADShowAward("AddRep");
    }

    public void UnLock()
    {
        
    }
    public void AddRep()
    {
       
    }
}