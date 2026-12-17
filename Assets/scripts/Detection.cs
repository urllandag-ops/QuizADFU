using UnityEngine;

public class Detection : MonoBehaviour
{
    private void OnTriggerEnter2D(Collider2D collision)
    {
        Debug.Log("Touché !");
        UnityEngine.SceneManagement.SceneManager.LoadScene("test assya");
    }
}