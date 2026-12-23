using UnityEngine;
using UnityEngine.Rendering;
using YemenDrivingSimulator.Presentation;
using YemenDrivingSimulator.Vehicle;

namespace YemenDrivingSimulator.Prototype
{
    [DefaultExecutionOrder(-1000)]
    public sealed class VehicleTestSceneBootstrapper : MonoBehaviour
    {
        private const float RoadLength = 210f;

        private Material groundMaterial;
        private Material roadMaterial;
        private Material boundaryMaterial;
        private Material bodyMaterial;
        private Material glassMaterial;
        private Material tireMaterial;
        private Material hubMaterial;

        private void Awake()
        {
            if (!CreateMaterials())
            {
                return;
            }

            CreateTestTrack();
            CreatePlayerVehicle();
            CreateCameraAndHud();
        }

        private bool CreateMaterials()
        {
            bool usingUrp = GraphicsSettings.currentRenderPipeline != null;
            Shader shader = Shader.Find(usingUrp ? "Universal Render Pipeline/Lit" : "Standard");
            if (shader == null)
            {
                shader = Shader.Find("Diffuse");
            }

            if (shader == null)
            {
                Debug.LogError("No compatible material shader was found for the vehicle test scene.", this);
                return false;
            }

            groundMaterial = CreateMaterial(shader, new Color(0.35f, 0.39f, 0.30f));
            roadMaterial = CreateMaterial(shader, new Color(0.18f, 0.19f, 0.20f));
            boundaryMaterial = CreateMaterial(shader, new Color(0.95f, 0.74f, 0.12f));
            bodyMaterial = CreateMaterial(shader, new Color(0.12f, 0.35f, 0.68f));
            glassMaterial = CreateMaterial(shader, new Color(0.10f, 0.17f, 0.22f));
            tireMaterial = CreateMaterial(shader, new Color(0.045f, 0.05f, 0.055f));
            hubMaterial = CreateMaterial(shader, new Color(0.55f, 0.58f, 0.60f));
            return true;
        }

        private static Material CreateMaterial(Shader shader, Color color)
        {
            Material material = new Material(shader)
            {
                color = color
            };

            return material;
        }

        private void CreateTestTrack()
        {
            GameObject ground = GameObject.CreatePrimitive(PrimitiveType.Plane);
            ground.name = "Test Ground";
            ground.transform.position = new Vector3(0f, -0.12f, RoadLength * 0.35f);
            ground.transform.localScale = new Vector3(32f, 1f, 32f);
            ground.GetComponent<Renderer>().sharedMaterial = groundMaterial;

            CreateBox(
                "Test Road",
                new Vector3(0f, -0.025f, RoadLength * 0.35f),
                new Vector3(10f, 0.15f, RoadLength),
                roadMaterial,
                true);
            CreateBox(
                "Left Road Boundary",
                new Vector3(-5.3f, 0.30f, RoadLength * 0.35f),
                new Vector3(0.25f, 0.50f, RoadLength),
                boundaryMaterial,
                true);
            CreateBox(
                "Right Road Boundary",
                new Vector3(5.3f, 0.30f, RoadLength * 0.35f),
                new Vector3(0.25f, 0.50f, RoadLength),
                boundaryMaterial,
                true);

            GameObject lightObject = new GameObject("Test Track Directional Light");
            lightObject.transform.rotation = Quaternion.Euler(48f, -32f, 0f);
            Light directionalLight = lightObject.AddComponent<Light>();
            directionalLight.type = LightType.Directional;
            directionalLight.intensity = 1.15f;
            directionalLight.shadows = LightShadows.Soft;
            RenderSettings.ambientMode = AmbientMode.Flat;
            RenderSettings.ambientLight = new Color(0.55f, 0.58f, 0.62f);
        }

        private void CreatePlayerVehicle()
        {
            GameObject vehicleRoot = new GameObject("Player Vehicle");
            vehicleRoot.SetActive(false);
            vehicleRoot.transform.position = new Vector3(0f, 0f, 3f);

            Rigidbody body = vehicleRoot.AddComponent<Rigidbody>();
            body.mass = 1350f;
            body.drag = 0.02f;
            body.angularDrag = 0.55f;
            body.interpolation = RigidbodyInterpolation.Interpolate;
            body.collisionDetectionMode = CollisionDetectionMode.ContinuousDynamic;

            BoxCollider chassisCollider = vehicleRoot.AddComponent<BoxCollider>();
            chassisCollider.center = new Vector3(0f, 0.78f, 0f);
            chassisCollider.size = new Vector3(1.72f, 0.52f, 3.8f);

            CreateVehicleVisual(vehicleRoot.transform, PrimitiveType.Cube, "Body", new Vector3(0f, 0.79f, 0f), new Vector3(1.72f, 0.52f, 3.8f), bodyMaterial);
            CreateVehicleVisual(vehicleRoot.transform, PrimitiveType.Cube, "Cabin", new Vector3(0f, 1.32f, -0.05f), new Vector3(1.36f, 0.64f, 1.82f), glassMaterial);
            CreateVehicleVisual(vehicleRoot.transform, PrimitiveType.Cube, "Front Bumper", new Vector3(0f, 0.60f, 1.98f), new Vector3(1.70f, 0.18f, 0.16f), hubMaterial);
            CreateVehicleVisual(vehicleRoot.transform, PrimitiveType.Cube, "Rear Bumper", new Vector3(0f, 0.60f, -1.98f), new Vector3(1.70f, 0.18f, 0.16f), hubMaterial);

            VehicleAxle frontAxle = CreateAxle(
                vehicleRoot.transform,
                "Front",
                1.28f,
                true,
                false,
                true,
                false);
            VehicleAxle rearAxle = CreateAxle(
                vehicleRoot.transform,
                "Rear",
                -1.25f,
                false,
                true,
                true,
                true);

            KeyboardVehicleInputSource inputSource = vehicleRoot.AddComponent<KeyboardVehicleInputSource>();
            VehicleDrivetrain drivetrain = vehicleRoot.AddComponent<VehicleDrivetrain>();
            WheelColliderVehicleController controller = vehicleRoot.AddComponent<WheelColliderVehicleController>();
            controller.Configure(
                inputSource,
                drivetrain,
                new[] { frontAxle, rearAxle },
                new Vector3(0f, 0.62f, 0f));

            vehicleRoot.SetActive(true);
        }

        private VehicleAxle CreateAxle(
            Transform vehicleRoot,
            string axleName,
            float longitudinalOffset,
            bool steering,
            bool driven,
            bool serviceBrakes,
            bool handbrake)
        {
            WheelCollider leftWheel = CreateWheelCollider(
                vehicleRoot,
                $"{axleName} Left Wheel Collider",
                -0.87f,
                longitudinalOffset);
            WheelCollider rightWheel = CreateWheelCollider(
                vehicleRoot,
                $"{axleName} Right Wheel Collider",
                0.87f,
                longitudinalOffset);
            Transform leftVisual = CreateWheelVisual(
                vehicleRoot,
                $"{axleName} Left Wheel",
                -0.87f,
                longitudinalOffset);
            Transform rightVisual = CreateWheelVisual(
                vehicleRoot,
                $"{axleName} Right Wheel",
                0.87f,
                longitudinalOffset);

            VehicleAxle axle = new VehicleAxle();
            axle.Configure(
                leftWheel,
                rightWheel,
                leftVisual,
                rightVisual,
                steering,
                driven,
                serviceBrakes,
                handbrake);
            return axle;
        }

        private static WheelCollider CreateWheelCollider(
            Transform vehicleRoot,
            string objectName,
            float lateralOffset,
            float longitudinalOffset)
        {
            GameObject wheelObject = new GameObject(objectName);
            wheelObject.transform.SetParent(vehicleRoot, false);
            wheelObject.transform.localPosition = new Vector3(lateralOffset, 0.41f, longitudinalOffset);

            WheelCollider wheel = wheelObject.AddComponent<WheelCollider>();
            wheel.radius = 0.36f;
            wheel.mass = 20f;
            wheel.suspensionDistance = 0.22f;
            wheel.forceAppPointDistance = 0.22f;
            wheel.suspensionSpring = new JointSpring
            {
                spring = 35000f,
                damper = 4600f,
                targetPosition = 0.5f
            };
            wheel.forwardFriction = CreateFriction(0.42f, 1f, 0.80f, 0.85f, 1.25f);
            wheel.sidewaysFriction = CreateFriction(0.20f, 1f, 0.45f, 0.80f, 1.15f);
            return wheel;
        }

        private Transform CreateWheelVisual(
            Transform vehicleRoot,
            string objectName,
            float lateralOffset,
            float longitudinalOffset)
        {
            GameObject wheelRoot = new GameObject(objectName);
            wheelRoot.transform.SetParent(vehicleRoot, false);
            wheelRoot.transform.localPosition = new Vector3(lateralOffset, 0.41f, longitudinalOffset);

            GameObject wheel = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
            wheel.name = "Tire Mesh";
            wheel.transform.SetParent(wheelRoot.transform, false);
            wheel.transform.localRotation = Quaternion.Euler(0f, 0f, 90f);
            wheel.transform.localScale = new Vector3(0.72f, 0.22f, 0.72f);
            wheel.GetComponent<Renderer>().sharedMaterial = tireMaterial;
            wheel.GetComponent<Collider>().enabled = false;

            GameObject hub = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
            hub.name = $"{objectName} Hub";
            hub.transform.SetParent(wheelRoot.transform, false);
            hub.transform.localPosition = new Vector3(lateralOffset < 0f ? -0.14f : 0.14f, 0f, 0f);
            hub.transform.localRotation = Quaternion.Euler(0f, 0f, 90f);
            hub.transform.localScale = new Vector3(0.55f, 0.08f, 0.55f);
            hub.GetComponent<Renderer>().sharedMaterial = hubMaterial;
            hub.GetComponent<Collider>().enabled = false;
            return wheelRoot.transform;
        }

        private static WheelFrictionCurve CreateFriction(
            float extremumSlip,
            float extremumValue,
            float asymptoteSlip,
            float asymptoteValue,
            float stiffness)
        {
            return new WheelFrictionCurve
            {
                extremumSlip = extremumSlip,
                extremumValue = extremumValue,
                asymptoteSlip = asymptoteSlip,
                asymptoteValue = asymptoteValue,
                stiffness = stiffness
            };
        }

        private void CreateCameraAndHud()
        {
            GameObject cameraObject = new GameObject("Vehicle Chase Camera");
            cameraObject.tag = "MainCamera";
            cameraObject.transform.position = new Vector3(0f, 3.2f, -4f);
            Camera camera = cameraObject.AddComponent<Camera>();
            camera.fieldOfView = 65f;
            camera.nearClipPlane = 0.1f;
            camera.farClipPlane = 600f;
            cameraObject.AddComponent<AudioListener>();

            VehicleChaseCamera chaseCamera = cameraObject.AddComponent<VehicleChaseCamera>();
            GameObject vehicle = GameObject.Find("Player Vehicle");
            Rigidbody vehicleBody = vehicle.GetComponent<Rigidbody>();
            WheelColliderVehicleController controller = vehicle.GetComponent<WheelColliderVehicleController>();
            chaseCamera.SetTarget(vehicle.transform, vehicleBody);

            VehicleTelemetryHud hud = cameraObject.AddComponent<VehicleTelemetryHud>();
            hud.SetVehicle(controller);
        }

        private static GameObject CreateBox(
            string objectName,
            Vector3 position,
            Vector3 scale,
            Material material,
            bool keepCollider)
        {
            GameObject box = GameObject.CreatePrimitive(PrimitiveType.Cube);
            box.name = objectName;
            box.transform.position = position;
            box.transform.localScale = scale;
            box.GetComponent<Renderer>().sharedMaterial = material;
            if (!keepCollider)
            {
                box.GetComponent<Collider>().enabled = false;
            }

            return box;
        }

        private static GameObject CreateVehicleVisual(
            Transform parent,
            PrimitiveType primitive,
            string objectName,
            Vector3 localPosition,
            Vector3 localScale,
            Material material)
        {
            GameObject visual = GameObject.CreatePrimitive(primitive);
            visual.name = objectName;
            visual.transform.SetParent(parent, false);
            visual.transform.localPosition = localPosition;
            visual.transform.localScale = localScale;
            visual.GetComponent<Renderer>().sharedMaterial = material;
            visual.GetComponent<Collider>().enabled = false;
            return visual;
        }
    }
}
