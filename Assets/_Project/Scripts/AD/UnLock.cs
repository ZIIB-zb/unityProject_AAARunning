using UnityEngine;
using UnityEngine.UI;
using System.Collections.Generic;

public class UnLock : MonoBehaviour
{
    public Button btn1;
    public Button btn2;
    public Button btn3;

    void Start()
    {
        string key1 = "Hide1";
        string key2 = "Hide2";
        string key3 = "Hide3";
        if (PlayerPrefs.GetInt(key1, 0) == 1)
        {
            btn1.gameObject.SetActive(false);
        }
        if (PlayerPrefs.GetInt(key2, 0) == 1)
        {
            btn2.gameObject.SetActive(false);
        }
        if (PlayerPrefs.GetInt(key3, 0) == 1)
        {
            btn3.gameObject.SetActive(false);
        }
        btn1.onClick.AddListener(() => AwardUnLock1());
        btn2.onClick.AddListener(() => AwardUnLock2());
        btn3.onClick.AddListener(() => AwardUnLock3());
    }

    void HideButton(Button btn)
    {
        string key = "Hide_" + btn.GetInstanceID();
        PlayerPrefs.SetInt(key, 1);
        PlayerPrefs.Save();
        btn.gameObject.SetActive(false);
    }

    public void AwardUnLock1()
    {
        AdvertisingSystem.ADShowAward("UnLock1");
    }

    public void AwardUnLock2()
    {
        AdvertisingSystem.ADShowAward("UnLock2");
    }

    public void AwardUnLock3()
    {
        AdvertisingSystem.ADShowAward("UnLock3");
    }

    public void UnLock1()
    {
        string key1 = "Hide1";
        PlayerPrefs.SetInt(key1, 1);
        PlayerPrefs.Save();
        btn1.gameObject.SetActive(false);
    }
    public void UnLock2()
    {
        string key2 = "Hide2";
        PlayerPrefs.SetInt(key2, 1);
        PlayerPrefs.Save();
        btn2.gameObject.SetActive(false);
    }
    public void UnLock3()
    {
        string key3 = "Hide3";
        PlayerPrefs.SetInt(key3, 1);
        PlayerPrefs.Save();
        btn3.gameObject.SetActive(false);
    }
}