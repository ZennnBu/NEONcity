using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;
using NeonCity;

namespace NeonCity.Editor
{
    public static class NeonCitySetup
    {
        [MenuItem("Neon City/Generate Playable Demo Scene")]
        public static void Generate()
        {
            if (!AssetDatabase.IsValidFolder("Assets/Scenes")) AssetDatabase.CreateFolder("Assets", "Scenes");
            Scene scene = EditorSceneManager.NewScene(NewSceneSetup.DefaultGameObjects, NewSceneMode.Single);
            scene.name = "NeonCity_Playable";
            Camera camera = Camera.main;
            camera.transform.position = new Vector3(0, 3.5f, -7f);
            camera.clearFlags = CameraClearFlags.Skybox;

            GameObject world = new GameObject("NeonCity World");
            world.AddComponent<CityWorldBuilder>();

            GameObject player = new GameObject("PLAYER - VISIBLE");
            player.transform.position = new Vector3(0, 1.1f, -8f);
            var cc = player.AddComponent<CharacterController>();
            cc.height = 2f; cc.radius = 0.34f; cc.center = new Vector3(0, 0, 0);
            player.AddComponent<PlayerMotor>();

            GameObject car = GameObject.CreatePrimitive(PrimitiveType.Cube);
            car.name = "Starter Car";
            car.transform.position = new Vector3(5f, 0.8f, -5f);
            car.transform.localScale = new Vector3(2.1f, 1f, 4f);
            car.GetComponent<Renderer>().material.color = new Color(0.72f, 0.08f, 0.12f);
            var rb = car.AddComponent<Rigidbody>();
            rb.mass = 1100f;
            car.AddComponent<ArcadeCarController>();
            var trigger = car.AddComponent<SphereCollider>();
            trigger.isTrigger = true; trigger.radius = 3.4f;

            var cameraRig = camera.gameObject.AddComponent<ThirdPersonCamera>();
            cameraRig.Target = player.transform;
            player.GetComponent<PlayerMotor>().CameraTransform = camera.transform;

            GameObject interaction = new GameObject("Vehicle Interaction");
            var vi = interaction.AddComponent<VehicleInteraction>();
            vi.SetPlayer(player.GetComponent<PlayerMotor>());
            vi.SetCamera(cameraRig);
            vi.SetNearbyVehicle(car.GetComponent<ArcadeCarController>());

            GameObject controls = new GameObject("Mobile Controls");
            controls.AddComponent<MobileControls>();

            GameObject hud = new GameObject("Game HUD and Save");
            var gameHud = hud.AddComponent<GameHUDAndSave>();
            var so = new SerializedObject(gameHud);
            so.FindProperty("player").objectReferenceValue = player.transform;
            so.FindProperty("car").objectReferenceValue = car.GetComponent<ArcadeCarController>();
            so.ApplyModifiedPropertiesWithoutUndo();

            EditorBuildSettings.scenes = new[] { new EditorBuildSettingsScene("Assets/Scenes/NeonCity_Playable.unity", true) };
            EditorSceneManager.SaveScene(scene, "Assets/Scenes/NeonCity_Playable.unity");
            AssetDatabase.SaveAssets();
            Selection.activeGameObject = player;
            EditorUtility.DisplayDialog("NEON CITY", "Playable demo scene created. Press Play to test. The player uses a clearly visible placeholder character until a custom model is imported.", "OK");
        }
    }
}