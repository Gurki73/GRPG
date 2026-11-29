using System.Collections;
using System.Collections.Generic;
using System.IO;

using UnityEngine;
using UnityEditor;

public class SpriteChanger : MonoBehaviour
{

    public bool IsTinted;

    private SpriteRenderer spriteRenderer;
    private SpriteRenderer spriteRenderer2;

    private string Folder;
    private bool IsPair;
    void Update()
    {
        if (Input.GetMouseButtonDown(0))
        {
            ChangeSprite();
        }
    }

    void ChangeSprite()
    {
        var info = new DirectoryInfo(Folder);
        var fileInfo = info.GetFiles();
        int randy = Random.Range(1, fileInfo.Length - 1);
        var newPath = fileInfo[randy].FullName;
        var Substr = newPath.Remove(newPath.IndexOf('A'));
        var result = newPath.Replace(Substr, "");
        spriteRenderer.sprite = AssetDatabase.LoadAssetAtPath<Sprite>(result);

        if (IsPair)
        {
            spriteRenderer2.sprite = AssetDatabase.LoadAssetAtPath<Sprite>(result);
        }

        if (IsTinted)
        {
            spriteRenderer.color = Random.ColorHSV();
        }
    }
    void Start()
    {
        spriteRenderer = gameObject.transform.GetChild(0).GetComponent<SpriteRenderer>();

        if (gameObject.transform.childCount > 1)
        {
            IsPair = true;
            spriteRenderer2 = gameObject.transform.GetChild(1).GetComponent<SpriteRenderer>();
        }


        string spritePath = AssetDatabase.GetAssetPath(spriteRenderer.sprite);
        Folder = spritePath.Remove(spritePath.LastIndexOf('/'));

    }
}
