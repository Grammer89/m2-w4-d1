using UnityEditor.Experimental.GraphView;
using UnityEngine;


public class Enemy
{
    public string nome;
    private int salute;
    public int livello;


    public void SetSlaute( int saluteSub )
    {
        if ( salute + saluteSub < 0)
        { Debug.Log("Il punteggio non può scendere sotto lo 0"); }
        else
        {  salute += saluteSub; }    
       }
    
    public int GetSalute()
    {
        return salute;
    }

    public void PrintEnemy()
    {
        Debug.Log("Nome: " + nome + "  Livello: " + livello + "  Salute: " + salute);
    }

    public int SubisciDanno( int danno)
    {

        SetSlaute(-danno);
        int health = GetSalute();
        return health;
    }


}
