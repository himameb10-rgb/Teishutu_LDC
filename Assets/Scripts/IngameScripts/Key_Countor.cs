using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class Key_Countor : MonoBehaviour
{
    public static Key_Countor keycounter{ get; private set; }

    [SerializeField] private int counter;
    bool[] checker = new bool[3];

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Awake()
    {
        // 既に自分以外のインスタンスが存在している場合
        if (keycounter != null && keycounter != this)
        {
            // 複製された自分自身を破棄して終了
            Destroy(gameObject);
            return;
        }

        // 自分が最初のインスタンスなら登録し、シーン切り替えでも残す
        keycounter = this;
        DontDestroyOnLoad(gameObject);
    }

    private void OnEnable()
    {
        // シーン切り替えイベントに登録
        SceneManager.sceneLoaded += OnSceneLoaded;
    }

    private void OnDisable()
    {
        // イベント登録を解除
        SceneManager.sceneLoaded -= OnSceneLoaded;
    }

    // シーンが切り替わった時に自動的に呼ばれる
    private void OnSceneLoaded(Scene scene, LoadSceneMode mode)
    {
        // 移動先が「タイトルシーン」だった場合
        if (scene.name == "LDC_Title")
        {
            // イベント登録を解除して自身を破棄
            SceneManager.sceneLoaded -= OnSceneLoaded;
            Destroy(gameObject);
        }
    }

    public void CountUpKey(int Number)
    {
        if(Number != -1)
        {
            if(checker[Number - 1] != true)
            {
                checker[Number - 1] = true;
                counter++;
            }
        }
    }

    public void CountDownKey(int Number)
    {
        if (Number != -1)
        {
            if (checker[Number - 1] != false)
            {
                checker[Number - 1] = false;
                counter--;
            }
        }
    }

    public int GetKeyCount()
    {
        return counter;
    }
}
