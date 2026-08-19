using UnityEngine;

public class GunShootXR : MonoBehaviour
{
    public Transform firePoint;
    public float range = 100f;
    public float fireRate = 0.1f;
    public LineRenderer laser;

    private float nextFireTime;

    void Start()
    {
        if (laser == null)
        {
            laser = GetComponent<LineRenderer>();
        }
    }

    void Update()
    {
        if (firePoint == null)
            return;

        if (laser != null)
        {
            laser.enabled = true;
            laser.SetPosition(0, firePoint.position);
            laser.SetPosition(1, firePoint.position + firePoint.forward * range);
        }
    }

    public void TryShoot()
    {
        if (Time.time < nextFireTime)
            return;

        if (firePoint == null)
            return;

        nextFireTime = Time.time + fireRate;

        Ray ray = new Ray(firePoint.position, firePoint.forward);

        if (Physics.Raycast(ray, out RaycastHit hit, range))
        {
            Debug.Log("Hit: " + hit.collider.name);

            Target target = hit.collider.GetComponent<Target>();
            if (target != null)
            {
                target.Hit();
            }
        }
    }
}