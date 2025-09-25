using UnityEngine;

public enum CreatureColor { Red, Blue }

public class Creature : MonoBehaviour
{
    [Header("Properties")]
    public CreatureColor color;
    public float age = 0f;
    public float reproductionCooldown = 0f;
    
    [Header("Rates")]
    public float maxAge = 10f;
    public float reproductionRate = 3f;
    
    private Renderer creatureRenderer;
    private bool canReproduce = false;

    void Awake()
    {
        creatureRenderer = GetComponent<Renderer>();
    }

    void Start()
    {
        SetColor(color);
    }

    void Update()
    {
        age += Time.deltaTime;
        reproductionCooldown -= Time.deltaTime;
        
        // Check if ready to reproduce
        canReproduce = reproductionCooldown <= 0f;
        
        // Die of old age
        if (age >= maxAge)
        {
            Die();
        }
    }

    public void SetColor(CreatureColor newColor)
    {
        color = newColor;
        creatureRenderer.material.color = (color == CreatureColor.Red) ? Color.red : Color.blue;
    }

    public void SetRates(float newMaxAge, float newReproRate)
    {
        maxAge = newMaxAge;
        reproductionRate = newReproRate;
        reproductionCooldown = reproductionRate;
    }

    public bool CanReproduce()
    {
        return canReproduce && age > 1f; // Must be at least 1 second old
    }

    public void ResetReproduction()
    {
        reproductionCooldown = reproductionRate;
    }

    void Die()
    {
        FindObjectOfType<SimulationManager>().RemoveCreature(this);
        Destroy(gameObject);
    }
}