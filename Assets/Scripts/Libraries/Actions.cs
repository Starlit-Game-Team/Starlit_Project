using UnityEngine;
using static UnityEngine.Object;
public static class Actions
{
    public static void damagePlayer(int hp)
    {
        if(GameObject.FindGameObjectWithTag("Shield") == null){
            damagePlayerWithNoRestriction(hp);
        }
    }
    public static void damagePlayerWithNoRestriction(int hp)
    {
        ScriptLive sl = FindAnyObjectByType<ScriptLive>();
        if (sl != null)
        {
            sl.addLive(-hp);
        }
        else
        {
            Debug.LogError("Actions/DamagePlayer: No scriptLive found");
        }
        
    }
}
