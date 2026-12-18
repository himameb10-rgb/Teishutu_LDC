using UnityEngine;
using UnityEngine.SceneManagement;

public class GoalFlag_Con : MonoBehaviour
{
    [SerializeField] string nextStage;

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if(collision.gameObject.tag == "Player")
        {
            SceneManager.LoadScene(nextStage);
        }
    }
}
