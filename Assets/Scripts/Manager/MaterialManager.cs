using System.Collections;
using System.Collections.Generic;
using UnityEngine;


public class MaterialManager : MonoBehaviour
{
    public static MaterialManager Instance;

    [Header("Parallax Materials")]
    public Material BackGroundMaterial;
    public Material MiddleGroundMaterial;
    public Material ForeGroundMaterial;

    [Header("Ground Materials")]
    public Material TilemapMaterial;
    public Material CaveMaterial;

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;

        DontDestroyOnLoad(gameObject);

        TimeManager.Initialize(
            this,
            BackGroundMaterial,
            MiddleGroundMaterial,
            ForeGroundMaterial,
            TilemapMaterial
        );
    }
}


