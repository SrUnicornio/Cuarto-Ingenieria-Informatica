/*
  ShieldRespawnManager.cs
  Gestiona el respawn de los escudos recolectados, aplicando un multiplicador de tiempo desde GameManager.
*/

using UnityEngine;

public class ShieldRespawnManager : MonoBehaviour
{
  public float respawnTime = 5f;

  private ShieldCollectible3 shieldCollectible;
  private bool isCollected = false;
  private GameManager gameManager;

  void Start()
  {
    shieldCollectible = GetComponent<ShieldCollectible3>();
    gameManager = FindFirstObjectByType<GameManager>();
  }

  void OnTriggerEnter(Collider other)
  {
    if (other.CompareTag("Player") && !isCollected)
    {
      isCollected = true;

      Debug.Log($"Escudo {name} recolectado");

      // Aplicar multiplicador de respawn
      float tiempoRespawn = respawnTime * gameManager.GetRespawnMultiplier();
      Invoke("RespawnShield", tiempoRespawn);
    }
  }

  void RespawnShield()
  {
    isCollected = false;

    // Reactivar usando el método del ShieldCollectible
    if (shieldCollectible != null)
    {
      shieldCollectible.ReactivateShield();
    }

    Debug.Log($"Escudo {name} respawneado");
  }
}