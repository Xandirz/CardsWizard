#if UNITY_EDITOR
using UnityEditor;
using UnityEngine;

public class SpriteImportSettings : AssetPostprocessor
{
    // Если хочешь применять ТОЛЬКО к конкретной папке — включи и укажи путь:
    // private const string TargetFolder = "Assets/Sprites/";

    private void OnPreprocessTexture()
    {
        // Ограничение по папке (опционально)
        // if (!assetPath.StartsWith(TargetFolder)) return;

        // Применяем только к картинкам
        if (!assetPath.EndsWith(".png", System.StringComparison.OrdinalIgnoreCase) &&
            !assetPath.EndsWith(".jpg", System.StringComparison.OrdinalIgnoreCase) &&
            !assetPath.EndsWith(".jpeg", System.StringComparison.OrdinalIgnoreCase) &&
            !assetPath.EndsWith(".tga", System.StringComparison.OrdinalIgnoreCase))
            return;

        var importer = (TextureImporter)assetImporter;

        // Sprite настройки
        importer.textureType = TextureImporterType.Sprite;
        importer.spriteImportMode = SpriteImportMode.Single;

        // Пиксель-арт настройки
        importer.filterMode = FilterMode.Point;
        importer.mipmapEnabled = false;
        importer.alphaIsTransparency = true;

        // Чтобы Unity не жала в какой-то формат сама
        importer.textureCompression = TextureImporterCompression.Uncompressed;

        // RGBA 32-bit через platform settings:
        // (ставим Override для Default/Standalone, и при желании для iOS/Android)
        SetPlatformRGBA32(importer, "Standalone");
        SetPlatformRGBA32(importer, "Android");
        SetPlatformRGBA32(importer, "iPhone");
    }

    private static void SetPlatformRGBA32(TextureImporter importer, string platformName)
    {
        var settings = importer.GetPlatformTextureSettings(platformName);
        settings.overridden = true;
        settings.format = TextureImporterFormat.RGBA32;
        settings.textureCompression = TextureImporterCompression.Uncompressed;
        importer.SetPlatformTextureSettings(settings);
    }
}
#endif
