using NUnit.Framework;
using System.Collections.Generic;
using UnityEngine;

public class B4P2MagicManager : MonoBehaviour
{
    [Tooltip("ボス4の魔法攻撃プレハブを設定してください")]
    [SerializeField] private GameObject magicPrefab;

    [Tooltip("次の攻撃を生成するまでの時間")]
    [SerializeField] private float attackInterval;

    private List<GameObject> magics = new List<GameObject>();

    /// <summary>
    ///  魔法攻撃を複数個生成する
    /// </summary>
    void CreateIces()
    {

    }

    /// <summary>
    /// 魔法攻撃を一つ生成
    /// </summary>
    void CreateIce()
    {

    }
}
