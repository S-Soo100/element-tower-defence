using System;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;

public class TowerPlacementUI : MonoBehaviour
{
    [SerializeField] private TowerData[] towerDataList;
    [SerializeField] private Transform towerParent;
    [SerializeField] private GameObject towerPrefab;
    [SerializeField] private Transform projectileParent;
    [SerializeField] private GameObject highlightGreenPrefab;
    [SerializeField] private GameObject highlightRedPrefab;

    private TowerData _selectedTower;
    private GameObject _currentHighlight;
    private Camera _cam;

    public event Action OnTowerPlaced;

    private void Awake()
    {
        _cam = Camera.main;
    }

    public void SelectTower(int index)
    {
        if (index < 0 || index >= towerDataList.Length) return;
        _selectedTower = towerDataList[index];
    }

    public void SelectTower(TowerData data)
    {
        _selectedTower = data;
    }

    public void Deselect()
    {
        _selectedTower = null;
        DestroyHighlight();
    }

    private void Update()
    {
        if (_selectedTower == null)
        {
            DestroyHighlight();
            return;
        }

        if (GridManager.Instance == null || _cam == null) return;

        var mouse = Mouse.current;
        if (mouse == null) return;

        Vector2 screenPos = mouse.position.ReadValue();
        Vector3 worldPos = _cam.ScreenToWorldPoint(new Vector3(screenPos.x, screenPos.y, -_cam.transform.position.z));
        worldPos.z = 0f;

        Vector2Int cell = GridManager.Instance.WorldToCell(worldPos);
        Vector3 cellWorld = GridManager.Instance.CellToWorld(cell);

        bool canPlace = GridManager.Instance.IsPlaceable(cell) &&
                        GameManager.Instance.Gold >= _selectedTower.cost;

        UpdateHighlight(cellWorld, canPlace);

        if (mouse.leftButton.wasPressedThisFrame && !EventSystem.current.IsPointerOverGameObject())
        {
            if (canPlace)
                PlaceTower(cell);
            else
                Deselect();
        }

        if (mouse.rightButton.wasPressedThisFrame)
            Deselect();
    }

    private void UpdateHighlight(Vector3 pos, bool canPlace)
    {
        DestroyHighlight();
        var prefab = canPlace ? highlightGreenPrefab : highlightRedPrefab;
        if (prefab != null)
            _currentHighlight = Instantiate(prefab, pos, Quaternion.identity);
    }

    private void DestroyHighlight()
    {
        if (_currentHighlight != null)
        {
            Destroy(_currentHighlight);
            _currentHighlight = null;
        }
    }

    private void PlaceTower(Vector2Int cell)
    {
        if (!GameManager.Instance.SpendGold(_selectedTower.cost)) return;

        Vector3 pos = GridManager.Instance.CellToWorld(cell);
        GridManager.Instance.OccupyTile(cell);

        var go = Instantiate(towerPrefab, pos, Quaternion.identity, towerParent);
        var tower = go.GetComponent<Tower>();
        tower.Initialize(_selectedTower, projectileParent);

        OnTowerPlaced?.Invoke();
        Deselect();
    }
}
