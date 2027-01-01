//=================================================================
// ModernControls.cs
//=================================================================
// VA2CST - modern controls
// Optional flat, rounded look for the controls that a skin cannot
// change with images: drop-down lists, number boxes, text boxes and
// frames of the main window.
//
// Option "Modern controls" in Setup > Appearance. When it is off,
// nothing changes. Nothing to add to the skins: the lists and the
// boxes use the picture of an ordinary button of the skin.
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
using System.IO;
using System.Runtime.InteropServices;
using System.Windows.Forms;

namespace Thetis
{
    /// <summary>
    /// Modern look of a skin. Lists and boxes use the button of the skin, stretched.
    /// The other colours are calculated from the skin background found behind the control.
    /// </summary>
    public class ModernStyle
    {
        private Bitmap _button = null;      // released button of the skin, used as the face of the lists and boxes
        private Color _led = Color.Empty;   // light of the button when it is on, empty if there is none
        private readonly Dictionary<int, int[]> _buttonFaces = new Dictionary<int, int[]>();    // key = height

        /// <summary>Round corners of the open list and of the boxes without button picture, in pixels.</summary>
        public int Radius { get { return 5; } }

        // ordinary buttons of the main window, same size in Thetis (50 x 23) and without text in the picture
        private static readonly string[] BUTTONS = new string[] { "chkANF", "chkMUT", "chkBIN", "chkDisplayAVG", "radBand160", "radModeUSB" };
        private const float BUTTON_RATIO = 50f / 23f;

        public ModernStyle(string skinFolder)
        {
            foreach (string name in BUTTONS)
            {
                _button = loadPicture(Path.Combine(skinFolder, "Console", name + "-0.png"));
                if (_button == null) continue;
                using (Bitmap on = loadPicture(Path.Combine(skinFolder, "Console", name + "-1.png")))
                    if (on != null) _led = findLed(on);
                return;
            }
        }

        private static Bitmap loadPicture(string file)
        {
            try
            {
                if (!File.Exists(file)) return null;
                using (Image image = Image.FromFile(file)) return new Bitmap(image);    // copy: the file stays free
            }
            catch (Exception ex)
            {
                Debug.Print("ModernStyle: " + ex.Message);
                return null;
            }
        }

        // brightest pixel of the lower half, in the middle of the button
        private static Color findLed(Bitmap on)
        {
            int x = on.Width / 2, led = on.Height / 2;
            for (int y = led; y < on.Height; y++)
                if (luminance(on.GetPixel(x, y)) > luminance(on.GetPixel(x, led))) led = y;

            Color c = on.GetPixel(x, led);
            if (c.A < 200 || luminance(c) < 130) return Color.Empty;

            // a white LED gets the colour of the glow just under it
            int below = led;
            while (below < on.Height - 1 && luminance(on.GetPixel(x, below)) > luminance(c) - 20) below++;
            Color glow = on.GetPixel(x, below);
            return luminance(glow) > 100 ? Mix(c, glow, 0.35f) : Color.FromArgb(255, c.R, c.G, c.B);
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

        private static Color faceTop(Color back) { return faceShift(back, 22, -34); }
        private static Color faceBottom(Color back) { return faceShift(back, 8, -46); }
        public Color ListBack(Color back) { return faceShift(back, 12, -44); }
        public Color ListBorder(Color back) { return shift(back, 50); }
        public Color ListHover(Color back) { return faceShift(back, 30, -24); }
        public Color Text(Color back) { return isLight(back) ? Color.FromArgb(32, 32, 34) : Color.FromArgb(222, 222, 226); }
        public Color Selection(Color back) { return Mix(ListActive(back), Arrow(back), 0.25f); }

        /// <summary>Colour of the LED of the skin, or grey.</summary>
        public Color Arrow(Color back)
        {
            if (!_led.IsEmpty && !isLight(back)) return _led;
            return Mix(Text(back), back, 0.2f);
        }

        /// <summary>Chosen line of the open list: dark tint of the arrow colour.</summary>
        public Color ListActive(Color back)
        {
            Color arrow = Arrow(back);
            int min = Math.Min(arrow.R, Math.Min(arrow.G, arrow.B)), max = Math.Max(arrow.R, Math.Max(arrow.G, arrow.B));
            if (max - min < 40) return Mix(ListBack(back), arrow, 0.2f);
            min = min * 7 / 10;     // less white, more colour
            return Mix(ListBack(back), Color.FromArgb(arrow.R - min, arrow.G - min, arrow.B - min), 0.45f);
        }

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
            int left = x, right = x;
            float part = 0;
            if (x >= w - end) left = right = width - (w - x);
            else if (x >= end)
            {
                // from one end to the other, without the LED in the middle of the button
                left = end - 1;
                right = width - end;
                part = (x - end + 1f) / (w - 2 * end + 1);
            }
            Color a = Color.FromArgb(face[y * width + left]), b = Color.FromArgb(face[y * width + right]);
            return Mix(old, Mix(a, b, part), (a.A + (b.A - a.A) * part) / 255f);
        }

        /// <summary>Pixel of a closed list or of a number box, without text and arrows.</summary>
        public Color FacePixel(int x, int y, int w, int h, Color back, Color old)
        {
            if (_button != null) return buttonPixel(x, y, w, h, old);

            float d = RoundRectDistance(x, y, new RectangleF(1, 1, w - 2, h - 2), Radius - 1);
            Color c = Mix(old, Mix(faceTop(back), faceBottom(back), y / (h - 1f)), Fill(d));
            return Mix(c, faceShift(back, 40, 24), Line(d, 1.2f));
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
            return _button != null ? buttonPixel(50, 10, 100, 21, back) : Mix(faceTop(back), faceBottom(back), 0.5f);
        }

        // Small thin numbers are hard to read on the bright reflection of a glass button:
        // keep the shape of the button, with a softer reflection.
        private static Color soften(Color c)
        {
            const double LIMIT = 40;
            double l = luminance(c);
            return l <= LIMIT ? c : Mix(c, Color.Black, (float)(1 - (LIMIT + (l - LIMIT) * 0.3) / l));
        }

        /// <summary>Same as FacePixel, for the boxes with a number or a small text.</summary>
        public Color BoxPixel(int x, int y, int w, int h, Color back, Color old)
        {
            Color c = FacePixel(x, y, w, h, back, old);
            return isLight(back) || isLight(FaceColor(back)) ? c : soften(c);
        }

        public Color BoxColor(Color back)
        {
            Color c = FaceColor(back);
            return isLight(back) || isLight(c) ? c : soften(c);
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

        /// <summary>Call after a skin is loaded, or when the option is changed.</summary>
        public static void Apply(Form form, string skinFolder, bool on)
        {
            apply(form, on ? new ModernStyle(skinFolder) : null);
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
                    ModernStyle.Paint(bmp, delegate (int x, int y, Color old) { return _style.BoxPixel(x, y, w, h, back, old); });
                    if (withText)
                    {
                        Color face = _style.BoxColor(back), text = _style.ReadableText(_control.ForeColor, face);
                        if (!_control.Enabled) text = ModernStyle.Mix(text, face, 0.4f);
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
