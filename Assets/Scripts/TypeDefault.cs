using System.Collections.Generic;
using NUnit.Compatibility;
using UnityEngine;

[CreateAssetMenu(fileName = "TypeDefault", menuName = "Scriptable Objects/TypeDefault")]
public class TypeDefault : ScriptableObject
{
    public Dictionary<string, List<TypeDefault>> tablaTipos;
    public Tipos currentType;
    public List<TypeDefault> tablaX05;
    public List<TypeDefault> tablaX2;
    public float GetDamage(TypeDefault tipo)
    {

        foreach(TypeDefault def in tablaX05)
        {
            if(def == tipo)
            {
                return 0.5f;
            }
        }

        foreach(TypeDefault def in tablaX2)
        {
            if(def == tipo)
            {
                return 2f;
            }
        }

        return 1f;
    }
}
