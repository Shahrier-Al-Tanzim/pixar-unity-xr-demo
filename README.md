# PIXAR Lab Unity AR/XR Mini-Project

I used Unity’s AR Foundation sample to learn how a tracked camera, detected planes, and virtual objects work together. I built a cube placement demo, used a simulated pen detection to place a label in the room, and ran a pretrained YOLO model on saved bottle photos.

## Environment

I used Unity **6.6 (`6000.6.12f1`)** on Windows and ran the demos in the Unity Editor with **XR Simulation**. The packages I used directly were:

| Package | Version | What I used it for |
| --- | --- | --- |
| AR Foundation | 6.6.2 | XR Simulation, plane detection, and AR raycasts |
| XR Plug-in Management | 4.7.0 | Enabling XR Simulation on desktop |
| Input System | 1.20.1 | Reading Space and B and using the sample’s simulator controls |
| Unity Inference Engine (Sentis) | 2.6.1 | Importing the ONNX model and running inference on the CPU |

I used TextMeshPro for the labels in the scene. The [package manifest](arfoundation-samples-6.3/Packages/manifest.json) and [package lock](arfoundation-samples-6.3/Packages/packages-lock.json) record the project dependencies.

## Open and run

1. Clone this repository or download and extract the ZIP. In **Unity Hub → Projects → Add → Add project from disk**, select **`arfoundation-samples-6.3`**, the folder containing `Assets`, `Packages`, and `ProjectSettings`.
2. Open the project with Unity `6000.6.12f1` and wait for the first import. If the simulator does not start, check **Edit → Project Settings → XR Plug-in Management → desktop tab → XR Simulation**. [Unity XR Simulation setup](https://docs.unity3d.com/Packages/com.unity.xr.arfoundation@6.6/manual/xr-simulation/simulation-getting-started.html)
3. In Play mode, click inside the **Game** view. Hold **right-click** and move the mouse to look around. Use **WASD** to move and **Q/E** to change height while holding right-click. Release right-click before using Space or B.

### A. Explore the Unity Editor and XR Simulation

Open **Assets → Scenes → PlaneDetection → PlaneDetectionMode → PixarPractice**. I copied the sample plane detection scene, explored how **XR Origin** contains the camera rig, and practiced moving through the simulated room in the Game view. The blue dotted surfaces visualize planes that AR Foundation detected. If the sample menu covers the view, select **Canvas Template** and disable its **Canvas** component during Play.

### B. Place and move a cube

In **PixarPractice**, aim the center of the Game view at a blue floor area and press **Space**. I used `ARRaycastManager` to cast a ray from the camera through the center of the view. A plane hit gives the script a 3D point where it can reveal and position the cube. Press Space over another detected spot to move the same cube. If the ray misses, the cube stays at its last position and the Console reports a miss.

I put the cube and its TextMeshPro label under the same `PlacementMarker` so they move together. The label uses `Camera.main` to copy the main camera’s rotation and stay readable as I move around.

### C. Place a label from a simulated pen detection

Open **Assets → PixarMilestoneC → PixarMilestoneC**. Before pressing Play, temporarily deactivate **BottleDetector** in the Hierarchy if the photo overlay would cover the scene. In the Game view, aim the center of the dark **Pen (simulated)** rectangle at a blue surface and press **B**.

I used a fixed 2D rectangle to represent a detector’s result. The script casts an AR ray through its center. On a hit, the white pen label appears 0.10 Unity units above the hit point. Move without pressing B again to see the label stay at its position in the room while it turns to face the camera. This is a simulated detection and a real raycast against the simulated planes.

### Stretch goal. Detect a bottle in a saved photo

In **PixarMilestoneC**, enable **BottleDetector**. Before pressing Play, check that **Yolo Model** has `yolov8n` assigned. In **Bottle Photo**, choose one of the included photos, such as `bottle` for the original test or `bottle3` for the 5 L bottle. Press **Play** to process the photo. Stop Play before selecting another photo to run the model again. The Console shows the best bottle score.

I used **YOLOv8n**, a pretrained ONNX model. My script resizes the photo to **640 × 640**, converts it to a tensor, and runs the model on the CPU. It checks the bottle scores in the output, takes the highest scoring candidate, and draws one green box if the score passes the cutoff. The box coordinates are scaled to fit the photo overlay in the Game view.

## Decisions I made

1. **Reuse the AR Foundation sample.** I kept its XR Origin, simulated room, and plane visualizers so I could focus on how camera movement and raycasts affect placement.
2. **Move one cube and keep its label attached.** I used one parent object for both. This let me reuse the placement logic while giving the label its own rotation.
3. **Try placement with a simulated detection first.** I used a fixed rectangle to isolate the step from a 2D point on the screen to a 3D hit position. Then I used a saved photo to try actual model inference separately.
4. **Change the cutoff after checking the 5 L result.** The best bottle score was about **0.1566**, below my original cutoff of **0.50**. I lowered the cutoff to **0.10** and checked that the box lined up with the bottle. The same model produced the prediction. A lower cutoff can also let weaker guesses through, so this was a demo setting based on the photos I tried.

## Results, limitations, and next question

I tested cube placement, repositioning, raycast hits and misses, and labels that turn toward the camera. I also checked YOLO on saved photos of different bottles. The original bottle produced a score of about **0.825**. The large bottle gave me a concrete example of how a confidence cutoff affects what the viewer sees.

I worked in the Windows Unity Editor without a headset for this demo. The YOLO test takes one saved image at a time and displays at most one bottle box. The 3D pen label comes from the simulated rectangle. Live camera input and device performance are untested. My next question is whether I can run YOLO on a frame from the simulated XR camera and use its box center to estimate where to place a label in the room.

## Main files

| File | Purpose |
| --- | --- |
| [PixarPractice.unity](arfoundation-samples-6.3/Assets/Scenes/PlaneDetection/PlaneDetectionMode/PixarPractice.unity) | XR Simulation and the cube placement demo |
| [PixarMilestoneC.unity](arfoundation-samples-6.3/Assets/PixarMilestoneC/PixarMilestoneC.unity) | Simulated pen placement and the bottle photo demo |
| [CubePlacement.cs](arfoundation-samples-6.3/Assets/CubePlacement.cs) | Reads Space and moves the cube to a plane hit |
| [FaceCamera.cs](arfoundation-samples-6.3/Assets/FaceCamera.cs) | Turns the labels with the camera |
| [SimulatedPenDetection.cs](arfoundation-samples-6.3/Assets/SimulatedPenDetection.cs) | Draws the pen rectangle and handles B and the label raycast |
| [BottleDetection.cs](arfoundation-samples-6.3/Assets/PixarMilestoneC/BottleDetection.cs) | Runs YOLO, reads bottle scores, and draws the selected box |

## Attribution

- I reused the XR rig, simulator setup, and plane visualizers from [Unity Technologies’ AR Foundation Samples, branch 6.3](https://github.com/Unity-Technologies/arfoundation-samples/tree/6.3). The sample’s [copyright notice and license](arfoundation-samples-6.3/LICENSE.md) are included.
- I used the pretrained `yolov8n.onnx` model from [Unity Technologies’ YOLO Inference Engine example](https://huggingface.co/unity/inference-engine-yolo/tree/main/models). The [upstream model card](https://huggingface.co/unity/inference-engine-yolo) lists the model distribution’s license.
- I created the practice and Milestone C scenes from the sample, wired the scene objects, integrated the model, and tried the demos in the Editor. I used [ChatGPT/Codex](https://chatgpt.com/) to learn the Unity workflow, get help with C# code, troubleshoot, and prepare this README.
