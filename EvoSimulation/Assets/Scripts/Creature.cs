using UnityEngine;

public enum CreatureColor
{
    Red,
    Blue
};

public class Creature : MonoBehaviour
{
    [Header("Properties")]
    public CreatureColor creatureColor;
    public float age = 0f; 
    public float reproductionCoolDown = 0f;

    [Header("Rates")] public float maxAge = 10f;
    public float reproductionRate = 3f;

    private Renderer creatureRenderer;
    private bool canReproduce = false;
    

    void Awake()
    {
        creatureRenderer = GetComponent<Renderer>();
    }
    
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        SetColor(creatureColor);
    }

    // Update is called once per frame
    void Update()
    {
        age += Time.deltaTime; 
        reproductionCoolDown -= Time.deltaTime;

        canReproduce = reproductionCoolDown <= 0f;

        if (age > maxAge)
        {
            Die(); 
        }
    }

    public void SetColor(CreatureColor newColor)
    {
        creatureColor = newColor;

        if (creatureColor == CreatureColor.Red)
            creatureRenderer.material.color = Color.red; 
        else if (creatureColor == CreatureColor.Blue)
            creatureRenderer.material.color = Color.blue; 
    }

    public void SetRates(float newMaxAge, float newReproRate)
    {
        maxAge = newMaxAge;
        reproductionRate = newReproRate;
        reproductionCoolDown = reproductionRate; 
    }

    public bool CanReproduce()
    {
        return canReproduce && age > 1f; 
    }

    public void ResetReproduction()
    {
        reproductionCoolDown = reproductionRate; 
    }

    void Die()
    { 
        FindObjectOfType<SimulationManager>().RemoveCreature(this); 
      Destroy(gameObject);
    }
    
    
}
