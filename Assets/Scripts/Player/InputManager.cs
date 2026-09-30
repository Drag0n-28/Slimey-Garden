namespace SlimeyGarden.Player
{
    using System;
    using System.Collections.Generic;
    using UnityEngine;
    using UnityEngine.InputSystem;

    public static class InputManager
    {
        public static Dictionary<string, InputAction> inputs = new Dictionary<string, InputAction>();

        static InputManager()
        {
            inputs.Add("Move", InputSystem.actions.FindAction("Move"));
            inputs.Add("Jump", InputSystem.actions.FindAction("Jump"));
            inputs.Add("Crouch", InputSystem.actions.FindAction("Crouch"));
            inputs.Add("Primary", InputSystem.actions.FindAction("Primary"));
            inputs.Add("Secondary", InputSystem.actions.FindAction("Secondary"));
            inputs.Add("Interact", InputSystem.actions.FindAction("Interact"));
            inputs.Add("Sprint", InputSystem.actions.FindAction("Sprint"));
            inputs.Add("Scroll", InputSystem.actions.FindAction("ScrollWheel"));
            inputs.Add("Look", InputSystem.actions.FindAction("Look"));
            inputs.Add("Point", InputSystem.actions.FindAction("Point"));
            inputs.Add("Inventory", InputSystem.actions.FindAction("Inventory"));
            for (int i = 1; i < 10; i++)
            {
                inputs.Add($"Alpha{i}", InputSystem.actions.FindAction($"Alpha{i}"));
            }
            inputs.Add("AnyAlphaKey", InputSystem.actions.FindAction("AnyAlphaKey"));
        }

        public static bool GetAlphaKey(out int alpha)
        {
            for (int i = 1; i < 10; i++)
            {
                if (inputs[$"Alpha{i}"].WasPressedThisFrame())
                {
                    alpha = i; return true;
                }
            }
            alpha = 0;
            return false;
        }
    }
}