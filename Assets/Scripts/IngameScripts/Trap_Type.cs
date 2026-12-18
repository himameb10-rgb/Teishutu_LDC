using UnityEngine;

public class Trap_Type : MonoBehaviour
{
    public enum TrapType
    {
        Thorn,
        Spring,
        Rope,
        Ice,
        WoodenBox,
        Flame,
        Trap_Max
    }

    [SerializeField] TrapType type;

    public TrapType GetTrapType()
    {
        return type;
    }
}
