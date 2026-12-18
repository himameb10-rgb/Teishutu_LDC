using System;
using UnityEngine;

public class PlacementLocation_Con : MonoBehaviour
{
    [SerializeField] GameObject yajirushi;

    public enum PlacementStates
    {
        None,
        tmpSelected,
        Selected,
        Max
    }

    private PlacementStates state;
    private float YajirushiBlinkingCountor;
    const float YajirushiBlinkingCount = 0.5f;

    bool alreadyplaced;

    public event Action<PlacementLocation_Con> tmpSelectedEvent;
    public event Action<PlacementLocation_Con> SelectedEvent;

    private void Awake()
    {
        state = PlacementStates.None;
        YajirushiBlinkingCountor = 0;
    }

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        alreadyplaced = false;
    }

    private void Update()
    {
        if(state == PlacementStates.tmpSelected)
        {
            YajirushiBlinkingCountor += Time.deltaTime;

            if(YajirushiBlinkingCountor > YajirushiBlinkingCount)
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
        if (state == PlacementStates.Selected) return;

        ChangeTotmpSelected();
    }

    public void ChangeToStateNone()
    {
        state = PlacementStates.None;
        yajirushi.SetActive(false);
    }

    public void ChangeTotmpSelected()
    {
        state = PlacementStates.tmpSelected;
        yajirushi.SetActive(true);
        YajirushiBlinkingCountor = 0;

        tmpSelectedEvent?.Invoke(this);
    }

    public void ChangeToSelected()
    {
        if(state == PlacementStates.tmpSelected)
        {
            state = PlacementStates.Selected;
            yajirushi.SetActive(true);

            SelectedEvent?.Invoke(this);
        }
    }

    public PlacementStates GetState()
    {
        return state;
    }

    public void ChangeAlreadyPlaced(bool change)
    {
        alreadyplaced = change;
    }

    public bool GetAlreadyPlaced()
    {
        return alreadyplaced;
    }
}
