using UnityEngine;

/// <summary>
/// プレイヤーの攻撃ターンを管理する   
/// </summary>
public class PlayerAttackManager : MonoBehaviour
{
    [SerializeField] private bool isPlayerAttack;

    private bool isAttackStart;

    private PlayerUseCard playerUseCard;

    private CardManager cardManager;

    private TurnManager turnManager;

    private AnimatorStateInfo animator;


    private float ATTACK_START_TIME = 1.0f;

    [SerializeField] private float attackStartTime;

    [SerializeField] private int cardCount;




    void Start()
    {
        playerUseCard = FindAnyObjectByType<PlayerUseCard>();
        cardManager = FindAnyObjectByType<CardManager>();
        turnManager = FindAnyObjectByType<TurnManager>();
        animator = GetComponent<Animator>().GetCurrentAnimatorStateInfo(0);
        attackStartTime = ATTACK_START_TIME;
        isPlayerAttack = false;
        isAttackStart = false;
    }

    
    void Update()
    {
        if (isAttackStart&&isPlayerAttack)
        {
            cardCount = cardManager.GetUseCardCount();

            if (cardCount>0)
            {
                attackStartTime -= Time.deltaTime;
                if (attackStartTime <= 0.0f)
                {
                    playerUseCard.UseCard();
                    attackStartTime = ATTACK_START_TIME;
                    cardCount--;
                }
            }
            else
            {
                isPlayerAttack = false;
                isAttackStart = false;
                playerUseCard.ResetCombo();
                cardCount = 0;
            }

        }

        
        if (turnManager.GetCurrentTurn() == TurnManager.TURN_TYPE.ENEMY_TURN && !isPlayerAttack)
        {
            isPlayerAttack = true;
        }
    }

    public bool GetIsPlayerAttack()
    {
        return isPlayerAttack;
    }

    public void OnButtonPush()
    {
        if(isPlayerAttack)
        {
            isAttackStart = true;
        }

        

    }

}
