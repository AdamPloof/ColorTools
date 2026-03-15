using System;

namespace ColorTools.Colors;

/// <summary>
/// Represents a color using hue, saturation, and value components.
/// </summary>
public class Hsv : IColor {
    private double _hue;
    private double _saturation;
    private double _value;

    /// <summary>
    /// Initializes a new HSV color.
    /// </summary>
    public Hsv() {}

    /// <summary>
    /// Initializes a new HSV color from an RGB color.
    /// </summary>
    /// <param name="rgb">The RGB color to convert.</param>
    public Hsv(Rgb rgb) {
        double r = rgb.Red / 255.0;
        double g = rgb.Green / 255.0;
        double b = rgb.Blue / 255.0;
        List<double> components = new List<double>() {r, g, b};
        double max = components.Max();
        double min = components.Min();
        double delta = max - min;

        if (max == 0) {
            // Normalize to "true" black for consistency
            // the is because max color channel of 0 translates to
            // a value of 0, which is black
            Hue = 0;
            Saturation = 0;
            Value = 0;

            return;
        }

        double h;
        if (delta == 0) {
            h = 0;
        } else if (max == r) {
            h = 60 * (((g - b) / delta) % 6);
        } else if (max == g) {
            h = 60 * (((b - r) / delta) + 2);
        } else {
            h = 60 * (((r - g) / delta) + 4);
        }

        // Ensure hue is positive
        if (h < 0) {
            h += 360;
        }

        double s;
        if (max == 0) {
            s = 0;
        } else {
            s = delta / max;
        }

        double v = max;

        Hue = h;
        Saturation = s;
        Value = v;
    }

    /// <summary>
    /// Gets or sets the hue component, from 0 to 360.
    /// </summary>
    public double Hue {
        get => _hue;
        set {
            if (value > 360 || value < 0) {
                throw new ArgumentException($"Hue must be between 0 and 360 got: {value}");
            }
        
            _hue = value;
        }
    }

    /// <summary>
    /// Gets or sets the saturation component, from 0 to 1.
    /// </summary>
    public double Saturation {
        get => _saturation;
        set {
            if (value > 1 || value < 0) {
                throw new ArgumentException($"Saturation must be between 0 and 1 got: {value}");
            }
        
            _saturation = value;
        }
    }

    /// <summary>
    /// Gets or sets the value component, from 0 to 1.
    /// </summary>
    public double Value {
        get => _value;
        set {
            if (value > 1 || value < 0) {
                throw new ArgumentException($"Value must be between 0 and 1 got: {value}");
            }
        
            _value = value;
        }
    }

    /// <summary>
    /// Returns the color formatted as an HSV tuple.
    /// </summary>
    /// <returns>The color in <c>(h, s, v)</c> format.</returns>
    public override string ToString() {
        return $"({_hue}, {_saturation}, {_value})";
    }

    /// <summary>
    /// Converts the color to a hexadecimal RGB string.
    /// </summary>
    /// <returns>The color in <c>#RRGGBB</c> format.</returns>
    public string ToHex() {
        Rgb rgb = new Rgb(this);
        return rgb.ToHex();
    }
}
