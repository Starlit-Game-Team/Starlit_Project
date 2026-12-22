using UnityEngine;
using UnityEngine.InputSystem;
using TMPro;

public class ScriptKeyBindingButton : MonoBehaviour
{
    [SerializeField] InputActionReference inputActionToRebind;
    [SerializeField] int inputActionIndex = 0; //esto se usa si el input action es compuesto, como por ejemplo move que tiene 4 controles dentro (WASD)
    //acordarse de buscar sobre los contextMenu para hacer mas facil la asignacion del indice

    [SerializeField] TextMeshProUGUI textKey;








    [ContextMenu("display action indices from assigned inputAction")]
    private void displayIndices()
    {
        if (inputActionToRebind == null)
        {
            Debug.LogError("KeyBindingButton: can't dispaly action indices, no inputActionToRebind assinged");
        }

        //UnityEngine.InputSystem.Utilities.ReadOnlyArray<InputBinding> bindings = inputActionToRebind.action.bindings;   (esto es lo mismo que la linea de abajo)
        var bindings = inputActionToRebind.action.bindings;
        for (int i = 0; i < bindings.Count; i++)
        {
            string type = bindings[i].isComposite ? "<color=red>[ Composed - INVALID] </color>)" : "<color=green>[single key- VALID]</color>";
            if (inputActionIndex ==i)
            {
                type += "<color=orange> <------- Current index point here</color>";
            }
            Debug.Log($"[{i}]: {bindings[i].name} ({bindings[i].ToDisplayString()}) {type}");
        }
    }















    // Start is called once before the first execution of Update after the MonoBehaviour is created
    private void Awake()
    {
        if (textKey == null)
        {
            textKey = GetComponentInChildren<TextMeshProUGUI>();

            if(textKey == null) Debug.LogWarning($"KeyBindingButton: textKey isn't assigned");
        }
    }
    private void OnEnable()
    {
        UpadetKeyText();
    }


    public void rebindKey()
    {
        if (!checkAssigments())
        {
            return;
        }

        if (textKey != null)
        {
            textKey.text ="...";
        }



        inputActionToRebind.action.Disable(); //al parecer es obligatorio para cambiar asignaciones

        inputActionToRebind.action.PerformInteractiveRebinding(inputActionIndex)
            .WithControlsExcluding("Mouse") //esto tambien bloquea los clicks y la rueda pero dudo que suponga un problema
            .OnComplete(endRebindKey)
            .Start();
    }

    private void endRebindKey(InputActionRebindingExtensions.RebindingOperation operation)
    {
        operation.Dispose();
        inputActionToRebind.action.Enable();
        UpadetKeyText();
        //aqui debe añadirse para que se guarden los cambios entre sesiones
    }

    private void UpadetKeyText()
    {
        
        if (textKey == null || !checkAssigments())
        {
            return;
        }

        textKey.text = inputActionToRebind.action.GetBindingDisplayString(inputActionIndex);


    }


    private bool checkAssigments()
    {
        if (inputActionToRebind == null)
        {
            Debug.LogError($"KeyBindingButton: inputActionToRebind is null. Make sure to assign one");
            return false;
        }
        int maxposibleIndex = inputActionToRebind.action.bindings.Count - 1;
        if (inputActionIndex < 0 || inputActionIndex > maxposibleIndex)
        {
            Debug.LogError($"KeyBindingButton: inputActionIndex [{inputActionIndex}] is not valid for the assigned inputAction" +
                $"expected values [0{(maxposibleIndex > 0 ? $"..{maxposibleIndex}" : "")}]");
            return false;
        }
        if (inputActionToRebind.action.bindings[inputActionIndex].isComposite)
        {
            Debug.LogError($"KeyBindingButton: inputActionToRebind.action.bindings[inputActionIndex] with inputActionIndex [{inputActionIndex}] is composite");
            return false;
        }
        return true;
    }
}
