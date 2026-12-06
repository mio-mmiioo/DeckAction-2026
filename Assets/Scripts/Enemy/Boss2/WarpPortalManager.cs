using System.Collections.Generic;
using UnityEngine;

public class WarpPortalManager : MonoBehaviour
{
    [Tooltip("warpPortalプレハブを設定してください")]
    [SerializeField] GameObject warpPortalPrefab;

    private List<GameObject> portals = new List<GameObject>(); // 剣の発射までを管理する

    public void CreatePortal()
    {
        Vector2 spawnPosition = new Vector2(0.0f, 0.0f);
        GameObject portal = Instantiate(warpPortalPrefab, spawnPosition, Quaternion.identity);
        Vector3 rotate = new Vector3(0.0f, 0.0f, 0.0f);
        portal.GetComponent<WarpPortal>().Create(1.0f, 1.0f, transform.position, rotate);
    }
}
