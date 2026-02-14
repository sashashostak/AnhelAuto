using UnityEngine;

namespace CarSim.Core
{
    public class PartInteractor : MonoBehaviour
    {
        [SerializeField] private Camera mainCamera;
        [SerializeField] private StepRunner stepRunner;
        [SerializeField] private LayerMask interactLayers = ~0;

        private void Awake()
        {
            if (mainCamera == null)
            {
                mainCamera = Camera.main;
            }

            if (stepRunner == null)
            {
                stepRunner = GetComponent<StepRunner>();
            }
        }

        private void Update()
        {
            if (Input.GetMouseButtonDown(0))
            {
                TryClick();
            }
        }

        private void TryClick()
        {
            if (mainCamera == null || stepRunner == null)
            {
                return;
            }

            Ray ray = mainCamera.ScreenPointToRay(Input.mousePosition);
            if (Physics.Raycast(ray, out RaycastHit hit, 100f, interactLayers))
            {
                var partTag = hit.collider.GetComponentInParent<PartTag>();
                if (partTag != null)
                {
                    stepRunner.TryPerformAction(partTag.PartId);
                }
            }
        }
    }
}
