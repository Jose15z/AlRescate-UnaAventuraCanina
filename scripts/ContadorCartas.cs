using System.Collections;
using System.Collections.Generic;
using UnityEditorInternal;
using UnityEngine;
using TMPro;
public class ContadorCartas : MonoBehaviour
{
    public static ContadorCartas instance;

    public TMP_Text textoCarta;
    public int cartasActuales = 0;

    void Awake()
    {
        instance = this;
    }

    void Start()
    {
        textoCarta.text = "A  = " + cartasActuales.ToString() + "/1";
    }

    public void incrementarCartas(int v)
    {
        cartasActuales += v;
        textoCarta.text = "A  = " + cartasActuales.ToString() + "/1";
    }
}
