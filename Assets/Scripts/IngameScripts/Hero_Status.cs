using UnityEngine;
using UnityEngine.Audio;
using static Hero_Con;

public class Hero_Status : MonoBehaviour
{
    public const float burningtime = 20f;

    [SerializeField] Hero_Con hero_con;

    [SerializeField] private int Number; 

    [SerializeField] private float maxhp;
    [SerializeField] private float hp;
    [SerializeField] private float speed;
    [SerializeField] private float jumphigh;
    [SerializeField] private float burningcount;
    [SerializeField] private float burningdamagecount;

    [SerializeField] HPBar_Manager HPBar_Manager;
    [SerializeField] ParticleSystem BurningParticle;
    [SerializeField] StatusAilmentIconManager StatusAilmentIconManager;

    [SerializeField] private bool isgrounded;
    [SerializeField] private bool isburning;
    [SerializeField] private bool ishanging;
    [SerializeField] private bool islightwight;

    private void Start()
    {
        hp = maxhp;
        burningcount = 0;
        burningdamagecount = 0;

        isgrounded = false;
        isburning = false;
        ishanging = false;
    }

    private void Update()
    {
        if(hp < maxhp) HealHP(1);

        if (isburning) CountBurning();
    }

    public void DecreaseHP(int damage)
    {
        hp -= damage;

        if(hp < 1) hp = 1;

        HPBar_Manager.DecreaseHP_Effect();
    }

    private void HealHP(int heal)
    {
        hp += heal;

        if( hp > maxhp ) hp = maxhp;
        else HPBar_Manager.HealHP_Effect();
    }

    public float GetMaxHP()
    {
        return maxhp;
    }

    public float GetHP()
    {
        return hp;
    }

    public float GetJumpHight()
    {
        return jumphigh;
    }

    public float GetSpeed()
    {
        return speed;
    }

    public void ChnageisLightWeight(bool change)
    {
        islightwight = change;
        StatusAilmentIconManager.ChangeLightWeightIcon(change);
    }

    public bool GetisLightWeight()
    {
        return islightwight;
    }

    public void StartBurning()
    {
        isburning = true;
        burningcount = burningtime;
        BurningParticle.Play();
        StatusAilmentIconManager.ChangeBurningIcon(true);

        hero_con.PlaySE(SEs.BuningSE);
    }

    private void CountBurning()
    {
        burningdamagecount += Time.deltaTime;

        if( burningdamagecount >= 1 )
        {
            DecreaseHP(1);
            burningdamagecount -= 1;
        }

        burningcount -= Time.deltaTime;

        if( burningcount < 0 )
        {
            burningcount = 0;
            burningdamagecount = 0;
            isburning = false;
            BurningParticle.Stop();
            StatusAilmentIconManager.ChangeBurningIcon(false);
        }
    }

    public bool GetisBurning()
    {
        return isburning;
    }

    public void ChangeisGraound(bool change)
    {
        isgrounded = change;
    }

    public bool GetisGrounded()
    {
        return isgrounded;
    }

    public void ChangeisHanging(bool change)
    {
        ishanging = change;
    }

    public bool GetisHanging()
    {
        return ishanging;
    }

    public int GetNumber()
    {
        return Number;
    }
}
