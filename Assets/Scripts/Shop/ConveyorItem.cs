using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class ConveyorItem : MonoBehaviour
{
    private float itemHop = 50.0f;
    private ItemFoods item;
    private Vector3 direction;
    private float speed;
    private Vector3 despawnPoint;
    private Vector3 cashPoint;

    private Vector3 size;
    private Vector3 sizeBig;
    private Text priceText;

    private bool scanned = false;

    public void Initialize(ItemFoods item, Vector3 direction, float speed, Vector3 despawnPoint,
                           Vector3 cashPoint, Text priceText, Vector3 size, Vector3 sizeBig)
    {
        this.item = item;
        this.direction = direction;
        this.speed = speed;
        this.despawnPoint = despawnPoint;
        this.cashPoint = cashPoint;
        this.priceText = priceText;
        this.size = size;
        this.sizeBig = sizeBig;
    }

    void Update()
    {
        transform.localPosition += direction * speed * Time.deltaTime;

        if (transform.localPosition.x > cashPoint.x && !scanned)
        {
            scanned = true;
            ShowPrice();
        }

        if (transform.localPosition.x > despawnPoint.x)
        {
            Destroy(gameObject);
        }
    }

    void ShowPrice()
    {
        if (item == null)
        {
            Debug.LogWarning(" no item defined");
            return;
        }
        if (item.price == 0) item.price = UnityEngine.Random.Range(50, 1000);
        float priceInDollars = item.price / 100f;

        priceText.text = $"${priceInDollars.ToString("F2")}";
        // AudioManager.PlayScannerBeep();
        StartCoroutine(BlinkEffectCoroutine());
    }


    IEnumerator BlinkEffectCoroutine()
    {
        transform.localScale = sizeBig;
        transform.localPosition = new Vector3(transform.localPosition.x, transform.localPosition.y + itemHop, transform.localPosition.z);

        yield return new WaitForSeconds(0.25f);

        transform.localScale = size;

        transform.localPosition = new Vector3(transform.localPosition.x, transform.localPosition.y - itemHop, transform.localPosition.z);
    }

}

