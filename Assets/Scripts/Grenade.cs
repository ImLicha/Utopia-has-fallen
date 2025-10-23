using UnityEngine;

public class Grenade : MonoBehaviour
{
    public float throwForce = 10f; // Si³a rzutu granatem
    public float explosionDelay = 3f; // Czas do wybuchu
    public float explosionRadius = 100f; // Promieñ wybuchu
    public float explosionForce = 700f; // Si³a wybuchu
    public GameObject explosionEffect; // Efekt wybuchu (np. dŸwiêk, cz¹steczki)
    public LayerMask explosionLayer;

    private bool hasExploded = false; // Sprawdza, czy granat ju¿ wybuch³
    private Rigidbody rb;

    public float damage = 200f;
    private void Start()
    {
        rb = GetComponent<Rigidbody>();
        explosionLayer = LayerMask.GetMask("Entity");
    }

    private void Update()
    {
        // Jeœli granat nie wybuch³, odliczamy czas do wybuchu
        if (!hasExploded)
        {
            explosionDelay -= Time.deltaTime;

            if (explosionDelay <= 0f)
            {
                Explode(); // Wywo³anie wybuchu po odliczeniu
            }
        }
    }

    // Funkcja wybuchu granatu
    private void Explode()
    {
        hasExploded = true; // Granat wybuch³

        // Tworzenie efektu wybuchu
        if (explosionEffect != null)
        {
            Instantiate(explosionEffect, transform.position, transform.rotation);
        }

        // Przeszukujemy obszar wybuchu i nadajemy obra¿enia
        Collider[] colliders = Physics.OverlapSphere(transform.position, explosionRadius, explosionLayer);
        Debug.Log($"Found {colliders.Length} colliders in explosion radius");
        foreach (Collider collider in colliders)
        {
            //// Sprawdzenie, czy obiekt ma Rigidbody i nadanie si³y wybuchu
            //Rigidbody targetRb = collider.GetComponent<Rigidbody>();
            //if (targetRb != null)
            //{
            //    targetRb.AddExplosionForce(explosionForce, transform.position, explosionRadius);

            //}
            Debug.Log("Applying damage to: " + collider.name);
            // Dodatkowo, mo¿emy dodaæ obra¿enia do wrogów lub gracza (jeœli masz system obra¿eñ)
            if (collider.CompareTag("Enemy"))
            {
                collider.GetComponent<Stats>().TakeDamage(damage);
            }
            if(collider.CompareTag("Player"))
            {
                
                collider.GetComponent<Stats>().TakeDamage(collider.GetComponent<Stats>().grenadeDamageBonus + damage);
            }
        }

        // Zniszczenie granatu po wybuchu
        Destroy(gameObject);
    }

    // Funkcja do rzucania granatem (wywo³ywana przez gracza)
    public void Throw(Vector3 playerPosition)
    {
        if (rb == null) // Upewniamy siê, ¿e Rigidbody jest przypisane
        {
            rb = GetComponent<Rigidbody>();
        }

        // U¿yj transform.forward, aby ustawiæ kierunek rzutu w zale¿noœci od kierunku, w którym patrzy postaæ
        Vector3 throwDirection = transform.forward; // Kierunek w którym patrzy postaæ

        // Obliczanie si³y rzutu w zale¿noœci od odleg³oœci
        Ray ray = Camera.main.ScreenPointToRay(Input.mousePosition);
        if (Physics.Raycast(ray, out RaycastHit hit))
        {
            // Obliczanie odleg³oœci i si³y rzutu
            float distance = Vector3.Distance(playerPosition, hit.point);
            float throwForce = Mathf.Clamp(distance, 0, 20);

            // U¿ycie si³y i kierunku rzutu
            rb.AddForce(throwDirection * throwForce, ForceMode.VelocityChange);
        }
    }

    // Opcjonalnie: Narysowanie obszaru wybuchu w edytorze
    private void OnDrawGizmos()
    {
        Gizmos.color = Color.red;
        Gizmos.DrawWireSphere(transform.position, explosionRadius);
    }
}
