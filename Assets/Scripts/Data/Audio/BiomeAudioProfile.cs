using UnityEngine;

public class BiomeAudioProfile : MonoBehaviour
{
    [Header("Biome Identification")]
    public Terrain terrain;

    [Header("Looping Ambient")]
    public AudioClip ambientLoop;

    [Header("Random One-Shot SFX")]
    [Range(0f, 1f)]
    public float randomChancePerHour = 0.15f;
    public AudioClip[] randomClips;
}
