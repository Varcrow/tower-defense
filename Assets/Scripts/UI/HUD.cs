using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class HUD : MonoBehaviour
{
  [Header("HUD Components")]
  public TMP_Text currencyText;
  public TMP_Text waveCountText;
  public Image fill;
  public Button startWaveButton;
  public Button speedButton;
  public TMP_Text speedButtonText;

  public void SetCurrency(int value)
  {
    currencyText.text = "$" + value.ToString();
  }

  public void SetHealth(float current, float max)
  {
    fill.fillAmount = current / max;
  }

  public void SetWave(int currentWave, int maxWaves)
  {
    waveCountText.text = $"{currentWave} / {maxWaves}";
  }

  public void SetSpeedLabel(float speed) {
    speedButtonText.text = $"{speed}x";
  }
}
