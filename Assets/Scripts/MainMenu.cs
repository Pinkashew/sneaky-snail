using UnityEngine;

public class MainMenu : MonoBehaviour
{
    public GameObject instructionsMenu;
    private bool instructionsOn = true;
    public void play()
    {
        UnityEngine.SceneManagement.SceneManager.LoadScene(1);

    }

    public void Update()
    {
        if (Input.GetKeyDown(KeyCode.Space) && instructionsOn)
        {
            instructionsMenu.SetActive(false);
            instructionsOn = false;
        }
    }

    public bool GetInstructionsStatus()
    {
        return instructionsOn;
    }
}
