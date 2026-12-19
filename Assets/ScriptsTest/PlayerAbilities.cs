using UnityEngine;
using System.Collections.Generic;

public class PlayerAbilities : MonoBehaviour
{
    [SerializeField] private int maxAbilities = 3;
    public List<Ability> abilityPile { get; private set; }

    private void Awake()
    {
        abilityPile = new List<Ability>();
    }
    public void newAbility(Ability ability)
    {
        if (abilityPile == null)
        {
            Debug.LogWarning("Ability pile is null. Initializing a new list.");
            abilityPile = new List<Ability>();
        }
        if (abilityPile.Count >= maxAbilities)
        {
            Debug.LogWarning("Ability pile is full. Cannot add new ability.");
            abilityPile.RemoveAt(abilityPile.Count - 1);
        }
        abilityPile.Insert(0, ability);
    }
    public void executeAbility()
    {
        if (abilityPile == null)
        {
            Debug.Log("Ability pile is null. Executing regular attack.");
            return;
        }
        Debug.Log("Executing abilities in the pile:" + abilityPile[0].name);
        abilityPile.RemoveAt(0);
    }
}
