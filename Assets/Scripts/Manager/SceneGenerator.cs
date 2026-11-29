using UnityEngine;
using System.Collections.Generic;

public enum Alignment { TopLeft, TopRight, Top, BottomLeft, BottomRight, Bottom, Center, FullScreen, Right, Left }
public class SceneGenerator : MonoBehaviour
{
    //     [HideInInspector] public Vector2Int TestStartLength = new Vector2Int(2, 16); // x = urban ; y = length
    //     [HideInInspector] public Vector2Int TestEndLength = new Vector2Int(1, 14);
    //     private LevelScreen[] level;
    //     private int levelLength = -1;
    //     public int minCaveLength = 4; 
    // 
    //     public Material BackgroundMaterial;
    //     public Material MiddlegroundMaterial;
    // 
    //     public GameObject Path;
    // 
    //     public Camera mainCamera;
    //     public bool test = true;
    //     
    // 
    //     public static SceneGenerator Instance;
    // 
    //    
    // 
    //     private void Awake()
    //     {
    //         if (Instance == null)
    //         {
    //             Instance = this;
    //         }
    //         else
    //         {
    //             Debug.LogWarning("Another instance of SceneManager already exists. Destroying this one.");
    //             Destroy(gameObject);
    //             return;
    //         }
    // 
    //         TimeManager.Initialize(this, BackgroundMaterial, MiddlegroundMaterial);
    //     }
    // 
    //     void Start()
    //     {
    //         Test = GameManager.Instance.GetTest();
    //         levelLength = (Test) ? TestStartLength.y + TestEndLength.y : startLength + endLength;
    // 
    //         level = CreateScreenArray();
    // 
    //         BackgroundMaterial = SceneGenerator.Instance.GetBackgroundMaterial();
    //         MiddlegroundMaterial = SceneGenerator.Instance.GetMiddlegroundMaterial();
    // 
    //         gO_Player.GetComponent<Rigidbody2D>().isKinematic = true;
    // 
    //         ScreenSize = SpriteManager.GetScreenSize();
    //         SetCameraBoundaries();
    //         CameraHandler.Instance.UpdateBoundaries();
    // 
    //         SpriteManager.ResizeSpriteToHeightFractionOfScreen(gO_Sky, 0.65f, true, 0.00f);
    //         SpriteManager.ResizeSpriteToHeightFractionOfScreen(gO_Path, PATH_HEIGHT, false, TASKMENU_PADDING);
    //         SpriteManager.AddMaterialToSprite(gO_Path, MiddlegroundMaterial);
    // 
    //         CalculateCaveLength(level);
    //         CreateMainObstacles(level);
    //         Caves.DrawCaves(level);
    //         Caves.DrawPlainsAndCaveExits(level);
    //         SetPathHeights();
    //         DrawMainObstacles(level);
    //         CreateBackground();
    //         HandleWalls();
    //         AlignForeground();
    //     }
    //     public Material GetBackgroundMaterial() { return BackgroundMaterial; }
    //     public Material GetMiddlegroundMaterial() { return MiddlegroundMaterial; }
    // 
    //     private void GenerateLevel()
    //     {
    //         int totalScreens = 30;  // Total number of screens in the level
    //         
    //         List<LevelScreen> levelScreens = new List<LevelScreen>();
    //         bool inCave = false;
    //         int caveLengthCounter = 0;
    // 
    //         for (int i = 0; i < totalScreens; i++)
    //         {
    //             LevelScreen screen = new LevelScreen();
    // 
    //             // Determine if the current screen should have a cave
    //             bool shouldHaveCave = ShouldHaveCave();
    // 
    //             if (shouldHaveCave)
    //             {
    //                 if (!inCave)
    //                 {
    //                     inCave = true;
    //                     caveLengthCounter = 0;
    //                 }
    // 
    //                 caveLengthCounter++;
    //                 screen.hasCave = true;
    // 
    //                 // End the cave if it reaches the minimum length
    //                 if (caveLengthCounter >= minCaveLength)
    //                 {
    //                     inCave = false;
    //                     caveLengthCounter = 0;
    //                 }
    //             }
    //             else
    //             {
    //                 if (inCave)
    //                 {
    //                     inCave = false;
    //                     caveLengthCounter = 0;
    //                 }
    //             }
    // 
    //             levelScreens.Add(screen);
    //         }
    // 
    //         // Ensure the level ends in a city or similar
    //         if (levelScreens.Count > 0 && levelScreens[levelScreens.Count - 1].hasCave)
    //         {
    //             // Optionally adjust the last screen if needed
    //         }
    //     }
    // 
    //     private bool ShouldHaveCave()
    //     {
    //         float likelihood = caveLikelihoods[currentLevelType];
    //         return Random.value < likelihood;
    //     }
    // 
    // 
    //     private int GetLevelLength()
    //     {
    //         return (int)(Camera.main.GetComponent<CameraHandler>().GetParallaxMidground() * levelLength);
    //     }
    //     private LevelScreen[] CreateScreenArray()
    //     {
    //         LevelScreen[] Level = new LevelScreen[GetLevelLength()];
    //         for (int i = 0; i < Level.Length; i++) Level[i] = new LevelScreen();
    //         for (int i = 0; i < Level.Length; i++)
    //         {
    //             Caves.GenerateCaves(i, Level);
    //         }
    //         return Level;
    //     }
    // 
    //   
    // 
    // 
    //     
    //     private void SetCameraBoundaries()
    //     {
    //         gO_CameraBoundary_left.transform.position = Vector3.zero;
    //         gO_CameraBoundary_right.transform.position = new Vector3(((float)LevelLength * 2 * ScreenSize.x) - ScreenSize.x, 0.00f, 0.00f);
    //     }
    // 
    //     
}
