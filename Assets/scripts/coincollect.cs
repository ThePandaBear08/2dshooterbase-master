using UnityEditor.Build.Content;
using UnityEngine;

public class coincollect : MonoBehaviour
{
    public int scoreValue = 1;

    void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            gamemanager gm = FindFirstObjectByType<gamemanager>();
            if(gm != null)
            {
                gm.addScore(scoreValue);
            }

            Destroy(gameObject);
        }
    }
}
