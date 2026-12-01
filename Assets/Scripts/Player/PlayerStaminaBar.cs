using System.Runtime.CompilerServices;
using UnityEngine;
using UnityEngine.UI;
using TMPro;

/// <summary>
/// スタミナの見た目を決めるスクリプト
/// </summary>
public class PlayerStaminaBar : MonoBehaviour
{
    private Slider staminaSlider;
   [SerializeField] private Stamina playerStamina;
    private RectTransform rectTransform;
    private TextMeshProUGUI staminaText;
    private Vector3 originalScale;
    private Image image;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        staminaSlider = GetComponent<Slider>();
        rectTransform=GetComponent<RectTransform>();
        staminaText = GetComponentInChildren<TextMeshProUGUI>();
        staminaSlider.maxValue = playerStamina.GetMaxStamina();
        originalScale= rectTransform.localScale;
        image= GetComponentInChildren<Image>();
    }

    // Update is called once per frame
    void LateUpdate()
    {
        staminaSlider.value = playerStamina.GetCurrentStamina();
        if(staminaText)
        {
            string text = playerStamina.GetCurrentStamina().ToString();
            staminaText.text = text;
            staminaText.enabled = image.enabled;
            
        }
        
    }
}
