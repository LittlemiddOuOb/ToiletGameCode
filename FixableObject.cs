using UnityEngine;
using System.Collections;

public class FixableObject : MonoBehaviour
{
    public string needToolID;    
    public GameObject repairResult; 
    public AudioClip fixSound;
    
    public static bool IsPlayingSound = false; // 全域鎖定
    private AudioSource audioSource;

    void Start()
    {
        GameObject manager = GameObject.Find("AudioManager");
        if (manager != null) audioSource = manager.GetComponent<AudioSource>();
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        ToolItem tool = other.GetComponent<ToolItem>();
        
        // 沒在播音效且工具正確才觸發
        if (tool != null && tool.toolID == needToolID && !IsPlayingSound)
        {
            StartCoroutine(FixSequence());
        }
    }

    IEnumerator FixSequence()
    {
        IsPlayingSound = true;

        if (audioSource != null && fixSound != null)
        {
            audioSource.PlayOneShot(fixSound);
            if (repairResult != null) repairResult.SetActive(true);
            
            // 隱藏自己
            GetComponent<SpriteRenderer>().enabled = false;
            GetComponent<Collider2D>().enabled = false;

            yield return new WaitForSeconds(fixSound.length);
        }

        IsPlayingSound = false;
        
        // 通知管理員檢查是否全數清完
        FindAnyObjectByType<CleanupManager>()?.ObjectCleared();
        
        gameObject.SetActive(false);
    }
}