using UnityEngine;

public class NewMonoBehaviourScript : MonoBehaviour
{
    //(nom, pts action, type dégâts, nombre dégâts, tours restants)

    [SerializeField]
    private int tourRestantMax;
    
    private int currentTourRestant;
    
    [SerializeField] private int actionPoints;
    
    [SerializeField]  private Type type;

    [SerializeField] private int damage;

    [SerializeField] private string name;
}
