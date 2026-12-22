using UnityEngine;

public class PlayerEffect : MonoBehaviour
{
    Animator p;
    [SerializeField] private GameObject swordEffectPrefab; // 斬撃プレハブ
    [SerializeField] private GameObject magicEffectPrefab; // 魔術プレハブ
    [SerializeField] private Vector3 effectOffset = new Vector3(1.0f, -0.3f, 0f); // プレイヤー中心からのズレ

    [SerializeField] private Vector3 playerAttackPos;
    [SerializeField] private Vector3 playerMagicPos;
    [SerializeField] private Vector3 playerDefaultPos;

    [SerializeField] private float attackDistance;
    [SerializeField] private float magicDistance;


    Transform playerTransform;
    Transform bossTransform;

    void Start()
    {
        attackDistance = 2;
        magicDistance = 10;

        playerTransform = GetComponent<Transform>();
        playerDefaultPos = new Vector3(5.67f, -3.0f, 0);

       

    }


    void Update()
    {
        if (!bossTransform)
        {
            bossTransform = FindAnyObjectByType<WaveManager>().GetWaveBoss().GetComponent<Transform>();
        }

        // Kキーを押したらエフェクトを出す
        if (Input.GetKeyDown(KeyCode.K))
        {
            p = GetComponent<Animator>();
            p.SetTrigger("Attack");
            //SpawnSwordEffect();
        }
    }

    public void SpawnSwordEffect()
    {
        SetScale();

        float direction = transform.localScale.x >= 0 ? 1f : -1f;

        //playerAttackPos = new Vector3(bossTransform.position.x - attackDistance, playerDefaultPos.y, playerDefaultPos.z); ;
        //playerTransform.position = playerAttackPos;

        // 出現位置の計算
        Vector3 spawnPos = transform.position + new Vector3(effectOffset.x * direction, effectOffset.y, 0f);

        // エフェクト生成
        GameObject effect = Instantiate(swordEffectPrefab, spawnPos, Quaternion.identity);

        // 左向きの場合はエフェクトの左右も反転
        if (direction < 0)
        {
            Vector3 scale = effect.transform.localScale;
            scale.x *= -1f;
            effect.transform.localScale = scale;
        }

        // 0.3秒後に自動削除（アニメーションの長さに合わせて調整）
        Destroy(effect, 0.31f);
    }

    public void SpawnMagicEffect()
    {
        SetScale();


        float direction = transform.localScale.x >= 0 ? 1f : -1f;


        playerMagicPos = new Vector3(bossTransform.position.x - magicDistance, playerDefaultPos.y, playerDefaultPos.z); ;
        playerTransform.position = playerMagicPos;

        // 出現位置の計算
        Vector3 spawnPos = transform.position + new Vector3(effectOffset.x * direction, effectOffset.y, 0f);

        // エフェクト生成
        GameObject effect = Instantiate(magicEffectPrefab, spawnPos, Quaternion.identity);

        // 左向きの場合はエフェクトの左右も反転
        if (direction < 0)
        {
            Vector3 scale = effect.transform.localScale;
            scale.x *= -1f;
            effect.transform.localScale = scale;
        }
    }

    public void SetDefaultPos()
    {
        SetScale();


        playerTransform.position = playerDefaultPos;
    }
   
    private void SetScale()
    {
        Vector3 scale = playerTransform.localScale;
        scale.x = Mathf.Abs(scale.x);

        playerTransform.localScale = scale;
    }

}
