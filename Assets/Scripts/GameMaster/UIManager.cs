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
    }

    // Update is called once per frame
    void Update()
    {
        if(turnManager.GetCurrentTurn() == TurnManager.TURN_TYPE.PLAYER_TURN&&!isPlayerTurn)
        {
            SetPlayerUI(true);
            isPlayerTurn = true;
        }
        else if(turnManager.GetCurrentTurn() == TurnManager.TURN_TYPE.ENEMY_TURN&&isPlayerTurn)
        {
            SetPlayerUI(false);
            isPlayerTurn = false;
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
