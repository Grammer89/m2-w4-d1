
using UnityEngine;
using System.Collections;
using System.Collections.Generic;


public class Player
{

    public string nome;
    //public int punteggio;
    private int punteggio;

    public void PrintPlayer()
    {
        Debug.Log("Nome: " + nome + "  Punteggio:" + punteggio);
    }

    public int GetPunteggio()
    {
        return punteggio;
    }

    public void SetPunteggio(int addPunteggio)
    {
        GetPunteggio();
        if (addPunteggio < 0)
        {
            Debug.Log("Il punteggio non può scendere sotto lo 0");
        }
        else
        {
            punteggio = addPunteggio;
        }
    }

    public void IncrementaPunteggio(int addPunteggio)
    {
        punteggio += addPunteggio;
    }

    public void AttaccaNemico(Enemy enemy, int danno)
    {
        int HpRestanti = enemy.SubisciDanno(danno);
        if (HpRestanti > 0)
        {
            Debug.Log("Il nemico " + enemy.nome + " ha " + HpRestanti + " salute rimanente");
        }
        else
        {
            Debug.Log("Il nemico " + enemy.nome + " è stato sconfitto - YOU WIN");
        }
    }
}
