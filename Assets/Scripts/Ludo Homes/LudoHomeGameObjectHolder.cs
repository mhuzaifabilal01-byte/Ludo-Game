using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class LudoHomeGameObjectHolder : MonoBehaviour
{
    public GameObject[] players;
    public int currentPlayerIndex = 0;
    public GameObject currentPlayer;
    public static LudoHomeGameObjectHolder instance;
    private void Start()
    {
        SetCurrentPlayer();
    }
    private void Awake()
    {
        instance = this; 
    }
    public void SetCurrentPlayer()
    {
        foreach (var player in players)
        {
            player.SetActive(false);
        }
        currentPlayer = players[currentPlayerIndex];
        currentPlayer.SetActive(true);
    }
}
