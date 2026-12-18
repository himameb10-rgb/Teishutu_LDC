using UnityEngine;

public class IceBrockManager : MonoBehaviour
{
    [SerializeField] GameObject IceBrock;
    [SerializeField] GameObject BrokenIceBrock;
    [SerializeField] BoxCollider2D boxCollider;
    [SerializeField] AudioSource audiosource;

    public void IceBrockBreak()
    {
        IceBrock.SetActive(false);
        BrokenIceBrock.SetActive(true);
        boxCollider.enabled = false;
        audiosource.Play();
    }
}
