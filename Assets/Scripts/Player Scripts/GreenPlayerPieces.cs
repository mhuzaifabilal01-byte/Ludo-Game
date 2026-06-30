using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class GreenPlayerPieces : PlayerPieces
{
    private RollingDice greenHomeRollingDice;
    private void Start()
    {
        greenHomeRollingDice = GetComponentInParent<GreenHome>().rollingDice;
    }
    private void OnMouseDown()
    {
        if (GameManager.instance.rolledDice != null)
        {
            if (!isReady)
            {
                if (GameManager.instance.rolledDice == greenHomeRollingDice && GameManager.instance.numberofStepsMove == 6)
                {
                    GameManager.instance.greenOutPlayer++;
                    MakePlayerReadyToMove(pathObjects.greenPathPoint);
                    GameManager.instance.numberofStepsMove = 0;
                    return;
                }

            }
            if (GameManager.instance.rolledDice == greenHomeRollingDice && isReady)
            {
                canMove = true;
            }

        }
        MoveSteps(pathObjects.greenPathPoint);

    }
}
