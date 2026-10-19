using System;
using System.IO;
using System.Security.Cryptography;
using System.Text;
using UnityEngine;

[Serializable]
public class SaveData
{
    public long lastPlayTimeBinary;
    public int gold;
    public int fragments;
    public int ores;
    
    public int furnaceLevel = 0;
    public int characterLevel = 0;
    public int currentStage = 0; // 0-indexed stage progress
}

public class DataManager : MonoBehaviour
{
    public static DataManager Instance { get; private set; }

    public SaveData CurrentData;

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
        if (CurrentData == null) return;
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
        CurrentData = new SaveData
        {
            gold = 0,
            fragments = 0,
            ores = 100, // Starter resources
            lastPlayTimeBinary = DateTime.Now.ToBinary()
        };
        SaveGame();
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
