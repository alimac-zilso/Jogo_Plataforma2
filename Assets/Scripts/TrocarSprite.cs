using UnityEngine;

public class TrocarSprite : MonoBehaviour
{
    private SpriteRenderer spriteRenderer;

    [Header("Sprites para Alternar")]
    public Sprite spriteOriginal;
    public Sprite spriteNovo;

    [Header("Configurações")]
    public KeyCode teclaParaMudar = KeyCode.F; // Define a tecla, padrão Space

    void Start()
    {
        // Pega o componente SpriteRenderer do próprio objeto
        spriteRenderer = GetComponent<SpriteRenderer>();

        // Define o sprite inicial
        if (spriteRenderer.sprite == null)
        {
            spriteRenderer.sprite = spriteOriginal;
        }
    }

    void Update()
    {
        // Verifica se a tecla foi pressionada
         if (Input.GetKeyDown(teclaParaMudar))
        {
            spriteRenderer.sprite = spriteNovo;
        }
        
        // Opcional: Volta ao original ao soltar a tecla (Input.GetKeyUp)
        if (Input.GetKeyUp(teclaParaMudar))
        {
            spriteRenderer.sprite = spriteOriginal;
        }
    }
}