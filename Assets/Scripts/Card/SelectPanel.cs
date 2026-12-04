using UnityEngine;

public class SelectPanel : MonoBehaviour
{
    [HideInInspector] public bool isSelectTurn;

    private Vector3 originPos;

    private float panelHeight;

    void Start()
    {
        originPos = this.transform.position;
        panelHeight = 0;
    }

    
    void Update()
    {
        if(isSelectTurn)
        {
            FallPane();
        }
        else if(this.transform.position!=originPos)
        {
            ResetPos();
        }
    }

    private void FallPane()
    {
        if (this.transform.position.y > panelHeight)
        {
            Vector3 pos = this.transform.position;
           // this.transform.position = new Vector3(pos.x, pos.y - 4, pos.z);
        }
    }

    private void ResetPos()
    {
        this.transform.position = originPos;
    }
}
