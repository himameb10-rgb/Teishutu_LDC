using UnityEngine;

public class Key_Con : MonoBehaviour
{
    [SerializeField] GameObject key_graph;
    [SerializeField] CircleCollider2D circleCollider;
    [SerializeField] ParticleSystem particlesystem;
    [SerializeField] AudioSource audiosource;

    public void DeleteProcess()
    {
        key_graph.SetActive(false);
        circleCollider.enabled = false;
        particlesystem.Play();
        audiosource.Play();
    }
}
