using System.Collections;
using UnityEngine;

public class ControladorCarta : MonoBehaviour
{
    public GameObject botonCarta;
    public GameObject Player;
    public GameObject Carta;
    public int valor;
    public float tiempoVisible = 0.5f; // Tiempo en segundos que el objeto estará visible

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Player"))
        {
            StartCoroutine(ActivarDesactivarCarta());
            ContadorCartas.instance.incrementarCartas(valor);
        }
    }

    private IEnumerator ActivarDesactivarCarta()
    {
        botonCarta.SetActive(true);
        MovimientoJose movimientoScript = Player.GetComponent<MovimientoJose>();
        if (movimientoScript != null)
        {
            movimientoScript.enabled = false;
        }

        SpriteRenderer spriteRenderer = Player.GetComponent<SpriteRenderer>();  
        if (spriteRenderer != null)
        {
            spriteRenderer.enabled = false;
        }
        
        Rigidbody2D rb2D = Player.GetComponent<Rigidbody2D>();
        if (rb2D != null)
        {
            rb2D.velocity = Vector2.zero; 
        }

        yield return new WaitForSeconds(tiempoVisible);

        botonCarta.SetActive(false);

        
        if (spriteRenderer != null)
        {
            spriteRenderer.enabled = true;
        }

        if (movimientoScript != null)
        {
            movimientoScript.enabled = true;
        }
        Carta.SetActive(false);
        
    }
}
