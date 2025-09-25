using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;
using UnityEngine.UIElements;
using static UnityEditor.Experimental.GraphView.GraphView;
using static UnityEngine.Rendering.DebugUI;

public class DealCard : MonoBehaviour
{
    //UI variables
    public GameObject dealtCard;
    private GameObject currentButton;
    public int cardGenerate;
    public Sprite[] cardImages_;
    public List<Sprite> cardImages;
    public Canvas canvas;
    public UnityEngine.UI.Button buttonPrefab;

    //Game variables
    public static int round;
    public static int currentRound;
    public static int players = 2;
    public static int playerCount = 0;
    public static int currentPlayer;
    public static List<int> playerOrder = Enumerable.Range(1, players).ToList();
    public static List<int> playerLifes;
    public static List<int> playerBets = new int[players].ToList();
    public static List<int> playerCards = new int[players].ToList();
    public static int[] cardDeck = { 142,22,32,42,52,62,72,82,92,102,112,122,132,143,23,33,43,53,63,73,83,93,103,113,123,133,144,24,34,44,54,64,74,84,94,104,114,124,134,141,21,31,41,51,61,71,81,91,101,111,121,131 };
    public static List<int> currentDeck;
    public  int currentBet;
    public static int chosenBet;
    public static int chosenCard;

    public void StartGame()
    {
        Debug.Log("StartGame");
        playerLifes = Enumerable.Repeat(5, players).ToList();
        round = 4;
        StartRound();
    }

    public void StartRound()
    {
        Debug.Log("StartRound " + currentRound);
        if (currentRound == 4)
        {
            DealMyNewCard();
        }
        else
        {
            currentBet = 0;
            playerCount = 0;
            DealMyNewCard();
        }
    }

    public void DealMyNewCard()
    {
        Debug.Log("DealMyNewCard");
        currentDeck = cardDeck.ToList();
        cardImages_ = Resources.LoadAll<Sprite>("card_list");
        cardImages  = cardImages_.ToList();

        for (int j = 1; j <= players; j++)
        {
            for (int i = 1; i <= round; i++)
            {
                //Random number
                cardGenerate = UnityEngine.Random.Range(0, currentDeck.Count);
                
                //Get card image in corresponding card
                dealtCard = GameObject.Find("GuessCardDeck_" + i + "_" + j);
                dealtCard.GetComponent<UnityEngine.UI.Image>().sprite = cardImages[cardGenerate];
                dealtCard.GetComponent<UnityEngine.UI.Image>().enabled = true;
                dealtCard.tag = currentDeck[cardGenerate].ToString();

                //Delete from cardDeck
                currentDeck.RemoveAt(cardGenerate);
                //Delete image from image array
                cardImages.RemoveAt(cardGenerate);
            }
        }
        Betting();
    }

    public void Betting()
    {
        Debug.Log("Betting");
        if (playerCount < players)
        {
            currentPlayer = playerOrder[playerCount];
            //Debug.Log("Current round is " + round);
            Debug.Log("Current player is " + currentPlayer);
            Debug.Log("The current sum of bets is " + currentBet);
            //Activate betting buttons
            for (int i = 0; i <= round; i++)
            {
                currentButton = GameObject.Find("Bet_1_" + i);
                UnityEngine.UI.Image currentImage = currentButton.GetComponent<UnityEngine.UI.Image>();
                UnityEngine.UI.Button yourButton = currentButton.GetComponent<UnityEngine.UI.Button>();
                yourButton.interactable = true;
                //Restrict options for last player
                if (i == round - currentBet && playerCount == players - 1)
                {
                    yourButton.interactable = false;
                }
                currentImage.enabled = true;
            }
            playerCount += 1;
        }
        else 
        {
            playerCount = 0;
            currentPlayer = playerOrder[playerCount];
            //Deactivate betting buttons
            for (int i = 0; i <= round; i++)
            {
                currentButton = GameObject.Find("Bet_1_" + i);
                UnityEngine.UI.Image currentImage = currentButton.GetComponent<UnityEngine.UI.Image>();
                UnityEngine.UI.Button yourButton = currentButton.GetComponent<UnityEngine.UI.Button>();
                yourButton.interactable = false;
                currentImage.enabled = false;
            }
            Debug.Log("Total sum of bets is " + currentBet);
            Debug.Log("Betting Round Is Over");
            InitiateRound();
        }
    }

    public void InitiateRound()
    {
        
        currentRound = round;
        playerCount = 0;
        currentPlayer = playerOrder[playerCount];
        Debug.Log("InitiateRound " + currentRound);
        //Activate card buttons for first player
        for (int i = 1; i <= round; i++)
        {
            currentButton = GameObject.Find("GuessCardDeck_" + i + "_" + currentPlayer);
            //UnityEngine.UI.Image currentImage = currentButton.GetComponent<UnityEngine.UI.Image>();
            UnityEngine.UI.Button yourButton = currentButton.GetComponent<UnityEngine.UI.Button>();
            yourButton.interactable = true;
        }
    }
    public void PlayCard(GameObject pressedCard)
    {
        Debug.Log("PlayerCard() playerCount " + playerCount);
        currentPlayer = playerOrder[playerCount];
        chosenCard = Int32.Parse(pressedCard.tag);
        playerCards[playerCount] = chosenCard;
        //Deactivate image for chosen card
        pressedCard.GetComponent<UnityEngine.UI.Image>().enabled = false;
        //Deactivate button from rest of cards for player
        for (int i = 1; i <= round; i++)
        {
            currentButton = GameObject.Find("GuessCardDeck_" + i + "_" + currentPlayer);
            UnityEngine.UI.Button yourButton = currentButton.GetComponent<UnityEngine.UI.Button>();
            yourButton.interactable = false;
        }

        if (playerCount < players -1)
        {
           playerCount += 1;  
            currentPlayer = playerOrder[playerCount];
            Debug.Log("Activating cards for player " + currentPlayer);
            ActivateNextPlayer();
        } else
        {
            playerCount = 0;
            currentRound -= 1;
            currentPlayer = playerOrder[playerCount];
            Debug.Log("Current round " + currentRound);
            CalculateWinner();
        }
    }

    public void CalculateWinner()
    {
        Debug.Log("Calculate winner");
        //Calculate winner
        int winner = playerCards.ToList().IndexOf(playerCards.Max());
        //Calculate remaining bet
        Debug.Log("winner is " + winner);
        playerBets[winner] = playerBets[winner] - 1;
        for (int i = 0; i < players; i++)
        {
            Debug.Log("Player " + playerOrder[i] + " has " + playerBets[i] + "left");
        }
        //If Its the last round => calculate lives
        if (currentRound == 0)
        {
            CalculateLifes();
            //Activate next round
            if (round == 1)
            {
                round = 4;
            }
            else
            {
                round -= 1;
            }
            if (players == 1)
            {
                Debug.Log("Last man standing");
            }
            else
            {
                StartRound();
            } 
        }
    }
    public void CalculateLifes()
    {
        for (int i = 0; i < players; i++)
        {
            playerLifes[i] = playerLifes[i] - Math.Abs(playerBets[i]);
            Debug.Log("Player " + playerOrder[i] + " remaining lifes :" + playerLifes[i]);
        }
        for (int i = 0; i < players; i++)
        {
            if (playerLifes[i] <= 0)
            {
                playerLifes.RemoveAt(i);
                playerOrder.RemoveAt(i); //mirar esto
                playerBets.RemoveAt(i);
                playerCards.RemoveAt(i);
                players -= 1;
            }
        }
    }

    public void ActivateNextPlayer()
    {
        //Activate next players cards
        for (int i = 1; i <= round; i++)
        {
            currentButton = GameObject.Find("GuessCardDeck_" + i + "_" + (currentPlayer));
            //UnityEngine.UI.Image currentImage = currentButton.GetComponent<UnityEngine.UI.Image>();
            UnityEngine.UI.Button yourButton = currentButton.GetComponent<UnityEngine.UI.Button>();
            yourButton.interactable = true;
        }
    }
    public void Bet(GameObject pressedButton)
    {
        Debug.Log("Bet");
        chosenBet = Int32.Parse(pressedButton.name.Substring(pressedButton.name.Length - 1, 1));
        currentBet += chosenBet;
        playerBets[playerCount-1] = chosenBet;
    }
}