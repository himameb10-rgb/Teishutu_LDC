using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

// 新しい設置物が追加されるたびにprefabsに当たり判定を付けたプレハブを,trapsに選択用の当たり判定を付けたシーン内オブジェクトを割り当てる。
// 新しい設置場所が追加されるたびにplacementsに追加する

public class PlacementManager : MonoBehaviour
{
    [SerializeField] private InGameManager inGameManager;
    [SerializeField] private AudioSource audiosource;

    [SerializeField] private AudioClip click;
    [SerializeField] private AudioClip changeselect;
 
    [SerializeField] private List<GameObject> prefabs = new List<GameObject>();
    [SerializeField] private List<GameObject> placements = new List<GameObject>();
    [SerializeField] private List<GameObject> traps = new List<GameObject>();

    [SerializeField] private List<GameObject> placedCounters = new List<GameObject>();
    [SerializeField] private int maxPlaceNum;
    private int placedcount;

    [SerializeField] private GameObject StartButton;
    private bool startbuttonSelected;

    private PlacementLocation_Con currentSelectedPlacement;
    private Trap_Con currentSelectedTrap;

    private int tmpselectedPlacementNum;
    private int tmpselectedTrapNum;

    private bool isPlacementSelectTurn;

    private const float ReactionThreshold = 0.5f;

    private bool Input_Right;
    private bool Input_Left;
    private bool Input_Up;
    private bool Input_Down;
    private bool Input_Decision;
    private bool Input_Cancel;
    private bool Input_Delete;

    private bool rightHeld;
    private bool leftHeld;
    private bool upHeld;
    private bool downHeld;

    void Start()
    {
        foreach (GameObject obj in placements)
        {
            if (obj != null && obj.TryGetComponent<PlacementLocation_Con>(out var comp))
            {
                // イベント登録
                comp.tmpSelectedEvent += NarrowtmpSelectedPlacement;
                comp.SelectedEvent += SelectPlacementProcess;
            }
        }

        foreach (GameObject obj in traps)
        {
            if(obj != null && obj.TryGetComponent<Trap_Con>(out var comp))
            {
                comp.tmpSelectedEvent += NarrowtmpSelectedTrap;
                comp.SelectedEvent += SelectTrapProcess;
            }
        }

        currentSelectedPlacement = null;
        currentSelectedTrap = null;

        placedcount = 0;

        tmpselectedPlacementNum = 0;
        placements[tmpselectedPlacementNum].GetComponent<PlacementLocation_Con>().ChangeTotmpSelected();

        tmpselectedTrapNum = 0;
        traps[tmpselectedTrapNum].GetComponent<Trap_Con>().ChangeTotmpSelected();

        ChangeisPlacementSelectTurn(true);

        startbuttonSelected = false;
    }

    private void Update()
    {
        GetInput();

        if(Input_Up)
        {
            startbuttonSelected = true;
            EventSystem.current.SetSelectedGameObject(null);
            StartButton.GetComponent<Button>().Select();

            tmpselectedTrapNum = -1;
            currentSelectedTrap = null;
            for (int i = 0; i < traps.Count; i++)
            {
                traps[i].GetComponent<Trap_Con>().ChangeToStateNone();
            }
            tmpselectedPlacementNum = -1;
            currentSelectedPlacement = null;
            for (int i = 0; i < placements.Count; i++)
            {
                placements[i].GetComponent<PlacementLocation_Con>().ChangeToStateNone();
            }
        }

        if(startbuttonSelected)
        {
            if(Input_Decision)
            {
                StartButton.GetComponent <Button>().onClick.Invoke();
            }

            if(Input_Down)
            {
                startbuttonSelected = false;
                EventSystem.current.SetSelectedGameObject(null);

                ChangeisPlacementSelectTurn(true);
            }
        }
        else
        {
            if (isPlacementSelectTurn)
            {
                if (currentSelectedPlacement == null)
                {
                    if (Input_Left)
                    {
                        MovetmpPlacement(-1);
                    }

                    if (Input_Right)
                    {
                        MovetmpPlacement(1);
                    }

                    if (Input_Decision)
                    {
                        placements[tmpselectedPlacementNum].GetComponent<PlacementLocation_Con>().ChangeToSelected();
                    }
                }
            }
            else
            {
                if (currentSelectedTrap == null)
                {
                    if (Input_Left)
                    {
                        MovetmpTrap(-1);
                    }

                    if (Input_Right)
                    {
                        MovetmpTrap(1);
                    }

                    if (Input_Decision)
                    {
                        traps[tmpselectedTrapNum].GetComponent<Trap_Con>().ChangeToSelected();
                    }
                }
            }

            if (currentSelectedPlacement != null)
            {
                if (Input_Delete)
                {
                    Transform arrangement = currentSelectedPlacement.gameObject.transform.Find("Arrangement");

                    for (int i = arrangement.childCount - 1; i >= 0; i--)
                    {
                        foreach (var obj in traps)
                        {
                            if (obj.GetComponent<Trap_Type>().GetTrapType() == arrangement.GetChild(i).GetComponent<Trap_Type>().GetTrapType())
                            {
                                obj.GetComponent<Trap_Con>().ChangePlacedCount(-1);
                            }
                        }

                        Destroy(arrangement.GetChild(i).gameObject);
                    }

                    if (arrangement.childCount != 0)
                    {
                        currentSelectedPlacement.ChangeAlreadyPlaced(false);

                        CheckPlacedTrapNumber();
                    }

                    PlacementLocation_Con PreviousSelectedPlacement = currentSelectedPlacement;
                    currentSelectedPlacement = null;
                    PreviousSelectedPlacement.ChangeTotmpSelected();
                    PreviousSelectedPlacement = null;

                    ChangeisPlacementSelectTurn(true);
                }

                if (Input_Cancel)
                {
                    PlacementLocation_Con PreviousSelectedPlacement = currentSelectedPlacement;
                    currentSelectedPlacement = null;
                    PreviousSelectedPlacement.ChangeTotmpSelected();
                    PreviousSelectedPlacement = null;

                    ChangeisPlacementSelectTurn(true);
                }
            }

            if (currentSelectedTrap != null)
            {
                if (Input_Cancel)
                {
                    Trap_Con PreviousSelectedTrap = currentSelectedTrap;
                    currentSelectedTrap = null;
                    PreviousSelectedTrap.ChangeTotmpSelected();
                    PreviousSelectedTrap = null;
                }
            }
        }
    }

    private void MovetmpPlacement(int move)
    {
        tmpselectedPlacementNum += move;

        if(tmpselectedPlacementNum == placements.Count) tmpselectedPlacementNum = 0;
        if(tmpselectedPlacementNum < 0) tmpselectedPlacementNum = placements.Count - 1;

        placements[tmpselectedPlacementNum].GetComponent<PlacementLocation_Con>().ChangeTotmpSelected();
    }

    private void MovetmpTrap(int move)
    {
        tmpselectedTrapNum += move;

        if (tmpselectedTrapNum == traps.Count) tmpselectedTrapNum = 0;
        if (tmpselectedTrapNum < 0) tmpselectedTrapNum = traps.Count - 1;

        traps[tmpselectedTrapNum].GetComponent<Trap_Con>().ChangeTotmpSelected();
    }

    private void TrySpawnTrap()
    {
        if (currentSelectedPlacement != null && currentSelectedTrap != null)
        {
            if (currentSelectedPlacement.GetState() != PlacementLocation_Con.PlacementStates.Selected)
            {
                currentSelectedPlacement = null;
                return;
            }

            if (currentSelectedTrap.GetState() != Trap_Con.TrapStates.Selected)
            {
                currentSelectedTrap = null;
                return;
            }

            if (placedcount < maxPlaceNum && currentSelectedTrap.CanPlaceTrap())
            {
                // Arrangement の下にあるオブジェクトをすべて削除
                Transform arrangement = currentSelectedPlacement.gameObject.transform.Find("Arrangement");
                for (int i = arrangement.childCount - 1; i >= 0; i--)
                {
                    foreach (var obj in traps)
                    {
                        if (obj.GetComponent<Trap_Type>().GetTrapType() == arrangement.GetChild(i).GetComponent<Trap_Type>().GetTrapType())
                        {
                            obj.GetComponent<Trap_Con>().ChangePlacedCount(-1);
                        }
                    }

                    Destroy(arrangement.GetChild(i).gameObject);
                }

                Trap_Type.TrapType selectedtype = currentSelectedTrap.gameObject.GetComponent<Trap_Type>().GetTrapType();

                foreach (GameObject pre in prefabs)
                {
                    if (pre.GetComponent<Trap_Type>().GetTrapType() == selectedtype)
                    {
                        GameObject spawnedObj = Instantiate(pre, arrangement);
                        spawnedObj.transform.localPosition = Vector3.zero;
                        inGameManager.AddStartupRightUpTheStartCompornent(spawnedObj.GetComponent<BoxCollider2D>());

                        currentSelectedPlacement.ChangeAlreadyPlaced(true);

                        CheckPlacedTrapNumber();
                        currentSelectedTrap.ChangePlacedCount(1);

                        Debug.Log("生成されたよ");
                    }
                }
            }
            else
            {
                Debug.Log("カウントにはじかれた");
            }

            PlacementLocation_Con PreviousSelectedPlacement = currentSelectedPlacement;
            currentSelectedPlacement = null;
            PreviousSelectedPlacement.ChangeTotmpSelected();
            PreviousSelectedPlacement = null;

            Trap_Con PreviousSelectedTrap = currentSelectedTrap;
            currentSelectedTrap = null;
            PreviousSelectedTrap.ChangeTotmpSelected();
            PreviousSelectedTrap = null;

            ChangeisPlacementSelectTurn(true);
        }
        else
        {
            if(currentSelectedPlacement == null)
            {
                Debug.Log("placementがNULLだよ");
            }

            if(currentSelectedTrap == null)
            {
                Debug.Log("trapがNULLだよ");
            }
        }
    }

    private void NarrowtmpSelectedPlacement(PlacementLocation_Con comp)
    {
        if(startbuttonSelected)
        {
            startbuttonSelected = false;
            EventSystem.current.SetSelectedGameObject(null);
        }

        if (currentSelectedPlacement != null)
        {
            comp.ChangeToStateNone();
            return;
        }

        // リストの中で comp の GameObject が何番目にあるか検索
        int index = placements.IndexOf(comp.gameObject);
        tmpselectedPlacementNum = index;

        if (index != -1)
        {
            for (int i = 0; i < placements.Count; i++)
            {
                if (i != index)
                {
                    placements[i].GetComponent<PlacementLocation_Con>().ChangeToStateNone();
                }
            }
        }

        PlacementSoundPlay(changeselect);
    }

    private void SelectPlacementProcess(PlacementLocation_Con comp)
    {
        currentSelectedPlacement = comp;

        PlacementSoundPlay(click);

        ChangeisPlacementSelectTurn(false);

        TrySpawnTrap();
    }

    private void NarrowtmpSelectedTrap(Trap_Con comp)
    {
        if (startbuttonSelected)
        {
            startbuttonSelected = false;
            EventSystem.current.SetSelectedGameObject(null);
        }

        if (currentSelectedTrap != null)
        {
            comp.ChangeToStateNone();
            return;
        }

        // リストの中で comp の GameObject が何番目にあるか検索
        int index = traps.IndexOf(comp.gameObject);
        tmpselectedTrapNum = index;

        if (index != -1)
        {
            for (int i = 0; i < traps.Count; i++)
            {
                if (i != index)
                {
                    traps[i].GetComponent<Trap_Con>().ChangeToStateNone();
                }
            }
        }

        PlacementSoundPlay(changeselect);
    }

    private void SelectTrapProcess(Trap_Con comp)
    {
        currentSelectedTrap = comp;

        PlacementSoundPlay(click);

        ChangeisPlacementSelectTurn(true);

        TrySpawnTrap();
    }

    private void CheckPlacedTrapNumber()
    {
        int tmpplacedcount = 0;

        foreach(var placement in placements)
        {
            if(placement.GetComponent<PlacementLocation_Con>().GetAlreadyPlaced())
            {
                tmpplacedcount++;
            }
        }

        placedcount = tmpplacedcount;

        int targetcount = maxPlaceNum - placedcount;
        for(int i = 0; i < placedCounters.Count;i++)
        {
            if(i == targetcount) placedCounters[i].SetActive(true);
            else placedCounters[i].SetActive(false);
        }
    }

    private void ChangeisPlacementSelectTurn(bool change)
    {
        isPlacementSelectTurn = change;

        if(change == true)
        {
            if(currentSelectedPlacement == null)
            {
                tmpselectedPlacementNum = 0;
                placements[tmpselectedPlacementNum].GetComponent<PlacementLocation_Con>().ChangeTotmpSelected();
            }
            tmpselectedTrapNum = -1;
            for (int i = 0; i < traps.Count; i++)
            {
                if (traps[i].GetComponent<Trap_Con>().GetState() != Trap_Con.TrapStates.Selected)
                {
                    traps[i].GetComponent<Trap_Con>().ChangeToStateNone();
                }
            }
        }
        else
        {
            if(currentSelectedTrap == null)
            {
                tmpselectedTrapNum = 0;
                traps[tmpselectedTrapNum].GetComponent<Trap_Con>().ChangeTotmpSelected();
            }
            tmpselectedPlacementNum = -1;
            for(int i = 0;i < placements.Count;i++)
            {
                if (placements[i].GetComponent<PlacementLocation_Con>().GetState() != PlacementLocation_Con.PlacementStates.Selected)
                {
                    placements[i].GetComponent<PlacementLocation_Con>().ChangeToStateNone();
                }
            }
        }
    }

    public int GetPlacementsNum()
    {
        return placements.Count;
    }

    public GameObject GetPlacement(int index)
    {
        return placements[index];
    }

    public void PointerEnter()
    {
        startbuttonSelected = true;
        EventSystem.current.SetSelectedGameObject(null);
        StartButton.GetComponent<Button>().Select();

        tmpselectedTrapNum = -1;
        currentSelectedTrap = null;
        for (int i = 0; i < traps.Count; i++)
        {
            traps[i].GetComponent<Trap_Con>().ChangeToStateNone();
        }
        tmpselectedPlacementNum = -1;
        currentSelectedPlacement = null;
        for (int i = 0; i < placements.Count; i++)
        {
            placements[i].GetComponent<PlacementLocation_Con>().ChangeToStateNone();
        }
    }

    private void PlacementSoundPlay(AudioClip clip)
    {
        audiosource.PlayOneShot(clip);
    }

    private void GetInput()
    {
        // 左右入力の取得
        float horizontalInput = Input.GetAxisRaw("Horizontal");
        if(horizontalInput > ReactionThreshold)
        {
            if(!rightHeld)
            {
                Input_Right = true;

                rightHeld = true;
                leftHeld = false;
            }
            else Input_Right = false;

            Input_Left = false;
        }
        else if(horizontalInput < -ReactionThreshold)
        {
            if(!leftHeld)
            {
                Input_Left = true;

                leftHeld = true;
                rightHeld = false;
            }
            else Input_Left = false;

            Input_Right = false;
        }
        else
        {
            Input_Right = false;
            Input_Left = false;

            rightHeld = false;
            leftHeld = false;
        }

        // 上下入力の取得
        float vertical = Input.GetAxisRaw("Vertical");
        if (vertical > ReactionThreshold)
        {
            if (!upHeld)
            {
                Input_Up = true;

                upHeld = true;
                downHeld = false;
            }
            else Input_Up = false;

            Input_Down = false;
        }
        else if (vertical < -ReactionThreshold)
        {
            if (!downHeld)
            {
                Input_Down = true;

                downHeld = true;
                upHeld = false;
            }
            else Input_Down = false;

            Input_Up = false;
        }
        else
        {
            Input_Up = false;
            Input_Down = false;

            upHeld = false;
            downHeld = false;
        }

        // 決定の取得
        if (Input.GetKeyDown(KeyCode.Return) || Input.GetKeyDown(KeyCode.Joystick1Button1))
        {
            Input_Decision = true;
        }
        else Input_Decision = false;

        // キャンセルの取得
        if (Input.GetKeyDown(KeyCode.Space) || Input.GetKeyDown(KeyCode.Joystick1Button0))
        {
            Input_Cancel = true;
        }
        else Input_Cancel = false;

        // 消去の取得
        if(Input.GetKeyDown(KeyCode.Backspace) || Input.GetKeyDown(KeyCode.Joystick1Button2))
        {
            Input_Delete = true;
        }
        else Input_Delete = false;
    }
}
