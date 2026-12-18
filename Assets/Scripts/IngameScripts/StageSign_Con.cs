using UnityEngine;
using UnityEngine.UI;

public class StageSign_Con : MonoBehaviour
{
    [SerializeField] Text text;

    void Update()
    {
        Color TextcurrentColor = text.color;
        TextcurrentColor.a -= Time.deltaTime;
        if (TextcurrentColor.a < 0)
        {
            TextcurrentColor.a = 0;
            this.gameObject.SetActive(false);
        }
        
        text.color = TextcurrentColor;
    }
}
