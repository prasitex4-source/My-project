using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class PokeButton : MonoBehaviour
{
    Pokemon_Base pokeBase;
    ButtonMangaer manager;

    public void InstantiatePokemon(Pokemon_Base pokeData, ButtonMangaer mana)
    {
        pokeBase = pokeData;
        manager = mana;
        GetComponentInChildren<TMP_Text>().text = pokeBase.Nombre;
        GetComponent<Image>().sprite = pokeBase.Sprite;
    }

    public void OnButtonClick()
    {
        manager.SelectMon(pokeBase);
       
    }

}
