using UnityEngine;

public class TrocarSpriteSapo : MonoBehaviour
{
    public Sprite novoSprite; // Arraste o novo sprite aqui no Inspector
    private SpriteRenderer spriteRenderer;
    public Sprite spriteOriginal;
    public int contador;

    void Start()
    {
        // Pega o componente SpriteRenderer do próprio objeto
        spriteRenderer = GetComponent<SpriteRenderer>();
    }

    // Chamado quando a colisão física ocorre
    private void OnCollisionEnter2D(Collision2D collision)
    {
        // Verifica se colidiu com um objeto específico (opcional, por tag)
        if (collision.gameObject.CompareTag("BolaDeFogo"))
        {
            if (novoSprite != null)
            {
                spriteRenderer.sprite = novoSprite; // Troca o sprite
            }
        }
    }

    void Update()
    {
        if(contador > 0) {
            contador = contador -1;
        }

        else {
            contador = 300;
            spriteRenderer.sprite = spriteOriginal;
        }

        //Debug.Log ("Contador:" + contador);
    }
}
