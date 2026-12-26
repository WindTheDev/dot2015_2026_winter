
using UnityEngine;
using TMPro;

public class HUD : MonoBehaviour
{
    [SerializeField] private TMP_Text coinsText;
    [SerializeField] private TMP_Text livesText;
    [SerializeField] private TMP_Text timeText;

    // Copy the numbers from the GameManager every frame.
    private void Update()
    {
        GameManager gm = GameManager.Instance;
        coinsText.text = "x " + gm.Coins;
        livesText.text = "x " + gm.Lives;
        timeText.text = "TIME " + Mathf.CeilToInt(gm.TimeLeft);
    }
}
