using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public static class EventManager2
{
    // Define delegate types for events
    public delegate void ScreenCheckpointReachedEventHandler(int index, bool movingLeft);
    public delegate void CaveCheckpointReachedEventHandler(int index, bool movingLeft);
    public delegate void PauseGameEventHandler(bool isPaused); // Pause event delegate

    // Events for screen, cave checkpoints, and pause
    public static event ScreenCheckpointReachedEventHandler OnScreenCheckpointReached;
    public static event CaveCheckpointReachedEventHandler OnCaveCheckpointReached;
    public static event PauseGameEventHandler OnPauseGame; // Pause event

    // Method to trigger screen checkpoint reached event
    public static void TriggerScreenCheckpointReached(int index, bool movingLeft)
    {
        OnScreenCheckpointReached?.Invoke(index, movingLeft); // Invoke event if there are subscribers
    }

    // Method to trigger cave checkpoint reached event
    public static void TriggerCaveCheckpointReached(int index, bool movingLeft)
    {
        OnCaveCheckpointReached?.Invoke(index, movingLeft); // Invoke event if there are subscribers
    }

    // Method to trigger pause game event
    public static void TriggerPauseGame(bool isPaused)
    {
        OnPauseGame?.Invoke(isPaused); // Invoke event if there are subscribers
    }
}
