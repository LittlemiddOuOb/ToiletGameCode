using UnityEngine;

public class CleanupManager : MonoBehaviour
{
    public int totalObjects; 
    private int clearedCount = 0;
    public GameObject winEffect; // 最終全乾淨的效果圖
    public GameObject windowSettings; // 可選：掛載視窗設定

    void Awake()
    {
        // 強制小視窗模式 (800x600)
        Screen.SetResolution(800, 600, FullScreenMode.Windowed);
    }

    public void ObjectCleared()
    {
        clearedCount++;
        if (clearedCount >= totalObjects)
        {
            ShowWinEffect();
        }
    }

    void ShowWinEffect()
    {
        if (winEffect != null) winEffect.SetActive(true);
        Debug.Log("馬桶亮晶晶！遊戲結束。");
    }
}