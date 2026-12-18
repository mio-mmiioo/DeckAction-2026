using UnityEngine;

public class PlayerEffect : MonoBehaviour
{
    Animator p;
    [SerializeField] private GameObject swordEffectPrefab; // 斬撃プレハブ
    [SerializeField] private GameObject magicEffectPrefab; // 魔術プレハブ
    [SerializeField] private Vector3 effectOffset = new Vector3(1.0f, 0f, 0f); // プレイヤー中心からのズレ

    void Update()
    {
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
        float direction = transform.localScale.x >= 0 ? 1f : -1f;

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
        float direction = transform.localScale.x >= 0 ? 1f : -1f;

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

}
