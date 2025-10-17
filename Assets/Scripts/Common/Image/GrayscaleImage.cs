using UnityEngine;
using UnityEngine.UI;

[RequireComponent(typeof(Image))]
public class GrayscaleImage : MonoBehaviour
{
    private Image _image; // The UI Image component
    private Texture2D _originalTexture; // The original colored texture
    private Texture2D _grayscaleTexture; // The grayscale texture
    bool _isLoaded = false;

    void Start()
    {
        if (!_isLoaded) LoadComponents();
    }

    bool LoadComponents()
    {
        _image = GetComponent<Image>();
        // Get the original texture from the Image's sprite
        _originalTexture = SpriteToTexture2D(_image.sprite);

        // Create the grayscale texture
        _grayscaleTexture = new Texture2D(_originalTexture.width, _originalTexture.height);
        ConvertToGrayscale();
        _isLoaded = true;

        return true;
    }

    // Toggle between grayscale and original color
    public void SetState(bool val)
    {
        if (!_isLoaded) LoadComponents();
        if (val)
        {
            // Set the grayscale texture
            _image.sprite = TextureToSprite(_grayscaleTexture);
        }
        else
        {
            // Set the original colored texture
            _image.sprite = TextureToSprite(_originalTexture);
        }
    }

    // Convert original texture to grayscale
    void ConvertToGrayscale()
    {
        Color[] pixels = _originalTexture.GetPixels();

        // Loop through each pixel and convert to grayscale
        for (int i = 0; i < pixels.Length; i++)
        {
            float grayscaleValue = pixels[i].grayscale;
            pixels[i] = new Color(grayscaleValue, grayscaleValue, grayscaleValue, pixels[i].a);
        }

        // Apply the grayscale pixels to the grayscale texture
        _grayscaleTexture.SetPixels(pixels);
        _grayscaleTexture.Apply();
    }

    // Helper function to convert a sprite to a Texture2D
    Texture2D SpriteToTexture2D(Sprite sprite)
    {
        Texture2D texture = new Texture2D((int)sprite.rect.width, (int)sprite.rect.height);
        Color[] pixels = sprite.texture.GetPixels((int)sprite.textureRect.x, (int)sprite.textureRect.y, (int)sprite.textureRect.width, (int)sprite.textureRect.height);
        texture.SetPixels(pixels);
        texture.Apply();
        return texture;
    }

    // Helper function to convert a Texture2D back to a sprite
    Sprite TextureToSprite(Texture2D texture)
    {
        return Sprite.Create(texture, new Rect(0, 0, texture.width, texture.height), new Vector2(0.5f, 0.5f));
    }
}
