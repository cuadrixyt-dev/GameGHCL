// === GameManager.cs ===
// Attach to an empty GameObject called "GameManager"
// This script spawns notes for two lanes and handles input & scoring.
using UnityEngine;
using System.Collections.Generic;
using TMPro;

public class GameManager : MonoBehaviour
{
     

    public TextMeshProUGUI scoreText; // assign in the inspector
    

    [Header("Note & lane settings")]
    public GameObject notePrefab;            // prefab that has Note.cs + SpriteRenderer
    public Sprite[] noteSprites = new Sprite[2]; // two sprites: lane 0 and lane 1
    public Vector2[] lanePositions = new Vector2[2]; // world positions (x,y) where notes spawn

    [Header("Timing & movement")]
    public float spawnInterval = 0.7f;      // seconds between spawns
    public float noteSpeed = 4f;            // downward speed (units/sec)

    [Header("Hit settings")]
    public float hitY = -3.5f;              // y position of the hit line
    public float hitWindow = 0.5f;          // max distance from hitY considered a hit

    [Header("Input keys")]
    public KeyCode[] laneKeys = new KeyCode[2] { KeyCode.A, KeyCode.D };

    [Header("UI / scoring (simple)")]
    public int score = 0;

    float spawnTimer = 0f;
    List<Note> activeNotes = new List<Note>();

    public float totalTime = 90;

   void UpdateScoreText()
    {
        if (scoreText != null)
            scoreText.text = "Score: " + score;
    }

    void Start()
    {
        if (lanePositions.Length < 2)
        {
            UpdateScoreText();
            lanePositions = new Vector2[2] { new Vector2(-2f, 6f), new Vector2(2f, 6f) };
        }
    }

    void Update()
    {
        // spawning
        spawnTimer += Time.deltaTime;
        if (spawnTimer >= spawnInterval)
        {
            spawnTimer -= spawnInterval;
            SpawnRandomNote();
        }

        // input handling: check both lanes when key pressed
        for (int lane = 0; lane < 2; lane++)
        {
            if (Input.GetKeyDown(laneKeys[lane]))
            {
                TryHit(lane);
            }
        }

        // cleanup destroyed notes from list
        activeNotes.RemoveAll(n => n == null);
    }

    void SpawnRandomNote()
    {
        int lane = Random.Range(0, 2);
        Vector2 spawnPos = lanePositions[lane];

        GameObject go = Instantiate(notePrefab, spawnPos, Quaternion.identity);
        Note note = go.GetComponent<Note>();
        note.Initialize(lane, noteSpeed, hitY);

        // give the sprite for that lane
        SpriteRenderer sr = go.GetComponent<SpriteRenderer>();
        if (sr != null && noteSprites != null && noteSprites.Length > lane)
            sr.sprite = noteSprites[lane];

        activeNotes.Add(note);
    }

    void TryHit(int lane)
    {
        // find closest active note in that lane
        Note best = null;
        float bestDist = float.MaxValue;
        UpdateScoreText();


        foreach (var n in activeNotes)
        {
            if (n == null) continue;
            if (n.lane != lane) continue;

            float d = Mathf.Abs(n.transform.position.y - hitY);
            if (d < bestDist)
            {
                bestDist = d;
                best = n;
            }
        }

        if (best != null && bestDist <= hitWindow)
        {
            // Successful hit
            score += 100; // simple scoring
            best.Hit(); // destroys note (or plays animation)
            Debug.Log("Hit! Score=" + score);
        }
        else
        {
            // Miss
            score -= 50;
            Debug.Log("Miss! Score=" + score);
        }
    }
}
