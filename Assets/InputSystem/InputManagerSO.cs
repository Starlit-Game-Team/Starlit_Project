using System;
using UnityEngine;
using UnityEngine.InputSystem;

[CreateAssetMenu(menuName = "InputManagerSO")]
public class InputManagerSO : ScriptableObject
{
    Controls myInputs;
    
    const int ATTACK = 0, DEFENSE = 1, AGILITY = 2;
    public event Action<Vector2> OnMove;
    public event Action<int> OnExecute;
    public event Action<int> OnAttackStar;
    public event Action<int> OnDefenseStar;
    public event Action<int> OnAgilityStar;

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

    private void AttackStar(InputAction.CallbackContext obj)
    {
        OnAttackStar?.Invoke(ATTACK);
    }
    private void Move(InputAction.CallbackContext ctx)
    {
        OnMove?.Invoke(ctx.ReadValue<Vector2>());
    }
    private void DefenseStar(InputAction.CallbackContext ctx)
    {
        OnDefenseStar?.Invoke(DEFENSE);
    }
    private void AgilityStar(InputAction.CallbackContext ctx)
    {
        OnAgilityStar?.Invoke(AGILITY);
    }
    private void DebugInput(InputAction.CallbackContext ctx)
    {
        OnDebug?.Invoke();
    }
}
