using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using static UnityEngine.PlayerLoop.EarlyUpdate;


public class GameManager : MonoBehaviour
{
    public static GameManager Instance;

    public BallLauncher launcher;
    public BallResetController resetController;

    private bool levelCompleted;

    private void Awake()
    {
        Instance = this;
    }
    private void Start()
    {
        OnLevelLoad();
    }


    public IEnumerator OnWin()
    {
        if (levelCompleted)
            yield break;

        levelCompleted = true;
        WinPanel.SetActive(true);
        yield return new WaitForSeconds(1f);
        WinPanel.SetActive(false);
        ScoreUpdate(100);// Score update on win
        Debug.Log("LEVEL COMPLETE");

        // Next Level
        yield return new WaitForSeconds(.5f);
        
        GoToNextLevel();
        resetController.ResetBall();

        levelCompleted = false;
    }

    public IEnumerator OnFail()
    {
        FailedPanel.SetActive(true);
        yield return new WaitForSeconds(1f);
        ScoreUpdate(-10);// Score update on fail

        FailedPanel.SetActive(false);
        yield return new WaitForSeconds(0.5f);

        resetController.ResetBall();
    }

    //Implemented because if player drop on same pillar or when ball is stuck

    public IEnumerator CheckBallStopped()
    {
        while (launcher.IsLaunched)
        {
            if (launcher.ballRb.linearVelocity.magnitude < 0.05f)
            {
                yield return new WaitForSeconds(2f);

                if (launcher.ballRb.linearVelocity.magnitude < 0.05f)
                {                   
                    yield break;
                }
            }

            yield return null;
        }
    }

    //Level Change and win condition
    public GameLevel currentLevel;

    public Transform ballPosition;
    public List<Vector2> ballStartingPosList = new();

    public List<GameObject> gameLevelStoringList = new();

    void GoToNextLevel()
    {
        int nextLevel = (int)currentLevel + 1;

        if (nextLevel < gameLevelStoringList.Count)
        {
            currentLevel = (GameLevel)nextLevel;
        }
        else
        {
            restartBtn.SetActive(true);
        }
        OnLevelLoad();
    }

    private void OnLevelLoad()
    {
        switch (currentLevel)
        {
            case GameLevel.Level1:
                LoadLevel(0);
                break;

            case GameLevel.Level2:
                LoadLevel(1);
                break;

            case GameLevel.Level3:
                LoadLevel(2);
                break;
        }
    }

    private void LoadLevel(int index)
    {
        for (int i = 0; i < gameLevelStoringList.Count; i++)
        {
            if (i == index)
            {

                ballPosition.position = ballStartingPosList[i];
            }
            gameLevelStoringList[i].SetActive(i == index);
        }
    }


    /////UI Elements//////
    public GameObject restartBtn;
    public GameObject WinPanel;
    public GameObject FailedPanel;
    public Text Scoretext;
    public int score;

    private void ScoreUpdate(int value)
    {
        if (score >= 0)
        {
            score = score + value;
        }
        Scoretext.text = score.ToString();
      
    }

    public void RestartGame()
    {
        restartBtn.SetActive(false);
        currentLevel = GameLevel.Level1;
        OnLevelLoad();
    }
}
public enum GameLevel 
{
    Level1, Level2, Level3
}
