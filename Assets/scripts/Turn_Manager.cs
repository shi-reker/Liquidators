using System;
using UnityEngine;
using UnityEngine.Tilemaps;

public class Turn_Manager : MonoBehaviour{
    [SerializeField] World_Generator tileManager;
    [SerializeField] Unit_Spawner unitManager;
    [SerializeField] Corruption_Manager corrManager;
    [SerializeField] Resource_Manager resManager;
    [SerializeField] Tile_Selector selector;
    Action currentUpdate;   // runs every frame (can be null)
    Action currentExit;     // cleanup for the state we're leaving
    public int turn { get; private set; }

    private void Start(){
        SetState(PlayerEnter, PlayerUpdate, PlayerExit);
    }
    private void FixedUpdate(){
        currentUpdate?.Invoke();
    }

    void SetState(Action enter, Action update, Action exit = null){
        currentExit?.Invoke();
        currentExit = exit;
        currentUpdate = update;
        enter?.Invoke();
    }

    // ---- Player turn ----
    void PlayerEnter(){
        turn++;
    }
    void PlayerUpdate(){
        unitManager.Tick();
        corrManager.Tick();
        selector.Tick();
    }
    void PlayerExit(){
        
    }

    public void EndPlayerTurn() => SetState(CorruptionEnter, CorruptionUpdate, null);

    // ---- Enemy turn ----
    void CorruptionEnter(){
        corrManager.TickSpread();  // one tick per turn
        SetState(PlayerEnter, PlayerUpdate, PlayerExit); // go straight back
    }

    void CorruptionUpdate(){
        
    }

    public void EndEnemyTurn() => SetState(PlayerEnter, PlayerUpdate, PlayerExit);
}