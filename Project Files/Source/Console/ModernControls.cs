//=================================================================
// ModernControls.cs
//=================================================================
// VA2CST - modern controls
// Optional flat, rounded look for the controls that a skin cannot
// change with images. Step A: drop-down lists of the main window.
//
// The look is used only when the folder of the current skin contains
// the file "modern_controls.ini". Without that file, nothing changes.
//
// Copyright (C) 2027 Claude Perreault, VA2CST
//
// This program is free software; you can redistribute it and/or
// modify it under the terms of the GNU General Public License
// as published by the Free Software Foundation; either version 2
// of the License, or (at your option) any later version.
//
// This program is distributed in the hope that it will be useful,
// but WITHOUT ANY WARRANTY; without even the implied warranty of
// MERCHANTABILITY or FITNESS FOR A PARTICULAR PURPOSE.  See the
// GNU General Public License for more details.
//=================================================================

using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Drawing;
using System.Drawing.Imaging;
using System.Globalization;
using System.IO;
using System.Runtime.InteropServices;
using System.Windows.Forms;

namespace Thetis
{
    /// <summary>
    /// Colours of the modern look. Any colour missing from the skin file is
    /// calculated from the skin background found behind the control.
    /// </summary>
    public class ModernStyle
    {
        public const string FILE_NAME = "modern_controls.ini";

        private readonly Dictionary<string, Color> _colors = new Dictionary<string, Color>(StringComparer.OrdinalIgnoreCase);
        private int _radius = 5;

        public int Radius { get { return _radius; } }

        /// <summary>Returns null when the skin does not ask for the modern look.</summary>
        public static ModernStyle Load(string skinFolder)
        {
            string file = Path.Combine(skinFolder, FILE_NAME);
            string[] lines;
            try
            {
                if (!File.Exists(file)) return null;
                lines = File.ReadAllLines(file);
            }
            catch (Exception ex)
            {
                Debug.Print("ModernStyle: " + ex.Message);
                return null;
            }

            // "name = value", ';' starts a comment, unknown or invalid lines are ignored
            ModernStyle style = new ModernStyle();
            foreach (string raw in lines)
            {
                string line = raw;
                int comment = line.IndexOf(';');
                if (comment >= 0) line = line.Substring(0, comment);

                int equal = line.IndexOf('=');
                if (equal < 0) continue;

                string key = line.Substring(0, equal).Trim();
                string value = line.Substring(equal + 1).Trim().TrimStart('#');
                int n;

                if (key.Equals("radius", StringComparison.OrdinalIgnoreCase))
                {
                    if (int.TryParse(value, NumberStyles.None, CultureInfo.InvariantCulture, out n))
                        style._radius = Math.Min(n, 10);
                }
                else if (value.Length == 6 && int.TryParse(value, NumberStyles.AllowHexSpecifier, CultureInfo.InvariantCulture, out n))
                    style._colors[key] = Color.FromArgb(255, (n >> 16) & 0xff, (n >> 8) & 0xff, n & 0xff);
            }
            return style;
        }

        // light skin = same effect, reversed
        private static bool isLight(Color c)
        {
            return c.R * 0.299 + c.G * 0.587 + c.B * 0.114 > 128;
        }

        private static Color shift(Color c, int amount)
        {
            if (isLight(c)) amount = -amount;
            return Color.FromArgb(
                Math.Max(0, Math.Min(255, c.R + amount)),
                Math.Max(0, Math.Min(255, c.G + amount)),
                Math.Max(0, Math.Min(255, c.B + amount)));
        }

        public static Color Mix(Color a, Color b, float amountOfB)
        {
            return Color.FromArgb(
                (int)(a.R + (b.R - a.R) * amountOfB),
                (int)(a.G + (b.G - a.G) * amountOfB),
                (int)(a.B + (b.B - a.B) * amountOfB));
        }

        private Color get(string key, Color calculated)
        {
            Color c;
            return _colors.TryGetValue(key, out c) ? c : calculated;
        }

        public Color FaceTop(Color back) { return get("face_top", shift(back, 22)); }
        public Color FaceBottom(Color back) { return get("face_bottom", shift(back, 8)); }
        public Color Border(Color back) { return get("border", shift(back, 40)); }
        public Color ListBack(Color back) { return get("list_back", shift(back, 12)); }
        public Color ListBorder(Color back) { return get("list_border", shift(back, 50)); }
        public Color ListHover(Color back) { return get("list_hover", shift(back, 30)); }
        public Color Text(Color back) { return get("text", isLight(back) ? Color.FromArgb(32, 32, 34) : Color.FromArgb(222, 222, 226)); }
        public Color Arrow(Color back) { return get("arrow", Mix(Text(back), back, 0.2f)); }
        public Color ListActive(Color back) { return get("list_active", Mix(ListBack(back), Arrow(back), 0.2f)); }

        /// <summary>Keeps the text colour chosen by Thetis, unless it cannot be read on this skin.</summary>
        public Color ReadableText(Color wanted, Color back)
        {
            return Math.Abs(wanted.GetBrightness() - back.GetBrightness()) < 0.25f ? Text(back) : wanted;
        }

        // The shapes are calculated pixel by pixel instead of using the GDI+ paths:
        // the four corners are then identical, smooth, and the same on every computer.

        public delegate Color PixelFunc(int x, int y, Color old);

        public static void Paint(Bitmap bmp, PixelFunc func)
        {
            int w = bmp.Width, h = bmp.Height;
            int[] pixels = new int[w * h];
            BitmapData data = bmp.LockBits(new Rectangle(0, 0, w, h), ImageLockMode.ReadWrite, PixelFormat.Format32bppRgb);
            try
            {
                // 32 bits per pixel: no padding at the end of the lines
                Marshal.Copy(data.Scan0, pixels, 0, pixels.Length);
                for (int y = 0; y < h; y++)
                    for (int x = 0; x < w; x++)
                        pixels[y * w + x] = func(x, y, Color.FromArgb(pixels[y * w + x] | unchecked((int)0xff000000))).ToArgb();
                Marshal.Copy(pixels, 0, data.Scan0, pixels.Length);
            }
            finally { bmp.UnlockBits(data); }
        }

        /// <summary>Distance from the centre of pixel (x, y) to the edge of a rounded rectangle, negative inside.</summary>
        public static float RoundRectDistance(int x, int y, RectangleF r, float radius)
        {
            radius = Math.Min(radius, Math.Min(r.Width, r.Height) / 2);
            float dx = Math.Abs(x + 0.5f - (r.X + r.Width / 2)) - r.Width / 2 + radius;
            float dy = Math.Abs(y + 0.5f - (r.Y + r.Height / 2)) - r.Height / 2 + radius;
            float ox = Math.Max(dx, 0), oy = Math.Max(dy, 0);
            return (float)Math.Sqrt(ox * ox + oy * oy) + Math.Min(Math.Max(dx, dy), 0) - radius;
        }

        /// <summary>Distance from the centre of pixel (x, y) to a "v" whose tip is at (tipX, tipY).</summary>
        public static float ArrowDistance(int x, int y, float tipX, float tipY, float size)
        {
            float px = Math.Abs(x + 0.5f - tipX), py = tipY - (y + 0.5f);
            float t = Math.Max(0, Math.Min(size, (px + py) / 2));
            return (float)Math.Sqrt((px - t) * (px - t) + (py - t) * (py - t));
        }

        /// <summary>Part of the pixel covered by a shape, 0 to 1.</summary>
        public static float Fill(float distance) { return Math.Max(0, Math.Min(1, 0.5f - distance)); }
        public static float Line(float distance, float width)
        {
            distance = Math.Abs(distance);
            return Math.Max(0, Math.Min(distance + 0.5f, width / 2) - Math.Max(distance - 0.5f, -width / 2));
        }
    }

    public static class ModernControls
    {
        /// <summary>
        /// Call after a skin is loaded. Turns the modern look on or off for the
        /// controls of this form, depending on the skin.
        /// </summary>
        public static void Apply(Form form, string skinFolder)
        {
            apply(form, ModernStyle.Load(skinFolder));
        }

        private static void apply(Control parent, ModernStyle style)
        {
            foreach (Control c in parent.Controls)
            {
                ComboBoxTS combo = c as ComboBoxTS;
                if (combo != null)
                    combo.ModernStyle = style;
                else
                    apply(c, style);
            }
        }
    }
}
