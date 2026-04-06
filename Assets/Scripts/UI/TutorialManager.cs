using System.Collections;
using TMPro;
using UnityEngine;

public class TutorialManager : MonoBehaviour
{
    [SerializeField] private TextMeshProUGUI tutorialText;
    [SerializeField] private TowerPlacementUI placementUI;
    [SerializeField] private WaveManager waveManager;

    private int _tutorialStep = 1;
    private bool _firstKillShown = false;

    private void Start()
    {
        ShowStep(1);

        if (placementUI != null)
            placementUI.OnTowerPlaced += OnTowerPlaced;

        if (waveManager != null)
        {
            waveManager.OnWaveStarted += OnWaveStarted;
            waveManager.OnEnemyKilled += OnEnemyKilled;
        }
    }

    private void OnDestroy()
    {
        if (placementUI != null)
            placementUI.OnTowerPlaced -= OnTowerPlaced;

        if (waveManager != null)
        {
            waveManager.OnWaveStarted -= OnWaveStarted;
            waveManager.OnEnemyKilled -= OnEnemyKilled;
        }
    }

    private void ShowStep(int step)
    {
        if (tutorialText == null) return;
        switch (step)
        {
            case 1:
                tutorialText.text = "Click a tower below, then place on a green tile";
                tutorialText.gameObject.SetActive(true);
                break;
            case 2:
                tutorialText.text = "Press Start Wave to spawn enemies";
                tutorialText.gameObject.SetActive(true);
                break;
            case 3:
                tutorialText.text = "Gold earned!";
                tutorialText.gameObject.SetActive(true);
                StartCoroutine(HideAfterDelay(3f));
                break;
            default:
                tutorialText.gameObject.SetActive(false);
                break;
        }
    }

    private void OnTowerPlaced()
    {
        if (_tutorialStep == 1)
        {
            _tutorialStep = 2;
            ShowStep(2);
        }
    }

    private void OnWaveStarted(int wave)
    {
        if (_tutorialStep == 2)
        {
            _tutorialStep = 3;
            HideText();
        }
    }

    private void OnEnemyKilled(Enemy enemy)
    {
        if (_tutorialStep == 3 && !_firstKillShown)
        {
            _firstKillShown = true;
            _tutorialStep = 4;
            ShowStep(3);
        }
    }

    private void HideText()
    {
        if (tutorialText != null)
            tutorialText.gameObject.SetActive(false);
    }

    private IEnumerator HideAfterDelay(float delay)
    {
        yield return new WaitForSeconds(delay);
        HideText();
    }
}
