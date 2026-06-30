using System.Collections;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using UnityEngine;

public class PlayerPieces : MonoBehaviour
{
    public bool isReady;
    public bool canMove;
    public bool moveNow;
    public int numberOfStepsAlreadyMoved;
    public PathObjects pathObjects;
    private Coroutine playerMovementCoroutine;
    public PathPoint previousPathPoint;
    public PathPoint currentPathPoint;
    
    public static PlayerPieces instance;
    private void Awake()
    {
        pathObjects = FindObjectOfType<PathObjects>();
        instance = this;
    }
    public void MakePlayerReadyToMove(PathPoint[] pathPointsToMoveOn)
    {
        isReady = true;
        transform.position = pathPointsToMoveOn[0].transform.position;
        numberOfStepsAlreadyMoved = 1;
        previousPathPoint = pathPointsToMoveOn[0];
        currentPathPoint = pathPointsToMoveOn[0];
        currentPathPoint.AddPlayerPieces(this);
        GameManager.instance.AddPathPoint(currentPathPoint);
        GameManager.instance.canDiceRoll = true;
        GameManager.instance.selfDice = true;
        GameManager.instance.transferDice = false;
    }
    public void MoveSteps(PathPoint[] pathPointsToMoveOn)
    {
        playerMovementCoroutine = StartCoroutine(PlayerMovementCoroutine(pathPointsToMoveOn));
    }
    IEnumerator PlayerMovementCoroutine(PathPoint[] pathPointsToMoveOn)
    {
        GameManager.instance.transferDice = false;
        yield return new WaitForSeconds(0.25f);
        int numberofStepsTOMove = GameManager.instance.numberofStepsMove;
        if (canMove)
        {
            previousPathPoint.RescaleAndRepositionAllPlayerPieces();
            for (int i = numberOfStepsAlreadyMoved; i < ( numberOfStepsAlreadyMoved + numberofStepsTOMove ); i++)
            {
                if (IsPathPointAvailableToMove(numberofStepsTOMove, numberOfStepsAlreadyMoved, pathPointsToMoveOn))
                {
                    transform.position = pathPointsToMoveOn[i].transform.position;
                    yield return new WaitForSeconds(0.25f);
                }
            }
           GameManager.instance.numberofStepsMove = 0;
        }
        if (IsPathPointAvailableToMove(numberofStepsTOMove, numberOfStepsAlreadyMoved, pathPointsToMoveOn))
        {
            numberOfStepsAlreadyMoved += numberofStepsTOMove;
            GameManager.instance.RemovePathPoint(previousPathPoint);
            previousPathPoint.RemovePlayerPieces(this);
            currentPathPoint = pathPointsToMoveOn[numberOfStepsAlreadyMoved - 1];
            if(currentPathPoint.AddPlayerPieces(this))
            {
                if(numberOfStepsAlreadyMoved == 57)
                {
                    GameManager.instance.selfDice = true;
                }
                else
                {
                    if (numberofStepsTOMove != 6)
                    {
                        GameManager.instance.transferDice = true;
                    }
                    else
                    {
                        GameManager.instance.selfDice = true;
                    }
                }
            }
            else
            {
                GameManager.instance.selfDice = true;
            }
            GameManager.instance.AddPathPoint(currentPathPoint);
            previousPathPoint = currentPathPoint;
            
           
        }

        GameManager.instance.ManageRollingDice();

        if (playerMovementCoroutine != null)
        {
            StopCoroutine(playerMovementCoroutine);
        }
    }
    public bool IsPathPointAvailableToMove(int numberOfStepsToMove,int numberOfStepsAlreadyMoved ,PathPoint[] pathPointToMoveOn)
    {
        int leftNumberOfPathPoints = pathPointToMoveOn.Length - numberOfStepsAlreadyMoved;
        if(numberOfStepsToMove <= leftNumberOfPathPoints)
        {
            return true;
        }
        return false;
    }
    
}
