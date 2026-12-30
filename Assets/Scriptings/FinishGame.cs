using UnityEngine;
using UnityEngine.SceneManagement;

public class FinishGame : MonoBehaviour
{
    public GameObject panelMenang;

    private bool sudahMenang = false;

    void Start()
    {
        Time.timeScale = 1f;

        if (panelMenang != null)
        {
            panelMenang.SetActive(false);
        }
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player") && !sudahMenang)
        {
            sudahMenang = true;
            panelMenang.SetActive(true);
            Time.timeScale = 0f;
        }
    }

    public void PlayAgain()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene(
            SceneManager.GetActiveScene().buildIndex
        );
    }

    public void MainMenu()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene(0);
    }
}