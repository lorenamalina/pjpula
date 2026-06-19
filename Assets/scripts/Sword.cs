using UnityEngine;

public class Sword : MonoBehaviour
{
    public float viteza = 5f;

    void Update()
    {
        transform.Translate(Vector2.up * viteza * Time.deltaTime);
        if (transform.position.y > 20f)
            Destroy(gameObject);
    }

    private void OnTriggerEnter2D(Collider2D altObiect)
    {
        Debug.Log("[SWORD] Am lovit: " + altObiect.name + " tag: " + altObiect.tag);

        if (altObiect.CompareTag("Player")) return; // ignoram playerul

        if (altObiect.CompareTag("Enemy"))
        {
            Debug.Log("[SWORD] Inamic distrus!");
            Destroy(altObiect.gameObject);
            Destroy(gameObject);
        }
    }
}