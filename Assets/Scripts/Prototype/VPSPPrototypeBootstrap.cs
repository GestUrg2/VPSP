using UnityEngine;

namespace VPSP.Prototype
{
    public class VPSPPrototypeBootstrap : MonoBehaviour
    {
        private void Start()
        {
            if (GameObject.Find("PROTOTYPE_WORLD") != null)
                return;

            BuildWorld();
        }

        private void BuildWorld()
        {
            GameObject world = new GameObject("PROTOTYPE_WORLD");

            RenderSettings.ambientMode =
                UnityEngine.Rendering.AmbientMode.Flat;

            RenderSettings.ambientLight =
                new Color(.55f, .58f, .63f);

            RenderSettings.fog = true;
            RenderSettings.fogColor =
                new Color(.65f, .70f, .76f);

            RenderSettings.fogStartDistance = 75;
            RenderSettings.fogEndDistance = 250;

            // TERRAIN
            CreateBox(
                world.transform,
                "Terrain",
                new Vector3(0, -.6f, 20),
                new Vector3(150, 1, 200),
                new Color(.25f, .32f, .25f)
            );

            // ROUTE PRINCIPALE
            CreateBox(
                world.transform,
                "Route principale",
                new Vector3(0, -.02f, 15),
                new Vector3(12, .12f, 190),
                new Color(.12f, .13f, .14f)
            );

            // MARQUAGES AU SOL
            for (int z = -75; z < 110; z += 12)
            {
                CreateBox(
                    world.transform,
                    "Ligne centrale",
                    new Vector3(0, .06f, z),
                    new Vector3(.16f, .025f, 5),
                    new Color(.95f, .91f, .75f)
                );

                CreateBox(
                    world.transform,
                    "Bord gauche",
                    new Vector3(-5.65f, .06f, z),
                    new Vector3(.12f, .025f, 5),
                    Color.white
                );

                CreateBox(
                    world.transform,
                    "Bord droit",
                    new Vector3(5.65f, .06f, z),
                    new Vector3(.12f, .025f, 5),
                    Color.white
                );
            }

            // PREMIERS IMMEUBLES
            Color[] colors =
            {
                new Color(.68f, .66f, .61f),
                new Color(.75f, .72f, .65f),
                new Color(.49f, .56f, .60f),
                new Color(.77f, .75f, .69f)
            };

            for (int i = 0; i < 12; i++)
            {
                float z = -55 + i * 16;

                CreateBuilding(
                    world.transform,
                    new Vector3(-19, z),
                    new Vector3(12, 12 + (i % 3) * 3, 13),
                    colors[i % colors.Length]
                );

                CreateBuilding(
                    world.transform,
                    new Vector3(19, z + 7),
                    new Vector3(13, 11 + (i % 2) * 4, 15),
                    colors[(i + 1) % colors.Length]
                );
            }

            // PARKING DE LA BASE
            CreateBox(
                world.transform,
                "Parking base",
                new Vector3(0, .02f, -85),
                new Vector3(34, .12f, 24),
                new Color(.17f, .18f, .20f)
            );

            for (int x = -14; x <= 14; x += 4)
            {
                CreateBox(
                    world.transform,
                    "Marquage parking",
                    new Vector3(x, .10f, -85),
                    new Vector3(.10f, .025f, 17),
                    Color.white
                );
            }

            // ÉCLAIRAGE
            GameObject sun = new GameObject("Soleil");
            Light sunlight = sun.AddComponent<Light>();

            sunlight.type = LightType.Directional;
            sunlight.intensity = 1.2f;
            sunlight.color = new Color(1f, .94f, .85f);

            sun.transform.rotation =
                Quaternion.Euler(48, -32, 0);

            // VÉHICULE
            GameObject ambulance = CreateAmbulance(world.transform);

            ambulance.transform.position =
                new Vector3(0, .8f, -70);

            ambulance.AddComponent<VPSPVehicleController>();

            // CAMÉRA
            GameObject cameraObject = new GameObject("Camera VPSP");

            Camera camera = cameraObject.AddComponent<Camera>();
            camera.tag = "MainCamera";
            camera.fieldOfView = 67;
            camera.nearClipPlane = .08f;
            camera.farClipPlane = 350;

            cameraObject.AddComponent<AudioListener>();

            VPSPCameraFollow follow =
                cameraObject.AddComponent<VPSPCameraFollow>();

            follow.SetTarget(ambulance.transform);

            // HUD
            GameObject hudObject = new GameObject("HUD VPSP");

            VPSPPrototypeHUD hud =
                hudObject.AddComponent<VPSPPrototypeHUD>();

            hud.SetVehicle(
                ambulance.GetComponent<VPSPVehicleController>()
            );
        }

        private GameObject CreateAmbulance(Transform parent)
        {
            GameObject car = new GameObject("VPSP — véhicule prototype");

            car.transform.SetParent(parent);

            Rigidbody rb = car.AddComponent<Rigidbody>();

            rb.mass = 2850;
            rb.drag = .12f;
            rb.angularDrag = 2.2f;
            rb.centerOfMass = new Vector3(0, -.45f, 0);

            // CHÂSSIS
            CreateBox(
                car.transform,
                "Châssis",
                new Vector3(0, .75f, 0),
                new Vector3(2.15f, 1.25f, 4.8f),
                Color.white
            );

            // CELLULE SANITAIRE
            CreateBox(
                car.transform,
                "Cellule arrière",
                new Vector3(0, 1.75f, -.35f),
                new Vector3(2.05f, 1.05f, 2.25f),
                new Color(.94f, .95f, .96f)
            );

            // BANDE ROUGE
            CreateBox(
                car.transform,
                "Bande rouge",
                new Vector3(0, 1.25f, .03f),
                new Vector3(2.17f, .22f, 4.82f),
                new Color(.78f, .035f, .055f)
            );

            // PARE-BRISE
            CreateBox(
                car.transform,
                "Pare-brise",
                new Vector3(0, 1.65f, 1.05f),
                new Vector3(1.75f, .68f, .04f),
                new Color(.12f, .22f, .28f)
            );

            // GYROPHARES
            CreateBox(
                car.transform,
                "Rampe lumineuse",
                new Vector3(0, 2.34f, .15f),
                new Vector3(.9f, .12f, .28f),
                new Color(.05f, .25f, .95f)
            );

            // ROUES
            for (int side = -1; side <= 1; side += 2)
            {
                for (int z = -1; z <= 1; z += 2)
                {
                    GameObject wheel =
                        GameObject.CreatePrimitive(PrimitiveType.Cylinder);

                    wheel.name = "Roue";
                    wheel.transform.SetParent(car.transform);

                    wheel.transform.localPosition =
                        new Vector3(side * 1.08f, .48f, z * 1.55f);

                    wheel.transform.localRotation =
                        Quaternion.Euler(0, 0, 90);

                    wheel.transform.localScale =
                        new Vector3(.72f, .22f, .72f);

                    wheel.GetComponent<Renderer>().material =
                        MakeMaterial(new Color(.035f, .04f, .045f));
                }
            }

            return car;
        }

        private void CreateBuilding(
            Transform parent,
            Vector3 position,
            Vector3 size,
            Color color
        )
        {
            CreateBox(
                parent,
                "Immeuble",
                new Vector3(position.x, size.y / 2f, position.z),
                size,
                color
            );

            for (float y = 2; y < size.y - 1; y += 3)
            {
                for (
                    float x = -size.x / 2f + 1.5f;
                    x < size.x / 2f - 1;
                    x += 3
                )
                {
                    CreateBox(
                        parent,
                        "Fenêtre",
                        new Vector3(
                            position.x + x,
                            y,
                            position.z - size.z / 2f - .07f
                        ),
                        new Vector3(1.15f, 1.25f, .04f),
                        new Color(.16f, .29f, .37f)
                    );
                }
            }
        }

        private GameObject CreateBox(
            Transform parent,
            string objectName,
            Vector3 position,
            Vector3 scale,
            Color color
        )
        {
            GameObject obj =
                GameObject.CreatePrimitive(PrimitiveType.Cube);

            obj.name = objectName;
            obj.transform.SetParent(parent);
            obj.transform.position = position;
            obj.transform.localScale = scale;

            obj.GetComponent<Renderer>().material =
                MakeMaterial(color);

            return obj;
        }

        private Material MakeMaterial(Color color)
        {
            Shader shader =
                Shader.Find("Universal Render Pipeline/Lit");

            if (shader == null)
                shader = Shader.Find("Standard");

            Material material = new Material(shader);
            material.color = color;

            return material;
        }
    }
}