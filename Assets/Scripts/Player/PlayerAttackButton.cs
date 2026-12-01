using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class PlayerAttackButton : MonoBehaviour
{
    private TextMeshProUGUI attackText;
    private Image image;

    void Start()
    {
        attackText = GetComponentInChildren<TextMeshProUGUI>();
        image = GetComponent<Image>();
    }

    void LateUpdate()
    {
        if (attackText)
        {
            attackText.enabled = image.enabled;
        }
    }
}
