using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class Transition : MonoBehaviour
{
    public Image transitionImage;
    // public AudioSource transitionSound;

    public float transitionTime = 0.4f;
    public enum Transi
    {
        GlasBreak,
        SmokeRise,
        SparkLeft,
        WaterDrop 
    }

    private Dictionary<Transi, int[]> transitionPatterns = new Dictionary<Transi, int[]>
    {
        { Transi.GlasBreak, new int[] { 0, 6, 7, 9, 10, 2, 5, 8, 1, 3, 4, 11 } },
        { Transi.SmokeRise, new int[] { 0, 3, 4, 6, 7, 2, 5, 8, 9, 2 } },
        { Transi.SparkLeft, new int[] { 0, 1, 3, 4, 6, 7, 2, 5 } },
        { Transi.WaterDrop, new int[] { 0, 1, 3, 4, 6, 7, 2, 5 } },
    };    
    public Transi transi;

    public void Awake()
    {
        transitionImage.gameObject.SetActive(false);
    }
    public void StartTransition(bool forward)
    {
        StartCoroutine(PlayTransitions(forward));
    }

    public IEnumerator PlayTransitions(bool forward)
    {
        int[] selectedPattern;

        if (transitionPatterns.TryGetValue(transi, out selectedPattern))
        {
            // transitionSound.Play();
            string SpriteSheetName = "Trans_" + transi.ToString();
            Sprite[] sprites = Resources.LoadAll<Sprite>("Effect/" +SpriteSheetName);

            // Play the frames forward
            if(forward)
            {
                transitionImage.gameObject.SetActive(true);
                foreach (int index in selectedPattern)
                {
                    string frameName = "Trans_" + transi.ToString() + "_" + index;
                    Sprite transitionSprite = System.Array.Find(sprites, s => s.name == frameName);

                    if (transitionSprite != null)
                    {
                        transitionImage.sprite = transitionSprite;
                        transitionImage.color = new Color(1f, 1f, 1f, 1f);
                        yield return new WaitForSeconds(transitionTime / (2 * selectedPattern.Length));
                    }
                    else
                    {
                        Debug.LogError("Failed to load transition sprite: " + frameName);
                    }
                }
            }
            else 
            {
                // Play the frames backward
                for (int i = selectedPattern.Length - 1; i >= 0; i--)
                {
                    int index = selectedPattern[i];
                    string frameName = "Trans_" + transi.ToString() + "_" + index;
                    Sprite transitionSprite = System.Array.Find(sprites, s => s.name == frameName);

                    if (transitionSprite != null)
                    {
                        transitionImage.sprite = transitionSprite;
                        transitionImage.color = new Color(1f, 1f, 1f, 1f);
                        yield return new WaitForSeconds(transitionTime / (2 * selectedPattern.Length));
                    }
                    else
                    {
                        Debug.LogError("Failed to load transition sprite: " + frameName);
                    }
                transitionImage.gameObject.SetActive(false);
                }
            }
        }
        else
        {
            Debug.LogError("Transition pattern not found for: " + transi);
        }
    }

}