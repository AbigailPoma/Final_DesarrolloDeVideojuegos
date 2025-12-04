using UnityEngine;
using TMPro; // Necesario si usas TextMeshPro
using UnityEngine.UI; // Necesario si usas Texto Normal (Legacy)

namespace AztechGames
{
    public class GameManager : MonoBehaviour
    {
        public static GameManager Instance; // Para acceder desde cualquier lado

        [Header("Configuración UI")]
        public TextMeshProUGUI scoreTextTMP; // Usa este si creaste TextMeshPro
        public Text scoreTextLegacy;         // Usa este si creaste Legacy Text

        private int currentScore = 0;

        void Awake()
        {
            // Configuración del Singleton
            if (Instance == null)
            {
                Instance = this;
            }
            else
            {
                Destroy(gameObject);
            }
        }

        // Esta función será llamada por el anillo
        public void AddScore(int amount)
        {
            currentScore += amount;
            UpdateUI();
        }

        void UpdateUI()
        {
            // Actualiza el texto dependiendo de cuál estés usando
            if (scoreTextTMP != null)
            {
                scoreTextTMP.text = "Puntos: " + currentScore.ToString();
            }
            else if (scoreTextLegacy != null)
            {
                scoreTextLegacy.text = "Puntos: " + currentScore.ToString();
            }
        }
    }
}