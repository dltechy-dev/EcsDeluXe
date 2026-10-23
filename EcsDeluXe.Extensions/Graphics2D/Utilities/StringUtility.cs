using EcsDeluXe.Entities;
using EcsDeluXe.Extensions.Graphics2D.Components;
using EcsDeluXe.Scenes;
using FontStashSharp;
using Microsoft.Xna.Framework;
using System;
using System.Text;

namespace EcsDeluXe.Extensions.Graphics2D.Utilities;

public static class StringUtility
{
    public static float MeasureStringX(SpriteFontBase font, string text)
    {
        return font.MeasureString(text).X;
    }

    public static float MeasureStringY(SpriteFontBase font, string text)
    {
        int lineCount = 1;
        ReadOnlySpan<char> textSpan = text.AsSpan();
        for (int characterIndex = 0; characterIndex < textSpan.Length; characterIndex++)
        {
            if (textSpan[characterIndex] == '\n')
            {
                lineCount++;
            }
        }

        return font.LineHeight * lineCount;
    }

    public static Vector2 MeasureString(SpriteFontBase font, string text)
    {
        return new Vector2(MeasureStringX(font, text), MeasureStringY(font, text));
    }

    public static ReadOnlySpan<char> GetUpTo(ReadOnlySpan<char> textSpan, char delimiter, int startIndex)
    {
        if (startIndex > textSpan.Length)
        {
            return "";
        }

        for (int endIndex = startIndex; endIndex < textSpan.Length; endIndex++)
        {
            if (textSpan[endIndex] == delimiter)
            {
                return textSpan[startIndex..endIndex];
            }
        }

        return textSpan[startIndex..];
    }

    public static string WrapText(SpriteFontBase font, string text, float maxWidth)
    {
        StringBuilder stringBuilder = new();

        float spaceWidth = MeasureStringX(font, " ");

        int lineStartIndex = 0;
        ReadOnlySpan<char> textSpan = text.AsSpan();
        while (lineStartIndex < textSpan.Length)
        {
            ReadOnlySpan<char> lineSpan = GetUpTo(textSpan, '\n', lineStartIndex);
            lineStartIndex += lineSpan.Length + 1;

            stringBuilder.Append('\n');

            if (lineSpan.Length == 0)
            {
                continue;
            }

            int wordStartIndex = 0;

            ReadOnlySpan<char> wordSpan = GetUpTo(lineSpan, ' ', wordStartIndex);
            wordStartIndex += wordSpan.Length + 1;

            string word = wordSpan.ToString();

            float lineWidth = MeasureStringX(font, word);
            stringBuilder.Append(word);

            while (wordStartIndex < lineSpan.Length)
            {
                wordSpan = GetUpTo(lineSpan, ' ', wordStartIndex);
                wordStartIndex += wordSpan.Length + 1;

                word = wordSpan.ToString();

                float wordWidth = MeasureStringX(font, word);

                if (lineWidth + spaceWidth + wordWidth <= maxWidth)
                {
                    stringBuilder.Append(' ');
                    stringBuilder.Append(word);

                    lineWidth += spaceWidth + wordWidth;
                }
                else
                {
                    stringBuilder.Append('\n');
                    stringBuilder.Append(word);

                    lineWidth = wordWidth;
                }
            }
        }

        stringBuilder.Remove(0, 1);

        return stringBuilder.ToString();
    }

    public static ref DrawableText2DComponent ResolveDrawableText(EcsScene scene, Entity entity)
    {
        ref var drawableText2D = ref scene.EntityManager.GetComponent<DrawableText2DComponent>(entity);

        if (!drawableText2D.IsDirty)
        {
            return ref drawableText2D;
        }

        drawableText2D.IsDirty = false;
        drawableText2D.Lines.Clear();

        if (drawableText2D.Font == null)
        {
            return ref drawableText2D;
        }

        float offsetXMultiplier;
        switch (drawableText2D.TextAlignment)
        {
            case DrawableText2DComponent.HorizontalAlignment.Center:
                offsetXMultiplier = 0.5f;
                break;
            case DrawableText2DComponent.HorizontalAlignment.Right:
                offsetXMultiplier = 1f;
                break;
            default:
                drawableText2D.Lines.Add((drawableText2D.Text, Vector2.Zero));
                return ref drawableText2D;
        }

        float textWidth = MeasureStringX(drawableText2D.Font, drawableText2D.Text);

        int lineIndex = 0;
        int lineStartIndex = 0;
        ReadOnlySpan<char> textSpan = drawableText2D.Text.AsSpan();
        while (lineStartIndex < textSpan.Length)
        {
            ReadOnlySpan<char> lineSpan = GetUpTo(textSpan, '\n', lineStartIndex);
            lineStartIndex += lineSpan.Length + 1;

            string line = lineSpan.ToString();

            float lineWidth = MeasureStringX(drawableText2D.Font, line);
            float lineOffsetX = (textWidth - lineWidth) * offsetXMultiplier;

            Vector2 positionOffset = new Vector2(lineOffsetX, drawableText2D.Font.LineHeight * lineIndex);

            drawableText2D.Lines.Add((line, positionOffset));

            lineIndex++;
        }

        return ref drawableText2D;
    }
}
