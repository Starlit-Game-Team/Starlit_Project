using UnityEngine;

[CreateAssetMenu(fileName = "ScriptObjectCast", menuName = "Scriptable Objects/ScriptObjectCast")]
public class ScriptObjectCast : ScriptableObject
{
    public string castingSpellName;
    public Direction[] castSequence;
}
