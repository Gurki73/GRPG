using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;

public class StartScreen : MonoBehaviour
{
    private string sceneToLoad = "Test";
    private Transition transitionScript;
    public GameObject transitionObject;
    public Text legacyText;
    private string legacyName;
    private string[] g = {  "glitchy", "good", "German", "greek", "generic", "green", "gold", "gorgeous", "glorious", "giddy", "grumopy",
                            "ghostly", "gleaming", "glimming", "grinding", "galactic", "geographic", "gentle", "gracefull",
                            "groovy", "grand", "grim", "gods", "giddy", "glitchy", "glittering", "gobbledygook", "grandiose",
                            "garish", "gruesome", "grisly", "genie", "garden", "gameing", "gummy", };
    private string[] p = { "Playing", "partying", "performing", "partizipating", "puzzling", "plotting", "passport", "passing",
                           "plane", "port", "public", "pilmgrim", "picnic", "pudding", "pesto", "pasta", "pot", "pan", "pineaple",
                           "pepper", "paprika", "portal", "podcast", "pooping", "piping", "paroting", "pleeing", "pluming","pushing",
                           "pulling", "pointing", "pulver", "ping-pong", "painting", "private", "photo", "printing", "paying", "prize",
                           "purpose", "pulp", "punk", "provoking", "parody", "pirate", "poor", "palpitating", "paradoxical", "poetic",
                           "perplexing", "pulsating", "peculiar", "panoramic", "potent", "panorama", "passport", "pilgrimage", "pack",
                           "passage", "plane", "planet", "prehistoric", "paradoxical", "personal", "phatetic", "private", "provocant" };

    private string[] r = { "Role", "robot", "rubish", "race", "riddle", "ruins", "rainbow", "refuge", "rice", "ranger", "ritual",
                            "river", "rover", "romance", "rouge", "ratatouille", "reduction", "roasting", "Risoto", "roast", "rug",
                            "random", "reality", "run", "roof", "rooster", "regret", "rock", "ray", "ratio", "rant", "royality",
                            "reckless", "rouge", "reckless", "resourceful", "resolute", "rapsody", "reverberating", "rustic",
                            "roaming", "remembering", "roasting","rustic", "romantic", "relishing", "rustling", "rich", "rooster",
                            "royal", "rollicking", "rolinking", "rual", "rinswind",  };

    public GameObject gamepad;
    public Image progressBar;
    void Awake()
    {
        GameManager.Instance.SetTest(false);

        if (SceneManager.GetSceneByName(sceneToLoad) == null)
        {
            Debug.LogError("Scene '" + sceneToLoad + "' not found in build settings.");
        }
        else
        {
            Debug.Log(" *** Scene '" + sceneToLoad + "' found in build settings. ***");
        }
    }
    void Start()
    {
        progressBar.gameObject.SetActive(false);

        transitionScript = transitionObject.GetComponent<Transition>();
        legacyText.text = GetRandomTitle();
        CheckForGamepad();

        bool loadedLastSavedGame = GameManager.Instance.LoadLastSavedGame();

        if (loadedLastSavedGame)
        {
            Debug.Log("Last saved game loaded successfully.");
        }
        else
        {
            Debug.Log("No saved game found. Creating a new game...");
            GameManager.Instance.CreateNewGame();
        }
    }
    void CheckForGamepad()
    {
        string[] joystickNames = Input.GetJoystickNames();

        if (joystickNames.Length > 0)
        {
            gamepad.SetActive(false);
            Debug.Log("A gamepad is connected.");
            progressBar.gameObject.SetActive(true);
            transitionObject.SetActive(true);
            // StartCoroutine(SimulateLoading());
            LoadSceneWithTransition();
            // LoadSceneWithoutProgressBar();
        }
        else
        {
            gamepad.SetActive(true);
            Debug.Log("No gamepad detected.");
        }
    }
    // IEnumerator LoadSceneWithoutProgressBar()
    // {
    //     Debug.Log("LoadSceneWithoutProgressBar coroutine started.");
    // 
    //     AsyncOperation asyncLoad = SceneManager.LoadSceneAsync(sceneToLoad);
    // 
    //     // Wait until the new scene is fully loaded
    //     while (!asyncLoad.isDone)
    //     {
    //         yield return null;
    //     }
    // 
    //     // Now the scene is fully loaded
    //     Debug.Log("Scene loaded: " + sceneToLoad);
    // }
    IEnumerator LoadSceneWithTransition()
    {
        Debug.Log("LoadSceneWithTransition coroutine started.");
        AsyncOperation asyncLoad = SceneManager.LoadSceneAsync(sceneToLoad);

        progressBar.gameObject.SetActive(true);

        // bool blink = true;

        // while (!asyncLoad.isDone)
        // {
        //     Debug.Log("Loading progress: " + asyncLoad.progress);
        //     progressBar.fillAmount = asyncLoad.progress;
        //     progressBar.gameObject.SetActive(blink);
        //     blink = !blink;
        //     yield return null;
        // }

        while (!asyncLoad.isDone)
        {
            float progress = Mathf.Clamp01(asyncLoad.progress / 0.9f);
            progressBar.fillAmount = progress;
            yield return null;
        }


        progressBar.gameObject.SetActive(false);

        yield return StartTransition(true);
        SceneManager.LoadScene(sceneToLoad);
        yield return StartTransition(false);
    }
    public IEnumerator StartTransition(bool forward)
    {
        if (transitionScript != null)
        {
            yield return StartCoroutine(transitionScript.PlayTransitions(forward));
        }
    }
    string GetRandomTitle()
    {
        string newName;
        int randomIndex = Random.Range(0, g.Length);
        newName = g[randomIndex];
        randomIndex = Random.Range(0, r.Length);
        newName = newName + " " + r[randomIndex];
        randomIndex = Random.Range(0, p.Length);
        newName = newName + " " + p[randomIndex] + " game";
        return newName;
    }
    IEnumerator SimulateLoading()
    {
        Debug.Log("show progressbar");
        float progress = 0f;
        while (progress <= 1f)
        {
            progressBar.fillAmount = progress;
            progress += Time.deltaTime * 0.5f;
            yield return null;
        }
        LoadNextScene();
    }

    void LoadNextScene()
    {
        // Use SceneManager.LoadScene to load the next scene
        // SceneManager.LoadScene("YourNextSceneName");
    }
}