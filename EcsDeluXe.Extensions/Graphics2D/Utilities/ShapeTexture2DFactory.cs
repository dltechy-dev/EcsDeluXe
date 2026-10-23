using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;

namespace EcsDeluXe.Extensions.Graphics2D.Utilities;

public static class ShapeTexture2DFactory
{
    public static Texture2D CreateRectangle(Game game, int width, int height, Color color)
    {
        var colors = new Color[width * height];
        for (int pixelIndex = 0; pixelIndex < width * height; pixelIndex++)
        {
            colors[pixelIndex] = color;
        }

        Texture2D texture = new(game.GraphicsDevice, width, height);
        texture.SetData(colors);

        return texture;
    }

    public static Texture2D CreateRectangleWithBorder(Game game, int width, int height, int borderThickness, Color borderColor, Color fillColor)
    {
        var colors = new Color[width * height];

        for (int x = 0; x < width; x++)
        {
            for (int y = 0; y < borderThickness; y++)
            {
                int pixelIndex = x + y * width;
                colors[pixelIndex] = borderColor;

                pixelIndex = x + (height - y - 1) * width;
                colors[pixelIndex] = borderColor;
            }
        }

        for (int y = 0; y < height; y++)
        {
            for (int x = 0; x < borderThickness; x++)
            {
                int pixelIndex = x + y * width;
                colors[pixelIndex] = borderColor;

                pixelIndex = (width - x - 1) + y * width;
                colors[pixelIndex] = borderColor;
            }
        }

        for (int x = borderThickness; x < width - borderThickness; x++)
        {
            for (int y = borderThickness; y < height - borderThickness; y++)
            {
                int pixelIndex = x + y * width;
                colors[pixelIndex] = fillColor;
            }
        }

        Texture2D texture = new(game.GraphicsDevice, width, height);
        texture.SetData(colors);

        return texture;
    }
    public static Texture2D CreateRoundedRectangle(Game game, int width, int height, int cornerRadius, Color color)
    {
        var colors = new Color[width * height];
        for (int pixelIndex = 0; pixelIndex < width * height; pixelIndex++)
        {
            colors[pixelIndex] = color;
        }

        Vector2 center = new(cornerRadius);
        for (int x = 0; x < cornerRadius; x++)
        {
            for (int y = 0; y < cornerRadius; y++)
            {
                Vector2 position = new(x, y);
                if (Vector2.Distance(position, center) > cornerRadius)
                {
                    int pixelIndex = x + y * width;
                    colors[pixelIndex] = Color.Transparent;

                    pixelIndex = (width - x - 1) + y * width;
                    colors[pixelIndex] = Color.Transparent;

                    pixelIndex = x + (height - y - 1) * width;
                    colors[pixelIndex] = Color.Transparent;

                    pixelIndex = (width - x - 1) + (height - y - 1) * width;
                    colors[pixelIndex] = Color.Transparent;
                }
            }
        }

        Texture2D texture = new(game.GraphicsDevice, width, height);
        texture.SetData(colors);

        return texture;
    }

    public static Texture2D CreateCircle(Game game, int diameter, Color color)
    {
        float radius = diameter / 2f;

        Vector2 center = new((diameter - 1f) / 2f);

        var colors = new Color[diameter * diameter];
        for (int x = 0, i = 0; x < diameter; x++)
        {
            for (int y = 0; y < diameter; y++, i++)
            {
                Vector2 position = new(x, y);
                if (Vector2.Distance(position, center) <= radius)
                {
                    colors[i] = color;
                }
                else
                {
                    colors[i] = Color.Transparent;
                }
            }
        }

        Texture2D texture = new(game.GraphicsDevice, diameter, diameter);
        texture.SetData(colors);

        return texture;
    }

    public static Texture2D CreateCircle(Game game, int outerDiameter, int innerDiameter, Color strokeColor)
    {
        return CreateCircle(game, outerDiameter, innerDiameter, strokeColor, Color.Transparent);
    }

    public static Texture2D CreateCircle(Game game, int outerDiameter, int innerDiameter, Color strokeColor, Color fillColor)
    {
        float outerRadius = outerDiameter / 2f;
        float innerRadius = innerDiameter / 2f;

        Vector2 center = new((outerDiameter - 1f) / 2f);

        var colors = new Color[outerDiameter * outerDiameter];
        for (int x = 0, i = 0; x < outerDiameter; x++)
        {
            for (int y = 0; y < outerDiameter; y++, i++)
            {
                Vector2 position = new(x, y);
                float pointDistance = Vector2.Distance(position, center);
                if (pointDistance <= outerRadius && pointDistance > innerRadius)
                {
                    colors[i] = strokeColor;
                }
                else if (pointDistance <= innerRadius)
                {
                    colors[i] = fillColor;
                }
                else
                {
                    colors[i] = Color.Transparent;
                }
            }
        }

        Texture2D texture = new(game.GraphicsDevice, outerDiameter, outerDiameter);
        texture.SetData(colors);

        return texture;
    }
}
