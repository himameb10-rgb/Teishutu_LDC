using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;

public class Credit_Manager : MonoBehaviour
{
    [SerializeField] GameObject credits;
    [SerializeField] Ending_Con ending_con;

    private void Awake()
    {
        // カーソルを表示する
        Cursor.visible = true;
        // カーソルのロックを解除する
        Cursor.lockState = CursorLockMode.None;
    }

    void Update()
    {
        if (Input.GetKeyDown(KeyCode.Escape) || Input.GetKeyDown(KeyCode.Joystick1Button7))
        {
            GoTitle();
        }

        if (ending_con.GetEndingEnd())
        {
            ending_con.enabled = false;
            credits.SetActive(true);
        }
    }

    public void GoTitle()
    {
        SceneManager.LoadScene("LDC_Title");
    }
}
