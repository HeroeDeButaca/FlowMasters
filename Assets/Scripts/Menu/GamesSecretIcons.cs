using UnityEngine;
using System.IO;
using System;
using System.Collections.Generic;
using System.Collections;

public class GamesSecretIcons : MonoBehaviour
{
    [Serializable]
    public struct FileSearchTarget
    {
        [Tooltip("The subfolder inside 'Videojuegos Monte")]
        public string SubFolder;

        [Tooltip("The exact name of the file with its extension")]
        public string FileName;

        public int IconToUnlock;
    }

    [Header("Search Settings")]
    [SerializeField] private List<FileSearchTarget> _filesToFind;
    [SerializeField] private float _timeBeforeSearching = 1f;

    private Dictionary<string, bool> _searchResults = new Dictionary<string, bool>();

    void Start()
    {
#if !UNITY_ANDROID
        string localLowPath = Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData).Replace("Roaming", "LocalLow");
        string baseMontePath = Path.Combine(localLowPath, "Videojuegos Monte");

        StartCoroutine(CheckingWaitingCo(baseMontePath));
#else
        this.enabled = false;
#endif
    }

    private IEnumerator CheckingWaitingCo(string baseMontePath)
    {
        yield return new WaitForSeconds(_timeBeforeSearching);
        CheckAllFiles(baseMontePath);
    }

    private void CheckAllFiles(string basePath)
    {
        if (_filesToFind == null || _filesToFind.Count == 0)
        {
            Debug.LogWarning("No files were configured for search in the Inspector.");
            return;
        }

        foreach (FileSearchTarget target in _filesToFind)
        {
            string fullPath = Path.Combine(basePath, target.SubFolder, target.FileName);

            try
            {
                bool isFilePresent = File.Exists(fullPath);

                string resultKey = $"{target.SubFolder}/{target.FileName}";
                _searchResults[resultKey] = isFilePresent;

                if (isFilePresent)
                {
                    Debug.Log($"Found: {resultKey} at {fullPath}");
                    IconUnlocker.Instance.UnlockIcon(target.IconToUnlock);
                }
                else
                {
                    Debug.Log($"Not Found: {resultKey}");
                }
            }
            catch (Exception ex)
            {
                Debug.LogError($"[ERROR] Failed to check file '{target.FileName}': {ex.Message}");
            }
        }
    }
}
