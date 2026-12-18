using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class InGameManager : MonoBehaviour
{
    [SerializeField] PlacementManager placementManager;
    bool placementmanager_state;

    [SerializeField] Hero_Con hero;
    bool heroCon_state;

    [SerializeField] List<GameObject> StartupRightUpTheStartGameObject = new List<GameObject>();
    [SerializeField] List<Behaviour> StartupRightUpTheStartCompornent = new List<Behaviour>();
    [SerializeField] List<GameObject> ShutdownRightUpTheStartGameObject = new List<GameObject>();
    [SerializeField] List<Behaviour> ShutdownRightUpTheStartCompornent = new List<Behaviour>();

    [SerializeField] GameObject PauseScreen;
    [SerializeField] GameObject SettingScreen;

    private void Start()
    {
        // カーソルを表示する
        Cursor.visible = true;
        // カーソルのロックを解除する
        Cursor.lockState = CursorLockMode.None;

        for (int i = 0; i < placementManager.GetPlacementsNum(); i++)
        {
            ShutdownRightUpTheStartGameObject.Add((placementManager.GetPlacement(i).transform.Find("Waku")).gameObject);
        }

        for (int i = 0; i < placementManager.GetPlacementsNum(); i++)
        {
            ShutdownRightUpTheStartCompornent.Add(placementManager.GetPlacement(i).GetComponent<PlacementLocation_Con>());
        }
    }

    private void Update()
    {
        if(Input.GetKeyDown(KeyCode.Escape) || Input.GetKeyDown(KeyCode.Joystick1Button7))
        {
            PauseScreen.SetActive(true);
            heroCon_state = hero.enabled;
            hero.enabled = false;
            placementmanager_state = placementManager.enabled;
            placementManager.enabled = false;

            // カーソルを表示する
            Cursor.visible = true;
            // カーソルのロックを解除する
            Cursor.lockState = CursorLockMode.None;
        }
    }

    public void StartupOrShutdownRightUpTheStart()
    {
        foreach(var obj  in StartupRightUpTheStartGameObject)
        {
            if (obj != null)
            {
                obj.SetActive(true);
            }
        }

        foreach(var cmp  in StartupRightUpTheStartCompornent)
        {
            if(cmp != null)
            {
                cmp.enabled = true;
            }
        }

        foreach(var obj in ShutdownRightUpTheStartGameObject)
        {
            if(obj != null)
            {
                obj.SetActive(false);
            }
        }

        foreach(var cmp in ShutdownRightUpTheStartCompornent)
        {
            if(cmp != null)
            {
                cmp.enabled = false;
            }
        }

        // カーソルを非表示にする
        Cursor.visible = false;
        // カーソルを画面中央にロック（固定）する
        Cursor.lockState = CursorLockMode.Locked;
    }

    public void AddStartupRightUpTheStartCompornent(Behaviour cmp)
    {
        StartupRightUpTheStartCompornent.Add(cmp);
    }

    public void OnReturnButtonClicked()
    {
        GameObject.Find("KeyCountor").GetComponent<Key_Countor>().CountDownKey(hero.gameObject.GetComponent<Hero_Status>().GetNumber());

        // 現在アクティブなシーンの情報を取得する
        Scene currentScene = SceneManager.GetActiveScene();

        // 取得したシーンの名前（またはインデックス）を指定してロードし直す
        SceneManager.LoadScene(currentScene.name);
    }

    public void OnTitleButtonClicked()
    {
        SceneManager.LoadScene("LDC_Title");
    }

    public void OnExitButtonClicked()
    {
        PauseScreen.SetActive(false);
        hero.enabled = heroCon_state;
        placementManager.enabled = placementmanager_state;

        if(heroCon_state == true)
        {
            // カーソルを非表示にする
            Cursor.visible = false;
            // カーソルを画面中央にロック（固定）する
            Cursor.lockState = CursorLockMode.Locked;
        }        
    }

    public void ChangeSettingScrean(bool change)
    {
        SettingScreen.SetActive(change);
        PauseScreen.SetActive(!change);
    }
}
