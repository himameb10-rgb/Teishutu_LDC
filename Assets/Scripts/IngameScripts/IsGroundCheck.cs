using UnityEngine;

public class IsGroundCheck : MonoBehaviour
{
    [SerializeField] Hero_Status hero_sta;
    [SerializeField] Hero_Con hero_con;

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.tag == "Trap" && !collision.isTrigger)
        {
            hero_sta.ChangeisGraound(true);

            if (collision.gameObject.GetComponent<Trap_Type>().GetTrapType() == Trap_Type.TrapType.Thorn)
            {
                hero_sta.DecreaseHP(1);
            }
            else if(collision.gameObject.GetComponent<Trap_Type>().GetTrapType() == Trap_Type.TrapType.Spring)
            {
                hero_sta.ChnageisLightWeight(true);  
            }
        }
    }

    private void OnTriggerStay2D(Collider2D collision)
    {
        if (collision.tag == "Ground" || (collision.tag == "Trap" && !collision.isTrigger))
        {
            hero_sta.ChangeisGraound(true);
            hero_con.MigrationFromFallAnimation();
        }
    }

    private void OnTriggerExit2D(Collider2D collision)
    {
        if (collision.tag == "Ground") hero_sta.ChangeisGraound(false);
        else if (collision.tag == "Trap" && !collision.isTrigger)
        {
            hero_sta.ChangeisGraound(false);

            if (collision.gameObject.GetComponent<Trap_Type>().GetTrapType() == Trap_Type.TrapType.Spring)
            {
                hero_sta.ChnageisLightWeight(false);
            }
        }
    }
}
