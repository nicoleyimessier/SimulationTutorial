using UnityEngine;
using System.Collections.Generic;
using TMPro;
using UnityEngine.UI;

public class SimulationManager : MonoBehaviour
{

    [Header("Prefabs")] public GameObject creaturePrefab;

    [Header("Simulation Settings")] public int initialCreatureCount = 20;
    public int maxCreatures = 50;
    public float spawnRadius = 8f;

    [Header("Survival Rates")] 
    [Range(0.1f, 1f)] public float matchingEnvironmentSurvivalRate = 0.8f;
    [Range(0.1f, 1f)]public float nonMatchingSurvival = 0.3f;

    [Header("UI")] public TextMeshProUGUI redCountText; 
    public TextMeshProUGUI blueCountText;
    public TextMeshProUGUI evironmentText;
    public Button switchEnvironemntButton; 
    
    private List<Creature> creatures = new List<Creature>();
    private EnvironmentManager environmentManager;
    private float reproductionTimer = 0f; 
    private float environmentSwitchTimer = 0f; 
    
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        environmentManager = FindObjectOfType<EnvironmentManager>();
        SpawnInitialCreatures(); 
        
        switchEnvironemntButton.onClick.AddListener(()=>SwitchEnvironment());
    }

    // Update is called once per frame
    void Update()
    {
        reproductionTimer += Time.deltaTime;
        environmentSwitchTimer += Time.deltaTime;

        if (reproductionTimer >= 0.5f)
        {
            HandleReproduction();
            reproductionTimer = 0f;
        }
        
        UpdateUI();
    }

    void SpawnInitialCreatures()
    {
        for (int i = 0; i < initialCreatureCount; i++)
        {
            CreatureColor randomColor = (Random.value > 0.5f) ? CreatureColor.Red : CreatureColor.Blue;
            SpawnCreature(randomColor, GetRandomnPosition());
        }
    }

    public void SpawnCreature(CreatureColor color, Vector3 position)
    {
        GameObject createObj = Instantiate(creaturePrefab, position, Quaternion.identity);
        Creature creature = createObj.GetComponent<Creature>();

        creature.SetColor(color);

        bool matchesEnv = environmentManager.CreatureMatchesEnvironment(creature); 
        float survivalRate = matchesEnv ? matchingEnvironmentSurvivalRate : nonMatchingSurvival;

        float maxAge = 5f + (survivalRate * 10f);
        float reproRate = 4f - (survivalRate * 2f); 
        
        creature.SetRates(maxAge, reproRate);
        creatures.Add(creature);
    }

    void HandleReproduction()
    {
        if (creatures.Count >= maxCreatures) return; 
        
        List<Creature> reproducingCreatures = new List<Creature>();

        foreach (Creature creature in creatures)
        {
            if(creature.CanReproduce())
                reproducingCreatures.Add(creature);
        }
        
        int reproductionsThisFrame = Mathf.Min(reproducingCreatures.Count, maxCreatures - creatures.Count);

        for (int i = 0; i < reproductionsThisFrame; i++)
        {
            Creature parent = reproducingCreatures[i];

            CreatureColor childColor = parent.creatureColor;
            if (Random.value < 0.1f)
            {
                childColor = (childColor == CreatureColor.Red) ? CreatureColor.Blue : CreatureColor.Red;
            }

            Vector3 childPosition = parent.transform.position + Random.insideUnitSphere * 2f;
            SpawnCreature(childColor, childPosition);
            parent.ResetReproduction();
        }
    }

    public void RemoveCreature(Creature creature)
    {
        creatures.Remove(creature); 
    }

    public void SwitchEnvironment()
    {
        environmentManager.SwitchEvironment();

        foreach (Creature creature in creatures)
        {
            bool matchesEnv = environmentManager.CreatureMatchesEnvironment(creature); 
            float survivalRate = matchesEnv ? matchingEnvironmentSurvivalRate : nonMatchingSurvival;
            
            float maxAge = 5f + (survivalRate * 10f);
            float reproRate = 4f - (survivalRate * 2f); 
            
            creature.SetRates(maxAge, reproRate);
        }
    }
    
    void UpdateUI()
    {
        int redCount = 0, blueCount = 0;
        
        foreach (Creature creature in creatures)
        {
            if (creature.creatureColor == CreatureColor.Red) redCount++;
            else blueCount++;
        }
        
        redCountText.text = $"Red: {redCount}";
        blueCountText.text = $"Blue: {blueCount}";
        evironmentText.text = $"Environment: {environmentManager.currentEnvironment} (favors {(environmentManager.currentEnvironment == EnvironmentType.Circle ? "Blue" : "Red")})";
    }

    Vector3 GetRandomnPosition()
    {
        Vector2 randomCircle = Random.insideUnitCircle * spawnRadius; 
        return new Vector3(randomCircle.x, 0.5f, randomCircle.y);
    }
}
