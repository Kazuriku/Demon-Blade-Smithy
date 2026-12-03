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

    public void ClearInventory()
    {
        ownedKatanas.Clear();
        equippedKatana = null;
    }

    public void RestoreInventory(List<KatanaInstance> katanas, KatanaInstance equipped)
    {
        ownedKatanas.Clear();
        if (katanas != null)
        {
            ownedKatanas.AddRange(katanas);
        }
        equippedKatana = (equipped != null && ownedKatanas.Contains(equipped)) ? equipped : null;
    }

    public void AddKatana(KatanaInstance katana)
    {
        ownedKatanas.Add(katana);
        DataManager.Instance?.SaveGame();
    }

    public void EquipKatana(KatanaInstance katana)
    {
        if (ownedKatanas.Contains(katana))
        {
            equippedKatana = katana;
            DataManager.Instance?.SaveGame();
            Debug.Log($"Equipped {katana.data.katanaName}");
        }
    }

    public static int GetDismantleFragments(Rarity rarity)
    {
        switch (rarity)
        {
            case Rarity.Normal: return 5;
            case Rarity.Advanced: return 12;
            case Rarity.Rare: return 30;
            case Rarity.Epic: return 75;
            case Rarity.Legendary: return 200;
            case Rarity.Mythic: return 500;
            case Rarity.Yodo: return 1500;
            default: return 10;
        }
    }

    public void DismantleKatana(KatanaInstance katana)
    {
        if (ownedKatanas.Contains(katana) && katana != equippedKatana)
        {
            ownedKatanas.Remove(katana);
            
            // Give fragments based on rarity
            int fragmentsToGive = GetDismantleFragments(katana.data.rarity);
            ResourceManager.Instance.Fragments += fragmentsToGive;
            DataManager.Instance?.SaveGame();
            
            Debug.Log($"Dismantled {katana.data.katanaName} for {fragmentsToGive} fragments.");
        }
    }

    public static float GetKatanaScore(KatanaInstance k)
    {
        if (k == null || k.data == null) return 0f;
        return k.data.baseAttack * Mathf.Max(0.1f, k.data.attackSpeedModifier);
    }

    public void SortOwnedKatanas()
    {
        ownedKatanas.Sort((a, b) =>
        {
            if (a == equippedKatana && b != equippedKatana) return -1;
            if (b == equippedKatana && a != equippedKatana) return 1;
            float scoreB = GetKatanaScore(b);
            float scoreA = GetKatanaScore(a);
            int cmp = scoreB.CompareTo(scoreA);
            if (cmp != 0) return cmp;
            int rB = b?.data != null ? (int)b.data.rarity : 0;
            int rA = a?.data != null ? (int)a.data.rarity : 0;
            return rB.CompareTo(rA);
        });
    }

    public KatanaInstance GetBestOwnedKatana()
    {
        KatanaInstance best = null;
        float bestScore = -1f;
        foreach (var k in ownedKatanas)
        {
            float s = GetKatanaScore(k);
            if (s > bestScore)
            {
                bestScore = s;
                best = k;
            }
        }
        return best;
    }

    public bool EquipBestKatana()
    {
        KatanaInstance best = GetBestOwnedKatana();
        if (best != null && best != equippedKatana)
        {
            EquipKatana(best);
            return true;
        }
        return false;
    }

    public void GetDismantleLowerPreview(out int count, out int totalFragments)
    {
        count = 0;
        totalFragments = 0;
        if (ownedKatanas.Count <= 1) return;

        KatanaInstance refKatana = equippedKatana != null ? equippedKatana : GetBestOwnedKatana();
        float refScore = GetKatanaScore(refKatana);

        foreach (var k in ownedKatanas)
        {
            if (k == null || k.data == null || k == refKatana) continue;
            if (GetKatanaScore(k) <= refScore)
            {
                count++;
                totalFragments += GetDismantleFragments(k.data.rarity);
            }
        }
    }

    public int DismantleAllLowerKatanas(out int totalFragmentsGained)
    {
        totalFragmentsGained = 0;
        if (ownedKatanas.Count <= 1) return 0;

        if (equippedKatana == null)
        {
            EquipBestKatana();
        }

        KatanaInstance protectedKatana = equippedKatana != null ? equippedKatana : GetBestOwnedKatana();
        float refScore = GetKatanaScore(protectedKatana);

        int dismantledCount = 0;
        for (int i = ownedKatanas.Count - 1; i >= 0; i--)
        {
            KatanaInstance k = ownedKatanas[i];
            if (k == null || k.data == null || k == protectedKatana) continue;

            // Protect weapons strictly stronger than the currently equipped weapon
            if (GetKatanaScore(k) <= refScore)
            {
                totalFragmentsGained += GetDismantleFragments(k.data.rarity);
                ownedKatanas.RemoveAt(i);
                dismantledCount++;
            }
        }

        if (dismantledCount > 0 && ResourceManager.Instance != null)
        {
            ResourceManager.Instance.Fragments += totalFragmentsGained;
            DataManager.Instance?.SaveGame();
            Debug.Log($"Bulk dismantled {dismantledCount} lower katanas for +{totalFragmentsGained} Fragments.");
        }

        return dismantledCount;
    }
}
