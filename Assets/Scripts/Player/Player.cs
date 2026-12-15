using UnityEngine;
using UnityEngine.InputSystem;

public class Player : MonoBehaviour
{
    [Tooltip("プレイヤーの移動速度を設定してください")]
    [SerializeField] private float moveSpeed = 5.0f;

    [Tooltip("プレイヤーのジャンプ力を設定してください")]
    [SerializeField] private float jumpForce = 1.0f; // ジャンプ力

    private Rigidbody2D rb; // Rigidbody2Dの情報を取得するための変数
    private CheckOnGround checkOnGround; // 地面との当たり判定をする
    private CharaHp charaHp; // 体力を管理する
    private CharaSetAttackTurn attackTurn;

    private PlayerUseCard playerUseCard;

    private bool isJump = false; // ジャンプするならtrue
    public bool isFalling = false;
    private bool isRight = true; // 右方向を向いているならtrue

    private float DUSH_TIME = 0.1f;
    //private float dushToIdle;//ダッシュからアイドルに移行するまでの時間

    private Animator playerAnimator;

    private bool isAttack = false; // 攻撃中ならtrue

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        checkOnGround = GetComponent<CheckOnGround>();
        charaHp = GetComponent<CharaHp>();
        attackTurn = GetComponentInParent<CharaSetAttackTurn>();
        playerUseCard = GetComponentInParent<PlayerUseCard>();
        playerAnimator = GetComponent<Animator>();
        playerAnimator.Play("Idle");
        isFalling = false;
        //dushToIdle = DUSH_TIME;
    }

    void Update()
    {
        if (charaHp.GetHP() <= 0)
        {
            return;
        }

        if (attackTurn.GetIsAttackTurn() == true)
        {
            playerAnimator.SetTrigger("Idle");
            return;
        }

        if(Input.GetKeyDown(KeyCode.Z))
         {
            playerAnimator.Play("Magic");
        }

        if (Input.GetKeyDown(KeyCode.X))
        {
            playerAnimator.Play("Attack");
        }


        else
        {
            Walk();
            // ジャンプ
            if (Keyboard.current.spaceKey.wasPressedThisFrame && checkOnGround.onGround == true)
            {
                isJump = true;
            }
        }

        if (isFalling == false)
        {
            if (rb.linearVelocity.y < 0.0f)
            {
                isFalling = true;
                playerAnimator.SetTrigger("Landing");
            }
        }

        // ジャンプアニメーション
        {
            if (checkOnGround.onGround == true)
            {
                //playerAnimator.SetBool("IsJump", false);
                
            }
            else
            {
                //playerAnimator.SetBool("IsJump", true);
            }
        }

        if (!Input.anyKey && checkOnGround.onGround == true)
        {
            //playerAnimator.SetTrigger("Idle");
        }


        //if (!Input.anyKey)
        //{
        //    dushToIdle -= Time.deltaTime;
        //}
        //else
        //{
        //    dushToIdle = DUSH_TIME;
        //}

        //if (dushToIdle < 0)
        //{
        //    playerAnimator.SetBool("IsDush", false);
        //}


    }

    void FixedUpdate()
    {
        Jump();
    }

    /// <summary>
    /// プレイヤーの移動処理
    /// </summary>
    private void Walk()
    {
        float direction = 0.0f; // 進む方向 -1:左, 1:右
        if (Keyboard.current.aKey.isPressed)
        {
            direction = -1.0f;
            isRight = false;
            //if (!isJump && checkOnGround.onGround)
            //    playerAnimator.SetBool("IsDush", true);
            //playerAnimator.SetTrigger("Move");
        }
        if (Keyboard.current.dKey.isPressed)
        {
            direction = 1.0f;
            isRight = true;
            //if (!isJump && checkOnGround.onGround)
            //    playerAnimator.SetBool("IsDush", true);
            //playerAnimator.SetTrigger("Move");
        }
        rb.linearVelocity = new Vector2(direction * moveSpeed, rb.linearVelocity.y);

        // 移動アニメーションをセットする
        float x = Input.GetAxisRaw("Horizontal");
        if (x != 0)
        {
            playerAnimator.SetTrigger("Move");
        }
        else
        {
            playerAnimator.SetTrigger("Idle");
        }

        // 体の向きに関する部分
        Vector3 scale = transform.localScale;
        if (isRight == true)
        {
            scale.x = Mathf.Abs(scale.x);
        }
        else
        {
            scale.x = Mathf.Abs(scale.x) * -1.0f;
        }
        transform.localScale = scale;
    }

    /// <summary>
    /// プレイヤーのジャンプ処理
    /// </summary>
    private void Jump()
    {
        if (isJump == true)
        {
            isJump = false;
            isFalling = false;
            rb.AddForce(Vector2.up * jumpForce, ForceMode2D.Impulse);
            playerAnimator.SetTrigger("Jump");
        }
    }

  
}
