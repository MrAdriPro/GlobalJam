using UnityEngine;

public class PowerUpPickup : MonoBehaviour
{
    public PowerUpData data;

    private bool _picked;

    private void OnTriggerEnter(Collider other)
    {
        //Evita que los dos jugadores cojan la misma mascara en el mismo frame
        if (_picked) return;

        PowerUpManager manager = other.GetComponent<PowerUpManager>();
        if (manager != null)
        {
            _picked = true;
            manager.ApplyPowerUp(data);
            Destroy(gameObject);
        }
    }
}
