using System.Collections;
using System.Collections.Generic;
using System.Runtime.Serialization.Formatters.Binary;
using UnityEngine;
using System.IO;

public class GlobalSaveData
{
    public int TotalNumberPlayableChar;
    public List<string> ItemBooksIDs;
    public List<string> VictoryPointsDishes;
    public List<string> VictoryPointsSkills;
    public List<string> VictoryPointsCountrys;

    public int LastSavedXPmove;
    public int LastSavedXPaction;
    public int LastSavedXPcommunication;
    public int LastSavedXPjocker;

    public List<Faces> allFaces;
    public List<string> currentLocationforEveryPlayer;

    public List<string> allSkillsInUse;
}

[System.Serializable]
public class SkillDiccitonary
{
    public int playerIndex;
    public List<string> skillID;
}

[System.Serializable]
public class Faces
{
    public bool isAlive;
    public string locationID;
    public string faceNose;
    public string faceEyes;
    public string faceMouth;
    public string faceEars;
}

[System.Serializable]
public class DynamicSaveData
{
    public int playerIndex;
    public int money;

    public int health;

    public int hunger;

    public List<FoodItemInventory> ItemFood;
    public List<ClothItemInventory> ItemClothIDs;

    public List<SkillDiccitonary> PlayerSkills;
    public List<string> ItemToolsIDs;
    public List<string> ItemBooksIDs;
    public List<string> ItemTrashIDs;
    public List<string> ItemOthersIDs;

    public string wig;
    public Color hairColor;
}

[System.Serializable]
public class FoodItemInventory
{
    public List<string> ItemFoodIDs;
    public int Count;
    public int Age;
}

[System.Serializable]
public class ClothItemInventory
{
    public List<string> ClothFoodIDs;
    public int Age;
    public Color fabricColor;
}

[System.Serializable]
public class StaticSaveData
{
    public string zodiac;
    public string cZodiac;

    public int rudness;
    public int force;
    public Color SkinColor;
    public Color HandyColor;
}

public enum Modus { gameplay, combat, menu, action, pause }



public class GameManager : MonoBehaviour
{
    private static GameManager _instance;

    private bool isTestMode = false;
    private bool isGamepad;

    private Modus modus;
    private Stack<Modus> modusStack = new Stack<Modus>();
    private const int MaxStackSize = 20;

    private const string CurrentPlayerIndexKey = "CurrentPlayer";
    private const string CurrentXPmoveKey = "CurrentXPmove";
    private const string CurrentXPactionKey = "CurrentXPaction";
    private const string CurrentXPcommunicationKey = "CurrentXPcommunication";
    private const string CurrentXPjockerKey = "CurrentXPjocker";
    private const string filePath = "savedgame";
    private const string fileNameGlobal = "global";
    private const string fileNameDynamic = "dynamic";
    private const string fileNameStatic = "static";

    private static int LastSavedXPmove;
    private static int LastSavedXPaction;
    private static int LastSavedXPcommunication;
    private static int LastSavedXPjocker;
    private static int currentPlayerIndex;
    private static int currentXPmove;
    private static int currentXPaction;
    private static int currentXPcommunication;
    private static int currentXPjocker;
    private static int TotalNumberPlayableChar;
    private static string savedCountryID;
    private static List<string> savedCountryIDs = new List<string>();

    public static GameManager Instance
    {
        get
        {
            if (_instance == null)
            {
                _instance = new GameObject("GameManager").AddComponent<GameManager>();
                DontDestroyOnLoad(_instance.gameObject);
            }
            return _instance;
        }
    }

    public void Start()
    {
        // modus = Modus.pause;
        SetModus(modus);
        string[] joystickNames = Input.GetJoystickNames();

        isGamepad = joystickNames.Length > 0;

    }

    public void SetTest(bool isTest)
    {
        isTestMode = isTest;
    }
    public bool GetTest()
    {
        return isTestMode;
    }
    public bool GetGamepad()
    {
        return isGamepad;
    }
    public void SetModus(Modus modus)
    {
        this.modus = modus;
    }

    private void PushModusToStack(Modus state)
    {
        if (modusStack.Count >= MaxStackSize)
        {
            // To maintain the last 20 states, we need to convert the stack to a list to remove the bottom element
            List<Modus> tempList = new List<Modus>(modusStack);
            tempList.RemoveAt(0);
            modusStack = new Stack<Modus>(tempList);
        }
        modusStack.Push(state);
    }

    private void ReturnToPreviousModus()
    {
        if (modusStack.Count > 0)
        {
            Modus previousState = modusStack.Pop();
            SetModus(previousState);
        }
        else
        {
            Debug.LogWarning("State stack is empty. Cannot return to previous state.");
        }
    }

    public Modus GetModus()
    {
        return modus;
    }
    public void SaveCurrentState()
    {
        PlayerPrefs.SetInt(CurrentPlayerIndexKey, currentPlayerIndex);
        PlayerPrefs.SetInt(CurrentXPactionKey, currentXPaction);
        PlayerPrefs.SetInt(CurrentXPmoveKey, currentXPmove);
        PlayerPrefs.SetInt(CurrentXPcommunicationKey, currentXPcommunication);
        PlayerPrefs.SetInt(CurrentXPjockerKey, currentXPjocker);
    }

    public void LoadLastSavedState()
    {
        currentPlayerIndex = PlayerPrefs.GetInt(CurrentPlayerIndexKey, 0);
        currentXPmove = PlayerPrefs.GetInt(CurrentXPmoveKey, LastSavedXPmove);
        currentXPaction = PlayerPrefs.GetInt(CurrentXPactionKey, LastSavedXPaction);
        currentXPcommunication = PlayerPrefs.GetInt(CurrentXPcommunicationKey, LastSavedXPcommunication);
        currentXPjocker = PlayerPrefs.GetInt(CurrentXPjockerKey, LastSavedXPjocker);
    }

    public void ShowGameOver()
    {
        // Placeholder: display game over UI
        Debug.Log("ShowGameOver called");
    }

    public bool LoadLastSavedGame()
    {
        bool result = LoadGlobalData();
        if (!result)
        {
            Debug.LogError("No global save data found.");
            return false;
        }

        LoadLastSavedState();
        if (savedCountryIDs != null && savedCountryIDs.Count > 0)
        {
            int savedPlayerIndex = Mathf.Clamp(currentPlayerIndex, 0, savedCountryIDs.Count - 1);
            savedCountryID = savedCountryIDs[savedPlayerIndex];
        }

        Location savedCountry = FindLocationByID(savedCountryID);
        if (savedCountry != null)
        {
            WorldStateManager.Instance.SetCountry(savedCountry);
        }
        result = TimeManager.LoadLastGameTimestamp();

        if (!result)
        {
            Debug.LogError("No Time stamp save data found.");
            return false;
        }

        for (int i = 0; i < TotalNumberPlayableChar; i++)
        {
            result = LoadStaticData(i);
            if (!result)
            {
                Debug.LogError("No static save data for playable character " + i + " found.");
                return false;
            }

            result = LoadDynamicData(i);
            if (!result)
            {
                Debug.LogError("No dynamic save data for playable character " + i + " found.");
                return false;
            }
        }

        return true;
    }

    public void SaveDynamicData(DynamicSaveData dynamicData, int playerIndex)
    {
        BinaryFormatter formatter = new BinaryFormatter();
        string filePath = GetDynamicFilePath(playerIndex);

        using (FileStream fileStream = File.Create(filePath))
        {
            formatter.Serialize(fileStream, dynamicData);
        }
    }

    public bool LoadGlobalData()
    {
        GlobalSaveData globalData = null;
        string filePath = GetFilePath(fileNameGlobal);

        if (File.Exists(filePath))
        {
            BinaryFormatter formatter = new BinaryFormatter();

            using (FileStream fileStream = File.Open(filePath, FileMode.Open))
            {
                globalData = (GlobalSaveData)formatter.Deserialize(fileStream);
            }

            savedCountryIDs = globalData.currentLocationforEveryPlayer ?? new List<string>();
        }
        else
        {
            Debug.LogWarning("Global save file not found.");
            return false;
        }

        return true;
    }

    private static Location FindLocationByID(string locationID)
    {
        if (string.IsNullOrEmpty(locationID))
        {
            return null;
        }

        Location[] allLocations = Resources.FindObjectsOfTypeAll<Location>();
        for (int i = 0; i < allLocations.Length; i++)
        {
            Location location = allLocations[i];
            if (location != null && location.name == locationID)
            {
                return location;
            }
        }

        Debug.LogWarning("Saved location could not be resolved: " + locationID);
        return null;
    }
    public bool LoadDynamicData(int playerIndex)
    {
        DynamicSaveData dynamicData = null;
        string filePath = GetDynamicFilePath(playerIndex);

        if (File.Exists(filePath))
        {
            BinaryFormatter formatter = new BinaryFormatter();

            using (FileStream fileStream = File.Open(filePath, FileMode.Open))
            {
                dynamicData = (DynamicSaveData)formatter.Deserialize(fileStream);
            }
        }
        else
        {
            Debug.LogWarning("Dynamic save file not found for player index " + playerIndex);
            return false;
        }

        return true;
    }

    public void SaveStaticData(StaticSaveData staticData, int playerIndex)
    {
        BinaryFormatter formatter = new BinaryFormatter();
        string filePath = GetStaticFilePath(playerIndex);

        using (FileStream fileStream = File.Create(filePath))
        {
            formatter.Serialize(fileStream, staticData);
        }
    }

    public bool LoadStaticData(int playerIndex)
    {
        StaticSaveData staticData = null;
        string filePath = GetStaticFilePath(playerIndex);

        if (File.Exists(filePath))
        {
            BinaryFormatter formatter = new BinaryFormatter();

            using (FileStream fileStream = File.Open(filePath, FileMode.Open))
            {
                staticData = (StaticSaveData)formatter.Deserialize(fileStream);
            }

            // Assign staticData to your static variables here
        }
        else
        {
            Debug.LogWarning("Static save file not found for player index " + playerIndex);
            return false;
        }

        return true;
    }

    private string GetDynamicFilePath(int playerIndex)
    {
        return Path.Combine(filePath, fileNameDynamic + "_" + playerIndex + ".dat");
    }

    private string GetStaticFilePath(int playerIndex)
    {
        return Path.Combine(filePath, fileNameStatic + "_" + playerIndex + ".dat");
    }

    private string GetFilePath(string fileName)
    {
        return Path.Combine(filePath, fileName + ".dat");
    }
    public void CreateNewGame()
    {
        Debug.Log(" create new game ");
    }
    public int GetCurrentPlayerIndex()
    {
        return currentPlayerIndex;
    }
}
