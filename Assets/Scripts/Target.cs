using UnityEngine;

public class Target : MonoBehaviour
{
    public static int score = 0;

    private Rigidbody rb;
    private MeshRenderer meshRenderer;
    private Collider col;
    private Vector3 startPosition;
    private Quaternion startRotation;
    private bool isHit;

    public float vanishDelay = 1f;
    public float respawnDelay = 2f;

    void Start()
    {
        rb = GetComponent<Rigidbody>();
        meshRenderer = GetComponent<MeshRenderer>();
        col = GetComponent<Collider>();

        startPosition = transform.position;
        startRotation = transform.rotation;

        if (rb != null)
        {
            rb.isKinematic = true;
            rb.useGravity = false;
        }
    }

    public void Hit()
    {
        if (isHit)
            return;

        isHit = true;
        score++;

        if (rb != null)
        {
            rb.isKinematic = false;
            rb.useGravity = true;
            rb.AddForce(-transform.forward * 6f, ForceMode.Impulse);
            rb.AddTorque(new Vector3(0, 0, 25f), ForceMode.Impulse);
        }

        StartCoroutine(FallAndRespawn());
    }

    private System.Collections.IEnumerator FallAndRespawn()
    {
        yield return new WaitForSeconds(vanishDelay);

        if (meshRenderer != null)
            meshRenderer.enabled = false;

        if (col != null)
            col.enabled = false;

        yield return new WaitForSeconds(respawnDelay);

        transform.position = startPosition;
        transform.rotation = startRotation;

        if (rb != null)
        {
            rb.velocity = Vector3.zero;
            rb.angularVelocity = Vector3.zero;
            rb.isKinematic = true;
            rb.useGravity = false;
        }

        if (meshRenderer != null)
            meshRenderer.enabled = true;

        if (col != null)
            col.enabled = true;

        isHit = false;
    }
}