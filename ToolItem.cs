using UnityEngine;

public class ToolItem : MonoBehaviour
{
    private bool isDragging = false;
    private Collider2D myCollider;
    public string toolID; 

    void Start()
    {
        myCollider = GetComponent<Collider2D>();
        if (Camera.main == null) Debug.LogError("請將攝影機的 Tag 設定為 MainCamera");
    }

    void Update()
    {
        // 偵測點擊
        if (Input.GetMouseButtonDown(0))
        {
            Vector3 mousePos = Camera.main.ScreenToWorldPoint(Input.mousePosition);
            if (myCollider == Physics2D.OverlapPoint((Vector2)mousePos))
            {
                isDragging = true;
            }
        }

        // 放開滑鼠
        if (Input.GetMouseButtonUp(0)) isDragging = false;

        // 拖拽移動
        if (isDragging)
        {
            Vector3 mousePos = Camera.main.ScreenToWorldPoint(Input.mousePosition);
            transform.position = new Vector3(mousePos.x, mousePos.y, 0);
        }
    }
}