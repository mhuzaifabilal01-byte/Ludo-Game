using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class RedPlayerPieces : PlayerPieces
{
    private RollingDice redHomeRollingDice;
    private void Start()
    {
        redHomeRollingDice = GetComponentInParent<RedHome>().rollingDice;
    }
    private void OnMouseDown()
    {
        if (GameManager.instance.rolledDice != null)
        {
            if (!isReady)
            {
                if (GameManager.instance.rolledDice == redHomeRollingDice && GameManager.instance.numberofStepsMove == 6)
                {
                    GameManager.instance.redOutPlayer++;
                    MakePlayerReadyToMove(pathObjects.redPathPoint);
                    GameManager.instance.numberofStepsMove = 0;
                    return;
                }

            }
            if (GameManager.instance.rolledDice == redHomeRollingDice && isReady)
            {
                canMove = true;
            }

        }
        MoveSteps(pathObjects.redPathPoint);

    }
}
