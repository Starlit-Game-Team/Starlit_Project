using System;
using UnityEngine;

public class SpellHeal : MonoBehaviour
{
    [SerializeField] int healHp;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }
    public void castHeal(GameObject[] orbs)
    {
        Actions.damagePlayerWithNoRestriction(-healHp);
        foreach (GameObject orb in orbs) //esto luego lo cambiare a una animacion que dure un beat o asi
        {
            Destroy(orb);
        }
    }
}
