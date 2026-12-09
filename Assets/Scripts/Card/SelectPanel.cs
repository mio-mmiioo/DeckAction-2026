using UnityEngine;
using static UnityEditor.PlayerSettings;

public class SelectPanel : MonoBehaviour
{
    [HideInInspector] public bool isSelectTurn;

    private Vector3 originPos;

    private float panelHeight;

    void Start()
    {
        originPos = this.transform.position;
        panelHeight = 230;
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
            this.transform.position = new Vector3(pos.x, pos.y - 3, pos.z);
        }

        if(this.transform.position.y < panelHeight)
        {
            Vector3 pos = this.transform.position;
            this.transform.position = new Vector3(pos.x, panelHeight, pos.z);
        }
    }

    private void ResetPos()
    {
        this.transform.position = originPos;
    }
}
