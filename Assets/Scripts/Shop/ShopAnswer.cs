using UnityEngine;
using UnityEngine.UI;

public class ShopAnswer : MonoBehaviour
{
    public GameObject count1;
    public GameObject count2;
    public GameObject count3;
    public GameObject count4_Coin;
    public GameObject count5;
    public GameObject prize;
    public GameObject type;
    public GameObject correct;
    public GameObject wrong;

    void Start()
    {
        HideAll();
    }

    private void HideAll()
    {
        count1.SetActive(false);
        count2.SetActive(false);
        count3.SetActive(false);
        count4_Coin.SetActive(false);
        count5.SetActive(false);
        type.SetActive(false);
        prize.SetActive(false);
        correct.SetActive(false);
        wrong.SetActive(false);
    }

    public void ShowCount(int count, Sprite img)
    {
        HideAll();

        count1.GetComponent<Image>().sprite = img;
        count2.GetComponent<Image>().sprite = img;
        count3.GetComponent<Image>().sprite = img;
        count4_Coin.GetComponent<Image>().sprite = img;
        count5.GetComponent<Image>().sprite = img;

        switch (count)
        {
            case 1:
                count1.SetActive(true);
                break;
            case 2:
                count2.SetActive(true);
                count3.SetActive(true);
                break;
            case 3:
                count1.SetActive(true);
                count2.SetActive(true);
                count3.SetActive(true);
                break;
            case 4:
                count2.SetActive(true);
                count3.SetActive(true);
                count4_Coin.SetActive(true);
                count5.SetActive(true);
                break;
            case 5:
                count1.SetActive(true);
                count2.SetActive(true);
                count3.SetActive(true);
                count4_Coin.SetActive(true);
                count5.SetActive(true);
                break;
        }
    }

    public void ShowPrize(int prizeInCent, Sprite currency)
    {
        HideAll();
        count4_Coin.SetActive(true);
        count4_Coin.GetComponent<Image>().sprite = currency;

        // Using TextMeshPro for the prize text
        prize.GetComponent<Text>().text = (prizeInCent / 100f).ToString("F2");
    }

    public void ShowType(Sprite img)
    {
        HideAll();
        type.SetActive(true);
        type.GetComponent<Image>().sprite = img;
    }

    public void ShowResult(bool result)
    {
        correct.SetActive(result);
        wrong.SetActive(!result);
    }
}
