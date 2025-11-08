using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Exercise3 : MonoBehaviour
{
    // Start is called before the first frame update
    [SerializeField] int numeroMax;
    void Start()
    {
        List<int> list = new List<int>();
        for(int i = 0; i < numeroMax; i++)
        {
            int resto = i % 3;
            switch(resto)
            {
                case 0:
                    list.Insert(0, i);
                    break;

                case 1:
                    list.Insert(i%2, i);
                    break;
                case 2:
                    list.Add( i);
                    break;
            }

            Debug.Log(list[i]);
        }
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
