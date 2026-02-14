using UnityEngine;

namespace CarSim.Core
{
    public class SceneBootstrapper : MonoBehaviour
    {
        [SerializeField] private Vector3 wheelPosition = new Vector3(-1.5f, 0.5f, 0f);
        [SerializeField] private Vector3 caliperPosition = new Vector3(0f, 0.5f, 0f);
        [SerializeField] private Vector3 discPosition = new Vector3(1.5f, 0.5f, 0f);

        private void Start()
        {
            EnsureCamera();
            EnsureController();
            EnsurePart("wheel_fl", wheelPosition, new Vector3(1.2f, 1.2f, 0.3f));
            EnsurePart("caliper_fl", caliperPosition, new Vector3(0.6f, 0.4f, 0.6f));
            EnsurePart("brake_disc_fl", discPosition, new Vector3(1.0f, 1.0f, 0.2f));
        }

        private void EnsureCamera()
        {
            if (Camera.main != null)
            {
                return;
            }

            var cameraGo = new GameObject("Main Camera");
            cameraGo.tag = "MainCamera";
            cameraGo.transform.position = new Vector3(0f, 1f, -10f);
            cameraGo.transform.rotation = Quaternion.identity;
            cameraGo.AddComponent<Camera>();
            cameraGo.AddComponent<AudioListener>();
        }

        private void EnsureController()
        {
            var existing = GameObject.Find("ModuleController");
            if (existing != null)
            {
                return;
            }

            var controller = new GameObject("ModuleController");
            var modeManager = controller.AddComponent<CarSim.Modes.ModeManager>();
            var stepRunner = controller.AddComponent<StepRunner>();
            controller.AddComponent<PartInteractor>();
            controller.AddComponent<CarSim.UI.ModuleUI>();

            stepRunner.SetAssemblyMode(false);
        }

        private void EnsurePart(string partId, Vector3 position, Vector3 scale)
        {
            var existing = GameObject.Find(partId);
            if (existing != null)
            {
                return;
            }

            var go = GameObject.CreatePrimitive(PrimitiveType.Cube);
            go.name = partId;
            go.transform.position = position;
            go.transform.localScale = scale;
            var partTag = go.AddComponent<PartTag>();
            partTag.SetPartId(partId);
        }
    }
}
