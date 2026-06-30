using System.Collections;
using System.Collections.Generic;
using UnityEditor;
using UnityEngine;

public class GameManager : MonoBehaviour
{
    public static GameManager instance;
    public int numberofStepsMove;
    public RollingDice rolledDice;
    public bool canDiceRoll = true;
    public bool transferDice = false;
    public bool selfDice = false;
    public int blueOutPlayer;
    public int greenOutPlayer;
    public int redOutPlayer; 
    public int yellowOutPlayer;
    public int blueCompletedPlayer;
    public int greenCompletedPlayer;
    public int redCompletedPlayer;
    public int yellowCompletedPlayer;
    public RollingDice[] manageRollingDice;
    private List<PathPoint> playerOnPathPointList = new List<PathPoint>();
    public int totalPlayersCanPlay;
    public PlayerPieces[] bluePlayerPieces;
    public PlayerPieces[] redPlayerPieces; 
    public PlayerPieces[] greenPlayerPieces; 
    public PlayerPieces[] yellowPlayerPieces;
    private void Awake()
    {
        instance = this; 
    }
    public void AddPathPoint(PathPoint pathPoint)
    {
        playerOnPathPointList.Add(pathPoint);
    }
    public void RemovePathPoint(PathPoint pathPoint)
    {
        if(playerOnPathPointList.Contains(pathPoint))
        {
            playerOnPathPointList.Remove(pathPoint);
        }
        else
        {
            Debug.Log("Path Point Not Found to be Removed");
        }
    }
    public void ManageRollingDice()
    {
        if(transferDice)
        {
            if(GameManager.instance.numberofStepsMove != 6)
            {
                ShiftDice();
            }
            canDiceRoll = true;
        }
        else
        {
            if(selfDice)
            {
                selfDice = false;
                canDiceRoll = true;
            }
        }
    }
    private void ShiftDice()
    {
        int nextDice;
        if (totalPlayersCanPlay == 2)
        {
            if(rolledDice == manageRollingDice[0])
            {
                manageRollingDice[0].gameObject.SetActive(false);
                manageRollingDice[2].gameObject.SetActive(true);
            }
            else
            {
                manageRollingDice[0].gameObject.SetActive(true);
                manageRollingDice[2].gameObject.SetActive(false);
            }
        }
        else if(totalPlayersCanPlay == 4)
        {
            for (int i = 0; i < 4; i++)
            {
                if (i == 3)
                {
                    nextDice = 0;
                }
                else
                {
                    nextDice = i + 1;
                }
                if (rolledDice == manageRollingDice[i])
                {
                    manageRollingDice[i].gameObject.SetActive(false);
                    manageRollingDice[nextDice].gameObject.SetActive(true);
                }

            }
        }
        else if (totalPlayersCanPlay == 3)
        {
            for (int i = 0; i < 3; i++)
            {
                if (i == 2)
                {
                    nextDice = 0;
                }
                else
                {
                    nextDice = i + 1;
                }
                if (rolledDice == manageRollingDice[i])
                {
                    manageRollingDice[i].gameObject.SetActive(false);
                    manageRollingDice[nextDice].gameObject.SetActive(true);
                }

            }
        }
    }
}
