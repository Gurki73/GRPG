using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class EncounterSetup : MonoBehaviour
{

    public GameObject Player;

    public GameObject MindMap;

    public EncounterLoop loop;   // drag reference in inspector

    public SpriteRenderer background;

    public Sprite bg_forrest;
    public Sprite bg_city;
    public Sprite bg_swamp;
    public Sprite bg_snow;


    public Transform[] plattforms;

    public void OnStart()
    {
        initDisplay();
    }

    public void initDisplay()
    {

    }

    public void StartNewEncounter(List<GameObject> enemyPrefabs, int rounds)
    {
        List<EncounterEntity> entities = PrepareEncounter(enemyPrefabs);
        loop.StartEncounter(entities, rounds);
    }

    private List<EncounterEntity> PrepareEncounter(List<GameObject> enemyPrefabs)
    {
        List<EncounterEntity> entities = new List<EncounterEntity>();

        // Add Player
        GameObject playerObj = GameObject.FindGameObjectWithTag("Player");
        var playerEntity = new EncounterEntity(
            "Player",
            Player,
            20,     // health
            0,      // rudeness
            0,      // activeness
            0,      // intelligence
            EntityType.Human,
            true
        );

        entities.Add(playerEntity);

        // Add Enemies
        foreach (var prefab in enemyPrefabs)
        {
            GameObject enemy = Instantiate(prefab);
            var enemyEntity = new EncounterEntity(
               "Enemy",
               Player,
               20,     // health
               0,      // rudeness
               0,      // activeness
               0,      // intelligence
               EntityType.Human,
               true
            );
            entities.Add(enemyEntity);
        }

        return entities;
    }
}
