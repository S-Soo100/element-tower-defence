using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class TowerButton : MonoBehaviour
{
    [SerializeField] private TowerPlacementUI placementUI;
    [SerializeField] private int towerIndex;
    [SerializeField] private TowerData towerData;

    private void Start()
    {
        var btn = GetComponent<Button>();
        if (btn != null)
            btn.onClick.AddListener(OnClick);

        // Show cost on button label if TMP exists
        var label = GetComponentInChildren<TextMeshProUGUI>();
        if (label != null && towerData != null)
            label.text = $"{towerData.towerName}\n{towerData.cost}G";
    }

    public void OnClick()
    {
        placementUI?.SelectTower(towerIndex);
    }
}
