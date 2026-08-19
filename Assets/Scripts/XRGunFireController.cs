using UnityEngine;
using UnityEngine.XR.Interaction.Toolkit;

public class XRGunFireController : MonoBehaviour
{
    public GunShootXR gun;
    public ActionBasedController controller;

    void Update()
    {
        if (gun == null)
            return;

        bool shoot = Input.GetMouseButtonDown(0);

        if (controller != null)
        {
            float triggerValue = controller.activateActionValue.action.ReadValue<float>();
            if (triggerValue > 0.5f)
            {
                shoot = true;
            }
        }

        if (shoot)
        {
            Debug.Log("Gun fired");
            gun.TryShoot();
        }
    }
}