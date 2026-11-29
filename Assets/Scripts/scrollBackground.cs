using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class scrollBackground : MonoBehaviour
{

    public float speedX = 0.01f;
    public float speedY = 0.001f;

    private Material mat;
    private Vector2 offset = Vector2.zero;

    // Start is called before the first frame update
    void Start()
    {
        mat = GetComponent<Renderer> ().material;
        offset = mat.GetTextureOffset ("_MainTex");
    }

    // Update is called once per frame
    void Update()
    {
        offset.x = offset.x + speedX * Time.deltaTime;
        offset.y = offset.y + speedY * Time.deltaTime;
        mat.SetTextureOffset ("_MainTex", offset);
    }
}
