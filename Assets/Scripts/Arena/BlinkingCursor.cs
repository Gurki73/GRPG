using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class BlinkingCursor : MonoBehaviour
{
    private SpriteRenderer spriteRenderer;
    public Sprite[] cursors;
    private int counter = 0;
    private int index = 0;
    private bool play = true;

    void Start()
    {
        spriteRenderer = GetComponent<SpriteRenderer>();
    }

    public void setState(bool blinkCursor)
    {
       play = blinkCursor;
    }
    void Update()
    {
        if (play)
        {
            counter++;

            if (counter < 10) return;

            counter = 0;

            index--;

            if (index < 0) index = cursors.Length - 1;

            spriteRenderer.sprite = cursors[index];
        }
        else
        {
            spriteRenderer.sprite = cursors[index];
        }
    }
}
