using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class Hint : MonoBehaviour
{
    public bool isFlip = false;

    public Text keyTetx;

    public ActionName hintName;

    public Transform Frame;

    public GameObject HintGameObject;
    public GameObject Input_single_GameObject;
    public GameObject Input_multi_1_GameObject;
    public GameObject Input_multi_2_GameObject;

    private Image ImageHint;
    private Image ImageInputSingle;
    private Image ImageInputMulti1;
    private Image ImageInputMulti2;
    private void Start()
    {
        if (isFlip)
        {
            Frame.localScale = new Vector3(Frame.localScale.x * -1, Frame.localScale.y, Frame.localScale.z);
        }

        ImageHint = HintGameObject.GetComponent<Image>();
        ImageInputSingle = Input_single_GameObject.GetComponent<Image>();
        ImageInputMulti1 = Input_multi_1_GameObject.GetComponent<Image>();
        ImageInputMulti2 = Input_multi_2_GameObject.GetComponent<Image>();

        Sprite newHintSprite = MenuManager.Instance.GetSprite(hintName);
        Sprite[] newInputSprites = InputController.Instance.GetSprites(hintName);

        ImageHint.sprite = newHintSprite;

        Debug.Log(" Input sprites length: " + newInputSprites.Length);

        if (newInputSprites.Length == 1)
        {
            Debug.Log("single input");
            Input_single_GameObject.SetActive(true);
            Input_multi_1_GameObject.SetActive(false);
            Input_multi_2_GameObject.SetActive(false);

            ImageInputSingle.sprite = newInputSprites[0];
        }
        if (newInputSprites.Length > 1)
        {
            Debug.Log("multi Input");
            Input_single_GameObject.SetActive(false);
            Input_multi_1_GameObject.SetActive(true);
            Input_multi_2_GameObject.SetActive(true);
            
            ImageInputMulti1.sprite = newInputSprites[0];
            ImageInputMulti2.sprite = newInputSprites[1];
        }
    }
}
