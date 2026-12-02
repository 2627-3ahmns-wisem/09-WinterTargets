using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;
using TMPro;

public class GameManager : MonoBehaviour
{
    public GameObject[] targets;
    public GameObject parentOfTargets;
    public GameObject winSprite;
    public Text scoreText;
    public Text timerText;
    public float randomValue;
    public int randomIndex = 0;
    public GameObject restartButton;
    
    private int score = 0;
    private bool win = false;
    private float timeRemaining = 60f;
    private bool gameActive = true;
   

    private void Start()
    {
        
        score = 0;
        timeRemaining = 60f;
        gameActive = true;

        scoreText.text = score.ToString();
        timerText.text = "60";

        winSprite.SetActive(false);
        restartButton.SetActive(false);

        InvokeRepeating("Spawn", 1f, 1f);
    }

    private void Update()
    {
        if (!gameActive)
        {
            return;
        }
        timerText.text = Mathf.CeilToInt(timeRemaining).ToString();

        timeRemaining -= Time.deltaTime;

        if (timeRemaining <= 0)
        {
            EndGame();
            CancelInvoke("Spawn");
        }

       

        //every shoot (clicking left mouse button) produce a shooting sound.
        if (Input.GetMouseButtonDown(0))
        {
            gameObject.GetComponent<AudioSource>().Play();
        }
        
    }

    //Spawn a target at a random position within a specified x and y range.
    //Instantiate (make a concrete GameObject, i.e., a clone from the given prefeb target) the target as a child
    //of the GameObject ParentTargets. In this case transform.localPosition instead of transform.position is important!!
    private void Spawn()
    {
        Debug.Log("Neues Target wird erstellt!");
        float randomX = Random.Range(-365f, 365f);
        float randomY = Random.Range(-202f,202f);

        Vector2 random2DPosition = new Vector2(randomX, randomY);

        if (targets == null || targets.Length < 3)
        {
            Debug.LogError("Please assign 3 targets!");
            return;
        }

        randomValue = Random.Range(0f, 100f);

        Debug.Log(randomIndex);
        GameObject newTarget = Instantiate(targets[randomIndex], parentOfTargets.transform);

         // 60% chance for target 1
        if (randomValue < 60f)
        {
            randomIndex = 0;
        }
        // 30% chance for target 2
        else if (randomValue < 90f)
        {
            randomIndex = 1;
        }
        // 10% chance for target 3
        else
        {
            randomIndex = 2;
        }
        
        newTarget.transform.localPosition = random2DPosition;
        RectTransform parentRect = parentOfTargets.GetComponent<RectTransform>();
        RectTransform targetRect = newTarget.GetComponent<RectTransform>();
        


    }

    //is called in the class Target
    public void IncrementScore(int points)
    {
        score += points;
        print(score);

        scoreText.text = score.ToString();
        
         

        
    }
    private void EndGame()
    {
        gameActive = false;

        CancelInvoke("Spawn");

        winSprite.SetActive(true);
        restartButton.SetActive(true);

        Debug.Log("Spiel beendet! Endstand: " + score);
    }

    public void RestartGame()
    {
       UnityEngine.SceneManagement.SceneManager.LoadScene(UnityEngine.SceneManagement.SceneManager.GetActiveScene().buildIndex);


    }
}
