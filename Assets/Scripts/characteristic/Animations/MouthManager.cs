using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public enum MouthExpression
{
    Default,     // Default mouth for each character
    Happy,
    Angry,
    Surprised,
    Sad,
    Neutral,
    Talk1,       // Lip movements for talking (Mouth Open Small)
    Talk2,       // Lip movements for talking (Mouth Open Medium)
    Talk3,       // Lip movements for talking (Mouth Open Wide)
}

public class MouthManager : MonoBehaviour
{
    public SpriteRenderer mouthRenderer;
    private Sprite defaultMouthSprite;
    public Sprite happyMouthSprite;
    public Sprite angryMouthSprite;
    public Sprite surprisedMouthSprite;
    public Sprite sadMouthSprite;
    public Sprite neutralMouthSprite;
    public Sprite talk1Sprite;  // Lip movement 1
    public Sprite talk2Sprite;  // Lip movement 2
    public Sprite talk3Sprite;  // Lip movement 3

    private Dictionary<MouthExpression, Sprite> mouthExpressionMap; // Dictionary to hold the mapping


    void Start()
    {
        defaultMouthSprite = mouthRenderer.sprite;
        mouthExpressionMap = new Dictionary<MouthExpression, Sprite>
        {
            { MouthExpression.Default, defaultMouthSprite },
            { MouthExpression.Happy, happyMouthSprite },
            { MouthExpression.Angry, angryMouthSprite },
            { MouthExpression.Surprised, surprisedMouthSprite },
            { MouthExpression.Sad, sadMouthSprite },
            { MouthExpression.Neutral, neutralMouthSprite },
            { MouthExpression.Talk1, talk1Sprite },
            { MouthExpression.Talk2, talk2Sprite },
            { MouthExpression.Talk3, talk3Sprite }
        };
    }

    // Set mouth expression based on the provided enum
    public void SetMouthExpression(MouthExpression expression)
    {
        if (mouthExpressionMap.ContainsKey(expression))
        {
            mouthRenderer.sprite = mouthExpressionMap[expression]; // Set sprite based on the dictionary lookup
        }
        else
        {
            Debug.LogWarning("Unknown mouth expression: " + expression);
        }
    }
}
