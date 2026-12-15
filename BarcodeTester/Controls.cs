using System.Drawing.Drawing2D;

namespace BarcodeTester;

/// <summary>背景の角と枠を描画するパネル。中のコントロールはデザイナーで編集できます。</summary>
internal sealed class CardPanel : Panel
{
    public CardPanel()
    {
        DoubleBuffered = true;
        ResizeRedraw = true;
    }

    protected override void OnPaint(PaintEventArgs e)
    {
        base.OnPaint(e);
        if (Width < 24 || Height < 24 || Parent is null) return;

        var g = e.Graphics;
        g.Clear(Parent.BackColor);
        g.SmoothingMode = SmoothingMode.AntiAlias;
        var size = new Size(LogicalToDeviceUnits(9), LogicalToDeviceUnits(9));
        var rect = new Rectangle(0, 0, Width - 1, Height - 1);
        using var brush = new SolidBrush(BackColor);
        using var border = new Pen(Color.FromArgb(213, 222, 234));
        g.FillRoundedRectangle(brush, rect, size);
        g.DrawRoundedRectangle(border, rect, size);
    }
}

/// <summary>ヘッダー用の装飾。実際のバーコードとは別に描画します。</summary>
internal sealed class BarcodeMark : Control
{
    protected override void OnPaint(PaintEventArgs e)
    {
        base.OnPaint(e);
        Graphics g = e.Graphics;
        g.ScaleTransform(Width / 44f, Height / 44f);
        g.SmoothingMode = SmoothingMode.AntiAlias;
        using var blue = new SolidBrush(ForeColor);
        g.FillRoundedRectangle(blue, new Rectangle(0, 0, 43, 43), new Size(10, 10));
        g.SmoothingMode = SmoothingMode.None;
        int x = 9;
        foreach (int width in new[] { 2, 1, 3, 2, 1, 4, 1 })
        {
            g.FillRectangle(Brushes.White, x, 11, width, 21);
            x += width + 2;
        }
    }
}

/// <summary>プレビュー用に整数ドットのモジュール幅を優先し、補間でバーがぼやけるのを防ぎます。</summary>
internal sealed class BarcodePreview : Control
{
    private Bitmap? bitmap;
    private int dotsPerModule;
    private string humanReadable = "";

    public BarcodePreview()
    {
        DoubleBuffered = true;
        ResizeRedraw = true;
    }

    public void SetPreview(Bitmap? image, int dots, string caption)
    {
        bitmap?.Dispose();
        bitmap = image;
        dotsPerModule = dots;
        humanReadable = caption;
        AccessibleDescription = caption;
        Invalidate();
    }

    protected override void Dispose(bool disposing)
    {
        if (disposing) bitmap?.Dispose();
        base.Dispose(disposing);
    }

    protected override void OnPaint(PaintEventArgs e)
    {
        base.OnPaint(e);
        if (bitmap is null) return;
        int gap = LogicalToDeviceUnits(6);
        int captionHeight = Font.Height * 2 + gap;
        if (Height <= captionHeight || Width <= 0) return;

        double scale = Math.Min((double)Width / bitmap.Width, (double)(Height - captionHeight) / bitmap.Height);
        int module = (int)Math.Floor(scale * dotsPerModule);
        if (module > 0) scale = (double)module / dotsPerModule;

        int width = (int)Math.Round(bitmap.Width * scale);
        int height = (int)Math.Round(bitmap.Height * scale);
        int top = (Height - height - captionHeight) / 2;
        var dest = new Rectangle((Width - width) / 2, top, width, height);
        e.Graphics.InterpolationMode = InterpolationMode.NearestNeighbor;
        e.Graphics.PixelOffsetMode = PixelOffsetMode.Half;
        e.Graphics.DrawImage(bitmap, dest, 0, 0, bitmap.Width, bitmap.Height, GraphicsUnit.Pixel);

        var textArea = new Rectangle(0, dest.Bottom + gap, Width, captionHeight - gap);
        TextRenderer.DrawText(e.Graphics, humanReadable, Font, textArea, ForeColor,
            TextFormatFlags.NoPadding | TextFormatFlags.HorizontalCenter | TextFormatFlags.NoPrefix);
    }
}
