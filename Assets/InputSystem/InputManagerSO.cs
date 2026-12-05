using System;
using UnityEngine;
using UnityEngine.InputSystem;

[CreateAssetMenu(menuName = "InputManagerSO")]
public class InputManagerSO : ScriptableObject
{
    Controls myInputs;
    public event Action<Vector2> OnMove;
    public event Action OnExecute;
    public event Action OnAttackStar;
    public event Action OnDefenseStar;
    public event Action OnAgilityStar;
    
    //debug button
    public event Action OnDebug;
    private void OnEnable()
    {
        myInputs = new Controls();
        myInputs.Gameplay.Enable();
        myInputs.Gameplay.AttackStar.started += AttackStar; 
        myInputs.Gameplay.Move.started += Move;
        myInputs.Gameplay.DefenseStar.started += DefenseStar;
        myInputs.Gameplay.AgilityStar.started += AgilityStar;

        //
        myInputs.Gameplay.Debug.started += DebugInput;
        //
        
        Debug.Log("InputManagerSO OnEnable");
    }
    private void OnDisable()
    {
        myInputs.Gameplay.AttackStar.started -= AttackStar; 
        myInputs.Gameplay.Move.started -= Move;
        myInputs.Gameplay.DefenseStar.started -= DefenseStar;
        myInputs.Gameplay.AgilityStar.started -= AgilityStar;

        //
        myInputs.Gameplay.Debug.started -= DebugInput;
        //
    }

    private void AttackStar(InputAction.CallbackContext ctx)
    {
        OnAttackStar?.Invoke();
    }
    private void Move(InputAction.CallbackContext ctx)
    {
        OnMove?.Invoke(ctx.ReadValue<Vector2>());
    }
    private void DefenseStar(InputAction.CallbackContext ctx)
    {
        OnDefenseStar?.Invoke();
    }
    private void AgilityStar(InputAction.CallbackContext ctx)
    {
        OnAgilityStar?.Invoke();
    }
    private void DebugInput(InputAction.CallbackContext ctx)
    {
        OnDebug?.Invoke();
    }
}
