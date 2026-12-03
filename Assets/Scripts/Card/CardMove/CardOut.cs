using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.Rendering;


/// <summary>
/// エネミーターンへ切り替わるときの演出
/// </summary>
public class CardOut : MonoBehaviour
{
    private float outHeight;

    private float outSpeed;
    
    void Start()
    {
        outSpeed = 1.5f;

    }

    /// <summary>
    /// カメラの外へ移動させる関数
    /// </summary>
    /// <param name="gameObject"></param>
   public void OutCamera(GameObject gameObject)
    {
        outHeight=
        if(GetComponent<SpriteRenderer>().isVisible)
        {
            transform.position=new Vector3(transform.position.x,)
        }

        
    }

}
