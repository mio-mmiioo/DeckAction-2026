using UnityEngine;

/// <summary>
/// 敵がプレイヤーの方向を向くためのスクリプト
/// </summary>
public class EnemyCheckFlipX : MonoBehaviour
{
    [Tooltip("デフォルトが右向きの場合trueを設定してください")]
    [SerializeField] private bool isRight = false;

    private Transform enemy;
    private Transform player;
    private SpriteRenderer sr;

    void Start()
    {
        enemy = GetComponent<Transform>();
        player = GameObject.Find("Player").GetComponent<Transform>();
        sr = GetComponent<SpriteRenderer>();
    }

    void Update()
    {
        if (player.position.x > enemy.position.x)
        {
            sr.flipX = true;
        }
        else
        {
            sr.flipX = false;
        }
        if (isRight == true)
        {
            sr.flipX = !sr.flipX;
        }
    }
}
