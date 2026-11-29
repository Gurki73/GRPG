using UnityEngine;

public class ExplorerSetup : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private PlayerExplorer explorer;
    [SerializeField] private InputController inputController;

    void Start()
    {
        if (explorer == null)
            explorer = GetComponent<PlayerExplorer>();

        if (inputController == null)
            inputController = FindObjectOfType<InputController>();

        if (inputController != null && explorer != null)
        {
            inputController.RegisterPlayer(explorer);
            Debug.Log("Explorer registered with InputController");
        }
        else
        {
            Debug.LogWarning("Failed to register explorer - missing references");
        }
    }
}
