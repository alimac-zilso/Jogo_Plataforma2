using UnityEngine;

public class ColidirInimigo : MonoBehaviour
{
   // Esta função é chamada quando o objeto colide com outro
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
