using UnityEngine;

public class GoalkeeperCatch : MonoBehaviour
{
    public GameObject explosionEffect;
    public Transform spawnPoint;

    void OnCollisionEnter(Collision collision)
    {
        if (collision.gameObject.CompareTag("Gball"))
        {
            // «вук ловли
            if (AudioManager.Instance != null)
                AudioManager.Instance.PlayCatchSound();

            // Ёффект
            if (explosionEffect != null)
            {
                Vector3 pos = spawnPoint != null ? spawnPoint.position : transform.position;
                GameObject effect = Instantiate(explosionEffect, pos, Quaternion.identity);
                Destroy(effect, 1.5f);
            }

            Destroy(collision.gameObject);
            Debug.Log("¬ратарь поймал м€ч!");
        }
    }
}