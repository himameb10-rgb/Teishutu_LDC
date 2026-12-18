using System.Collections.Generic;
using System.Runtime.InteropServices.WindowsRuntime;
using UnityEngine;

public class Ending_Con : MonoBehaviour
{
    [SerializeField] private AudioSource audiosource;
    [SerializeField] private ParticleSystem particle;
    [SerializeField] private AudioClip clip_dead;
    [SerializeField] private AudioClip clip_life;
    [SerializeField] private SpriteRenderer viel;
    [SerializeField] private SpriteRenderer endingGraph;
    [SerializeField] private List<GameObject> keys = new List<GameObject>();
    [SerializeField] private List<Sprite> deadEnd = new List<Sprite>();
    [SerializeField] private List<Sprite> lifeEnd = new List<Sprite>();

    private int key_Num;
    private int ending_step;
    private bool viel_opening;

    private bool EndingEnd;

    private void Awake()
    {
        key_Num = GameObject.Find("KeyCountor").GetComponent<Key_Countor>().GetKeyCount();
        ending_step = 0;
        viel_opening = true;
        EndingEnd = false;

        if(key_Num == 3) audiosource.clip = clip_dead;
        else audiosource.clip = clip_life;

        audiosource.Play();
    }

    private void Update()
    {
        Color VielcurrentColor = viel.color;

        if (viel_opening)
        {
            VielcurrentColor.a -= Time.deltaTime;
            if (VielcurrentColor.a < 0)
            {
                VielcurrentColor.a = 0;
                viel_opening = false;
            }
        }
        else
        {
            VielcurrentColor.a += Time.deltaTime;
            if (VielcurrentColor.a > 1f)
            {
                switch (ending_step)
                {
                    case 0:
                        if (key_Num == 1)
                        {
                            keys[0].SetActive(true);
                        }
                        else if (key_Num == 2)
                        {
                            keys[1].SetActive(true);
                            keys[2].SetActive(true);
                        }
                        else if(key_Num == 3)
                        {
                            for(int i = 0; i < 3;  i++)
                            {
                                keys[i].SetActive(true);
                            }
                        }

                        ending_step++;
                        break;

                    case 1:
                        var mainModule = particle.main;
                        Color particlecolor;

                        if (key_Num == 3)
                        {
                            particlecolor = new Color(0.25f, 0.0f, 0.4f);
                        }
                        else
                        {
                            particlecolor = new Color(1.0f, 1.0f, 1.0f);
                        }

                        if(key_Num != 0)
                        {
                            mainModule.startColor = particlecolor;
                            particle.Play();
                        }

                        ending_step++;
                        break;

                    case 2:
                        for (int i = 0; i < 3; i++)
                        {
                            keys[i].SetActive(false);
                        }

                        particle.Stop();
                        particle.Clear();

                        if (key_Num == 3) endingGraph.sprite = deadEnd[0];
                        else endingGraph.sprite = lifeEnd[0];

                        ending_step++;
                        break;

                    case 3:
                        if (key_Num == 3) endingGraph.sprite = deadEnd[1];
                        else endingGraph.sprite = lifeEnd[1];

                        ending_step++;
                        break;

                    case 4:
                        if (key_Num == 3) endingGraph.sprite = deadEnd[2];
                        else endingGraph.sprite = lifeEnd[2];

                        ending_step++;
                        break;

                    case 5:
                        EndingEnd = true;
                        break;
                }

                VielcurrentColor.a = 1f;
                viel_opening = true;
            }
        }

        viel.color = VielcurrentColor;
    }

    public bool GetEndingEnd()
    {
        return EndingEnd;
    }
}
