using System;
using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;

namespace VehicleRentalSystemFinal
{
    public class ResponsiveLayoutHelper
    {
        private Size _originalContainerSize;
        private readonly Dictionary<Control, (Rectangle Bounds, float FontSize)> _originalStates
            = new Dictionary<Control, (Rectangle, float)>();

        public void Attach(Control container)
        {
            if (container.Width <= 0 || container.Height <= 0)
                return;

            _originalContainerSize = container.Size;
            _originalStates.Clear();
            CaptureControls(container);

            container.Resize += (s, e) => ResizeNow(container);
        }

        private void CaptureControls(Control parent)
        {
            foreach (Control c in parent.Controls)
            {
                // Skip docked controls because they already resize with their parent
                if (c.Dock == DockStyle.None)
                {
                    // Reset Anchor to Top|Left so WinForms anchoring doesn't fight our scaling
                    c.Anchor = AnchorStyles.Top | AnchorStyles.Left;
                    _originalStates[c] = (c.Bounds, c.Font.Size);
                }

                if (c.HasChildren)
                    CaptureControls(c);
            }
        }

        public void ResizeNow(Control container)
        {
            if (_originalContainerSize.Width <= 0 || _originalContainerSize.Height <= 0)
                return;
            if (container.Width <= 0 || container.Height <= 0)
                return;

            float xRatio = (float)container.Width / _originalContainerSize.Width;
            float yRatio = (float)container.Height / _originalContainerSize.Height;
            float fontRatio = Math.Min(xRatio, yRatio);

            container.SuspendLayout();
            ApplyScale(container, xRatio, yRatio, fontRatio);
            container.ResumeLayout(true);
        }

        private void ApplyScale(Control parent, float xRatio, float yRatio, float fontRatio)
        {
            foreach (Control c in parent.Controls)
            {
                if (c.Dock == DockStyle.None && _originalStates.TryGetValue(c, out var orig))
                {
                    c.Bounds = new Rectangle(
                        (int)Math.Round(orig.Bounds.X * xRatio),
                        (int)Math.Round(orig.Bounds.Y * yRatio),
                        Math.Max(1, (int)Math.Round(orig.Bounds.Width * xRatio)),
                        Math.Max(1, (int)Math.Round(orig.Bounds.Height * yRatio))
                    );

                    float newFontSize = Math.Max(7.5f, orig.FontSize * fontRatio);
                    if (Math.Abs(c.Font.Size - newFontSize) > 0.25f)
                    {
                        c.Font = new Font(c.Font.FontFamily, newFontSize, c.Font.Style);
                    }
                }

                // Make DataGridView columns fit inside the resized grid (fixes RentalControl3 column cutoff)
                if (c is DataGridView dgv)
                {
                    dgv.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
                }

                if (c.HasChildren)
                    ApplyScale(c, xRatio, yRatio, fontRatio);
            }
        }
    }
}