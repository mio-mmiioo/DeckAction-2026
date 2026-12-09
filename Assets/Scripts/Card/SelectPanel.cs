using UnityEngine;
using UnityEngine.UI;
using UnityEngine.EventSystems;

public class SelectPanel : MonoBehaviour,IPointerClickHandler
{
    [HideInInspector] public bool isSelectTurn;

    private Vector3 originPos;

    private float panelHeight;

    private RectTransform rectTransform;

    private float fallSpeed;

    void Start()
    {
        panelHeight = 70;
        rectTransform = GetComponent<RectTransform>();
        originPos = rectTransform.position;
        fallSpeed =2500;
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
        Vector2 pos= rectTransform.anchoredPosition;

        if (pos.y > panelHeight)
        {
            pos.y = pos.y - (fallSpeed * Time.deltaTime);
        }

        if(pos.y < panelHeight)
        {
            pos.y = panelHeight;
        }

        rectTransform.anchoredPosition = pos;
    }

    private void ResetPos()
    {
        rectTransform.position= originPos;
    }

    public void OnPointerClick(PointerEventData eventData)
    {
        BaseCard baseCard = GetComponentInChildren<BaseCard>();
        if(baseCard)
        {
            baseCard.isSelect = true;
        }
    }
}
