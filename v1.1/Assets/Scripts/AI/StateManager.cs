using UnityEngine;

public class StateManager : MonoBehaviour {

    public State currentState;
    public bool mort = false;
    public State dead;

    private void Update(){
        if(mort) 
        SwitchState(dead);
        
        RunStateMachine();
    }

    private void RunStateMachine(){
        State nextState = currentState?.RunCurrentState();

        if(nextState != null){
            SwitchState(nextState);
        }
    }

    private void SwitchState(State nextState){
        currentState = nextState;
    }
}
