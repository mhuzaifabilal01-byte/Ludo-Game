using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UIElements;

public class RollingDice : MonoBehaviour
{
    [SerializeField] private Sprite[] numberedSprite;
    [SerializeField] private SpriteRenderer numberedSpriteHolder;
    [SerializeField] private int numberGot;
    [SerializeField] private GameObject rollingDiceAnimation;
    private Coroutine RandomNumberOnDiceCoroutine;
    public int outPieces;
    private PathObjects pathObjects;
    private PlayerPieces[] currentPlayerPiece;
    private PathPoint[] pathPointToMoveOn;
    private Coroutine playerMovementCoroutine;
    private PlayerPieces outPlayerPiece;
    private void Awake()
    {
        pathObjects =FindObjectOfType<PathObjects>();
    }


    private void OnMouseDown()
    {
        RandomNumberOnDiceCoroutine = StartCoroutine(GenerateRandomNumberOnDiceCoroutine());
    }
    
    IEnumerator GenerateRandomNumberOnDiceCoroutine()
    {
        yield return new WaitForEndOfFrame();
        if (GameManager.instance.canDiceRoll)
        {
            GameManager.instance.canDiceRoll = false;
            numberedSpriteHolder.gameObject.SetActive(false);
            rollingDiceAnimation.SetActive(true);
            yield return new WaitForSeconds(1);
            numberGot = Random.Range(0, 6);
            numberedSpriteHolder.sprite = numberedSprite[numberGot];
            GameManager.instance.rolledDice = this;
            GameManager.instance.numberofStepsMove = numberGot + 1;
            rollingDiceAnimation.SetActive(false);
            numberedSpriteHolder.gameObject.SetActive(true);
            if (PlayerCanNotMove())
            {
                yield return new WaitForSeconds(0.5f);
                if (GameManager.instance.numberofStepsMove != 6)
                {
                    GameManager.instance.transferDice = true;
                }
                else
                {
                    GameManager.instance.selfDice = true;
                }
            }
            else
            {

                if (GameManager.instance.rolledDice == GameManager.instance.manageRollingDice[0])
                {
                    outPieces = GameManager.instance.blueOutPlayer;
                }
                else if (GameManager.instance.rolledDice == GameManager.instance.manageRollingDice[1])
                {
                    outPieces = GameManager.instance.redOutPlayer;
                }
                else if (GameManager.instance.rolledDice == GameManager.instance.manageRollingDice[2])
                {
                    outPieces = GameManager.instance.greenOutPlayer;
                }
                else if (GameManager.instance.rolledDice == GameManager.instance.manageRollingDice[3])
                {
                    outPieces = GameManager.instance.yellowOutPlayer;
                }
                if (outPieces == 0 && GameManager.instance.numberofStepsMove != 6)
                {
                    yield return new WaitForSeconds(0.5f);
                    GameManager.instance.transferDice = true;
                }
                else
                {
                    if (outPieces == 0 && GameManager.instance.numberofStepsMove == 6)
                    {
                        MakePlayerReadyToMove(0);
                    }
                    else if (outPieces == 1 && GameManager.instance.numberofStepsMove != 6)
                    {
                        int playerPiecePosition = CheckOutPlayer();
                        if (playerPiecePosition >= 0)
                        {
                            playerMovementCoroutine = StartCoroutine(PlayerMovementCoroutine(playerPiecePosition));
                        }
                        else
                        {
                            yield return new WaitForSeconds(0.5f);
                            if (GameManager.instance.numberofStepsMove != 6)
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
                        if(CheckOutPlayer()<0)
                        {
                            yield return new WaitForSeconds(0.5f);
                            if (GameManager.instance.numberofStepsMove != 6)
                            {
                                GameManager.instance.transferDice = true;
                            }
                            else
                            {
                                GameManager.instance.selfDice = true;
                            }
                        }
                    }

                }
            }
            if(outPieces == 0)
            {
                GameManager.instance.ManageRollingDice();
            }
            if (RandomNumberOnDiceCoroutine != null)
            {
                StopCoroutine(RandomNumberOnDiceCoroutine);
            }
        }


    }
    private bool PlayerCanNotMove()
    {
        bool canPlayerMove = false;
        if(outPieces > 0)
        {
            if (GameManager.instance.rolledDice == GameManager.instance.manageRollingDice[0])
            {
                currentPlayerPiece = GameManager.instance.bluePlayerPieces;
                pathPointToMoveOn = pathObjects.bluePathPoint;
            }
            else if (GameManager.instance.rolledDice == GameManager.instance.manageRollingDice[1])
            {
                currentPlayerPiece = GameManager.instance.redPlayerPieces;
                pathPointToMoveOn = pathObjects.redPathPoint;
            }
            else if (GameManager.instance.rolledDice == GameManager.instance.manageRollingDice[2])
            {
                currentPlayerPiece = GameManager.instance.greenPlayerPieces;
                pathPointToMoveOn = pathObjects.greenPathPoint;
            }
            else if (GameManager.instance.rolledDice == GameManager.instance.manageRollingDice[3])
            {
                currentPlayerPiece = GameManager.instance.yellowPlayerPieces;
                pathPointToMoveOn = pathObjects.yellowPathPoint;
            }
            for(int i = 0;i< currentPlayerPiece.Length; i++)
            {
                if (currentPlayerPiece[i].isReady)
                {
                    if (IsPathPointAvailableToMove(GameManager.instance.numberofStepsMove , currentPlayerPiece[i].numberOfStepsAlreadyMoved , pathPointToMoveOn))
                    {
                        return false;
                    }
                }
                else
                {
                   if(!canPlayerMove)
                    {
                        canPlayerMove = true;
                    }
                }

            }
            if(canPlayerMove)
            {
                return true;
            }
        }
        return false;
    }
    private int CheckOutPlayer()
    {
        if (GameManager.instance.rolledDice == GameManager.instance.manageRollingDice[0])
        {
            currentPlayerPiece = GameManager.instance.bluePlayerPieces;
            pathPointToMoveOn = pathObjects.bluePathPoint; ;
        }
        else if (GameManager.instance.rolledDice == GameManager.instance.manageRollingDice[1])
        {
            currentPlayerPiece = GameManager.instance.redPlayerPieces;
            pathPointToMoveOn = pathObjects.redPathPoint;
        }
        else if (GameManager.instance.rolledDice == GameManager.instance.manageRollingDice[2])
        {
            currentPlayerPiece = GameManager.instance.greenPlayerPieces;
            pathPointToMoveOn = pathObjects.greenPathPoint;

        }
        else if (GameManager.instance.rolledDice == GameManager.instance.manageRollingDice[3])
        {
            currentPlayerPiece = GameManager.instance.yellowPlayerPieces;
            pathPointToMoveOn = pathObjects.yellowPathPoint;
        }
        for(int i = 0 ;i < currentPlayerPiece.Length ; i ++ )
        {
            if(currentPlayerPiece[i].isReady && IsPathPointAvailableToMove(GameManager.instance.numberofStepsMove, outPlayerPiece.numberOfStepsAlreadyMoved, pathPointToMoveOn))
            {
                return i;
            }
        }
        return -1;
    }
    public bool IsPathPointAvailableToMove(int numberOfStepsToMove, int numberOfStepsAlreadyMoved, PathPoint[] pathPointToMoveOn)
    {
        int leftNumberOfPathPoints = pathPointToMoveOn.Length - numberOfStepsAlreadyMoved;
        if (numberOfStepsToMove <= leftNumberOfPathPoints)
        {
            return true;
        }
        return false;
    }
    public void MakePlayerReadyToMove(int position)
    {
        if (GameManager.instance.rolledDice == GameManager.instance.manageRollingDice[0])
        {
            outPlayerPiece = GameManager.instance.bluePlayerPieces[position];
            pathPointToMoveOn = pathObjects.bluePathPoint;
            GameManager.instance.blueOutPlayer += 1;
        }
        else if (GameManager.instance.rolledDice == GameManager.instance.manageRollingDice[1])
        {
            outPlayerPiece = GameManager.instance.redPlayerPieces[position];
            pathPointToMoveOn = pathObjects.redPathPoint;
            GameManager.instance.redOutPlayer += 1;
        }
        else if (GameManager.instance.rolledDice == GameManager.instance.manageRollingDice[2])
        {
            outPlayerPiece = GameManager.instance.greenPlayerPieces[position];
            pathPointToMoveOn = pathObjects.greenPathPoint;
            GameManager.instance.greenOutPlayer += 1;

        }
        else if (GameManager.instance.rolledDice == GameManager.instance.manageRollingDice[3])
        {
            outPlayerPiece = GameManager.instance.yellowPlayerPieces[position];
            pathPointToMoveOn = pathObjects.yellowPathPoint;
            GameManager.instance.yellowOutPlayer += 1;

        }
        outPlayerPiece.isReady = true;
        outPlayerPiece.transform.position = pathPointToMoveOn[0].transform.position;
        outPlayerPiece.numberOfStepsAlreadyMoved = 1;
        outPlayerPiece.previousPathPoint = pathPointToMoveOn[0];
        outPlayerPiece.currentPathPoint = pathPointToMoveOn[0];
        outPlayerPiece.currentPathPoint.AddPlayerPieces(outPlayerPiece);
        GameManager.instance.AddPathPoint(outPlayerPiece.currentPathPoint);
        GameManager.instance.canDiceRoll = true;
        GameManager.instance.selfDice = true;
        GameManager.instance.transferDice = false;
        GameManager.instance.numberofStepsMove = 0;
    }
    IEnumerator PlayerMovementCoroutine(int movePlayer)
    {
        if (GameManager.instance.rolledDice == GameManager.instance.manageRollingDice[0])
        {
            outPlayerPiece = GameManager.instance.bluePlayerPieces[movePlayer];
            pathPointToMoveOn = pathObjects.bluePathPoint;;
        }
        else if (GameManager.instance.rolledDice == GameManager.instance.manageRollingDice[1])
        {
            outPlayerPiece = GameManager.instance.redPlayerPieces[movePlayer];
            pathPointToMoveOn = pathObjects.redPathPoint;
        }
        else if (GameManager.instance.rolledDice == GameManager.instance.manageRollingDice[2])
        {
            outPlayerPiece = GameManager.instance.greenPlayerPieces[movePlayer];
            pathPointToMoveOn = pathObjects.greenPathPoint;

        }
        else if (GameManager.instance.rolledDice == GameManager.instance.manageRollingDice[3])
        {
            outPlayerPiece = GameManager.instance.yellowPlayerPieces[movePlayer];
            pathPointToMoveOn = pathObjects.yellowPathPoint;
        }

        GameManager.instance.transferDice = false;
        yield return new WaitForSeconds(0.25f);
        int numberofStepsTOMove = GameManager.instance.numberofStepsMove;
            outPlayerPiece.previousPathPoint.RescaleAndRepositionAllPlayerPieces();
            for (int i = outPlayerPiece.numberOfStepsAlreadyMoved; i < (outPlayerPiece.numberOfStepsAlreadyMoved + numberofStepsTOMove); i++)
            {
                if (IsPathPointAvailableToMove(numberofStepsTOMove, outPlayerPiece.numberOfStepsAlreadyMoved, pathPointToMoveOn))
                {
                    outPlayerPiece.transform.position = pathPointToMoveOn[i].transform.position;
                    yield return new WaitForSeconds(0.25f);
                }
            }
            GameManager.instance.numberofStepsMove = 0;
        if (IsPathPointAvailableToMove(numberofStepsTOMove, outPlayerPiece.numberOfStepsAlreadyMoved, pathPointToMoveOn))
        {
            outPlayerPiece.numberOfStepsAlreadyMoved += numberofStepsTOMove;
            GameManager.instance.RemovePathPoint(outPlayerPiece.previousPathPoint);
             outPlayerPiece.previousPathPoint.RemovePlayerPieces(outPlayerPiece);
            outPlayerPiece.currentPathPoint = pathPointToMoveOn[outPlayerPiece.numberOfStepsAlreadyMoved - 1];
            if (outPlayerPiece.currentPathPoint.AddPlayerPieces(outPlayerPiece))
            {
                if (outPlayerPiece.numberOfStepsAlreadyMoved == 57)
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
            GameManager.instance.AddPathPoint(outPlayerPiece.currentPathPoint);
            outPlayerPiece.previousPathPoint = outPlayerPiece.currentPathPoint;


        }
        GameManager.instance.ManageRollingDice();

        if (playerMovementCoroutine != null)
        {
            StopCoroutine(playerMovementCoroutine);
        }
    }

}
