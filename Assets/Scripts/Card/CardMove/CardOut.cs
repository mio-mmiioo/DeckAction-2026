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
        outHeight = -150.0f;
        outSpeed = 1.5f;
    }

    /// <summary>
    /// カメラの外へ移動させる関数
    /// </summary>
    /// <param name="gameObject"></param>
   public bool OutCamera(GameObject gameObject)
    {
        Vector2 outPosition = new Vector2(gameObject.transform.position.x, outHeight);

        gameObject.transform.position = Vector2.MoveTowards(gameObject.transform.position, outPosition, outSpeed);

        if(gameObject.transform.position.y > outHeight)
        {
            return false;
        }

        return true;

        
    }

}
