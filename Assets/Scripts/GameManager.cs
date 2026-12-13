using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class GameManager : MonoBehaviour
{
    public GameObject gameOverScreen;
    public GameObject gamePauseScreen;
    public TextMeshProUGUI scoreText;
    public TextMeshProUGUI timeLeftText;
    public GameObject titleScreen;

    public List<GameObject> targetPrefabs;

    private int score;
    private float _timeleft;
    private float spawnRate = 1.5f;
    public bool isGameActive;

    private float spaceBetweenSquares = 2.5f; 
    private float minValueX = -3.75f; //  x value of the center of the left-most square
    private float minValueY = -3.75f; //  y value of the center of the bottom-most square
    
    // Start , removing title screen, reseting score, and adjusting spawnRate based on difficulty button clicked
    public void StartGame(int difficulty)
    {
        Time.timeScale = 1f;
        _timeleft = 120.0f;
        _timeleft /= difficulty;
        spawnRate /= difficulty;
        isGameActive = true;
        DisplayTimer();
        StartCoroutine(SpawnTarget());
        score = 0;
        UpdateScore(0);
        titleScreen.SetActive(false);
        scoreText.gameObject.SetActive(true);
        timeLeftText.gameObject.SetActive(true);
    }

    public void Update()
    {
        if(isGameActive)
        {
            DisplayTimer();
        }
        if (Input.GetKeyDown(KeyCode.Escape) && isGameActive)
        {
            PauseGame();
        }
    }

    // While game is active spawn a random target
    IEnumerator SpawnTarget()
    {
        while (isGameActive)
        {
            yield return new WaitForSeconds(spawnRate);
            int index = Random.Range(0, targetPrefabs.Count);

            if (isGameActive)
            {
                Instantiate(targetPrefabs[index], RandomSpawnPosition(), targetPrefabs[index].transform.rotation);
            }
            
        }
    }

    private float CalculateTimer()
    {
        _timeleft -= Time.deltaTime;
        if (_timeleft < 0)
        {
            GameOver();
        }
        return _timeleft;
    }

    // Generate a random spawn position based on a random index from 0 to 3
    Vector3 RandomSpawnPosition()
    {
        float spawnPosX = minValueX + (RandomSquareIndex() * spaceBetweenSquares);
        float spawnPosY = minValueY + (RandomSquareIndex() * spaceBetweenSquares);

        Vector3 spawnPosition = new Vector3(spawnPosX, spawnPosY, 0);
        return spawnPosition;

    }

    // Generates random square index from 0 to 3, which determines which square the target will appear in
    int RandomSquareIndex()
    {
        return Random.Range(0, 4);
    }

    // Update score with value from target clicked
    public void UpdateScore(int scoreToAdd)
    {
        score += scoreToAdd;
        scoreText.text = "Score : " + score;
    }

    public void DisplayTimer()
    {
        timeLeftText.text = "Time : " + Mathf.Round(CalculateTimer());
    }
  
    // Stop game, bring up game over text and restart button
    public void GameOver()
    {
        gameOverScreen.SetActive(true);
        isGameActive = false;
    }

    // Restart game by reloading the scene
    public void RestartGame()
    {
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }

    public void PauseGame()
    {
        Time.timeScale = 0f;
        gamePauseScreen.SetActive(true);
        isGameActive = false;
    }

    public void ResumeGame()
    {
        Time.timeScale = 1f;
        isGameActive = true;
        gamePauseScreen.SetActive(false);
    }

    public void MainMenu()
    {
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }

    public void QuitGame()
    {
        Application.Quit();
    }
}