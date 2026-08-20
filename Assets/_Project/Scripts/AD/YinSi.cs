using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class YinSi : MonoBehaviour
{
    public void YinSiZC()
    {
        AdvertisingSystem.YinSiZhengCe();
    }

    public void UserAgr()
    {
        AdvertisingSystem.UserAgreement();
    }

    public void Quit()
    {
        AdvertisingSystem.ADShowQuit();
    }

    public void Logout()
    {
        AdvertisingSystem.Logout();
    }
}
