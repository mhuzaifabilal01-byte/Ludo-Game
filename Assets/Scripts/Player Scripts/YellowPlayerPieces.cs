using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class YellowPlayerPieces : PlayerPieces
{
    private RollingDice yellowHomeRollingDice;
    private void Start()
    {
        yellowHomeRollingDice = GetComponentInParent<YellowHome>().rollingDice;
    }
    private void OnMouseDown()
    {
        if (GameManager.instance.rolledDice != null)
        {
            if (!isReady)
            {
                if (GameManager.instance.rolledDice == yellowHomeRollingDice && GameManager.instance.numberofStepsMove == 6)
                {
                    GameManager.instance.yellowOutPlayer++;
                    MakePlayerReadyToMove(pathObjects.yellowPathPoint);
                    GameManager.instance.numberofStepsMove = 0;
                    return;
                }

            }
            if (GameManager.instance.rolledDice == yellowHomeRollingDice && isReady)
            {
                canMove = true;
            }

        }
        MoveSteps(pathObjects.yellowPathPoint);

    }
}
