using System;
using System.Collections.Generic;
using System.IO;
using System.Security.Cryptography;
using System.Text;
using UnityEngine;

[Serializable]
public class SavedKatanaEntry
{
    public string id;
    public string katanaName;
}

[Serializable]
public class SaveData
{
    public long lastPlayTimeBinary;
    public int gold;
    public int fragments;
    public int ores;
    
    public int furnaceLevel = 0;
    public int characterLevel = 0;
    public int soulLevel = 0;
    public int currentStage = 0; // 0-indexed stage progress
    public int maxUnlockedStage = 0; // Highest reached stage (0-indexed)
    public bool autoBossChallenge = true; // Whether to automatically challenge the boss upon reaching kill count
    public int lastSeenStoryStage = -1;
    public bool seenFinalBossIntro = false;

    public List<SavedKatanaEntry> ownedKatanas = new List<SavedKatanaEntry>();
    public string equippedKatanaId = "";
}

public class DataManager : MonoBehaviour
{
    public static DataManager Instance { get; private set; }

    public SaveData CurrentData;
    public bool IsDataLoaded { get; private set; } = false;

    private readonly byte[] Key = Encoding.UTF8.GetBytes("YodoSmithySecretKey1234567890123"); // 32 bytes for AES-256
    private readonly byte[] IV = Encoding.UTF8.GetBytes("YodoInitVector12"); // 16 bytes

    private string saveFilePath;

    private void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
            DontDestroyOnLoad(gameObject);
            saveFilePath = Path.Combine(Application.persistentDataPath, "save.dat");
            CurrentData = null;
            IsDataLoaded = false;
            // Do NOT LoadGame() automatically on awake anymore!
            // LoadGame();
        }
        else
        {
            Destroy(gameObject);
        }
    }

    public bool HasSaveData()
    {
        return File.Exists(saveFilePath);
    }

    public void SaveGame()
    {
        if (!IsDataLoaded || CurrentData == null) return;
        SyncInventoryToSaveData();
        CurrentData.lastPlayTimeBinary = DateTime.Now.ToBinary();
        string json = JsonUtility.ToJson(CurrentData);
        string encrypted = Encrypt(json);
        File.WriteAllText(saveFilePath, encrypted);
        Debug.Log("Game Saved.");
    }

    public void LoadGame()
    {
        if (File.Exists(saveFilePath))
        {
            try
            {
                string encrypted = File.ReadAllText(saveFilePath);
                string json = Decrypt(encrypted);
                CurrentData = JsonUtility.FromJson<SaveData>(json);
                if (CurrentData == null)
                {
                    CreateNewData();
                    return;
                }
                if (CurrentData.ownedKatanas == null)
                {
                    CurrentData.ownedKatanas = new List<SavedKatanaEntry>();
                }
                if (CurrentData.maxUnlockedStage < CurrentData.currentStage)
                {
                    CurrentData.maxUnlockedStage = CurrentData.currentStage;
                }
                IsDataLoaded = true;
                RestoreInventoryFromSaveData();
            }
            catch (Exception e)
            {
                Debug.LogError("Failed to load save file, creating new data. Error: " + e.Message);
                CreateNewData();
            }
        }
        else
        {
            CreateNewData();
        }
    }

    public void CreateNewData()
    {
        if (InventoryManager.Instance != null)
        {
            InventoryManager.Instance.ClearInventory();
        }
        if (CraftingManager.Instance != null)
        {
            CraftingManager.Instance.ResetLastCrafted();
        }

        CurrentData = new SaveData
        {
            gold = 0,
            fragments = 0,
            ores = 100, // Starter resources
            lastPlayTimeBinary = DateTime.Now.ToBinary(),
            ownedKatanas = new List<SavedKatanaEntry>(),
            equippedKatanaId = ""
        };
        IsDataLoaded = true;
        SaveGame();
    }

    private void SyncInventoryToSaveData()
    {
        if (CurrentData == null || InventoryManager.Instance == null) return;

        if (CurrentData.ownedKatanas == null)
        {
            CurrentData.ownedKatanas = new List<SavedKatanaEntry>();
        }
        else
        {
            CurrentData.ownedKatanas.Clear();
        }

        foreach (KatanaInstance k in InventoryManager.Instance.ownedKatanas)
        {
            if (k == null || k.data == null) continue;
            CurrentData.ownedKatanas.Add(new SavedKatanaEntry
            {
                id = k.id,
                katanaName = k.data.katanaName
            });
        }

        CurrentData.equippedKatanaId = (InventoryManager.Instance.equippedKatana != null)
            ? InventoryManager.Instance.equippedKatana.id
            : "";
    }

    private void RestoreInventoryFromSaveData()
    {
        if (InventoryManager.Instance == null) return;

        if (CraftingManager.Instance != null)
        {
            CraftingManager.Instance.ResetLastCrafted();
        }

        if (CurrentData == null || CurrentData.ownedKatanas == null || CurrentData.ownedKatanas.Count == 0)
        {
            InventoryManager.Instance.ClearInventory();
            return;
        }

        List<KatanaData> allData = CraftingManager.Instance != null ? CraftingManager.Instance.allKatanaData : null;
        if (allData == null || allData.Count == 0)
        {
            InventoryManager.Instance.ClearInventory();
            return;
        }

        List<KatanaInstance> restoredList = new List<KatanaInstance>();
        KatanaInstance restoredEquipped = null;

        foreach (SavedKatanaEntry entry in CurrentData.ownedKatanas)
        {
            if (entry == null || string.IsNullOrEmpty(entry.katanaName)) continue;

            KatanaData matchedData = allData.Find(d => d != null && (d.katanaName == entry.katanaName || d.name == entry.katanaName));
            if (matchedData == null) continue;

            KatanaInstance inst = new KatanaInstance(matchedData);
            if (!string.IsNullOrEmpty(entry.id))
            {
                inst.id = entry.id;
            }
            restoredList.Add(inst);

            if (!string.IsNullOrEmpty(CurrentData.equippedKatanaId) && inst.id == CurrentData.equippedKatanaId)
            {
                restoredEquipped = inst;
            }
        }

        InventoryManager.Instance.RestoreInventory(restoredList, restoredEquipped);
    }

    private void OnApplicationPause(bool pauseStatus)
    {
        if (pauseStatus)
        {
            SaveGame();
        }
    }

    private void OnApplicationQuit()
    {
        SaveGame();
    }

    #region AES-256 Encryption

    private string Encrypt(string plainText)
    {
        using (Aes aesAlg = Aes.Create())
        {
            aesAlg.Key = Key;
            aesAlg.IV = IV;

            ICryptoTransform encryptor = aesAlg.CreateEncryptor(aesAlg.Key, aesAlg.IV);

            using (MemoryStream msEncrypt = new MemoryStream())
            {
                using (CryptoStream csEncrypt = new CryptoStream(msEncrypt, encryptor, CryptoStreamMode.Write))
                {
                    using (StreamWriter swEncrypt = new StreamWriter(csEncrypt))
                    {
                        swEncrypt.Write(plainText);
                    }
                    return Convert.ToBase64String(msEncrypt.ToArray());
                }
            }
        }
    }

    private string Decrypt(string cipherText)
    {
        using (Aes aesAlg = Aes.Create())
        {
            aesAlg.Key = Key;
            aesAlg.IV = IV;

            ICryptoTransform decryptor = aesAlg.CreateDecryptor(aesAlg.Key, aesAlg.IV);

            using (MemoryStream msDecrypt = new MemoryStream(Convert.FromBase64String(cipherText)))
            {
                using (CryptoStream csDecrypt = new CryptoStream(msDecrypt, decryptor, CryptoStreamMode.Read))
                {
                    using (StreamReader srDecrypt = new StreamReader(csDecrypt))
                    {
                        return srDecrypt.ReadToEnd();
                    }
                }
            }
        }
    }

    #endregion
}
