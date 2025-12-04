using UnityEngine;

namespace AztechGames
{
    public class RingTrigger : MonoBehaviour
    {
        [Header("Configuración")]
        public int points = 100; // Puntos que vale este anillo
        public AudioClip passSound;
        public GameObject successEffect;

        private bool hasBeenPassed = false;

        private void OnTriggerEnter(Collider other)
        {
            if (other.CompareTag("Player") && !hasBeenPassed)
            {
                CollectRing();
            }
        }

        void CollectRing()
        {
            hasBeenPassed = true;

            // 1. LLAMAR AL GAMEMANAGER PARA SUMAR PUNTOS
            if (GameManager.Instance != null)
            {
                GameManager.Instance.AddScore(points);
            }

            // 2. Efectos (Sonido y Partículas)
            if (successEffect != null) Instantiate(successEffect, transform.position, Quaternion.identity);
            if (passSound != null) AudioSource.PlayClipAtPoint(passSound, transform.position);

            // 3. DESAPARECER EL ANILLO
            // Desactivamos el objeto padre. 
            // Si el script está en el objeto padre, usamos gameObject.SetActive(false)
            gameObject.SetActive(false);
        }
    }
}