//=================================================================
// ModernControls.cs
//=================================================================
// VA2CST - modern controls
// Optional flat, rounded look for the controls that a skin cannot
// change with images: drop-down lists, number boxes, text boxes and
// frames of the main window.
//
// The look is used when the folder of the current skin contains the file
// "modern_controls.ini", or for all skins with the option "Modern controls"
// in Setup > Appearance. Otherwise, nothing changes.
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
    /// Modern look of a skin. Lists and boxes use the button of the skin, stretched.
    /// Any colour missing from the skin file is calculated from the skin background
    /// found behind the control.
    /// </summary>
    public class ModernStyle
    {
        public const string FILE_NAME = "modern_controls.ini";

        private readonly Dictionary<string, Color> _colors = new Dictionary<string, Color>(StringComparer.OrdinalIgnoreCase);
        private int _radius = 5;
        private bool _relief = false;
        private bool _useButton = true;
        private Bitmap _button = null;      // released button of the skin, used as the face of the lists and boxes
        private readonly Dictionary<int, int[]> _buttonFaces = new Dictionary<int, int[]>();    // key = height

        public int Radius { get { return _radius; } }

        /// <summary>true = raised key in a dark slot, like the buttons of the Black Matte skin; false = flat.</summary>
        public bool Relief { get { return _relief; } }

        // ordinary buttons of the main window, same size in Thetis (50 x 23) and without text in the picture
        private static readonly string[] BUTTONS = new string[] { "chkANF", "chkMUT", "chkBIN", "chkDisplayAVG", "radBand160", "radModeUSB" };
        private const float BUTTON_RATIO = 50f / 23f;

        /// <summary>Style with calculated colours and the button of the skin.</summary>
        public ModernStyle(string skinFolder)
        {
            foreach (string name in BUTTONS)
            {
                string file = Path.Combine(skinFolder, "Console", name + "-0.png");
                try
                {
                    if (!File.Exists(file)) continue;
                    using (Image image = Image.FromFile(file)) _button = new Bitmap(image);    // copy: the file stays free
                    return;
                }
                catch (Exception ex) { Debug.Print("ModernStyle: " + ex.Message); }
            }
        }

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
            ModernStyle style = new ModernStyle(skinFolder);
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
                else if (key.Equals("relief", StringComparison.OrdinalIgnoreCase))
                    style._relief = value == "1";
                else if (key.Equals("button", StringComparison.OrdinalIgnoreCase))
                    style._useButton = value != "0";
                else if (value.Length == 6 && int.TryParse(value, NumberStyles.AllowHexSpecifier, CultureInfo.InvariantCulture, out n))
                    style._colors[key] = Color.FromArgb(255, (n >> 16) & 0xff, (n >> 8) & 0xff, n & 0xff);
            }
            return style;
        }

        private static double luminance(Color c)
        {
            return c.R * 0.299 + c.G * 0.587 + c.B * 0.114;
        }

        // light skin = same effect, reversed
        private static bool isLight(Color c)
        {
            return luminance(c) > 128;
        }

        // on a medium grey skin, white text needs a face darker than the skin
        private static Color faceShift(Color c, int darkSkin, int mediumSkin)
        {
            double l = luminance(c);
            return shift(c, l > 55 && l <= 128 ? mediumSkin : darkSkin);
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

        public Color FaceTop(Color back) { return get("face_top", faceShift(back, 22, -34)); }
        public Color FaceBottom(Color back) { return get("face_bottom", faceShift(back, 8, -46)); }
        public Color Border(Color back) { return get("border", faceShift(back, 40, 24)); }
        public Color ListBack(Color back) { return get("list_back", faceShift(back, 12, -44)); }
        public Color ListBorder(Color back) { return get("list_border", shift(back, 50)); }
        public Color ListHover(Color back) { return get("list_hover", faceShift(back, 30, -24)); }
        public Color Text(Color back) { return get("text", isLight(back) ? Color.FromArgb(32, 32, 34) : Color.FromArgb(222, 222, 226)); }
        public Color Arrow(Color back) { return get("arrow", Mix(Text(back), back, 0.2f)); }
        public Color ListActive(Color back) { return get("list_active", Mix(ListBack(back), Arrow(back), 0.2f)); }

        public Color Selection(Color back) { return Mix(ListActive(back), Arrow(back), 0.25f); }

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

        // value at position t (0 to 1) between the points of a gradient: position, value, position, value...
        private static float gradient(float t, params float[] stops)
        {
            if (t <= stops[0]) return stops[1];
            for (int i = 2; i < stops.Length; i += 2)
                if (t <= stops[i])
                    return stops[i - 1] + (stops[i + 1] - stops[i - 1]) * (t - stops[i - 2]) / (stops[i] - stops[i - 2]);
            return stops[stops.Length - 1];
        }

        private static Color add(Color c, int amount)
        {
            return Color.FromArgb(Math.Min(255, c.R + amount), Math.Min(255, c.G + amount), Math.Min(255, c.B + amount));
        }

        // colours written in the settings file have priority over the button
        private bool hasButton { get { return _button != null && _useButton && !_colors.ContainsKey("face_top"); } }

        // the button at this height: lines of pixels, width = height * BUTTON_RATIO
        private int[] buttonFace(int h, out int width)
        {
            width = Math.Max(8, (int)Math.Round(h * BUTTON_RATIO));
            int[] face;
            if (_buttonFaces.TryGetValue(h, out face)) return face;

            face = new int[width * h];
            using (Bitmap bmp = new Bitmap(width, h, PixelFormat.Format32bppArgb))
            {
                using (Graphics g = Graphics.FromImage(bmp))
                using (ImageAttributes attributes = new ImageAttributes())
                {
                    g.InterpolationMode = System.Drawing.Drawing2D.InterpolationMode.HighQualityBicubic;
                    g.PixelOffsetMode = System.Drawing.Drawing2D.PixelOffsetMode.HighQuality;
                    g.CompositingMode = System.Drawing.Drawing2D.CompositingMode.SourceCopy;
                    attributes.SetWrapMode(System.Drawing.Drawing2D.WrapMode.TileFlipXY);   // clean edges
                    g.DrawImage(_button, new Rectangle(0, 0, width, h), 0, 0, _button.Width, _button.Height, GraphicsUnit.Pixel, attributes);
                }
                BitmapData data = bmp.LockBits(new Rectangle(0, 0, width, h), ImageLockMode.ReadOnly, PixelFormat.Format32bppArgb);
                try { Marshal.Copy(data.Scan0, face, 0, face.Length); }
                finally { bmp.UnlockBits(data); }
            }
            _buttonFaces[h] = face;
            return face;
        }

        // the two ends of the button keep their shape, only the middle is stretched
        private Color buttonPixel(int x, int y, int w, int h, Color old)
        {
            int width;
            int[] face = buttonFace(h, out width);
            int end = Math.Min(Math.Min(width / 2 - 1, w / 2), 14);
            float column = x < end ? x : x >= w - end ? width - (w - x)
                : end + (x - end) * (width - 2f * end - 1) / Math.Max(1, w - 2 * end - 1);
            int left = (int)column, right = Math.Min(left + 1, width - 1);
            Color a = Color.FromArgb(face[y * width + left]), b = Color.FromArgb(face[y * width + right]);
            Color c = Mix(a, b, column - left);
            return Mix(old, c, (a.A + (b.A - a.A) * (column - left)) / 255f);
        }

        /// <summary>Pixel of a closed list or of a number box, without text and arrows.</summary>
        public Color FacePixel(int x, int y, int w, int h, Color back, Color old)
        {
            if (_relief) return reliefPixel(x, y, w, h, back, old);
            if (hasButton) return buttonPixel(x, y, w, h, old);

            float d = RoundRectDistance(x, y, new RectangleF(1, 1, w - 2, h - 2), Math.Max(0, _radius - 1));
            Color c = Mix(old, Mix(FaceTop(back), FaceBottom(back), y / (h - 1f)), Fill(d));
            return Mix(c, Border(back), Line(d, 1.2f));
        }

        /// <summary>Frame around a group of controls: thin, round corners, more light at the bottom.</summary>
        public Color GroupPixel(int x, int y, int w, int h, int top, Color back, Color old)
        {
            float line = Line(RoundRectDistance(x, y, new RectangleF(0.5f, top + 0.5f, w - 1, h - top - 1), 6), 1);
            if (line <= 0) return old;
            float t = (y - top + 1f) / (h - top + 1);
            if (isLight(back)) return Mix(old, Color.FromArgb(96, 96, 100), line * gradient(t, 0, 0.25f, 1, 0.7f));
            return Mix(old, add(back, (int)gradient(t, 0, 32, 0.5f, 44, 1, 120)), line * gradient(t, 0, 0.55f, 0.5f, 0.5f, 1, 0.8f));
        }

        /// <summary>Display sunk into the skin (VFO, meter): inside = its background colour.</summary>
        public Color DisplayPixel(int x, int y, int w, int h, Color inside, Color back, Color old)
        {
            float d = RoundRectDistance(x, y, new RectangleF(1, 1, w - 2, h - 2), 4);
            Color lip = isLight(back) ? Color.FromArgb(70, 72, 78) : Color.FromArgb(120, 123, 130);
            return Mix(Mix(old, inside, Fill(d)), lip, Line(d, 1.1f) * gradient((y + 0.5f) / h, 0, 0.02f, 0.5f, 0.15f, 1, 0.55f));
        }

        /// <summary>Colour in the middle of the face.</summary>
        public Color FaceColor(Color back)
        {
            if (!_relief && hasButton) return buttonPixel(50, 10, 100, 21, back);
            return _relief ? add(back, 15) : Mix(FaceTop(back), FaceBottom(back), 0.5f);
        }

        /// <summary>
        /// Pixel of a released key, same recipe as the buttons of the Black Matte skin:
        /// dark slot, light on its lower lip, face getting darker to the bottom, light on the upper edge.
        /// back = skin colour behind the control, old = picture of the skin at this pixel.
        /// </summary>
        private static Color reliefPixel(int x, int y, int w, int h, Color back, Color old)
        {
            float shade = isLight(back) ? 0.35f : 1;  // softer shadows on a light skin
            Color grey = Color.FromArgb(140, 140, 144), lip = Color.FromArgb(120, 123, 130), edge = Color.FromArgb(98, 98, 101);

            // slot and its lower lip
            float d = RoundRectDistance(x, y, new RectangleF(0.5f, 0.5f, w - 1, h - 1), 4);
            Color c = Mix(old, Mix(back, Color.Black, 0.6f * shade), Fill(d));
            c = Mix(c, lip, Line(d, 1) * gradient((y + 0.5f) / h, 0.6f, 0, 1, 0.28f));

            // face of the key
            float t = (y - 1.5f) / (h - 4);
            Color face = Mix(add(back, 19), add(back, 11), Math.Max(0, Math.Min(1, t)));
            face = Mix(face, grey, gradient(t, 0, 0.169f, 0.3f, 0.078f, 0.55f, 0));
            face = Mix(face, Color.Black, gradient(t, 0.55f, 0, 1, 0.494f) * shade);
            float side = Math.Min(x - 1.5f, w - 2.5f - x);
            face = Mix(face, Color.Black, gradient(side / 7, 0, 0.39f, 1, 0) * shade);
            c = Mix(c, face, Fill(RoundRectDistance(x, y, new RectangleF(2, 2, w - 4, h - 4), 3)));

            // edge of the key: light at the top, shadow at the bottom
            float line = Line(RoundRectDistance(x, y, new RectangleF(2.5f, 2.5f, w - 5, h - 5), 2.6f), 1);
            Color tone = Mix(Color.Black, edge, gradient(t, 0, 1, 0.35f, 0.63f, 1, 0));
            return Mix(c, tone, line * gradient(t, 0, 0.55f, 0.35f, 0.2f, 1, 0.4f * shade));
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
        [StructLayout(LayoutKind.Sequential)]
        private struct PAINTSTRUCT
        {
            public IntPtr hdc;
            public int fErase;
            public int left, top, right, bottom;
            public int fRestore;
            public int fIncUpdate;
            [MarshalAs(UnmanagedType.ByValArray, SizeConst = 32)] public byte[] rgbReserved;
        }

        [DllImport("user32.dll")] private static extern IntPtr BeginPaint(IntPtr hWnd, ref PAINTSTRUCT ps);
        [DllImport("user32.dll")] private static extern bool EndPaint(IntPtr hWnd, ref PAINTSTRUCT ps);

        /// <summary>Answers WM_PAINT with our own drawing instead of the one of Windows.</summary>
        public static void PaintWindow(ref Message m, Action<Graphics> draw)
        {
            PAINTSTRUCT ps = new PAINTSTRUCT();
            IntPtr hdc = BeginPaint(m.HWnd, ref ps);
            try
            {
                if (hdc != IntPtr.Zero)
                    using (Graphics g = Graphics.FromHdc(hdc)) draw(g);
            }
            finally { EndPaint(m.HWnd, ref ps); }
            m.Result = IntPtr.Zero;
        }

        private const TextFormatFlags EDIT_TEXT = TextFormatFlags.Left | TextFormatFlags.Top | TextFormatFlags.SingleLine | TextFormatFlags.NoPrefix | TextFormatFlags.NoPadding;
        private const int EM_GETSEL = 0x00B0;
        private const int EM_POSFROMCHAR = 0x00D6;

        [DllImport("user32.dll")] private static extern IntPtr SendMessage(IntPtr hWnd, int msg, IntPtr wParam, IntPtr lParam);

        private static Point charPosition(Control edit, int index)
        {
            int pos = (int)SendMessage(edit.Handle, EM_POSFROMCHAR, (IntPtr)index, IntPtr.Zero);
            return new Point((short)(pos & 0xffff), (short)((pos >> 16) & 0xffff));
        }

        /// <summary>
        /// Draws the text of a one line text box exactly where Windows puts it, so the cursor and
        /// the mouse still match. origin = position of its client area in the picture.
        /// centered = in the middle of the height, for the boxes with a border.
        /// </summary>
        public static void DrawEditText(Graphics g, Control edit, Point origin, Color color, Color selection, bool centered = false)
        {
            string s = edit.Text;
            if (s.Length == 0) return;

            // Windows does not always give the vertical position (it can be 0 even if the text is lower)
            Point p = charPosition(edit, 0);
            if (centered) origin.Y += (edit.ClientSize.Height - edit.Font.Height) / 2 - p.Y;

            TextRenderer.DrawText(g, s, edit.Font, new Point(origin.X + p.X, origin.Y + p.Y), color, EDIT_TEXT);

            if (!edit.Focused) return;
            int sel = (int)SendMessage(edit.Handle, EM_GETSEL, IntPtr.Zero, IntPtr.Zero);
            int start = Math.Min(sel & 0xffff, s.Length), end = Math.Min((sel >> 16) & 0xffff, s.Length);
            if (end <= start) return;

            string selected = s.Substring(start, end - start);
            p = charPosition(edit, start);
            Size size = TextRenderer.MeasureText(g, selected, edit.Font, new Size(int.MaxValue, int.MaxValue), EDIT_TEXT);
            Rectangle box = new Rectangle(origin.X + p.X, origin.Y + p.Y, size.Width, size.Height);
            using (Brush b = new SolidBrush(selection)) g.FillRectangle(b, box);
            TextRenderer.DrawText(g, selected, edit.Font, box.Location, color, EDIT_TEXT);
        }

        /// <summary>Messages after which a text box draws its text by itself, without WM_PAINT.</summary>
        public static bool EditDrawsText(ref Message m)
        {
            switch (m.Msg)
            {
                case 0x0200:    // WM_MOUSEMOVE, selecting with the left button
                    return ((long)m.WParam & 1) != 0;
                case 0x0007: case 0x0008:               // WM_SETFOCUS, WM_KILLFOCUS
                case 0x000A: case 0x000C: case 0x0030:  // WM_ENABLE, WM_SETTEXT, WM_SETFONT
                case 0x0100: case 0x0102: case 0x0113:  // WM_KEYDOWN, WM_CHAR, WM_TIMER
                case 0x0201: case 0x0203:               // WM_LBUTTONDOWN, WM_LBUTTONDBLCLK
                case 0x0300: case 0x0302: case 0x0303: case 0x0304: // WM_CUT, WM_PASTE, WM_CLEAR, WM_UNDO
                case 0x00B1: case 0x00C2:               // EM_SETSEL, EM_REPLACESEL
                    return true;
            }
            return false;
        }

        /// <summary>
        /// Call after a skin is loaded. Turns the modern look on or off for the
        /// controls of this form, depending on the skin.
        /// allSkins = also for the skins without settings file, with calculated colours.
        /// </summary>
        public static void Apply(Form form, string skinFolder, bool allSkins)
        {
            ModernStyle style = ModernStyle.Load(skinFolder);
            if (style == null && allSkins) style = new ModernStyle(skinFolder);
            apply(form, style);
        }

        private static void apply(Control parent, ModernStyle style)
        {
            // copy: the order of the controls can change below
            Control[] controls = new Control[parent.Controls.Count];
            parent.Controls.CopyTo(controls, 0);
            foreach (Control c in controls)
            {
                ComboBoxTS combo = c as ComboBoxTS;
                NumericUpDownTS number = c as NumericUpDownTS;
                if (combo != null)
                    combo.ModernStyle = style;
                else if (number != null)
                    number.ModernStyle = style;
                else if (ModernFrame.Supports(c))
                    ModernFrame.Apply(c, style);
                else
                {
                    GroupBoxTS group = c as GroupBoxTS;
                    if (group != null) group.ModernStyle = style;
                    apply(c, style);
                }
            }
        }
    }

    /// <summary>
    /// Border of the text boxes and of the meters. Two looks:
    /// 3D border (VFO, band, meter) = display sunk into the skin, Thetis still draws the inside;
    /// thin border (tune step, memory, band stack) = same face as the lists.
    /// </summary>
    public class ModernFrame : NativeWindow
    {
        private const int WM_PAINT = 0x000F;
        private const int WM_ERASEBKGND = 0x0014;
        private const int WM_NCPAINT = 0x0085;
        private const int WM_PRINTCLIENT = 0x0318;

        [DllImport("user32.dll")] private static extern IntPtr GetWindowDC(IntPtr hWnd);
        [DllImport("user32.dll")] private static extern int ReleaseDC(IntPtr hWnd, IntPtr hdc);
        [DllImport("user32.dll")] private static extern bool SetWindowPos(IntPtr hWnd, IntPtr after, int x, int y, int w, int h, int flags);

        // gives access to InvokePaintBackground
        private class BackgroundPainter : Control
        {
            public void Draw(Control c, PaintEventArgs e) { InvokePaintBackground(c, e); }
        }

        private static readonly BackgroundPainter _painter = new BackgroundPainter();
        private static readonly Dictionary<Control, ModernFrame> _frames = new Dictionary<Control, ModernFrame>();

        private readonly Control _control;
        private readonly bool _display;
        private ModernStyle _style;
        private int _zOrder = -1;

        private static BorderStyle borderOf(Control c)
        {
            TextBoxTS text = c as TextBoxTS;
            if (text != null && !text.Multiline) return text.BorderStyle;
            PictureBox picture = c as PictureBox;
            if (picture != null && picture.BorderStyle == BorderStyle.Fixed3D) return BorderStyle.Fixed3D;
            return BorderStyle.None;
        }

        public static bool Supports(Control c) { return borderOf(c) != BorderStyle.None; }

        /// <summary>style = null: back to the border of Windows.</summary>
        public static void Apply(Control c, ModernStyle style)
        {
            ModernFrame frame;
            _frames.TryGetValue(c, out frame);
            if (style == null)
            {
                if (frame == null) return;
                frame.detach();
                _frames.Remove(c);
            }
            else if (frame == null)
                _frames[c] = frame = new ModernFrame(c, style);
            else
                frame._style = style;
            frame.redrawAll();
        }

        private ModernFrame(Control c, ModernStyle style)
        {
            _control = c;
            _style = style;
            _display = borderOf(c) == BorderStyle.Fixed3D;
            c.HandleCreated += handleCreated;
            c.BackColorChanged += backColorChanged;
            if (!_display && c.Parent != null)
            {
                // a label beside the box can cover its right border
                _zOrder = c.Parent.Controls.GetChildIndex(c);
                c.BringToFront();
            }
            if (c.IsHandleCreated) AssignHandle(c.Handle);
        }

        private void detach()
        {
            _style = null;
            _control.HandleCreated -= handleCreated;
            _control.BackColorChanged -= backColorChanged;
            if (_zOrder >= 0 && _control.Parent != null) _control.Parent.Controls.SetChildIndex(_control, _zOrder);
            ReleaseHandle();
        }

        private void handleCreated(object sender, EventArgs e)
        {
            ReleaseHandle();
            AssignHandle(_control.Handle);
        }

        private void backColorChanged(object sender, EventArgs e) { redrawAll(); }

        private void redrawAll()
        {
            if (!_control.IsHandleCreated) return;
            // SWP_NOSIZE | SWP_NOMOVE | SWP_NOZORDER | SWP_NOACTIVATE | SWP_FRAMECHANGED: draws the border again
            SetWindowPos(_control.Handle, IntPtr.Zero, 0, 0, 0, 0, 0x0037);
            _control.Invalidate();
        }

        protected override void WndProc(ref Message m)
        {
            if (_style == null)
            {
                base.WndProc(ref m);
                return;
            }

            switch (m.Msg)
            {
                case WM_NCPAINT:
                    IntPtr hdc = GetWindowDC(m.HWnd);
                    if (hdc != IntPtr.Zero)
                    {
                        try
                        {
                            using (Graphics g = Graphics.FromHdc(hdc)) drawBorder(g);
                        }
                        finally { ReleaseDC(m.HWnd, hdc); }
                    }
                    m.Result = IntPtr.Zero;
                    return;
                case WM_ERASEBKGND:
                    if (_display) break;
                    m.Result = (IntPtr)1;
                    return;
                case WM_PAINT:
                    if (_display) break;
                    ModernControls.PaintWindow(ref m, drawClient);
                    return;
                case WM_PRINTCLIENT:
                    if (_display) break;
                    using (Graphics g = Graphics.FromHdc(m.WParam)) drawClient(g);
                    m.Result = IntPtr.Zero;
                    return;
            }

            base.WndProc(ref m);

            if (!_display && ModernControls.EditDrawsText(ref m) && _control.IsHandleCreated)
            {
                _control.Invalidate();
                _control.Update();
            }
        }

        // width of the border on one side
        private int border { get { return Math.Max(0, (_control.Width - _control.ClientSize.Width) / 2); } }

        private Bitmap draw(bool withText)
        {
            int w = _control.Width, h = _control.Height;
            Bitmap bmp = new Bitmap(w, h, PixelFormat.Format32bppRgb);
            using (Graphics g = Graphics.FromImage(bmp))
            {
                // the corners show the real skin behind the control, picture included
                Color back = Color.Black;
                if (_control.Parent != null)
                {
                    g.TranslateTransform(-_control.Left, -_control.Top);
                    using (PaintEventArgs pe = new PaintEventArgs(g, _control.Bounds)) _painter.Draw(_control.Parent, pe);
                    g.ResetTransform();
                    back = bmp.GetPixel(0, h / 2);
                }

                if (_display)
                {
                    Color inside = _control.BackColor;
                    ModernStyle.Paint(bmp, delegate (int x, int y, Color old) { return _style.DisplayPixel(x, y, w, h, inside, back, old); });
                }
                else
                {
                    ModernStyle.Paint(bmp, delegate (int x, int y, Color old) { return _style.FacePixel(x, y, w, h, back, old); });
                    if (withText)
                    {
                        Color face = _style.FaceColor(back), text = _style.ReadableText(_control.ForeColor, face);
                        if (!_control.Enabled) text = ModernStyle.Mix(text, face, 0.6f);
                        ModernControls.DrawEditText(g, _control, new Point(border, border), text, _style.Selection(back), true);
                    }
                }
            }
            return bmp;
        }

        private void drawBorder(Graphics g)
        {
            int w = _control.Width, h = _control.Height, b = border;
            if (b == 0 || w <= 2 * b || h <= 2 * b) return;
            using (Bitmap bmp = draw(false))
                foreach (Rectangle r in new Rectangle[] { new Rectangle(0, 0, w, b), new Rectangle(0, h - b, w, b), new Rectangle(0, b, b, h - 2 * b), new Rectangle(w - b, b, b, h - 2 * b) })
                    g.DrawImage(bmp, r, r, GraphicsUnit.Pixel);
        }

        private void drawClient(Graphics g)
        {
            Size size = _control.ClientSize;
            if (size.Width <= 0 || size.Height <= 0) return;
            using (Bitmap bmp = draw(true))
                g.DrawImage(bmp, new Rectangle(Point.Empty, size), new Rectangle(new Point(border, border), size), GraphicsUnit.Pixel);
        }
    }
}
