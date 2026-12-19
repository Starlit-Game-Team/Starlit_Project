using UnityEngine;

[CreateAssetMenu(fileName = "Ability", menuName = "Scriptable Objects/Ability")]
public class Ability : ScriptableObject
{
    [SerializeField] string abilityId;
    [SerializeField] int[] abilitySequence;
    [SerializeField] Sprite img;
}
