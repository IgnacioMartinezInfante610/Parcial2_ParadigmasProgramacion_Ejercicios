using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName = "Scriptable_Enemigo", menuName = "Enemigo")]
public class Scriptable_Enemigo : ScriptableObject
{
    [SerializeField] private string nombre;
    [SerializeField] private int vida;
    [SerializeField] private string saludo;
    [SerializeField] private string daño;

    public string Nombre { get { return nombre; } }
    public string Daño { get { return daño; } }
    public string Saludo { get { return saludo; } }
    public int Vida { get { return vida; } }

    public void PrintData()
    {
        Debug.Log(nombre);
        Debug.Log(daño);
        Debug.Log(saludo);
        Debug.Log(vida);//
    }
}
