using UnityEngine;

namespace Pickup
{
    public class CoinPickup : Pickup
    {
        protected override void OnPickup(GameObject collector)
        {
            Debug.Log("Coin picked up!");
        }
    }
}
