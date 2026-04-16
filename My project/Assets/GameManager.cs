// === GameManager.cs ===
// Attach to an empty GameObject called "GameManager"
// This script spawns notes for two lanes and handles input & scoring.
using UnityEngine;
using System.Collections.Generic;
using TMPro;
public class GameManager : MonoBehaviour
{
    public float noteSpeed = 4f;            // downward speed (units/sec)

    [Header("Hit settings")]
    public float hitY = -3.5f;              // y position of the hit line
    public float hitWindow = 0.5f;          // max distance from hitY considered a hit

    [Header("Input keys")]
    public KeyCode[] laneKeys = new KeyCode[2] { KeyCode.A, KeyCode.D };

    [Header("UI / scoring (simple)")]
    public int score = 0;





    class RandomNote{
        int robert;
        static int[] johnny;
        RandomNote(int robert){
                this.robert = robert;  
        }
        public int getRobert () {
    return this.robert;
    }
    public void setRobert( int robert) {
    this.robert = robert;
    }

        public static int[] RandomList(int robert){
            int al;
            for (int i=0;i>robert;i++){
             al = UnityEngine.Random.Range(0, 1);
                johnny[i]=al;
            }
            return johnny;
        }
    }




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
            lanePositions = new Vector2[] { new Vector2(-2f, 6f), new Vector2(2f, 6f) };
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

        //Randomnote.Randomlist()

        // input handling: check both lanes when key pressed
        for (int lane = 0; lane < 1; lane++)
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
    



    Vector2 spawnPos = lanePositions[lane];

    GameObject go = Instantiate(notePrefab, spawnPos, Quaternion.identity);
    Note note = go.GetComponent<Note>();
    note.Initialize(lane, noteSpeed, hitY);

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
