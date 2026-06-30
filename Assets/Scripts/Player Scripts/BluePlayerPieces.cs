using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class BluePlayerPieces : PlayerPieces
{
    private RollingDice blueHomeRollingDice;
    private void Start()
    {
        blueHomeRollingDice = GetComponentInParent<BlueHome>().rollingDice;
    }
    private void OnMouseDown()
    {
        if (GameManager.instance.rolledDice != null)
        {
            if (!isReady)
            {
                if (GameManager.instance.rolledDice == blueHomeRollingDice && GameManager.instance.numberofStepsMove == 6)
                {
                    GameManager.instance.blueOutPlayer++;
                    MakePlayerReadyToMove(pathObjects.bluePathPoint);
                    GameManager.instance.numberofStepsMove = 0;
                    return;
                }
                    
            }
            if (GameManager.instance.rolledDice == blueHomeRollingDice && isReady)
            {
                canMove = true;
            }
            
        } 
            MoveSteps(pathObjects.bluePathPoint);
        
    }
    
}
