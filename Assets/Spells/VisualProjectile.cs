using UnityEngine;

public class VisualProjectile : MonoBehaviour
{
    private Vector3 moveDirection;
    private float moveSpeed;
    private float maxDist;
    private float traveledDist = 0f;
    private Color spellColor;

    public void Initialize(Vector3 direction, float speed, float range, Color color)
    {
        moveDirection = direction.normalized;
        moveSpeed = speed;
        maxDist = range;
        spellColor = color;

        if (TryGetComponent<Renderer>(out var rend))
        {
            rend.material.color = spellColor;
        }
    }

    private void Update()
    {
        float step = moveSpeed * Time.deltaTime;
        transform.position += moveDirection * step;
        traveledDist += step;

        if (traveledDist >= maxDist)
        {
            Explode();
        }
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.GetComponent<TargetDummy>() != null)
        {
            Explode();
        }
    }

    private void Explode()
    {
        // Wizualny ma³y rozb³ysk uderzenia
        GameObject explosion = GameObject.CreatePrimitive(PrimitiveType.Sphere);
        explosion.transform.position = transform.position;
        explosion.transform.localScale = Vector3.one * 0.8f;
        Destroy(explosion.GetComponent<Collider>());

        var rend = explosion.GetComponent<Renderer>();
        if (rend != null) rend.material.color = spellColor;

        Destroy(explosion, 0.15f);
        Destroy(gameObject);
    }
}