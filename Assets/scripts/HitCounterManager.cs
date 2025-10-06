using UnityEngine;
using TMPro; 
public class HitCounterManager : MonoBehaviour
{
    public static HitCounterManager Instance { get; private set; }

    public TMP_Text hitText; 

    private int _hits = 0;

    private void Awake()
    {
        
        if (Instance == null) Instance = this;
        else Destroy(gameObject);

        UpdateUI();
    }

    public void AddHit()
    {
        _hits++;
        UpdateUI();
    }

    private void UpdateUI()
    {
        if (hitText != null)
            hitText.text = $"Hits: {_hits}";
    }
}
