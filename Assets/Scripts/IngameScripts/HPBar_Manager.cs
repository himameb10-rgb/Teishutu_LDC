using DG.Tweening;
using UnityEngine;
using UnityEngine.UI;

public class HPBar_Manager : MonoBehaviour
{
    [SerializeField] Hero_Status hero_sta;
    [SerializeField] private Slider hpSlider;

    [SerializeField] private RectTransform hpBarRect;
    [SerializeField] private ParticleSystem healparticle;

    public void DecreaseHP_Effect()
    {
        if (hpSlider != null)
        {
            // 割合（0.0 ～ 1.0）をSliderのvalueにセット
            hpSlider.value = hero_sta.GetHP() / hero_sta.GetMaxHP();

            hpSlider.DOComplete();
            hpBarRect.DOShakePosition(0.2f, 15f, 20);
        }
    }

    public void HealHP_Effect()
    {
        if (hpSlider != null)
        {
            // 割合（0.0 ～ 1.0）をSliderのvalueにセット
            hpSlider.value = hero_sta.GetHP() / hero_sta.GetMaxHP();
            healparticle.Play();
        }
    }
}
