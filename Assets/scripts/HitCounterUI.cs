using UnityEngine;
using TMPro;

public class HitCounterUI : MonoBehaviour
{
    public static HitCounterUI Instance { get; private set; }

    public TMP_Text hitText;
    private int hits = 0;

    void Awake()
    {
        Instance = this;
        UpdateUI();
    }

    public void AddHit()
    {
        hits++;
        UpdateUI();
    }

    private void UpdateUI()
    {
        if (hitText != null)
            hitText.text = $"HITS: {hits}";
    }
}
