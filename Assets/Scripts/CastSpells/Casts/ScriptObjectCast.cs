using UnityEngine;

[CreateAssetMenu(fileName = "ScriptObjectCast", menuName = "Scriptable Objects/ScriptObjectCast")]
public class ScriptObjectCast : ScriptableObject
{
    const int MAX_BEATS = 6;
    public string castingSpellName;
    public int[] castSequence = new int[MAX_BEATS];
    public Sprite spellImg;
}
