using Newtonsoft.Json;
using System.Collections.Generic;
using System.IO;
using UnityEngine;

[System.Serializable]
public class TransformSaveData
{
    [JsonProperty] public float posX, posY, posZ;
    [JsonProperty] public float rotX, rotY, rotZ, rotW;
    [JsonProperty] public bool isActive;

    [JsonConstructor]
    public TransformSaveData(float px, float py, float pz, float rx, float ry, float rz, float rw, bool active)
    {
        posX = px; posY = py; posZ = pz;
        rotX = rx; rotY = ry; rotZ = rz; rotW = rw;
        isActive = active;
    }
}

[System.Serializable]
public class SaveData
{
    [JsonProperty] private int _collectedCoins;
    [JsonProperty] private float _currentTime;
    [JsonProperty] private Dictionary<string, TransformSaveData> _savedTransforms;

    [JsonConstructor]
    public SaveData(int collectedCoins, float currentTime, Dictionary<string, TransformSaveData> savedTransforms)
    {
        _collectedCoins = collectedCoins;
        _currentTime = currentTime;
        _savedTransforms = savedTransforms;
    }

    public int CollectedCoins => _collectedCoins;
    public float CurrentTime => _currentTime;
    public Dictionary<string, TransformSaveData> SavedTransforms => _savedTransforms;
}

public class SaveJson : MonoBehaviour
{
    [SerializeField] private PlayerStats _playerStats;
    [SerializeField] private Transform[] _objectsToSave;

    private List<Transform> _finalObjectsToSave = new List<Transform>();
    private string _saveFilePath;

    private void Awake()
    {
        SaveRules();
    }

    private void Update()
    {
        if (Input.GetKeyDown(KeyCode.Y)) SaveGame();
        if (Input.GetKeyDown(KeyCode.L)) LoadGame();
    }

    private void SaveRules()
    {
        _saveFilePath = Application.persistentDataPath + "/playerData.json";

        foreach (Transform obj in _objectsToSave)
        {
            if (obj == null) continue;

            if (!_finalObjectsToSave.Contains(obj))
            {
                _finalObjectsToSave.Add(obj);
            }

            foreach (Transform child in obj)
            {
                if (!_finalObjectsToSave.Contains(child))
                {
                    _finalObjectsToSave.Add(child);
                }
            }
        }
    }

    private void SaveGame()
    {
        var transformsDict = new Dictionary<string, TransformSaveData>();

        foreach (Transform obj in _finalObjectsToSave)
        {
            if (obj == null) continue;

            TransformSaveData tData = new TransformSaveData(
                obj.position.x, obj.position.y, obj.position.z,
                obj.rotation.x, obj.rotation.y, obj.rotation.z, obj.rotation.w,
                obj.gameObject.activeSelf
            );

            transformsDict[obj.name] = tData;
        }

        SaveData dataToSave = new SaveData(_playerStats.CurrentCoins, _playerStats.CurrentTime, transformsDict);
        string jsonText = JsonConvert.SerializeObject(dataToSave, Formatting.Indented);
        File.WriteAllText(_saveFilePath, jsonText);

        Debug.Log("Gioco e Scena Salvati con successo!");
    }

    private void LoadGame()
    {
        if (!File.Exists(_saveFilePath)) return;

        string jsonText = File.ReadAllText(_saveFilePath);
        SaveData loadedData = JsonConvert.DeserializeObject<SaveData>(jsonText);

        _playerStats.LoadStats(loadedData.CollectedCoins, loadedData.CurrentTime);

        if (loadedData.SavedTransforms != null)
        {
            foreach (Transform obj in _finalObjectsToSave)
            {
                if (obj == null) continue;

                if (loadedData.SavedTransforms.TryGetValue(obj.name, out TransformSaveData savedTransform))
                {
                    obj.gameObject.SetActive(savedTransform.isActive);
                    obj.position = new Vector3(savedTransform.posX, savedTransform.posY, savedTransform.posZ);
                    obj.rotation = new Quaternion(savedTransform.rotX, savedTransform.rotY, savedTransform.rotZ, savedTransform.rotW);
                }
            }
        }

        Debug.Log("Scena Caricata perfettamente!");
    }
}
