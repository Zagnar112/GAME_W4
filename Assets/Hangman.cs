using UnityEngine;
using System.Collections.Generic;
using TMPro;

public class Hangman : MonoBehaviour
{
    public string correctWord;
    public string[] words;
    public string lettersGuessed;
    public int attemptsRemaining = 3;
    public TMP_Text wordText;
    public TMP_Text attemptsText;
    public TMP_Text guessedLettersText;
    public TMP_InputField guessInput;

    void Start()
    {
        LoadWords();
        ResetGame();
    }

    void LoadWords()
    {
        TextAsset wordFile = Resources.Load<TextAsset>("wordlist");

        if (wordFile != null)
        {
            words = wordFile.text.Split('\n');
        }
        else
        {
            Debug.LogError("Word list file not found!");
        }
    }

    void ChooseWord()
    {
        correctWord = words[Random.Range(0, words.Length)].Trim().ToUpper();
    }

    public void ResetGame()
    {
        ChooseWord();
        lettersGuessed = "";
        attemptsRemaining = 3;
        guessInput.text = "";

        UpdateText();
    }

    public void SubmitGuess()
    {
        string input = guessInput.text.ToUpper();

        if (input.Length != 1)
        {
            guessInput.text = "";
            return;
        }

        char guessedLetter = input[0];

        if (lettersGuessed.Contains(guessedLetter.ToString()))
        {
            guessInput.text = "";
            return;
        }

        lettersGuessed += guessedLetter;

        if (!correctWord.Contains(guessedLetter.ToString()))
        {
            attemptsRemaining--;
        }

        guessInput.text = "";
        UpdateText();
    }

    void UpdateText()
    {
        string displayedWord = "";

        foreach (char c in correctWord)
        {
            if(lettersGuessed.Contains(c.ToString()))
            {
                displayedWord += c;
            }
            else
            {
                displayedWord += "-";
            }
        }

        wordText.text = displayedWord;
        attemptsText.text = "Attempts Remaining: " + attemptsRemaining;
        guessedLettersText.text = "Guessed Letters: " + lettersGuessed;

        if (!displayedWord.Contains("-"))
        {
            attemptsText.text = "You Win!";
        }

        if (attemptsRemaining <= 0)
        {
            wordText.text = correctWord;
            attemptsText.text = "You Lose!";
        }
    }
}
