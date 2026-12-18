using UnityEngine;
using UnityEngine.SceneManagement;

public class Credit_Con : MonoBehaviour
{
    [SerializeField] GameObject credit;
    [SerializeField] int scrollspeed;

    private RectTransform creditRect;

    private void Start()
    {
        creditRect = GetComponent<RectTransform>();
    }

    private void Update()
    {
        if(creditRect.anchoredPosition.y < 520.0f)
        {
            ScrollCredit();
        }
    }

    private void ScrollCredit()
    {
        Vector2 pos = creditRect.anchoredPosition;

        pos.y += scrollspeed * Time.deltaTime;

        creditRect.anchoredPosition = pos;
    }
}
