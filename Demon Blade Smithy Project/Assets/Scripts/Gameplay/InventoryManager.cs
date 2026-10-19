using UnityEngine;
using System.Collections.Generic;

[System.Serializable]
public class KatanaInstance
{
    public string id;
    public KatanaData data;

    public KatanaInstance(KatanaData data)
    {
        this.data = data;
        this.id = System.Guid.NewGuid().ToString();
    }
}

public class InventoryManager : MonoBehaviour
{
    public static InventoryManager Instance { get; private set; }

    public List<KatanaInstance> ownedKatanas = new List<KatanaInstance>();
    public KatanaInstance equippedKatana;

    private void Awake()
    {
        if (Instance == null) Instance = this;
        else Destroy(gameObject);
    }

    public void AddKatana(KatanaInstance katana)
    {
        ownedKatanas.Add(katana);
    }

    public void EquipKatana(KatanaInstance katana)
    {
        if (ownedKatanas.Contains(katana))
        {
            equippedKatana = katana;
            Debug.Log($"Equipped {katana.data.katanaName}");
        }
    }

    public void DismantleKatana(KatanaInstance katana)
    {
        if (ownedKatanas.Contains(katana) && katana != equippedKatana)
        {
            ownedKatanas.Remove(katana);
            
            // Give fragments based on rarity
            int fragmentsToGive = ((int)katana.data.rarity + 1) * 10;
            ResourceManager.Instance.Fragments += fragmentsToGive;
            
            Debug.Log($"Dismantled {katana.data.katanaName} for {fragmentsToGive} fragments.");
        }
    }
}
