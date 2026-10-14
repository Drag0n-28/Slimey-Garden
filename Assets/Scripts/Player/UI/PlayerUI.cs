namespace SlimeyGarden.Player.UI
{
    using SlimeyGarden.Utilities;
    using System;
    using System.Collections.Generic;
    using System.Diagnostics.Contracts;
    using Unity.Cinemachine;
    using UnityEditor;
    using UnityEngine;

    public class PlayerUI : MonoBehaviour
    {
        [SerializeField] RectTransform[] categoryDestinations = new RectTransform[3];
        [SerializeField] float interpolationSpeed;

        private Animator animator;
        [SerializeField] RectTransform _transform;
        int currentCategory;
        private CinemachinePanTilt cinemachineCamera;
        private PlayerController controller;
        private PlayerHotbar hotbar;
        [SerializeField] Dictionary<RectTransform, RectTransform> anchors = new();

        private void Start()
        {
            controller = VitalComponents.Get<PlayerController>();
            animator = GetComponent<Animator>();
            cinemachineCamera = FindAnyObjectByType<CinemachinePanTilt>();
            hotbar = FindAnyObjectByType<PlayerHotbar>();

            foreach (var anchorPair in anchors)
            {
                anchorPair.Key.anchoredPosition = anchorPair.Value.anchoredPosition;
            }
        }
        private void Update()
        {
            if (InputManager.inputs["Inventory"].WasPressedThisFrame())
            {
                Toggle();
            }
            _transform.anchoredPosition = Vector2.Lerp(_transform.anchoredPosition, categoryDestinations[currentCategory].anchoredPosition, interpolationSpeed * Time.deltaTime);

        }

        public void Toggle()
        {
            animator.SetTrigger("Toggle");
            if (Cursor.lockState == CursorLockMode.Locked)
            {
                Cursor.lockState = CursorLockMode.None;
                controller.isInUI = true;
                hotbar.isInUI = true;
            }
            else
            {
                Cursor.lockState = CursorLockMode.Locked;
                controller.isInUI = false;
                hotbar.isInUI = false;
            }
            Cursor.visible = !Cursor.visible;
            cinemachineCamera.enabled = !cinemachineCamera.enabled;
        }

        public void ChangeCategory(int target)
        {
            currentCategory = target;
        }
    }
}