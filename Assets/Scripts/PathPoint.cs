using System;
using System.Collections;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using UnityEngine;

public class PathPoint : MonoBehaviour
{
    public PathObjects pathObjects;
    private List<PlayerPieces> playerPieces = new List<PlayerPieces>();
    private PathPoint[] pathPointsToMoveOn;
    private void Start()
    {
        pathObjects = GetComponentInParent<PathObjects>();
    }
    public bool AddPlayerPieces(PlayerPieces playerPiecesToAdd)
    {
        if(this.name == "Centre Path Point")
        {
            PlayerCompleted(playerPiecesToAdd);
        }
        if (this.name != "Player Point" && this.name != "Player Point (8)" && this.name != "Player Point (13)" && this.name != "Player Point (21)" && this.name != "Player Point (26)" && this.name != "Player Point (34)" && this.name != "Player Point (39)" && this.name != "Player Point (47)" && this.name != "Centre Path Point")
        {
            if (playerPieces.Count == 1)
            {
                string previousPlayerPiece = playerPieces[0].name;
                string currentPlayerPiece = playerPiecesToAdd.name;
                currentPlayerPiece = currentPlayerPiece.Substring(0, currentPlayerPiece.Length - 4);
                if (!previousPlayerPiece.Contains(currentPlayerPiece))
                {
                    playerPieces[0].isReady = false;
                    StartCoroutine(RevertOnStart(playerPieces[0]));
                    playerPieces[0].numberOfStepsAlreadyMoved = 0;
                    RemovePlayerPieces(playerPieces[0]);
                    playerPieces.Add(playerPiecesToAdd);
                    return false;
                }
            }
        }
        AddPlayer(playerPiecesToAdd);
       return true;
    }
    IEnumerator RevertOnStart(PlayerPieces playerPieces)
    {
        if (playerPieces.name.Contains("Blue"))
        {
            GameManager.instance.blueOutPlayer--;
            pathPointsToMoveOn = pathObjects.bluePathPoint;

        }
        else if (playerPieces.name.Contains("Red"))
        {
            GameManager.instance.redOutPlayer--;
            pathPointsToMoveOn = pathObjects.redPathPoint;
        }
        else if (playerPieces.name.Contains("Yellow"))
        {
            GameManager.instance.yellowOutPlayer--;
            pathPointsToMoveOn = pathObjects.yellowPathPoint;
        }
        else if (playerPieces.name.Contains("Green"))
        {
            GameManager.instance.greenOutPlayer--;
            pathPointsToMoveOn = pathObjects.greenPathPoint;
        }
        for(int i =playerPieces.numberOfStepsAlreadyMoved ; i>=0 ; i-- )
        {
            playerPieces.transform.position = pathPointsToMoveOn[i].transform.position;
            yield return new WaitForSeconds(0.02f);
        }
        playerPieces.transform.position = pathObjects.basePath[BasePathPosition(playerPieces.name)].transform.position;
    }
    private int BasePathPosition(string name)
    {
        
        for(int i = 0; i < pathObjects.basePath.Length ; i++)
        {
            if(pathObjects.basePath[i].name == name)
            {
                return i;
            }
        }
        return -1;
    }
    void AddPlayer(PlayerPieces playerPiece)
    {
        playerPieces.Add(playerPiece);
        RescaleAndRepositionAllPlayerPieces();
    }
    public void RemovePlayerPieces(PlayerPieces playerPiecesToRemove)
    {
        if (playerPieces.Contains(playerPiecesToRemove))
        {
            playerPieces.Remove(playerPiecesToRemove);
            RescaleAndRepositionAllPlayerPieces();
        }

    }
    public void PlayerCompleted(PlayerPieces playerPieces)
    {
        if (playerPieces.name.Contains("Blue"))
        {
            GameManager.instance.blueCompletedPlayer++;
            GameManager.instance.blueOutPlayer--;
            if (GameManager.instance.blueCompletedPlayer == 4)
            {
                ShowCeleberation();
            }
        }
        else if (playerPieces.name.Contains("Red"))
        {
            GameManager.instance.redCompletedPlayer++;
            GameManager.instance.redOutPlayer--;
            if (GameManager.instance.redCompletedPlayer == 4)
            {
                ShowCeleberation();
            }
        }
        else if (playerPieces.name.Contains("Yellow"))
        {
            GameManager.instance.yellowCompletedPlayer++;
            GameManager.instance.yellowOutPlayer--;
            if (GameManager.instance.yellowCompletedPlayer == 4)
            {
                ShowCeleberation();
            }
        }
        else if (playerPieces.name.Contains("Green"))
        {
            GameManager.instance.greenCompletedPlayer++;
            GameManager.instance.greenOutPlayer--;
            if (GameManager.instance.greenCompletedPlayer ==4 )
            {
                ShowCeleberation();
            }
        }
    }
    private void ShowCeleberation()
    {

    }
    public void RescaleAndRepositionAllPlayerPieces()
    {
        int plsCount = playerPieces.Count;
        bool isOdd = (plsCount % 2) == 0 ? false : true;
        int extent = plsCount / 2;
        int counter = 0;
        int spriteLayer = 0;
        if (isOdd)
        {
            for (int i = -extent; i <= extent; i++)
            {
                playerPieces[counter].transform.localScale = new Vector3(pathObjects.scale[plsCount - 1], pathObjects.scale[plsCount - 1], 1);
                playerPieces[counter].transform.position = new Vector3(transform.position.x + (i * pathObjects.positionDifference[plsCount - 1]), transform.position.y, 0f);
                counter++;
            }
        }
        else
        {
            for (int i = -extent; i < extent; i++)
            {
                playerPieces[counter].transform.localScale = new Vector3(pathObjects.scale[plsCount - 1], pathObjects.scale[plsCount - 1], 1f);
                playerPieces[counter].transform.position = new Vector3(transform.position.x + (i * pathObjects.positionDifference[plsCount - 1]),transform.position.y, 0f);
                counter++;
            }
        } 
        for(int i=0;i<playerPieces.Count;i++)
        {
            playerPieces[i].GetComponentInChildren<SpriteRenderer>().sortingOrder = spriteLayer;
            spriteLayer++;
        }
    }
}

