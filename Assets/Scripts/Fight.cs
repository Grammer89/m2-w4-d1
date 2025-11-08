using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Fight : MonoBehaviour
{
    [SerializeField] int punteggioP1, punteggioP2, punteggioP3, attaccoEnemy;
    // Start is called before the first frame update
    void Start()
    {
        Player Personaggio1 = new Player();
        Personaggio1.nome = "Dhalsim";
        Personaggio1.SetPunteggio(25);
        Personaggio1.PrintPlayer();
        Player Personaggio2 = new Player();
        Personaggio2.nome = "Mr. Bison";
        Personaggio2.SetPunteggio(punteggioP2);
        Personaggio2.PrintPlayer();
        // Pre e post incrementa Punteggio
        Player Personaggio3 = new Player();
        Personaggio3.nome = "Blanka";
        Personaggio3.SetPunteggio(punteggioP3);
        Personaggio3.PrintPlayer();
        Personaggio3.IncrementaPunteggio(10);
        Personaggio3.PrintPlayer();
        //Gestione punteggio private
        //Gestione Fight
        bool winner = iSVincitore(Personaggio1, punteggioP1);
        if (winner == true)
        {
            Debug.Log(Personaggio1.nome + "  è il vincitore");
        }
        //Gestione Enemy
        Enemy Enemy1 = new Enemy();
        Enemy1.nome = "Sagat";
        Enemy1.SetSlaute(100);
        Enemy1.livello = 10;
        //Combattimento
        Personaggio1.AttaccaNemico(Enemy1, attaccoEnemy);

    }

    bool iSVincitore(Player personaggio, int punteggio)
    {
        personaggio.SetPunteggio(punteggio);
        int val = personaggio.GetPunteggio();
        if (val == 100)
        {
            return true;
        }
        else
        {
            return false;
        }
    }
}
