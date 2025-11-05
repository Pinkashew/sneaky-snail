using UnityEngine;

public class MainMenu : MonoBehaviour
{
    public GameObject instructionsMenu;
    public void play()
    {
        UnityEngine.SceneManagement.SceneManager.LoadScene(1);
    }

    public void Update()
    {
        if (Input.GetKeyDown(KeyCode.Space))
        {
            instructionsMenu.SetActive(false);
        }
    }


}
