using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Exercise2 : MonoBehaviour
{
    [SerializeField] string stringa;
    // Start is called before the first frame update
    void Start()
    {

        int length = stringa.Length;
        bool parentesi = false;
        bool otherWords = false;
        string word = "";
        for (int i = 0; i < length; i++)
        {
            //Regola stringa = (|aaaa|;|bbbbb|;|......|)|frase di completamento|
            if (stringa[i] == '(')
            {
                parentesi = true;
                continue;
            }
            else if (stringa[i] == ')')
            {
                otherWords = true;
                parentesi = false;
                Debug.Log(word);
                word = "";
                continue;
            }
            else if (stringa[i] == ';')
            {
                Debug.Log(word);
                word = "";
                continue;
            }


            if (parentesi == true || otherWords == true)
            {
                word = word + stringa[i];
            }
            if (i == length - 1)
            {
                Debug.Log(word);
            }
        }

    }


}
