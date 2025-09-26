using UnityEngine;

public enum EnvironmentType
{
    Circle,
    Square
};
public class EnvironmentManager : MonoBehaviour
{
    [Header("Environment Settings")] public EnvironmentType currentEnvironment = EnvironmentType.Circle;
    public GameObject circleEnvironment;
    public GameObject squareEnvironment;

    [Header("Env Colors")] public Material circleMaterial;
    public Material squareMaterial; 
    
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        SetEnvironment(currentEnvironment);
    }

    // Update is called once per frame
    void Update()
    {
        
    }
    
    public void SetEnvironment(EnvironmentType environment)
    {
        currentEnvironment = environment;
        
        circleEnvironment.SetActive(environment == EnvironmentType.Circle );
        squareEnvironment.SetActive(environment == EnvironmentType.Square);

        if (environment == EnvironmentType.Circle)
        {
            circleEnvironment.GetComponent<Renderer>().material = circleMaterial; 
        }
        else if (environment == EnvironmentType.Square)
        {
            squareEnvironment.GetComponent<Renderer>().material = squareMaterial;
        }
    }

    public void SwitchEvironment()
    {
        EnvironmentType newEnv; 
        
        if(currentEnvironment == EnvironmentType.Circle)
            newEnv = EnvironmentType.Square;
        else
            newEnv = EnvironmentType.Circle;
        
        SetEnvironment(newEnv);
    }

    public bool CreatureMatchesEnvironment(Creature creature)
    {
        if (currentEnvironment == EnvironmentType.Circle && creature.creatureColor == CreatureColor.Blue)
            return true;

        if (currentEnvironment == EnvironmentType.Square && creature.creatureColor == CreatureColor.Red)
            return true;

        return false; 
    }
}
