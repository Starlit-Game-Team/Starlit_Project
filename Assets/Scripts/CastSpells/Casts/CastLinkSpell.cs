using System;
using UnityEngine;
using UnityEngine.Events;
[Serializable]
public class CastLinkSpell
{
    public ScriptObjectCast spellData;
    public UnityEvent<GameObject[]> onCastSpell;
}
