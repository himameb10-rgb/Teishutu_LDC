using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using UnityEngine.EventSystems;

public class TitleManager : MonoBehaviour
{
    [SerializeField] List<GameObject> buttons = new List<GameObject>();

    [SerializeField] private int selectButtonNum;

    private const float ReactionThreshold = 0.5f;

    private bool Input_Right;
    private bool Input_Left;
    private bool Input_Decision;

    private bool rightHeld;
    private bool leftHeld;

    private void Awake()
    {
        Application.targetFrameRate = 180;
    }

    void Start()
    {
        selectButtonNum = 0;

        EventSystem.current.SetSelectedGameObject(null);
        buttons[selectButtonNum].GetComponent<Button>().Select();
    }

    // Update is called once per frame
    void Update()
    {
        GetInput();

        if (Input_Right)
        {
            selectButtonNum++;
            if (selectButtonNum == buttons.Count) selectButtonNum = 0;

            EventSystem.current.SetSelectedGameObject(null);
            buttons[selectButtonNum].GetComponent<Button>().Select();
        }

        if (Input_Left)
        {
            selectButtonNum--;
            if (selectButtonNum < 0) selectButtonNum = buttons.Count - 1;

            EventSystem.current.SetSelectedGameObject(null);
            buttons[selectButtonNum].GetComponent<Button>().Select();
        }

        if (Input_Decision)
        {
            buttons[selectButtonNum].GetComponent <Button>().onClick.Invoke();
        }
    }

    public void PointerEnter(GameObject button)
    {
        EventSystem.current.SetSelectedGameObject(null);
        button.GetComponent<Button>().Select();

        for (int i = 0; i < buttons.Count; i++)
        {
            if (buttons[i] == button)
            {
                selectButtonNum = i;
                return;
            }
        }
    }

    public void OnStartButtonClicked()
    {
        // "GameScene" の部分を自分のゲーム画面のシーン名に変更
        SceneManager.LoadScene("LDC_Stage1");
    }

    public void OnExitButtonClicked()
    {
#if UNITY_EDITOR
        // Unityエディターで実行中の場合、Playモードを停止する
        UnityEditor.EditorApplication.isPlaying = false;
#else
            // ビルドされたアプリの場合、ゲームを終了する
            Application.Quit();
#endif
    }

    private void GetInput()
    {
        // 左右入力の取得
        float horizontalInput = Input.GetAxisRaw("Horizontal");
        if (horizontalInput > ReactionThreshold)
        {
            if (!rightHeld)
            {
                Input_Right = true;

                rightHeld = true;
                leftHeld = false;
            }
            else Input_Right = false;

            Input_Left = false;
        }
        else if (horizontalInput < -ReactionThreshold)
        {
            if (!leftHeld)
            {
                Input_Left = true;

                leftHeld = true;
                rightHeld = false;
            }
            else Input_Left = false;

            Input_Right = false;
        }
        else
        {
            Input_Right = false;
            Input_Left = false;

            rightHeld = false;
            leftHeld = false;
        }

        // 決定の取得
        if (Input.GetKeyDown(KeyCode.Return) || Input.GetKeyDown(KeyCode.Joystick1Button1))
        {
            Input_Decision = true;
        }
        else Input_Decision = false;
    }
}
