using System;
using System.IO;
using UnityEngine;
using EgyptBetweenWorlds.World;
using EgyptBetweenWorlds.Economy;

namespace EgyptBetweenWorlds.Save
{
    /// <summary>
    /// Prototype single-slot save system. Saves player transform and world clock.
    /// Press F5 to save and F9 to load while testing in Unity.
    /// </summary>
    public sealed class SaveGameManager : MonoBehaviour
    {
        [Serializable]
        private sealed class SaveData
        {
            public float playerX;
            public float playerY;
            public float playerZ;
            public float playerYaw;
            public int day;
            public float hour;
            public int cash;
        }

        [SerializeField] private Transform player;
        [SerializeField] private WorldClock worldClock;
        [SerializeField] private PlayerWallet playerWallet;
        [SerializeField] private KeyCode saveKey = KeyCode.F5;
        [SerializeField] private KeyCode loadKey = KeyCode.F9;

        private string SavePath => Path.Combine(Application.persistentDataPath, "ebw-save.json");

        private void Update()
        {
            if (Input.GetKeyDown(saveKey))
                Save();

            if (Input.GetKeyDown(loadKey))
                Load();
        }

        public void Save()
        {
            if (player == null)
            {
                Debug.LogWarning("SaveGameManager: Player reference is missing.", this);
                return;
            }

            SaveData data = new SaveData
            {
                playerX = player.position.x,
                playerY = player.position.y,
                playerZ = player.position.z,
                playerYaw = player.eulerAngles.y,
                day = worldClock != null ? worldClock.Day : 1,
                hour = worldClock != null ? worldClock.Hour : 8f,
                cash = playerWallet != null ? playerWallet.Balance : 0
            };

            try
            {
                File.WriteAllText(SavePath, JsonUtility.ToJson(data, true));
                Debug.Log($"Game saved: {SavePath}");
            }
            catch (Exception exception)
            {
                Debug.LogError($"Could not save game: {exception.Message}", this);
            }
        }

        public void Load()
        {
            if (player == null || !File.Exists(SavePath))
            {
                Debug.LogWarning("SaveGameManager: No save file or player reference found.", this);
                return;
            }

            try
            {
                SaveData data = JsonUtility.FromJson<SaveData>(File.ReadAllText(SavePath));
                if (data == null)
                    throw new InvalidDataException("Save file contained no readable data.");

                player.SetPositionAndRotation(
                    new Vector3(data.playerX, data.playerY, data.playerZ),
                    Quaternion.Euler(0f, data.playerYaw, 0f));

                if (worldClock != null)
                    worldClock.SetTime(data.day, data.hour);

                if (playerWallet != null)
                    playerWallet.SetBalance(data.cash);

                Debug.Log("Game loaded.");
            }
            catch (Exception exception)
            {
                Debug.LogError($"Could not load game: {exception.Message}", this);
            }
        }
    }
}
