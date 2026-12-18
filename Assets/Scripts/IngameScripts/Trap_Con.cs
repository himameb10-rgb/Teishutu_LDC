using System;
using System.Collections.Generic;
using UnityEngine;
using static PlacementLocation_Con;

public class Trap_Con : MonoBehaviour
{
    [SerializeField] GameObject yajirushi;
    [SerializeField] List<GameObject> canPlaceCounter = new List<GameObject>();
    [SerializeField] int maxPlaceNum;
    private int placedCount;

    //bool isselected;
    public enum TrapStates
    {
        None,
        tmpSelected,
        Selected,
        Max
    }

    private TrapStates state;
    private float YajirushiBlinkingCountor;
    const float YajirushiBlinkingCount = 0.5f;

    public event Action<Trap_Con> tmpSelectedEvent;
    public event Action<Trap_Con> SelectedEvent;

    private void Awake()
    {
        state = TrapStates.None;
        YajirushiBlinkingCountor = 0;
    }

    void Start()
    {
        placedCount = 0;
        ChangePlacedCount(placedCount);
    }

    private void Update()
    {
        if (state == TrapStates.tmpSelected)
        {
            YajirushiBlinkingCountor += Time.deltaTime;

            if (YajirushiBlinkingCountor > YajirushiBlinkingCount)
            {
                yajirushi.SetActive(!yajirushi.activeSelf);
                YajirushiBlinkingCountor = 0;
            }
        }
    }

    private void OnMouseDown()
    {
        ChangeToSelected();
    }

    private void OnMouseEnter()
    {
        // すでに自分が Selected（確定選択中）なら、カーソルが乗っても tmpSelected に上書きしない
        if (state == TrapStates.Selected) return;

        ChangeTotmpSelected();
    }

    public void ChangeToStateNone()
    {
        state = TrapStates.None;
        yajirushi.SetActive(false);
    }

    public void ChangeTotmpSelected()
    {
        state = TrapStates.tmpSelected;
        yajirushi.SetActive(true);
        YajirushiBlinkingCountor = 0;

        tmpSelectedEvent?.Invoke(this);
    }

    public void ChangeToSelected()
    {
        if (state == TrapStates.tmpSelected)
        {
            state = TrapStates.Selected;
            yajirushi.SetActive(true);

            SelectedEvent?.Invoke(this);
        }
    }

    public TrapStates GetState()
    {
        return state;
    }

    // 置いたときはプラス
    public void ChangePlacedCount(int howChange)
    {
        placedCount += howChange;
        int targetcount = maxPlaceNum - placedCount;
        for (int i = 0; i < canPlaceCounter.Count; i++)
        {
            if (i == targetcount) canPlaceCounter[i].SetActive(true);
            else canPlaceCounter[i].SetActive(false);
        }
    }

    public bool CanPlaceTrap()
    {
        if(maxPlaceNum -  placedCount > 0) return true;
        else return false;
    }
}
