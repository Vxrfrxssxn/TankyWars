using UnityEngine;
using UnityEditor;
using UnityEditor.SceneManagement;

namespace TankyWars.EditorTools
{
    /// <summary>
    /// One-click greybox Sandbox scene builder (Phase 1).
    /// Menu: <b>TankyWars > Build Sandbox Scene</b>, or headless via
    /// <c>-executeMethod TankyWars.EditorTools.SandboxSceneBuilder.Build</c>.
    /// Builds the scene through Unity's API so we never hand-author .unity YAML.
    /// </summary>
    public static class SandboxSceneBuilder
    {
        private const string ScenePath = "Assets/Scenes/Sandbox.unity";

        [MenuItem("TankyWars/Build Sandbox Scene")]
        public static void Build()
        {
            // Fresh scene with the default Main Camera + Directional Light.
            var scene = EditorSceneManager.NewScene(
                NewSceneSetup.DefaultGameObjects, NewSceneMode.Single);

            // --- Ground plane (greybox, no art) ---
            var ground = GameObject.CreatePrimitive(PrimitiveType.Plane);
            ground.name = "Ground";
            ground.transform.position = Vector3.zero;
            ground.transform.localScale = new Vector3(2f, 1f, 2f);

            // --- Tank root: physics body + controller ---
            var tank = new GameObject("Tank");
            tank.transform.position = new Vector3(0f, 0.5f, 0f);
            var rb = tank.AddComponent<Rigidbody>();
            rb.constraints = RigidbodyConstraints.FreezeRotationX
                           | RigidbodyConstraints.FreezeRotationZ;
            tank.AddComponent<TankController>();

            // Hull (cube)
            var hull = GameObject.CreatePrimitive(PrimitiveType.Cube);
            hull.name = "Hull";
            hull.transform.SetParent(tank.transform, false);
            hull.transform.localScale = new Vector3(1f, 0.5f, 1.6f);

            // Turret base (cylinder) — aiming is Phase 2, this is just a stub
            var turret = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
            turret.name = "TurretBase";
            turret.transform.SetParent(tank.transform, false);
            turret.transform.localPosition = new Vector3(0f, 0.4f, 0f);
            turret.transform.localScale = new Vector3(0.6f, 0.2f, 0.6f);

            // --- Camera angled down at the tank ---
            var cam = Camera.main;
            if (cam != null)
            {
                cam.transform.position = new Vector3(0f, 8f, -8f);
                cam.transform.rotation = Quaternion.Euler(35f, 0f, 0f);
            }

            EditorSceneManager.SaveScene(scene, ScenePath);
            AssetDatabase.SaveAssets();
            AssetDatabase.Refresh();
            Debug.Log("[TankyWars] Sandbox scene built and saved to " + ScenePath);
        }
    }
}
