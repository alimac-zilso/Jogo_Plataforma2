using UnityEngine;

public class Movimento : MonoBehaviour
{
    public float velocidade = 5.0f;
    public float forcaPulo = 5f;
    public bool estaNoChao;
    private Rigidbody2D rb;
    SpriteRenderer spriteRenderer;
    
    void Start() {
        rb = GetComponent<Rigidbody2D>();
        spriteRenderer = GetComponent<SpriteRenderer>();
    }

    void Update()
    {
        // Captura entrada horizontal (A/D ou Setas)
        float moverHorizontal = Input.GetAxis("Horizontal");
        // Captura entrada vertical (W/S ou Setas)
        float moverVertical = Input.GetAxis("Vertical");

        // Calcula o vetor de movimento
        Vector3 movimento = new Vector3(moverHorizontal, 0.0f, moverVertical);

        // Move o objeto transform.Translate(direção * velocidade * tempo)
        transform.Translate(movimento * velocidade * Time.deltaTime);
        if (Input.GetKeyDown(KeyCode.Space) && estaNoChao) {
            rb.linearVelocity = new Vector2(rb.linearVelocity.x, forcaPulo);
            estaNoChao = false; // Impede pulo no ar
        }
        if (Input.GetKeyDown(KeyCode.LeftArrow)) {
        spriteRenderer.flipX = true; // Vira para a esquerda
        }
        if (Input.GetKeyDown(KeyCode.RightArrow)) {
        spriteRenderer.flipX = false; // Vira para a direita
        }

    }

    void OnCollisionEnter2D(Collision2D col) {
        if (col.gameObject.CompareTag("chao")) {
            estaNoChao = true; // Permite pular novamente
        }
    }
}