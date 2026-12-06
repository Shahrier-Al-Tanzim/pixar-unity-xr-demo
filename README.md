# PIXAR Lab Unity AR/XR Mini-Project

This project places a virtual cube in a simulated room in the Unity Editor. I aim at a detected floor or table and press **Space** to place the cube. A second successful press moves the same cube. Its 3D label moves with it and turns toward the camera so I can read it from different angles.

## Open the project

- Unity Editor **6.6 (`6000.6.12f1`)**
- AR Foundation **6.6.2**, Input System **1.20.1**, and XR Plug-in Management **4.7.0**
- Tested on **Windows** in the Unity Editor with **XR Simulation**

1. Clone the repository or download and extract it. In **Unity Hub → Projects → Add → Add project from disk**, select **`arfoundation-samples-6.3`**, the folder containing **Assets**, **Packages**, and **ProjectSettings**.
2. Open it with Unity `6000.6.12f1` and let the first import finish.
3. In the Editor's **Project** panel, open **Assets → Scenes → PlaneDetection → PlaneDetectionMode → PixarPractice**. If you need to check the simulator, open **Edit → Project Settings → XR Plug-in Management** and check **XR Simulation** on the desktop tab. [Unity XR Simulation setup](https://docs.unity3d.com/Packages/com.unity.xr.arfoundation@6.6/manual/xr-simulation/simulation-getting-started.html)

## Run the demo

1. Press **Play** and click inside the **Game** view. Hold **right-click** to look around. Use **WASD** to move, **Q** to lower the camera, and **E** to raise it while holding right-click.
2. Look around until dotted surfaces appear. If the sample's menu covers the view, select **Canvas Template** in the Hierarchy and uncheck the **Canvas** component in the Inspector while still in Play Mode. This clears the menu for that run.
3. Aim the center of the Game view at a detected floor or table, release right-click, and press **Space**. The cube and label appear. Move around the cube to see the label turn toward the camera.
4. Aim at a second spot and press **Space** again. The cube and label move together. Aim away from all detected surfaces and press **Space** to see a `Miss` in the **Console** while the cube stays at its last position.

## What I built

| File or scene | What it does |
| --- | --- |
| [PixarPractice.unity](arfoundation-samples-6.3/Assets/Scenes/PlaneDetection/PlaneDetectionMode/PixarPractice.unity) | My copy of the plane detection sample. The cube and its TextMeshPro label are children of one `PlacementMarker`. |
| [CubePlacement.cs](arfoundation-samples-6.3/Assets/CubePlacement.cs) | Handles Space, casts an AR ray through the center of the Game view, and moves the marker to the first detected plane hit. |
| [FaceCamera.cs](arfoundation-samples-6.3/Assets/FaceCamera.cs) | Copies the tracked camera's rotation to the label each frame so the text stays readable. |

The raycast gives me a point on the plane. I put the parent at that point and offset the cube by half its height, so the cube's bottom rests on the surface. Using the same parent lets me move the cube and its label together.

## Current scope

The demo covers XR Simulation, plane detection, cube placement, and a world-space label. The placement script can hit walls as well as floors and tables. I used horizontal surfaces for the demo. Real-device testing and computer vision are future work.

## Credits

I started from [Unity Technologies' AR Foundation Samples, branch `6.3`](https://github.com/Unity-Technologies/arfoundation-samples/tree/6.3), and used its camera rig, simulation setup, and plane visualizers. I created the practice scene and added the placement and label behavior while learning Unity and C#. I used ChatGPT/Codex to explain editor steps, provide C# examples, and troubleshoot the implementation.

The sample's [copyright notice and license](arfoundation-samples-6.3/LICENSE.md) are included with the project.
