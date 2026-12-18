using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.EventSystems;

public class PauseScreenManager : MonoBehaviour
{
    [SerializeField] List<GameObject> buttons = new List<GameObject>();

    [SerializeField] private int selectButtonNum;

    private const float ReactionThreshold = 0.5f;

    private bool Input_Up;
    private bool Input_Down;
    private bool Input_Decision;

    private bool upHeld;
    private bool downHeld;

    private void OnEnable()
    {
        selectButtonNum = 0;

        EventSystem.current.SetSelectedGameObject(null);
        buttons[selectButtonNum].GetComponent<Button>().Select();
    }

    // Update is called once per frame
    void Update()
    {
        GetInput();

        if (Input_Up)
        {
            selectButtonNum--;
            if (selectButtonNum < 0) selectButtonNum = buttons.Count - 1;

            EventSystem.current.SetSelectedGameObject(null);
            buttons[selectButtonNum].GetComponent<Button>().Select();
        }

        if (Input_Down)
        {
            selectButtonNum++;
            if (selectButtonNum == buttons.Count) selectButtonNum = 0;

            EventSystem.current.SetSelectedGameObject(null);
            buttons[selectButtonNum].GetComponent<Button>().Select();
        }

        if (Input_Decision)
        {
            buttons[selectButtonNum].GetComponent<Button>().onClick.Invoke();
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

    private void GetInput()
    {
        // ¶‰E“ü—Í‚ÌŽæ“¾
        float vertical = Input.GetAxisRaw("Vertical");
        if (vertical > ReactionThreshold)
        {
            if (!upHeld)
            {
                Input_Up = true;

                upHeld = true;
                downHeld = false;
            }
            else Input_Up = false;

            Input_Down = false;
        }
        else if (vertical < -ReactionThreshold)
        {
            if (!downHeld)
            {
                Input_Down = true;

                downHeld = true;
                upHeld = false;
            }
            else Input_Down = false;

            Input_Up = false;
        }
        else
        {
            Input_Up = false;
            Input_Down = false;

            upHeld = false;
            downHeld = false;
        }

        // Œˆ’è‚ÌŽæ“¾
        if (Input.GetKeyDown(KeyCode.Return) || Input.GetKeyDown(KeyCode.Joystick1Button1))
        {
            Input_Decision = true;
        }
        else Input_Decision = false;
    }
}
