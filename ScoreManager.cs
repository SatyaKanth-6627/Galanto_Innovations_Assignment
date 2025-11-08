using UnityEngine;

public class ScoreManager : MonoBehaviour
{
    public static ScoreManager instance;
    private int score;

    void Awake() => instance = this;

    public void UpdateScore(int updateValue)
    {
        score += updateValue;
        Debug.Log($"Current Score: {score}");
    }
}
