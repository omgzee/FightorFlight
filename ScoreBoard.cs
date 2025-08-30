using UnityEngine;
using TMPro;
using Unity.VisualScripting;

public class ScoreBoard : MonoBehaviour
{
    int score = 0;
    [SerializeField] TextMeshProUGUI scoreText;

    private void Start()
    {
        if (scoreText != null)
        {
            scoreText.text = "Ready to Play";
        }
      
    }
    public void IncreaseScore(int amountToIncrease)
    {
        score += amountToIncrease;
        scoreText.text = score.ToString();

    }

}
