using UnityEngine;
using TMPro;

public class HitCounter : MonoBehaviour
{
    private int _hits = 0;

    [SerializeField] private TMP_Text hitText;

    private void OnCollisionEnter(Collision collision)
    {
        if (collision.gameObject.CompareTag("Projectile"))
        {
            _hits++;
            if (hitText != null)
            {
                hitText.text = $"HITS: {_hits}";
            }

          
            HitCounterUI.Instance?.AddHit();

          
            TargetSpawner spawner = Object.FindFirstObjectByType<TargetSpawner>();
            if (spawner != null)
            {
                spawner.OnTargetDestroyed(gameObject);
            }

            Destroy(collision.gameObject);
            gameObject.SetActive(false);
        }
    }
}

