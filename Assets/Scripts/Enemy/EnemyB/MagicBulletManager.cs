using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.VFX;

public class MagicBulletManager : MonoBehaviour
{
    [SerializeField] private GameObject magicBulletPrefab;

    private Transform player;
    private List<GameObject> magicBullets = new List<GameObject>();

    void Awake()
    {
        player = FindAnyObjectByType<Player>().GetComponent<Transform>();
    }

    public void CreateMagicBullet1(Vector3 spawnPosition)
    {
        GameObject magicBullet = Instantiate(magicBulletPrefab, spawnPosition, Quaternion.identity);
        magicBullets.Add(magicBullet);
        magicBullet.GetComponent<MagicBullet>().Init(player.position, spawnPosition);
        magicBullet.GetComponent<MagicBullet>().SetManager(this);
    }

    public void Remove(GameObject obj)
    {
        magicBullets.Remove(obj);
    }

    public void DestroyMagicBullets()
    {
        foreach (GameObject bullet in magicBullets)
        {
            if (bullet != null)
            {
                Destroy(bullet);
            }
        }
        magicBullets.Clear();
    }
}
