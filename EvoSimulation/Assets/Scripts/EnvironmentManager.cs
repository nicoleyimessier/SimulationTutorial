using UnityEngine;

public enum EnvironmentType { Circle, Square }

public class EnvironmentManager : MonoBehaviour
{
    [Header("Environment Settings")]
    public EnvironmentType currentEnvironment = EnvironmentType.Circle;
    public GameObject circleEnvironment;
    public GameObject squareEnvironment;
    
    [Header("Environment Colors")]
    public Material circleMaterial;
    public Material squareMaterial;

    void Start()
    {
        SetEnvironment(currentEnvironment);
    }

    public void SetEnvironment(EnvironmentType envType)
    {
        currentEnvironment = envType;
        
        // Toggle environment visibility
        circleEnvironment.SetActive(envType == EnvironmentType.Circle);
        squareEnvironment.SetActive(envType == EnvironmentType.Square);
        
        // Update materials
        if (envType == EnvironmentType.Circle)
        {
            circleEnvironment.GetComponent<Renderer>().material = circleMaterial;
        }
        else
        {
            squareEnvironment.GetComponent<Renderer>().material = squareMaterial;
        }
    }

    public void SwitchEnvironment()
    {
        EnvironmentType newEnv = (currentEnvironment == EnvironmentType.Circle) 
            ? EnvironmentType.Square : EnvironmentType.Circle;
        SetEnvironment(newEnv);
    }

    public bool CreatureMatchesEnvironment(Creature creature)
    {
        if (currentEnvironment == EnvironmentType.Circle && creature.color == CreatureColor.Blue)
            return true;
        if (currentEnvironment == EnvironmentType.Square && creature.color == CreatureColor.Red)
            return true;
        return false;
    }
}