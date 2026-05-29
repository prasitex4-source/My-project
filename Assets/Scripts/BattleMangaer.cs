using System.Collections;
using UnityEngine;

public class BattleMangaer : MonoBehaviour
{
    [SerializeField] GameObject A;
    [SerializeField] GameObject B;

    [SerializeField] GameObject ButtonFight;
    Pokemon_Base FighterA;
    Pokemon_Base FighterB;
    bool FightStarted = false;
    private void Button()
    {
        if (A.GetComponent<ButtonMangaer>().PIS && B.GetComponent<ButtonMangaer>().PIS)
        {
            ButtonFight.SetActive(true);
        }
    }
    void Update()
    {
        Button();
        if (FightStarted)
        {
            Timebetweenfights();
            Fight();
        }

    }

    public void OnFight()
    {
        A.SetActive(false);
        B.SetActive(false);
        ButtonFight.SetActive(false);
        FightStarted = true;
        Fight();

    }

    public void Fight()
    {
        FighterA = A.GetComponent<ButtonMangaer>().pokeFight;
        FighterB = B.GetComponent<ButtonMangaer>().pokeFight;


        if (FighterA.Agilidad > FighterB.Agilidad)
        {
            if (Peleanse(FighterB, FighterA))
            {
                FightStarted = false;
                return;
            }
        }

        if (FighterB.Agilidad > FighterA.Agilidad)
        {
            if (Peleanse(FighterA, FighterB))
            {
                FightStarted = false;
                return;
            }
        }

        if (FighterB.Agilidad == FighterA.Agilidad)
        {
            int fighter = Random.Range(0, 2);
            Debug.Log(fighter);
            if (fighter == 0)
            {
                if (Peleanse(FighterB, FighterA))
                {
                    FightStarted = false;
                    return;
                }
            }
            else
            {
                if (Peleanse(FighterA, FighterB))
                {

                    FightStarted = false;
                    return;
                }
            }


        }
        Debug.Log(FighterA.Vida + " " + FighterB.Vida);
        if (FighterA.Vida <= 0 && FighterB.Vida <= 0)
        {
            FightStarted = false;
            ButtonFight.SetActive(true);
            A.SetActive(true);
            B.SetActive(true);
        }

    }

    bool Peleanse(Pokemon_Base agresor, Pokemon_Base agredido)
    {
        agredido.Vida -= agresor.Fureza * agresor.Tipo.GetDamage(agredido.Tipo);
        if (agredido.Vida <= 0)
        {
            return true;
        }
        agresor.Vida -= agredido.Fureza * agredido.Tipo.GetDamage(agresor.Tipo);

        return false;
    }
    IEnumerator Timebetweenfights()
    {
        yield return new WaitForSeconds(2);
    }



}
