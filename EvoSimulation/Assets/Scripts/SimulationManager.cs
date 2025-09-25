using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class SimulationManager : MonoBehaviour
{
    [Header("Prefabs")]
    public GameObject creaturePrefab;
    
    [Header("Simulation Settings")]
    public int initialCreatureCount = 20;
    public int maxCreatures = 50;
    public float spawnRadius = 8f;
    
    [Header("Survival Rates")]
    [Range(0.1f, 1f)] public float matchingEnvironmentSurvival = 0.8f;
    [Range(0.1f, 1f)] public float nonMatchingSurvival = 0.3f;
    
    [Header("UI")]
    public TextMeshProUGUI redCountText;
    public TextMeshProUGUI blueCountText;
    public TextMeshProUGUI environmentText;
    public Button switchEnvironmentButton;
    
    private List<Creature> creatures = new List<Creature>();
    private EnvironmentManager environmentManager;
    private float reproductionTimer = 0f;
    private float environmentSwitchTimer = 0f;

    void Start()
    {
        environmentManager = FindObjectOfType<EnvironmentManager>();
        SpawnInitialCreatures();
        
        // Setup UI
        switchEnvironmentButton.onClick.AddListener(() => SwitchEnvironment());
    }

    void Update()
    {
        reproductionTimer += Time.deltaTime;
        environmentSwitchTimer += Time.deltaTime;
        
        // Handle reproduction every 0.5 seconds
        if (reproductionTimer >= 0.5f)
        {
            HandleReproduction();
            reproductionTimer = 0f;
        }
        
        // Auto-switch environment every 15 seconds for demo
        if (environmentSwitchTimer >= 15f)
        {
            SwitchEnvironment();
            environmentSwitchTimer = 0f;
        }
        
        UpdateUI();
    }

    void SpawnInitialCreatures()
    {
        for (int i = 0; i < initialCreatureCount; i++)
        {
            CreatureColor randomColor = (Random.value > 0.5f) ? CreatureColor.Red : CreatureColor.Blue;
            SpawnCreature(randomColor, GetRandomPosition());
        }
    }

    public void SpawnCreature(CreatureColor color, Vector3 position)
    {
        GameObject creatureObj = Instantiate(creaturePrefab, position, Quaternion.identity);
        Creature creature = creatureObj.GetComponent<Creature>();
        
        creature.SetColor(color);
        
        // Set survival rates based on environment match
        bool matchesEnv = environmentManager.CreatureMatchesEnvironment(creature);
        float survivalRate = matchesEnv ? matchingEnvironmentSurvival : nonMatchingSurvival;
        
        // Translate survival rate to lifespan and reproduction
        float maxAge = 5f + (survivalRate * 10f); // 5-15 seconds lifespan
        float reproRate = 4f - (survivalRate * 2f); // 2-4 seconds reproduction rate
        
        creature.SetRates(maxAge, reproRate);
        creatures.Add(creature);
    }

    void HandleReproduction()
    {
        if (creatures.Count >= maxCreatures) return;
        
        List<Creature> reproducingCreatures = new List<Creature>();
        
        foreach (Creature creature in creatures)
        {
            if (creature.CanReproduce())
            {
                reproducingCreatures.Add(creature);
            }
        }
        
        // Reproduce some creatures
        int reproductionsThisFrame = Mathf.Min(reproducingCreatures.Count, maxCreatures - creatures.Count);
        for (int i = 0; i < reproductionsThisFrame; i++)
        {
            Creature parent = reproducingCreatures[i];
            
            // Small chance of mutation (color change)
            CreatureColor childColor = parent.color;
            if (Random.value < 0.1f) // 10% mutation chance
            {
                childColor = (childColor == CreatureColor.Red) ? CreatureColor.Blue : CreatureColor.Red;
            }
            
            Vector3 childPosition = parent.transform.position + Random.insideUnitSphere * 2f;
            childPosition.y = 0.5f; // Keep on ground
            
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
        environmentManager.SwitchEnvironment();
        
        // Update all creature survival rates
        foreach (Creature creature in creatures)
        {
            bool matchesEnv = environmentManager.CreatureMatchesEnvironment(creature);
            float survivalRate = matchesEnv ? matchingEnvironmentSurvival : nonMatchingSurvival;
            
            float maxAge = 5f + (survivalRate * 10f);
            float reproRate = 4f - (survivalRate * 2f);
            
            creature.SetRates(maxAge, reproRate);
        }
    }

    Vector3 GetRandomPosition()
    {
        Vector2 randomCircle = Random.insideUnitCircle * spawnRadius;
        return new Vector3(randomCircle.x, 0.5f, randomCircle.y);
    }

    void UpdateUI()
    {
        int redCount = 0, blueCount = 0;
        
        foreach (Creature creature in creatures)
        {
            if (creature.color == CreatureColor.Red) redCount++;
            else blueCount++;
        }
        
        redCountText.text = $"Red: {redCount}";
        blueCountText.text = $"Blue: {blueCount}";
        environmentText.text = $"Environment: {environmentManager.currentEnvironment} (favors {(environmentManager.currentEnvironment == EnvironmentType.Circle ? "Blue" : "Red")})";
    }
}