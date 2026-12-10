using UnityEngine;
using Unity.InferenceEngine;

public class BottleDetection : MonoBehaviour
{
    [SerializeField] private ModelAsset yoloModel;
    [SerializeField] private Texture2D bottlePhoto;

    private Worker worker;

    private Rect detectedBox;
    private bool bottleFound;
    private float bestBottleScore;

    private const int ModelSize = 640;
    private const int CandidateCount = 8400;

    private const float PhotoX = 20f;
    private const float PhotoY = 20f;
    private const float PhotoSize = 400f;

    private void Start()
    {
        if (yoloModel == null || bottlePhoto == null)
        {
            Debug.LogError(
                "Assign both Yolo Model and Bottle Photo in the Inspector."
            );
            return;
        }

        Model model = ModelLoader.Load(yoloModel);
        worker = new Worker(model, BackendType.CPU);

        Debug.Log("YOLO model loaded. Photo: " + bottlePhoto.name);

        RenderTexture resizedPhoto = RenderTexture.GetTemporary(
            ModelSize,
            ModelSize
        );

        try
        {
            // Resize the photo to the input size expected by this model.
            Graphics.Blit(bottlePhoto, resizedPhoto);

            using Tensor<float> input = new Tensor<float>(
                new TensorShape(1, 3, ModelSize, ModelSize)
            );

            TextureConverter.ToTensor(resizedPhoto, input, default);
            worker.Schedule(input);

            using Tensor<float> output =
                (worker.PeekOutput() as Tensor<float>).ReadbackAndClone();

            Debug.Log("YOLO processed the photo. Output shape: " + output.shape);

            int bestBox = -1;
            bestBottleScore = 0f;

            // Channel 43 is the bottle class in this model's output.
            for (int i = 0; i < CandidateCount; i++)
            {
                float bottleScore = output[0, 43, i];

                if (bottleScore > bestBottleScore)
                {
                    bestBottleScore = bottleScore;
                    bestBox = i;
                }
            }

            Debug.Log(
                "Best bottle score: " + bestBottleScore + ", box: " + bestBox
            );

            if (bestBox < 0 || bestBottleScore <= 0.1f)
            {
                Debug.Log("No bottle found above the confidence threshold.");
                return;
            }

            float centerX = output[0, 0, bestBox];
            float centerY = output[0, 1, bestBox];
            float boxWidth = output[0, 2, bestBox];
            float boxHeight = output[0, 3, bestBox];

            Debug.Log("Box center: " + centerX + ", " + centerY);
            Debug.Log("Box size: " + boxWidth + " x " + boxHeight);

            float scale = PhotoSize / ModelSize;

            detectedBox = new Rect(
                PhotoX + (centerX - boxWidth / 2f) * scale,
                PhotoY + (centerY - boxHeight / 2f) * scale,
                boxWidth * scale,
                boxHeight * scale
            );

            bottleFound = true;
        }
        finally
        {
            RenderTexture.ReleaseTemporary(resizedPhoto);
        }
    }

    private void OnGUI()
    {
        if (bottlePhoto == null)
            return;

        // Display the same stretched shape that was sent to the model.
        GUI.DrawTexture(
            new Rect(PhotoX, PhotoY, PhotoSize, PhotoSize),
            bottlePhoto,
            ScaleMode.StretchToFill
        );

        if (!bottleFound)
            return;

        GUI.color = Color.green;
        float thickness = 3f;

        // Top edge
        GUI.DrawTexture(
            new Rect(detectedBox.x, detectedBox.y, detectedBox.width, thickness),
            Texture2D.whiteTexture
        );

        // Bottom edge
        GUI.DrawTexture(
            new Rect(
                detectedBox.x,
                detectedBox.yMax - thickness,
                detectedBox.width,
                thickness
            ),
            Texture2D.whiteTexture
        );

        // Left edge
        GUI.DrawTexture(
            new Rect(detectedBox.x, detectedBox.y, thickness, detectedBox.height),
            Texture2D.whiteTexture
        );

        // Right edge
        GUI.DrawTexture(
            new Rect(
                detectedBox.xMax - thickness,
                detectedBox.y,
                thickness,
                detectedBox.height
            ),
            Texture2D.whiteTexture
        );

        GUI.color = Color.white;
    }

    private void OnDestroy()
    {
        worker?.Dispose();
    }
}