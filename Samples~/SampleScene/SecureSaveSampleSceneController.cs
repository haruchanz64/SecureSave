using System;
using System.IO;
using SecureSave.Encryption;
using SecureSave.Handlers;
using UnityEngine;

namespace SecureSave.Samples.SampleScene
{
    [Serializable]
    public sealed class SampleSavePayload
    {
        public string playerName = "Adventurer";
        public int level = 1;
        public int gold = 250;
    }

    /// <summary>
    /// Interactive Play Mode demo for <see cref="EncryptionUtility"/> and <see cref="JsonSaveHandler"/>.
    /// </summary>
    public sealed class SecureSaveSampleSceneController : MonoBehaviour
    {
        [SerializeField] private string fileName = "securesave_sample.enc";
        [SerializeField] private SampleSavePayload data = new SampleSavePayload();

        private readonly ISaveHandler _serializer = new JsonSaveHandler();
        private string _status = "Ready. Modify stats and click Save Encrypted.";

        private string SavePath => Path.Combine(Application.persistentDataPath, fileName);

        private void OnGUI()
        {
            GUILayout.BeginArea(new Rect(16f, 16f, 400f, 250f), "SecureSave Sample Scene", GUI.skin.window);
            GUILayout.Label($"Player: {data.playerName} | Level: {data.level} | Gold: {data.gold}");
            GUILayout.Label($"Status: {_status}");
            GUILayout.Space(8f);

            if (GUILayout.Button("Level Up (+1 Lv, +100 Gold)"))
            {
                data.level++;
                data.gold += 100;
                _status = "Modified in memory (not saved yet).";
            }

            if (GUILayout.Button("Save Encrypted"))
            {
                string json = _serializer.Serialize(data);
                string cipher = EncryptionUtility.Encrypt(json);
                File.WriteAllText(SavePath, cipher);
                _status = $"Saved {cipher.Length} encrypted chars to {fileName}.";
            }

            if (GUILayout.Button("Load Encrypted"))
            {
                if (!File.Exists(SavePath))
                {
                    _status = "No save file found yet.";
                }
                else
                {
                    string cipher = File.ReadAllText(SavePath);
                    string json = EncryptionUtility.Decrypt(cipher);
                    data = _serializer.Deserialize<SampleSavePayload>(json);
                    _status = $"Loaded: {data.playerName} Lv.{data.level} ({data.gold}G).";
                }
            }

            if (GUILayout.Button("Delete Save File"))
            {
                if (File.Exists(SavePath))
                {
                    File.Delete(SavePath);
                    _status = "Deleted save file.";
                }
                else
                {
                    _status = "No save file to delete.";
                }
            }

            GUILayout.EndArea();
        }
    }
}
