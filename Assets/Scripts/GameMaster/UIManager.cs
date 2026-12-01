using System;
using UnityEngine;
using UnityEngine.InputSystem.iOS;
using UnityEngine.UI;

/// <summary>
/// UIの表示切替をする
/// </summary>
public class UIManager : MonoBehaviour
{
    private TurnManager turnManager;

    private bool isPlayerTurn; // プレイヤーターンならtrue


    void Start()
    {
        turnManager= GetComponent<TurnManager>();
        isPlayerTurn = false;
    }

    
    void Update()
    {
        if(turnManager.GetCurrentTurn() == TurnManager.TURN_TYPE.PLAYER_TURN)
        {
            SetPlayerUI(true);
        }
        else if(turnManager.GetCurrentTurn() == TurnManager.TURN_TYPE.ENEMY_TURN)
        {
            SetPlayerUI(false);
        }

    }


    private void SetPlayerUI(bool enable)
    {
        Image[] image = FindObjectsByType<Image>();

        foreach (Image im in image)
        {
            if (im.CompareTag("PlayerTurn_UI"))
            {
                im.enabled = enable;
            }
        }

    }
}
