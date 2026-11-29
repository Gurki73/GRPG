using UnityEngine;
using UnityEngine.UI;
using System.Collections.Generic;
public class MiniMapUpdater : MonoBehaviour
{
    public static MiniMapUpdater Instance { get; private set; }
    public Image playerIcon;
    public Image startFlag;
    public Image endFlag;
    public Rigidbody2D rigidBody;

    public Transform Caves;
    public GameObject[] caves;
    private float levelStartX;
    private float levelEndX;
    private float levelLength;

    private float screenWidth;
    private float leftBorder;
    private float rightBorder;

    private float slowSpeed = 0.66666f;

    private void Awake()
    {
        if (Instance == null) Instance = this;
        else Destroy(gameObject);
    }

    public void SetSlowSpeed(float speed)
    {
        //   TO DO
        // slowSpeed = speed;
    }
    public void SetStartPoint(float start_x)
    {
        levelStartX = start_x;
    }
    public void SetEndPoint(float end_x)
    {
        levelEndX = end_x;
    }
    public void SetFlags(Sprite start, Sprite end)
    {
        startFlag.sprite = start;
        endFlag.sprite = end;
        CenterFlags();
        caves = GetChildren(Caves);
        screenWidth = caves[1].transform.position.x - caves[0].transform.position.x;
    }
    private GameObject[] GetChildren(Transform parent)
    {
        List<GameObject> children = new List<GameObject>();
        foreach (Transform child in parent)
        {
            children.Add(child.gameObject);
        }
        return children.ToArray();
    }
    private void CenterFlags()
    {
        startFlag.rectTransform.anchoredPosition3D = new Vector3(0.5f, -0.5f, 0f);
        endFlag.rectTransform.anchoredPosition3D = new Vector3(0.5f, -0.5f, 0f);
        leftBorder = transform.Find("StartFrame").gameObject.GetComponent<Image>().rectTransform.anchoredPosition3D.x;
        rightBorder = transform.Find("EndFrame").gameObject.GetComponent<Image>().rectTransform.anchoredPosition3D.x;
    }
    public void InitializeMinimap()
    {
        gameObject.SetActive(true);
        transform.Find("MiniMap").gameObject.SetActive(true);
        transform.Find("Shoe").gameObject.SetActive(true);
        transform.Find("StartFrame").gameObject.SetActive(true);
        transform.Find("StartFrame").Find("StartFlag").gameObject.SetActive(true);
        transform.Find("EndFrame").gameObject.SetActive(true);
        transform.Find("EndFrame").Find("EndFlag").gameObject.SetActive(true);
        CenterFlags();

    }

    public void FixedUpdate()
    {
        if (rigidBody == null) return;
        levelLength = levelLength < 1 ? 1 : levelLength;
        float ratio = (rigidBody.position.x / levelLength) + 0.1f;
        float mapLength = rightBorder - leftBorder;
        float iconPositionX = leftBorder + (ratio * mapLength);
        // Debug.Log("ratio:" + ratio + "   Level length:" + levelLength + "   Player position" + rigidBody.position.x);
        playerIcon.rectTransform.anchoredPosition3D = new Vector3(iconPositionX, 0f, 0f);
        levelLength = (levelEndX - levelStartX) * 0.9f;
        for (int i = 0; i < caves.Length; i++)
        {
            float leftBoder = (i - 1.2f) * slowSpeed * screenWidth;
            float rightBorder = (i + 1) * slowSpeed * screenWidth;
            caves[i].SetActive(rigidBody.position.x > leftBoder && rigidBody.position.x < rightBorder);
        }
    }
}
