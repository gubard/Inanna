namespace Inanna.Enums;

public enum GrayscaleMode
{
    Luma, // Default (0.22 R + 0.72 G + 0.06 B)
    Luminance, // Linearized sRGB weights (0.2126 R + 0.7152 G + 0.0722 B)
    Lightness, // HSL: (Max + Min) / 2
    Average, // HSI: (R + G + B) / 3
    MaxValue, // HSV: Max(R, G, B)
}
