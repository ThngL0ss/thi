using UnityEngine;
using UnityEngine.SceneManagement;

public class Flag : MonoBehaviour
{
    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            if (ScoreManager.instance.CanFinish())
            {
                Debug.Log("YOU WIN!");

                SceneManager.LoadScene("Win");
            }
            else
            {
                Debug.Log(
                    "Need " +
                    (ScoreManager.instance.coinRequired -
                     ScoreManager.instance.coinCount)
                    + " more coins!"
                );
            }
        }
    }
}