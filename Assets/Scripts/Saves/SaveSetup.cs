using System.IO;
using UnityEngine;

public class SaveSetup : MonoBehaviour
{
    private static SaveSetup _instance;

    public static SaveSetup Instance
    {
        get { return _instance; }
    }





    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(this.gameObject);
        }
        else
        {
            _instance = this;
            DontDestroyOnLoad(this.gameObject);
        }
        CheckGraphicsSettingFileExists();
        CheckGraphicsSettingsReasonable();
        GraphicalSettingsManager.ApplyGraphicsSettings(SaveSystem.LoadGraphicsInfo());

    }

    //If no save file exists, creates a default profile
    private void CheckGraphicsSettingFileExists()
    {
        if(!File.Exists(SaveSystem.GetGraphicsInfoFilePath()))
        {
            SaveSystem.SaveGraphicsInfo(GraphicsInfo.CreateDefaultSettings());
        }
    }

    private void CheckGraphicsSettingsReasonable()
    {
        GraphicsInfo loadedSettings = SaveSystem.LoadGraphicsInfo();
        if (loadedSettings.resolutionX < 1 || loadedSettings.resolutionY < 1)
        {
            SaveSystem.SaveGraphicsInfo(GraphicsInfo.CreateDefaultSettings());
        }
    }
}
