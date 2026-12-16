using UnityEngine;

/// <summary>
/// アイテムを出したい床にセットする
/// </summary>
public class ItemCreator : MonoBehaviour
{
    private BoxCollider2D collider;

    private Vector3 itemPos;// アイテムを生成する場所


    void Start()
    {
        collider = GetComponent<BoxCollider2D>();
    }

    void Update()
    {
        
    }

    /// <summary>
    /// 床全体を対象とする生成
    /// </summary>
    private void SetItemOver()
    {

    }

    /// <summary>
    /// 一か所からのみアイテムを出す
    /// </summary>
    private void SetItemPosition()
    {

    }

    private void SetPos(Vector3 pos)
    {
        itemPos = pos;
    }
}
