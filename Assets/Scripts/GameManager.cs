using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;

public enum GameState { Planning, Running, Won, Lost }

public class GameManager : MonoBehaviour
{
    public static GameManager I { get; private set; }
    public GameState State { get; private set; } = GameState.Planning;

    public UnityEvent OnRun, OnReset, OnWin, OnLose;

    void Awake() { I = this; }

    public void StartRun() {
        if (State != GameState.Planning) return;
        State = GameState.Running;
        OnRun?.Invoke();
    }

    public void ResetLevel() {
        State = GameState.Planning;
        OnReset?.Invoke();
    }

    public void Win()  { if (State == GameState.Running){ State = GameState.Won;  OnWin?.Invoke(); } }
    public void Lose() { if (State == GameState.Running){ State = GameState.Lost; OnLose?.Invoke(); } }

    // Start is called before the first frame update
    void Start()
    {

    }

    // Update is called once per frame
    void Update()
    {

    }
}
