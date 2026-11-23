using UnityEngine;
using UnityEngine.InputSystem;

public class TestIngredientes : MonoBehaviour
{
    void Update()
    {
        var gm = PizzeriaGameManager.Instance;
        if (Keyboard.current.digit1Key.wasPressedThisFrame) gm.SubmitIngredient("Masa");
        if (Keyboard.current.digit2Key.wasPressedThisFrame) gm.SubmitIngredient("Tomate");
        if (Keyboard.current.digit3Key.wasPressedThisFrame) gm.SubmitIngredient("Queso");
    }
}