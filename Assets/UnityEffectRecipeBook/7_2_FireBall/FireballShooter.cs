using UnityEngine;

#if ENABLE_INPUT_SYSTEM
using UnityEngine.InputSystem;
#endif

public class FireballShooter : MonoBehaviour
{
    [SerializeField] private GameObject fireballPrefab;
    [SerializeField] private Transform firePoint;
    [SerializeField] private float fireballSpeed = 10f;

    private void Update()
    {
        if (IsFirePressedThisFrame())
        {
            ShootFireball();
        }
    }

    private bool IsFirePressedThisFrame()
    {
#if ENABLE_INPUT_SYSTEM
        if (Keyboard.current != null && Keyboard.current.spaceKey.wasPressedThisFrame)
            return true;
#endif

#if ENABLE_LEGACY_INPUT_MANAGER
        if (Input.GetKeyDown(KeyCode.Space))
            return true;
#endif

        return false;
    }

    private void ShootFireball()
    {
        if (fireballPrefab == null || firePoint == null) return;

        var fireball = Instantiate(fireballPrefab, firePoint.position, firePoint.rotation);

        if (fireball.TryGetComponent<Rigidbody>(out var rb))
        {
            SetLinearVelocity(rb, firePoint.forward * fireballSpeed);
        }
    }

    private static void SetLinearVelocity(Rigidbody rb, Vector3 v)
    {
#if UNITY_6000_0_OR_NEWER
        rb.linearVelocity = v;
#else
        rb.velocity = v;
#endif
    }
}
