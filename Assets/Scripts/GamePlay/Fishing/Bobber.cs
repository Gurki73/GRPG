using UnityEngine;
using UnityEngine.UI;

public class Bobber : MonoBehaviour
{
    public Text text;
    public float defaultTime = 60;
    private float timeLeft;
    private float vanishTime = 5;
    public SpriteRenderer sprite;
    public Material UVRevealer;
    public Material defaultMaterial;

    void Start()
    {
        sprite.material = defaultMaterial;
        timeLeft = defaultTime;
        UVRevealer.SetFloat("_RevealAmount", 0);
    }

    void Update()
    {
        timeLeft -= Time.deltaTime;

        text.text = Mathf.Ceil(timeLeft).ToString();
        if (timeLeft > 0 && timeLeft < vanishTime)
        {
            float revealAmount = 1 - (timeLeft / vanishTime);
            UVRevealer.SetFloat("_RevealAmount", revealAmount);
        }

        if (timeLeft < vanishTime)
        {
            sprite.material = UVRevealer;
        }

        if (timeLeft < 0)
        {
            gameObject.SetActive(false);
            timeLeft = defaultTime;
            sprite.material = defaultMaterial;
        }
    }

    void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.gameObject.layer == LayerMask.NameToLayer("Player"))
        {
            // EventInvoke(); 
        }
    }

    public float GetFish()
    {
        if (timeLeft <= 0.0f) return 0;
        return timeLeft / defaultTime;
    }
}
