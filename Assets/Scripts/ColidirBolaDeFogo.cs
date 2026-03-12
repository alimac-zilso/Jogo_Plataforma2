using UnityEngine;

public class ColidirBolaDeFogo : MonoBehaviour
{
   public int health = 10; // Vida total do objeto
    public string tagAgressor = "BolaDeFogo"; // Tag do objeto que causa dano

    // Chamado quando a colisão física ocorre
    private void OnCollisionEnter2D(Collision2D collision)
    {
        // Verifica se o objeto que tocou tem a tag correta
        if (collision.gameObject.CompareTag(tagAgressor))
        {
            TakeDamage(1); // Recebe 1 de dano
            Debug.Log("Objeto tocado! Dano recebido. Vida restante: " + health);
        }
    }

    // Método para reduzir a vida
    void TakeDamage(int damageAmount)
    {
        health -= damageAmount;

        if (health <= 0)
        {
            Die();
        }
    }

    void Die()
    {
        Debug.Log("Objeto destruído!");
        Destroy(gameObject);
    }
}