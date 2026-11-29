using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class WorldStateManager : MonoBehaviour
{
    public static WorldStateManager Instance { get; private set; }

    [Header("Current World State")]
    public Location CurrentCountry;
    public Location CurrentSubLocation;
    public Location[] caveLocations;
    public Person[] partyMembers;
    public int ActiveCharacter;

    public event System.Action OnLocationChanged;
    public event System.Action OnCharacterChanged;

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }
        Instance = this;
    }

    private void OnEnable()
    {
        EventManager2.OnCaveCheckpointReached += HandleCaveCheckpoint;
    }
    private void OnDisable()
    {
        EventManager2.OnCaveCheckpointReached -= HandleCaveCheckpoint;
    }

    public int getActiveCharacter()
    {
        return ActiveCharacter;
    }

    public void setCurrentPlayer(int newChar)
    {
        if (partyMembers == null || newChar < 0 || newChar >= partyMembers.Length || partyMembers[newChar] == null)
        {
            Debug.LogError($"SetActiveCharacter: invalid party index {newChar}");
            return;
        }
        SetActiveCharacter(newChar);
    }

    private void HandleCaveCheckpoint(int index, bool movingLeft)
    {
        if (caveLocations == null || index < 0 || index >= caveLocations.Length)
        {
            SetSubLocation(null);
            return;
        }

        SetSubLocation(caveLocations[index]);
    }

    public void SetCountry(Location newCountry)
    {
        if (CurrentCountry == newCountry) return;

        CurrentCountry = newCountry;
        OnLocationChanged?.Invoke();
    }

    public void SetSubLocation(Location sub)
    {
        CurrentSubLocation = sub;
        OnLocationChanged?.Invoke();
    }

    public void SetActiveCharacter(int newChar)
    {
        ActiveCharacter = newChar;
        OnCharacterChanged?.Invoke();
    }
}
