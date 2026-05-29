using UnityEngine;

[CreateAssetMenu(fileName = "Pokemon_Base", menuName = "Scriptable Objects/Pokemon_Base")]
public class Pokemon_Base : ScriptableObject
{
    public Sprite Sprite;
   public string Nombre;
   public  TypeDefault Tipo;
   public  float Vida;
   public  int Fureza;
    public int Agilidad;

    public Pokemon_Base(Pokemon_Base Abase)
    {
        Sprite = Abase.Sprite;
        Nombre = Abase.Nombre;
        Tipo = Abase.Tipo;
        Vida = Abase.Vida;
        Fureza = Abase.Fureza;
        Agilidad = Abase.Agilidad;
    }
}
