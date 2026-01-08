// === Note.cs ===
// Attach to the note prefab. The prefab should have a SpriteRenderer and a small Collider2D
using UnityEngine;

public class Note : MonoBehaviour
{
    [HideInInspector]
    public int lane = 0;
    [Header("Note speed settings")]
    public float speed = 0f;

    float hitY = -3.5f;

    bool alive = true;
    
    // call this right after instantiating
    public void Initialize(int laneIndex, float moveSpeed, float hitYPos)
    {
        lane = laneIndex;
        speed = moveSpeed;
        hitY = hitYPos;
    }

    void Update()
    {
        if (!alive) return;
        // move down along y axis
        transform.position += Vector3.down * speed * Time.deltaTime;

        // if below screen (far past hitY), consider it missed and destroy
        if (transform.position.y < hitY - 3f)
        {
            Destroy(gameObject);
        }
    }

    public void Hit()
    {
        if (!alive) return;
        alive = false;
        // placeholder for hit effect: could play particle, sound, animation
        Destroy(gameObject);
    }
}


/*

=== Setup Instructions ===
1) Create a new Unity project (2D template recommended).

2) Create a Note prefab:
   - Create an empty GameObject in the scene, name it "NotePrefab".
   - Add a SpriteRenderer component.
   - Add a BoxCollider2D (set isTrigger = true or false — not required for this simple version).
   - Attach the Note.cs script to it.
   - Drag the NotePrefab from the hierarchy into the Project view to make a prefab, then delete the scene instance.

3) Create a GameManager:
   - Create an empty GameObject named "GameManager".
   - Attach GameManager.cs to it.
   - Assign the Note prefab you created to the GameManager.notePrefab field.
   - Assign two sprites to GameManager.noteSprites[0] and [1].
   - Adjust lanePositions (x: -2 and 2, y: spawn Y, e.g. 6).
   - Optionally tweak spawnInterval, noteSpeed, hitY and hitWindow.
   - Set laneKeys to the keys you want (default A and D).

4) Camera and play:
   - Make sure your camera shows the lanes from spawn Y down past hitY.
   - Press Play and press A/D to hit notes as they pass near the hitY value.

This is intentionally minimal: expand by adding audio, judgement windows, a UI text element for score, particle effects, or different note patterns instead of random lanes.
*/
