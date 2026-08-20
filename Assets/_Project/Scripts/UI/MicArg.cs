using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class MicArg : MonoBehaviour
{
    public GameObject MicPanel;

    private void Start()
    {
        // 检查是否首次启动，不是首次就不显示
        if (PlayerPrefs.GetInt("FirstLaunch", 0) == 1)
        {
            MicPanel.SetActive(false);
            return;
        }

        // 首次启动，显示面板并记录状态
        MicPanel.SetActive(true);
        PlayerPrefs.SetInt("FirstLaunch", 1);
        PlayerPrefs.Save();
    }

    public void OpenMicPanel()
    {
        MicPanel.SetActive(true);
    }

    public void Arg()
    {
        MicPanel.SetActive(false);
    }

    public void UnArg()
    {
        Application.Quit();
    }
}