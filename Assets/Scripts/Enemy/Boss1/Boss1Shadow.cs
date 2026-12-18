using Unity.VisualScripting;
using UnityEngine;

public class Boss1Shadow : MonoBehaviour
{
    private float shadowHeiht;

    void Start()
    {
        shadowHeiht= transform.position.y;
    }

    void Update()
    {
        transform.position= new Vector3(transform.position.x, shadowHeiht,transform.position.z);
    }
}
