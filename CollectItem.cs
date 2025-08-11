using UnityEngine;

public class CollectItem : MonoBehaviour
{
    public int points = 10;

    void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            ScoreManager.Instance.AddScore(points);
            Destroy(gameObject);
        }
    }
}
