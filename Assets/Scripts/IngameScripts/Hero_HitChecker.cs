using UnityEngine;

public class Hero_HitChecker : MonoBehaviour
{
    [SerializeField] Hero_Status hero_sta;

    private void OnTriggerStay2D(Collider2D collision)
    {
        if (collision.tag == "Trap")
        {
            if (collision.gameObject.GetComponent<Trap_Type>().GetTrapType() == Trap_Type.TrapType.Flame)
            {
                hero_sta.StartBurning();
            }
        }
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if(collision.tag == "Trap")
        {
            if (collision.gameObject.GetComponent<Trap_Type>().GetTrapType() == Trap_Type.TrapType.Ice)
            {
                if (hero_sta.GetisBurning())
                {
                    collision.gameObject.GetComponent<IceBrockManager>().IceBrockBreak();
                }
            }

            if (collision.gameObject.GetComponent<Trap_Type>().GetTrapType() == Trap_Type.TrapType.Rope)
            {
                hero_sta.ChangeisHanging(true);
            }
        }

        if(collision.tag == "Key")
        {
            Key_Con keycon = collision.gameObject.GetComponent<Key_Con>();

            if (keycon  != null)
            {
                GameObject.Find("KeyCountor").GetComponent<Key_Countor>().CountUpKey(hero_sta.GetNumber());
                keycon.DeleteProcess();
            }
        }
    }

    private void OnTriggerExit2D(Collider2D collision)
    {
        if(collision.tag == "Trap")
        {
            if (collision.gameObject.GetComponent<Trap_Type>().GetTrapType() == Trap_Type.TrapType.Rope)
            {
                hero_sta.ChangeisHanging(false);
            }
        }
    }
}
