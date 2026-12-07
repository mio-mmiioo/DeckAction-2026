using System.Collections;
using System.Collections.Generic;
using UnityEditor.Experimental.GraphView;
using UnityEngine;
using UnityEngine.UIElements;

public class WarpPortalManager : MonoBehaviour
{
    struct CreateAttack
    {
        Vector3 spawnPosition; // 出現位置
        Vector3 rotate; // 回転量

        CreateAttack(Vector3 p, Vector3 r)
        {
            spawnPosition = p;
            rotate = r;
        }
    }

    [Tooltip("warpPortalプレハブを設定してください")]
    [SerializeField] GameObject warpPortalPrefab;

    private const int MAX_CREATE_SWORD = 1;


    private List<CreateAttack> creates = new List<CreateAttack>();

    private List<GameObject> portals = new List<GameObject>(); // 

    public void CreatePortal()
    {
        Vector2 spawnPosition = new Vector2(0.0f, 0.0f);
        GameObject portal = Instantiate(warpPortalPrefab, spawnPosition, Quaternion.identity);
        Vector3 rotate = new Vector3(0.0f, 0.0f, 0.0f);
        portal.GetComponent<WarpPortal>().Create(2.0f, 1.0f, transform.position, rotate);
    }

    //public IEnumerator CreateSword()
    //{
    //    for (int count = 0; count < MAX_CREATE_SWORD; count++)
    //    {
    //        GameObject portal = Instantiate(warpPortalPrefab, spawnPosition, Quaternion.identity);
    //        StartCoroutine(portal.GetComponent<WarpPortal>().CreatePortal(2.0f, 1.0f));
    //        yield return null;
    //    }

    //}
}
