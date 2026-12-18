using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class SettingScreenManager : MonoBehaviour
{
    [SerializeField] List<GameObject> objects = new List<GameObject>();

    [SerializeField] private int selectObjectNum;

    private const float ReactionThreshold = 0.5f;

    private bool Input_Right;
    private bool Input_Left;
    private bool Input_Up;
    private bool Input_Down;
    private bool Input_Decision;

    private bool rightHeld;
    private bool leftHeld;
    private bool upHeld;
    private bool downHeld;

    private void OnEnable()
    {
        selectObjectNum = 0;
        EventSystem.current.SetSelectedGameObject(null);
        if (objects[selectObjectNum].GetComponent<Button>() != null)
        {
            objects[selectObjectNum].GetComponent<Button>().Select();
        }
        else objects[selectObjectNum].GetComponent<Slider>().Select();
    }

    void Update()
    {
        GetInput();

        if (Input_Up)
        {
            selectObjectNum--;
            if (selectObjectNum < 0) selectObjectNum = objects.Count - 1;

            EventSystem.current.SetSelectedGameObject(null);
            if (objects[selectObjectNum].GetComponent<Button>() != null)
            {
                objects[selectObjectNum].GetComponent<Button>().Select();
            }
            else objects[selectObjectNum].GetComponent<Slider>().Select();
        }

        if (Input_Down)
        {
            selectObjectNum++;
            if (selectObjectNum == objects.Count) selectObjectNum = 0;

            EventSystem.current.SetSelectedGameObject(null);
            if (objects[selectObjectNum].GetComponent<Button>() != null)
            {
                objects[selectObjectNum].GetComponent<Button>().Select();
            }
            else objects[selectObjectNum].GetComponent<Slider>().Select();
        }

        if(Input_Left)
        {
            if (objects[selectObjectNum].GetComponent<Slider>() != null)
            {
                objects[selectObjectNum].GetComponent<Slider>().value -= 0.1f;
            }
        }

        if (Input_Right)
        {
            if (objects[selectObjectNum].GetComponent<Slider>() != null)
            {
                objects[selectObjectNum].GetComponent<Slider>().value += 0.1f;
            }
        }

        if (Input_Decision)
        {
            if (objects[selectObjectNum].GetComponent<Button>() != null)
            {
                objects[selectObjectNum].GetComponent<Button>().onClick.Invoke();
            }
        }
    }

    public void PointerEnter(GameObject gameobject)
    {
        EventSystem.current.SetSelectedGameObject(null);
        if(gameobject.GetComponent<Button>() != null )
        {
            gameobject.GetComponent<Button>().Select();
        }
        else gameobject.GetComponent<Slider>().Select();

        for (int i = 0; i < objects.Count; i++)
            {
                if (objects[i] == gameobject)
                {
                    selectObjectNum = i;
                    return;
                }
            }
    }

    private void GetInput()
    {
        // ¶‰E“ü—Í‚ÌŽæ“¾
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

        // ã‰º“ü—Í‚ÌŽæ“¾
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
