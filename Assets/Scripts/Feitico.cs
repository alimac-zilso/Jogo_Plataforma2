using UnityEngine;

public class Feitico : MonoBehaviour
{
    public float velocidade;
    private Rigidbody2D rb;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    
    void Start() 
    {
       Vector3 currentPosition = transform.position;
       Vector3 newPosition = new Vector3(currentPosition.x + 2f, currentPosition.y, currentPosition.z);
       transform.position = newPosition;
        rb = GetComponent<Rigidbody2D>();
        rb.AddForce(Vector2.right * velocidade, ForceMode2D.Impulse);
    

    }
    // Update is called once per frame
    void Update()
    {
    
    }

     private void OnCollisionEnter2D(Collision2D collision)
    {
        // Verifica se o objeto colidido tem a tag específica
        if (collision.gameObject.CompareTag("Inimigo"))
        {
            // Destrói o objeto que tem este script
            Destroy(gameObject);
            
            // Opcional: Destruir o objeto inimigo também
            // Destroy(collision.gameObject);
        }
    }
}
