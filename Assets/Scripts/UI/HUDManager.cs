using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class HUDManager : MonoBehaviour
{
    [SerializeField] private TextMeshProUGUI goldText;
    [SerializeField] private TextMeshProUGUI lifeText;
    [SerializeField] private TextMeshProUGUI waveText;
    [SerializeField] private Button waveStartButton;

    private void Start()
    {
        if (GameManager.Instance != null)
        {
            GameManager.Instance.OnGoldChanged += UpdateGoldText;
            GameManager.Instance.OnLivesChanged += UpdateLifeText;
            UpdateGoldText(GameManager.Instance.Gold);
            UpdateLifeText(GameManager.Instance.Lives);
        }

        if (WaveManager.Instance != null)
        {
            WaveManager.Instance.OnWaveStarted += OnWaveStarted;
            WaveManager.Instance.OnWaveCleared += OnWaveCleared;
        }

        UpdateWaveText(0);
        UpdateButtonState();
    }

    private void OnDestroy()
    {
        if (GameManager.Instance != null)
        {
            GameManager.Instance.OnGoldChanged -= UpdateGoldText;
            GameManager.Instance.OnLivesChanged -= UpdateLifeText;
        }
        if (WaveManager.Instance != null)
        {
            WaveManager.Instance.OnWaveStarted -= OnWaveStarted;
            WaveManager.Instance.OnWaveCleared -= OnWaveCleared;
        }
    }

    private void UpdateGoldText(int gold)
    {
        if (goldText != null) goldText.text = $"Gold: {gold}";
    }

    private void UpdateLifeText(int lives)
    {
        if (lifeText != null) lifeText.text = $"Life: {lives}";
    }

    private void UpdateWaveText(int wave)
    {
        if (waveText != null) waveText.text = $"Wave: {wave}";
    }

    private void OnWaveStarted(int wave)
    {
        UpdateWaveText(wave);
        UpdateButtonState();
    }

    private void OnWaveCleared(int wave)
    {
        UpdateButtonState();
    }

    private void UpdateButtonState()
    {
        if (waveStartButton == null || WaveManager.Instance == null) return;
        waveStartButton.interactable = WaveManager.Instance.Phase == GamePhase.Prepare
                                       && !GameManager.Instance.IsGameEnded();
    }

    public void OnStartWaveButton()
    {
        WaveManager.Instance?.StartWave();
        UpdateButtonState();
    }
}
