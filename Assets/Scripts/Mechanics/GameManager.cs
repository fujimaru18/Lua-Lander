using System;
using System.Collections.Generic;
using Unity.Cinemachine;
using UnityEditor;
using UnityEngine;
using UnityEngine.SceneManagement;

public class GameManager : MonoBehaviour
{
    public static GameManager Instance { get; private set; }
    private static int totalScore;
    private static int levelNumber = 1;

    public static void ResetStaticData()
    {
        totalScore = 0;
        levelNumber = 1;
    }
    public event EventHandler OnGamePaused;
    public event EventHandler OnGameResumed;
    [SerializeField] private List<GameLevel> gameLevelList;
    [SerializeField] private CinemachineCamera cinemachineCamera;

    private int score;
    private float timer;
    private bool isTimerActive;
    [SerializeField] private Lander lander;
    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }
        Instance = this;
    }

    private void Start()
    {
        lander.OnCoinPickup += Lander_OnCoinPickedUp;
        lander.OnLanded += Lander_OnLanded;
        lander.OnStateChanged += Lander_OnStateChanged;

        GameInput.Instance.OnMenuButtonPressed += GameInput_OnMenuButtonPressed;
        LoadCurrentLevel();
    }

    private void GameInput_OnMenuButtonPressed(object sender, EventArgs e)
    {
        PauseUnpauseGame();
    }
    private void Lander_OnStateChanged(object sender, Lander.OnStateChangedEventArgs e)
    {
        isTimerActive = e.state == Lander.State.Normal;
        if (e.state == Lander.State.Normal)
        {
            cinemachineCamera.Target.TrackingTarget = Lander.Instance.transform;
            CinemachineCameraZoom2D.Instance.SetNormalOrthographicSize();
        }
    }

    private void Update()
    {
        // Update the timer
        if (isTimerActive)
        {
            timer += Time.deltaTime;
        }
    }

    public float GetTime()
    {
        return timer;
    }
    private void Lander_OnLanded(object sender, Lander.LandingEventArgs e)
    {
        AddScore(e.landingScore);
    }

    private void Lander_OnCoinPickedUp(object sender, Lander.CoinPickupEventArgs e)
    {
        AddScore(e.coinValue);
    }

    private void AddScore(int score)
    {
        this.score += score;
        Debug.Log("Score added: " + score);
        Debug.Log("Total score: " + this.score);
    }

    public int GetScore()
    {
        return score;
    }
    public int GetTotalScore()
    {
        return totalScore;
    }
    private void LoadCurrentLevel()
    {
        GameLevel gameLevel = GetGameLevel();
        GameLevel spawnGameLevel = Instantiate(gameLevel, Vector3.zero, Quaternion.identity);
        Lander.Instance.transform.position = spawnGameLevel.GetLanderStartPosition();
        cinemachineCamera.Target.TrackingTarget = spawnGameLevel.GetCameraStartTargetTransform();
        CinemachineCameraZoom2D.Instance.SetTargetOrthographicSize(spawnGameLevel.GetZoomOutOrthographicSize());
    }
    private GameLevel GetGameLevel()
    {
        foreach (GameLevel gameLevel in gameLevelList)
        {
            if (gameLevel.GetLevelNumber() == levelNumber)
            {
                return gameLevel;
            }
        }
        return null;
    }
    public void GoToNextLevel()
    {
        levelNumber++;
        totalScore += score;
        if(GetGameLevel() == null)
        {
            SceneLoader.LoadScene(SceneLoader.Scene.GameOverScene);
        }
        else
        {
            SceneLoader.LoadScene(SceneLoader.Scene.GameScene);
        }
    }
    public void RetryLevel()
    {
        SceneLoader.LoadScene(SceneLoader.Scene.GameScene);
    }
    public int GetLevel()
    {
        return levelNumber;
    }
    public void PauseUnpauseGame()
    {
        if (Time.timeScale == 1f)
        {
            PauseGame();
        }
        else
        {
            ResumeGame();
        }
    }
    public void PauseGame()
    {
        Time.timeScale = 0f;
        OnGamePaused?.Invoke(this, EventArgs.Empty);
    }
    public void ResumeGame()
    {
        Time.timeScale = 1f;
        OnGameResumed?.Invoke(this, EventArgs.Empty);
    }
}
