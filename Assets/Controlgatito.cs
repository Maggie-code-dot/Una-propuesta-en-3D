using UnityEngine;

public class ControlGatito : MonoBehaviour
{
    public float velocidad = 5f;
    public float velocidadRotacion = 100f;
    public float fuerzaSalto = 7f; // La fuerza del brinco
    private Rigidbody rb;
    public bool tocandoSuelo = true; // Para que no salte infinitamente en el aire

    void Start()
    {
        // Obtenemos el Rigidbody del gatito al iniciar
        rb = GetComponent<Rigidbody>();
    }

    void Update()
    {
        // Caminar y Girar
        float movimientoZ = Input.GetAxis("Vertical") * velocidad * Time.deltaTime;
        transform.Translate(0, 0, movimientoZ);

        float rotacionY = Input.GetAxis("Horizontal") * velocidadRotacion * Time.deltaTime;
        transform.Rotate(0, rotacionY, 0);

        // Salto
        if (Input.GetKeyDown(KeyCode.Space) && tocandoSuelo)
        {
            rb.AddForce(Vector3.up * fuerzaSalto, ForceMode.Impulse);
            tocandoSuelo = false; // Ya no toca el suelo porque saltó
        }
    }

    // Detectar cuando el gatito vuelve a tocar el suelo
    private void OnCollisionEnter(Collision collision)
    {
        if (collision.gameObject.CompareTag("Suelo") || collision.gameObject.name == "Cube")
        {
            tocandoSuelo = true;
        }
    }
}