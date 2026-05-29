using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class ButtonMangaer : MonoBehaviour
{
  
    [SerializeField] GameObject prefab;
    [SerializeField] List<Pokemon_Base> pokemon;
    [SerializeField] Image bigSprite;
     public bool PIS = false;
    public Pokemon_Base pokeFight;
    void Start()
    {
        InstantiateButtons();
    }

    private void InstantiateButtons()
    {
        foreach (Pokemon_Base pokeBase in pokemon)
        {
            Pokemon_Base aux = new Pokemon_Base(pokeBase);
            GameObject pokeData = Instantiate(prefab, transform);
            pokeData.GetComponent<PokeButton>().InstantiatePokemon(aux, this);
           
        }
    }

    public void SelectMon(Pokemon_Base pokemonSelect)
    {
        pokeFight = pokemonSelect;
        bigSprite.sprite = pokemonSelect.Sprite;
        PIS = true;
    }
  
   
}