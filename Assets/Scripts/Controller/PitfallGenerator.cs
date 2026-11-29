using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class PitfallGenerator : MonoBehaviour
{
    
    public string Seed = "Test2";

    public int screenCount = 50;
    public int currentScreen = 25;

    public GameObject Holes;
    public GameObject Treasure;
    public GameObject EnemyPath;
    public GameObject EnemyTunnel;
    public GameObject ObstacleTunnel;
    public GameObject ObstacleSpawner;
    public GameObject Lake;

    public Transform BG_Top;
    public Transform BG_Bottom;
    public Transform BG_Center;

    private SpriteRenderer Renderer_Top;
    private SpriteRenderer Renderer_Bottom;
    private SpriteRenderer Renderer_Center;
    private float screenWidth;
    private float screenHeight; 

    public Sprite[] BackgroundTop;
    public Sprite[] BackgroundBottom;

    public int[][] scenes;

    void Start()
    {
        scenes = new int[screenCount + 2][];

        Renderer_Top = BG_Top.GetComponent<SpriteRenderer>();
        Renderer_Bottom = BG_Bottom.GetComponent<SpriteRenderer>();
        Renderer_Center = BG_Center.GetComponent<SpriteRenderer>();

        generateLevels();
        showLevel();
    }

    public void screenUp()
    {
        currentScreen ++;
        if (currentScreen > screenCount - 1) screenCount =  screenCount -1;
        showLevel();
    }

    public void screen2Down()
    {
        currentScreen -= 2;
        if (currentScreen < 0 ) currentScreen = 0;
        showLevel();
    }
    public void screen2Up()
    {
        currentScreen += 2;
        if (currentScreen > screenCount - 1) screenCount =  screenCount -1;
        showLevel();
    }

    public void screenDown()
    {
        currentScreen -= 1;
        if (currentScreen < 0 ) currentScreen = 0;
        showLevel();
    }

    private void generateLevels()
    {
        // Random.InitState (int.Parse(Seed));

        int[] type = new int[1];
        type[0] = 3;
        scenes[0] =  type;
        scenes[screenCount - 1] = type;

        for (int i = 1; i < screenCount; i++)
        {
            createRandom(i);
            while ( scenes[i][0] == scenes[i - 1][0])
            {
                createRandom(i);
            }
        }
    
    }

    private void createRandom(int i)
    {
        if (i >= screenCount ) return;
        
        int[] myInt = new int[4]; 
        
        myInt[0] = Random.Range(0, 5);
        myInt[1] = Random.Range(0, 5);
        myInt[2] = Random.Range(0, 2 * BackgroundTop.Length);
        myInt[3] = Random.Range(0, 2 * BackgroundBottom.Length);
        scenes[i] = myInt;
    }

    private void showLevel()
    {   
        Vector2 topRightCorner = new Vector2(1, 1);
        Vector2 edgeVector = Camera.main.ViewportToWorldPoint(topRightCorner);

        screenWidth = edgeVector.x * 2;
        screenHeight = edgeVector.y * 2;

        drawBackground();

        //resetLevel();

        int Randy = scenes[currentScreen][0];
        int BGtop = scenes[currentScreen][2] / 2;
        int BGbottom = scenes[currentScreen][3] / 2;

        Renderer_Top.sprite = BackgroundTop[BGtop];
        Renderer_Top.flipX = scenes[currentScreen][2] % 2 == 0;

        Renderer_Bottom.sprite = BackgroundBottom[BGbottom];
        Renderer_Bottom.flipX = scenes[currentScreen][3] % 2 == 0; 

        Holes.SetActive(Randy > 2);
        Holes.GetComponent<PifallHoles>().generate(scenes[currentScreen][1]);
        Lake.SetActive(Randy < 3);
        Lake.GetComponent<PitfallLake>().generate(scenes[currentScreen][1]);
        ObstacleSpawner.SetActive(Randy % 3 == 0);

    }

    private void resetLevel()
    {
        Holes.SetActive(false);
        Treasure.SetActive(false);
        EnemyPath.SetActive(false);
        EnemyTunnel.SetActive(false);
        ObstacleTunnel.SetActive(false);
        Lake.SetActive(false);
    }

    Vector3 getImgSize (SpriteRenderer img)
    {
        float imgX = img.bounds.size.x;
        float imgY = img.bounds.size.y;

        return new Vector3( imgX, imgY , 0f);
    }

    void drawBackground () 
    {
        Vector3 imgVec = getImgSize(Renderer_Top);          
        imgVec.x = 2.05f * screenWidth / imgVec.x;
        imgVec.y = screenHeight * 0.54f / imgVec.y;

        BG_Top.localPosition = new Vector3( -.5f, 0.45f * screenHeight - .5f, 0f);
        BG_Top.localScale = imgVec;

        imgVec = getImgSize(Renderer_Bottom);          
        imgVec.x =  2.05f *screenWidth / imgVec.x;
        imgVec.y = screenHeight  *0.58f / imgVec.y;
        
        BG_Bottom.localScale = imgVec;
        BG_Bottom.transform.localPosition = new Vector3( -.5f, -0.2f * screenHeight, 0f);

        imgVec = getImgSize(Renderer_Center);          
        imgVec.x =  2.05f *screenWidth / imgVec.x;
        imgVec.y = screenHeight  *0.25f / imgVec.y;
        
        BG_Center.localScale = imgVec;
        BG_Center.transform.localPosition = new Vector3( 0f, .65f, 0f);
    }
}

    

    

    