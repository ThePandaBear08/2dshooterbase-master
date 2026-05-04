using UnityEngine;
using UnityEngine.UI;

public class gamemanager : MonoBehaviour
{
    public int score = 0;
    public Text scoreText;
    public void addScore(int amount)
        {
        score += amount;
        if (scoreText != null)
            scoreText.text = "score:" + score;
        else
            Debug.Log("score:" + score);
    }
}
