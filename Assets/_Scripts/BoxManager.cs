using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;

public class BoxManager : MonoBehaviour
{
    private string correctGemOrder = "BlueRedGreen";
    private string enteredGemOrder = "";
    private int amountOfGems = 3;
    private int currentGem = 0;
    public Animator boxAnimator;
    public Gem[] gems;
    public UnityEvent gameIsWon;

    public void GemSelect(Gem gem)
    {
        enteredGemOrder += gem.gemColorName;

        currentGem += 1;
        if (currentGem == amountOfGems)
        {
            CompareGemOrder();
        }

        print("Entered Gem Order: " + enteredGemOrder);
    }

    public void CompareGemOrder()
    {
        if (enteredGemOrder == correctGemOrder)
        {
            CompleteGame();
        }
        else
        {
            ResetGame();
        }
    }

    private void CompleteGame()
    {
        gameIsWon.Invoke();
    }

    void ResetGame()
    {
        enteredGemOrder = "";
        currentGem = 0;

        foreach (Gem gem in gems)
        {
            gem.ChangeEmission(false);
        }
    }
}
