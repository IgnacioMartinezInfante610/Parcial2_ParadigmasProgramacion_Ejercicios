using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class GameManager2 : MonoBehaviour
{
    public Scriptable_Enemigo enemigoData; 

    void Start()
    {
        Debug.Log("Nombre del enemigo: " + enemigoData.Nombre);
        Debug.Log("Vida del enemigo: " + enemigoData.Vida);
        Debug.Log("Saludo del enemigo: " + enemigoData.Saludo);
        Debug.Log("Daño del enemigo: " + enemigoData.Daño);
    }
}
