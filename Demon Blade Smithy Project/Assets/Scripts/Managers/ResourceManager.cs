using System;
using UnityEngine;

public class ResourceManager : MonoBehaviour
{
    public static ResourceManager Instance { get; private set; }

    public event Action OnResourcesChanged;

    private void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
            DontDestroyOnLoad(gameObject);
        }
        else
        {
            Destroy(gameObject);
        }
    }

    public int Gold
    {
        get => (DataManager.Instance != null && DataManager.Instance.CurrentData != null) ? DataManager.Instance.CurrentData.gold : 0;
        set
        {
            if (DataManager.Instance == null || DataManager.Instance.CurrentData == null) return;
            DataManager.Instance.CurrentData.gold = value;
            OnResourcesChanged?.Invoke();
        }
    }

    public int Ores
    {
        get => (DataManager.Instance != null && DataManager.Instance.CurrentData != null) ? DataManager.Instance.CurrentData.ores : 0;
        set
        {
            if (DataManager.Instance == null || DataManager.Instance.CurrentData == null) return;
            DataManager.Instance.CurrentData.ores = value;
            OnResourcesChanged?.Invoke();
        }
    }

    public int Fragments
    {
        get => (DataManager.Instance != null && DataManager.Instance.CurrentData != null) ? DataManager.Instance.CurrentData.fragments : 0;
        set
        {
            if (DataManager.Instance == null || DataManager.Instance.CurrentData == null) return;
            DataManager.Instance.CurrentData.fragments = value;
            OnResourcesChanged?.Invoke();
        }
    }

    public void ForceUpdateUI()
    {
        OnResourcesChanged?.Invoke();
    }

    public void AddGold(int amount)
    {
        Gold += amount;
    }

    public void ConsumeGold(int amount)
    {
        Gold -= amount;
    }

    public bool HasEnoughGold(int amount)
    {
        return Gold >= amount;
    }

    public void ConsumeFragments(int amount)
    {
        Fragments -= amount;
    }
}
