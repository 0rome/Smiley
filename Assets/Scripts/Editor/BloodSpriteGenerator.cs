#if UNITY_EDITOR
using System.IO;
using UnityEditor;
using UnityEngine;

public static class BloodSpriteGenerator
{
    [MenuItem("Tools/Generate Blood Sprites")]
    public static void GenerateSprites()
    {
        string folderPath = "Assets/BloodSprites";
        if (!Directory.Exists(folderPath))
            Directory.CreateDirectory(folderPath);

        int size = 512;
        for (int variant = 0; variant < 5; variant++)
        {
            Texture2D tex = new Texture2D(size, size, TextureFormat.RGBA32, false);
            Color[] pixels = new Color[size * size];

            Random.InitState(100 + variant * 37);

            // Генерируем основную кляксу + сателлитные капли + потеки
            int blobCount = Random.Range(14, 24);
            Vector3[] blobs = new Vector3[blobCount]; // x, y, radius

            // Центральное крупное пятно
            blobs[0] = new Vector3(0.5f, 0.58f, Random.Range(0.14f, 0.20f));

            for (int i = 1; i < blobCount; i++)
            {
                float angle = Random.Range(0f, Mathf.PI * 2f);
                float dist = Random.Range(0.05f, 0.36f);
                float rad = Random.Range(0.015f, 0.085f) * (1f - dist * 1.4f);
                blobs[i] = new Vector3(
                    0.5f + Mathf.Cos(angle) * dist,
                    0.58f + Mathf.Sin(angle) * dist,
                    Mathf.Max(0.01f, rad)
                );
            }

            // 2-3 вертикальных потека вниз
            int dripCount = Random.Range(2, 4);
            Vector4[] drips = new Vector4[dripCount]; // x, startY, length, width
            for (int d = 0; d < dripCount; d++)
            {
                drips[d] = new Vector4(
                    Random.Range(0.36f, 0.64f),
                    Random.Range(0.45f, 0.58f),
                    Random.Range(0.18f, 0.38f),
                    Random.Range(0.008f, 0.018f)
                );
            }

            for (int y = 0; y < size; y++)
            {
                float v = (float)y / size;
                for (int x = 0; x < size; x++)
                {
                    float u = (float)x / size;
                    float field = 0f;

                    // Искажение шумом Перлина для рваных краев
                    float noise = (Mathf.PerlinNoise(u * 14f + variant * 10f, v * 14f) - 0.5f) * 0.045f;

                    for (int i = 0; i < blobCount; i++)
                    {
                        float dx = u - blobs[i].x + noise;
                        float dy = v - blobs[i].y + noise;
                        float d = Mathf.Sqrt(dx * dx + dy * dy);
                        float inf = Mathf.Clamp01(1f - d / blobs[i].z);
                        field += inf * inf;
                    }

                    // Добавляем потеки вниз (v уменьшается вниз)
                    for (int d = 0; d < dripCount; d++)
                    {
                        float startY = drips[d].y;
                        float endY = startY - drips[d].z;
                        if (v <= startY && v >= endY)
                        {
                            float t = (startY - v) / drips[d].z;
                            float wiggle = Mathf.Sin(t * 9f + d * 2f) * 0.006f;
                            float width = drips[d].w * Mathf.Lerp(1.1f, 0.45f, t) + (t > 0.85f ? 0.006f : 0f);
                            float dx = Mathf.Abs(u - (drips[d].x + wiggle));
                            float dripInf = Mathf.Clamp01(1f - dx / width);
                            field += dripInf * dripInf * 0.85f;
                        }
                    }

                    float alpha = Mathf.SmoothStep(0.32f, 0.42f, field);
                    if (alpha <= 0.001f)
                    {
                        pixels[y * size + x] = Color.clear;
                    }
                    else
                    {
                        // Темно-алый центр и чуть более темный контур
                        float thickness = Mathf.Clamp01((field - 0.32f) * 1.6f);
                        Color bloodCol = Color.Lerp(new Color(0.45f, 0.01f, 0.01f), new Color(0.22f, 0.002f, 0.002f), thickness);
                        bloodCol.a = alpha * 0.92f;
                        pixels[y * size + x] = bloodCol;
                    }
                }
            }

            tex.SetPixels(pixels);
            tex.Apply();

            string filePath = $"{folderPath}/BloodSplatter_{variant + 1}.png";
            File.WriteAllBytes(filePath, tex.EncodeToPNG());
            Object.DestroyImmediate(tex);
        }

        AssetDatabase.Refresh();

        // Автоматически переводим текстуры в режим Sprite
        for (int variant = 0; variant < 5; variant++)
        {
            string filePath = $"{folderPath}/BloodSplatter_{variant + 1}.png";
            TextureImporter importer = AssetImporter.GetAtPath(filePath) as TextureImporter;
            if (importer != null)
            {
                importer.textureType = TextureImporterType.Sprite;
                importer.SaveAndReimport();
            }
        }

        Debug.Log("5 спрайтов крови успешно созданы в Assets/BloodSprites!");
    }
}
#endif
