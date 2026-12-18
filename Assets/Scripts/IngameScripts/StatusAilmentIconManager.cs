using Unity.VisualScripting;
using UnityEngine;

public class StatusAilmentIconManager : MonoBehaviour
{
    const float changeactivecount = 0.5f;

    [SerializeField] Hero_Status hero_sta;

    [SerializeField] GameObject burningIcon;
    [SerializeField] GameObject burningMiniIcon;
    [SerializeField] GameObject lightweightIcon;
    [SerializeField] GameObject lightweightMiniIcon;


    bool complication;

    float complication_activecount;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        complication = false;
        complication_activecount = 0;
    }

    // Update is called once per frame
    void Update()
    {
        if(complication)
        {
            complication_activecount += Time.deltaTime;

            if(complication_activecount > changeactivecount )
            {
                burningIcon.SetActive(!burningIcon.activeSelf);
                lightweightIcon.SetActive(!lightweightIcon.activeSelf);

                complication_activecount = 0;
            }
        }
    }

    public void ChangeBurningIcon(bool change)
    {
        burningIcon.SetActive(change);
        burningMiniIcon.SetActive(change);

        CheckComplication();
    }

    public void ChangeLightWeightIcon(bool change)
    {
        lightweightIcon.SetActive(change);
        lightweightMiniIcon.SetActive(change);

        CheckComplication();
    }

    private void CheckComplication()
    {
        if (burningIcon.activeSelf && lightweightIcon.activeSelf)
        {
            complication = true;

            burningIcon.SetActive(true);
            lightweightIcon.SetActive(false);
            complication_activecount = 0;
        }
        else
        {
            complication = false;
            complication_activecount = 0;

            if (hero_sta.GetisBurning()) burningIcon.SetActive(true);
            if (hero_sta.GetisLightWeight()) lightweightIcon.SetActive(true);
        }
    }
}
