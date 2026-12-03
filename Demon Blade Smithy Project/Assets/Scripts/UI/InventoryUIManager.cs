using UnityEngine;
using UnityEngine.UI;
using TMPro;
using System.Collections.Generic;

public class InventoryUIManager : MonoBehaviour
{
    public static InventoryUIManager Instance { get; private set; }

    public Transform contentParent; // The Content object in ScrollView
    public GameObject slotPrefab;

    [Header("Action Bar Buttons")]
    public Button equipBestButton;
    public TextMeshProUGUI equipBestButtonText;
    public Button dismantleAllButton;
    public TextMeshProUGUI dismantleAllButtonText;

    private void Awake()
    {
        if (Instance == null) Instance = this;
        else Destroy(gameObject);
    }

    private void Start()
    {
        EnsureButtonsWired();
    }

    private void OnEnable()
    {
        EnsureButtonsWired();
        RefreshInventory();
    }

    private void EnsureButtonsWired()
    {
        if (equipBestButton == null)
        {
            Transform eb = transform.Find("EquipBestButton");
            if (eb != null) equipBestButton = eb.GetComponent<Button>();
        }
        if (equipBestButton != null)
        {
            if (equipBestButtonText == null) equipBestButtonText = equipBestButton.GetComponentInChildren<TextMeshProUGUI>(true);
            equipBestButton.onClick.RemoveAllListeners();
            equipBestButton.onClick.AddListener(OnClickEquipBest);
        }

        if (dismantleAllButton == null)
        {
            Transform da = transform.Find("DismantleAllButton");
            if (da != null) dismantleAllButton = da.GetComponent<Button>();
        }
        if (dismantleAllButton != null)
        {
            if (dismantleAllButtonText == null) dismantleAllButtonText = dismantleAllButton.GetComponentInChildren<TextMeshProUGUI>(true);
            dismantleAllButton.onClick.RemoveAllListeners();
            dismantleAllButton.onClick.AddListener(OnClickDismantleAllLower);
        }
    }

    public void OnClickEquipBest()
    {
        if (SoundManager.Instance != null) SoundManager.Instance.PlayUIClick();
        if (InventoryManager.Instance == null) return;

        if (InventoryManager.Instance.EquipBestKatana())
        {
            var eq = InventoryManager.Instance.equippedKatana;
            if (EffectManager.Instance != null && eq != null && eq.data != null)
            {
                EffectManager.Instance.ShowToastMessage($"최강 무기 장착: {eq.data.katanaName}", new Color(0.45f, 0.9f, 1f, 1f));
            }
            RefreshInventory();
        }
    }

    public void OnClickDismantleAllLower()
    {
        if (SoundManager.Instance != null) SoundManager.Instance.PlayUIClick();
        if (InventoryManager.Instance == null) return;

        int dismantledCount = InventoryManager.Instance.DismantleAllLowerKatanas(out int gainedFrags);
        if (dismantledCount > 0)
        {
            if (EffectManager.Instance != null)
            {
                EffectManager.Instance.ShowToastMessage($"하위 무기 {dismantledCount}개 일괄 분해! (+{gainedFrags:N0} 파편)", new Color(0.88f, 0.58f, 1f, 1f));
            }
            RefreshInventory();
        }
    }

    public void RefreshInventory()
    {
        if (InventoryManager.Instance == null) return;

        InventoryManager.Instance.SortOwnedKatanas();

        if (contentParent == null)
        {
            Transform content = transform.Find("Scroll View/Viewport/Content");
            if (content != null) contentParent = content;
            else return;
        }

        if (slotPrefab == null)
        {
#if UNITY_EDITOR
            slotPrefab = UnityEditor.AssetDatabase.LoadAssetAtPath<GameObject>("Assets/Prefabs/KatanaSlot.prefab");
#endif
            if (slotPrefab == null) return;
        }

        // Clear old slots
        foreach (Transform child in contentParent)
        {
            Destroy(child.gameObject);
        }

        // Create new slots
        foreach (KatanaInstance katana in InventoryManager.Instance.ownedKatanas)
        {
            GameObject slotObj = Instantiate(slotPrefab, contentParent);
            slotObj.transform.localScale = Vector3.one;

            LayoutElement le = slotObj.GetComponent<LayoutElement>();
            if (le == null) le = slotObj.AddComponent<LayoutElement>();
            le.minHeight = 100;

            KatanaSlotUI slotUI = slotObj.GetComponent<KatanaSlotUI>();
            if (slotUI != null)
            {
                slotUI.Setup(katana);
            }
        }

        RefreshActionBarButtons();
    }

    private void RefreshActionBarButtons()
    {
        if (InventoryManager.Instance == null) return;

        if (equipBestButton != null)
        {
            KatanaInstance best = InventoryManager.Instance.GetBestOwnedKatana();
            bool canEquipBetter = best != null && best != InventoryManager.Instance.equippedKatana;
            equipBestButton.interactable = canEquipBetter;
            if (equipBestButtonText != null)
            {
                equipBestButtonText.text = canEquipBetter
                    ? $"최강 장착 ({best.data.katanaName})"
                    : "최강 무기 장착 중";
            }
        }

        if (dismantleAllButton != null)
        {
            InventoryManager.Instance.GetDismantleLowerPreview(out int count, out int frags);
            dismantleAllButton.interactable = count > 0;
            if (dismantleAllButtonText != null)
            {
                dismantleAllButtonText.text = count > 0
                    ? $"하위 일괄 분해 ({count}개 | +{frags:N0} Frags)"
                    : "일괄 분해 대상 없음";
            }
        }
    }
}
