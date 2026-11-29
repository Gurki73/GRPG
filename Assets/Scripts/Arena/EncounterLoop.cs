using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class EncounterLoop : MonoBehaviour
{
    public int maxRounds = 3;          // Default for random encounters
    private int currentRound = 0;
    private int currentTurn = 0;

    private List<EncounterEntity> participants = new List<EncounterEntity>();
    private bool encounterActive = false;

    public delegate void EncounterEndHandler(string result);
    public event EncounterEndHandler OnEncounterEnd;

    // === PUBLIC API ===
    public void StartEncounter(List<EncounterEntity> entities, int rounds = 3)
    {
        participants = new List<EncounterEntity>(entities);
        maxRounds = rounds;
        currentRound = 1;
        currentTurn = 0;
        encounterActive = true;

        Debug.Log($"Encounter started! Rounds: {maxRounds}");
        StartCoroutine(RunEncounter());
    }

    // === MAIN LOOP ===
    private IEnumerator RunEncounter()
    {
        while (encounterActive)
        {
            Debug.Log($"--- Round {currentRound} ---");

            for (currentTurn = 0; currentTurn < participants.Count; currentTurn++)
            {
                EncounterEntity active = participants[currentTurn];
                if (active.IsDefeated) continue;

                yield return RunTurn(active);

                if (CheckVictoryConditions()) yield break;
            }

            currentRound++;
            if (currentRound > maxRounds)
            {
                EndEncounter("OutOfTurns");
                yield break;
            }
        }
    }

    // === TURN HANDLING ===
    private IEnumerator RunTurn(EncounterEntity entity)
    {
        Debug.Log($"Turn: {entity.Name}");

        if (entity.IsPlayerControlled)
        {
            // Wait for player menu input
            yield return StartCoroutine(WaitForPlayerChoice(entity));
        }
        else
        {
            // Simple AI placeholder
            yield return StartCoroutine(EnemyAIAction(entity));
        }
    }

    private IEnumerator WaitForPlayerChoice(EncounterEntity player)
    {
        // Hook into your menu system here
        Debug.Log("Waiting for player input...");
        yield return new WaitUntil(() => player.HasChosenAction);

        player.ExecuteChosenAction(participants);
        yield return null;
    }

    private IEnumerator EnemyAIAction(EncounterEntity enemy)
    {
        Debug.Log($"{enemy.Name} is thinking...");
        yield return new WaitForSeconds(1f);

        enemy.ExecuteRandomSkill(participants);
        yield return null;
    }

    // === END CONDITIONS ===
    private bool CheckVictoryConditions()
    {
        bool playerDead = participants.Exists(p => p.IsPlayerControlled && p.IsDefeated);
        bool allEnemiesDead = participants.TrueForAll(p => p.IsPlayerControlled || p.IsDefeated);

        if (playerDead)
        {
            EndEncounter("Defeat");
            return true;
        }
        if (allEnemiesDead)
        {
            EndEncounter("Victory");
            return true;
        }
        return false;
    }

    private void EndEncounter(string result)
    {
        Debug.Log($"Encounter ended: {result}");
        encounterActive = false;
        OnEncounterEnd?.Invoke(result);
    }


}

