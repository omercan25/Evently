using System.ComponentModel;
using System.Drawing.Drawing2D;
using Evently.Enums;
using Evently.Models;

namespace Evently.Controls;

/* GDI+ kullanarak etkinliğe özel salon oturma planını dinamik olarak çizen UserControl.
   [OOP - Kalıtım (Inheritance)]: Windows Forms'un UserControl sınıfından kalıtım alarak yeniden
   kullanılabilir bir özel görsel bileşen haline gelir.
   [OOP - Tek Sorumluluk İlkesi (SRP)]: Yalnızca koltuk haritasının çizimi (GDI+) ve fare etkileşiminden
   sorumludur; fiyat hesaplama veya veritabanı işlemleri yapmaz. */
public class SeatMapControl : UserControl
{
    private const float SeatWidth = 34f;
    private const float SeatHeight = 28f;
    private const float PaddingMargin = 20f;

    private Seat? _hoveredSeat;

    [Browsable(false)]
    [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
    public List<Seat> Seats { get; private set; } = new();

    [Browsable(false)]
    [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
    public string StagePosition { get; private set; } = "Top";

    [Browsable(false)]
    [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
    public int MapWidth { get; private set; } = 800;

    [Browsable(false)]
    [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
    public int MapHeight { get; private set; } = 600;

    public event EventHandler<Seat>? SeatClicked;

    public SeatMapControl()
    {
        DoubleBuffered = true;
        ResizeRedraw = true;
        BackColor = Color.White;
    }

    public void LoadMap(Event eventItem, List<Seat> seats)
    {
        if (eventItem == null)
        {
            throw new ArgumentNullException(nameof(eventItem));
        }

        if (eventItem.MapWidth <= 0 || eventItem.MapHeight <= 0)
        {
            throw new ArgumentOutOfRangeException(nameof(eventItem), "Salon haritası boyutları pozitif olmalıdır.");
        }

        Seats = seats ?? throw new ArgumentNullException(nameof(seats));
        StagePosition = eventItem.StagePosition;
        MapWidth = eventItem.MapWidth;
        MapHeight = eventItem.MapHeight;
        _hoveredSeat = null;

        Invalidate();
    }

    public void RefreshMap()
    {
        Invalidate();
    }

    /* [OOP - Çok Biçimlilik (Polymorphism)]: UserControl temel sınıfındaki OnPaint metodunu override ederek
       bileşen her yeniden çizildiğinde özel GDI+ sahne ve koltuk çizimlerimizin çalışmasını sağlar. */
    protected override void OnPaint(PaintEventArgs e)
    {
        base.OnPaint(e);

        Graphics g = e.Graphics;
        g.SmoothingMode = SmoothingMode.AntiAlias;
        g.TextRenderingHint = System.Drawing.Text.TextRenderingHint.ClearTypeGridFit;

        if (MapWidth <= 0 || MapHeight <= 0)
        {
            return;
        }

        var (scale, offsetX, offsetY) = GetTransform();

        GraphicsState state = g.Save();
        g.TranslateTransform(offsetX, offsetY);
        g.ScaleTransform(scale, scale);

        DrawStage(g);
        DrawSeats(g);

        g.Restore(state);
    }

    public void DrawStage(Graphics graphics)
    {
        float stageWidth = MapWidth * 0.56f;
        float stageHeight = 46f;
        float stageX = (MapWidth - stageWidth) / 2f;
        float stageY = string.Equals(StagePosition, "Bottom", StringComparison.OrdinalIgnoreCase)
            ? MapHeight - stageHeight - 24f
            : 24f;

        RectangleF stageRect = new(stageX, stageY, stageWidth, stageHeight);

        using GraphicsPath path = CreateRoundedRectangle(stageRect, 10f);
        using SolidBrush stageBrush = new(Color.FromArgb(38, 60, 88));
        using Pen stagePen = new(Color.FromArgb(24, 40, 60), 2f);
        using Font stageFont = new("Segoe UI", 12f, FontStyle.Bold);
        using SolidBrush textBrush = new(Color.White);
        using StringFormat sf = new()
        {
            Alignment = StringAlignment.Center,
            LineAlignment = StringAlignment.Center
        };

        graphics.FillPath(stageBrush, path);
        graphics.DrawPath(stagePen, path);
        graphics.DrawString("SAHNE", stageFont, textBrush, stageRect, sf);
    }

    public void DrawSeats(Graphics graphics)
    {
        using Font seatFont = new("Segoe UI", 7.5f, FontStyle.Bold);
        using StringFormat sf = new()
        {
            Alignment = StringAlignment.Center,
            LineAlignment = StringAlignment.Center
        };

        foreach (Seat seat in Seats)
        {
            if (seat.PositionX < 0 || seat.PositionY < 0 || seat.PositionX > MapWidth || seat.PositionY > MapHeight)
            {
                continue;
            }

            GraphicsState seatState = graphics.Save();
            graphics.TranslateTransform(seat.PositionX, seat.PositionY);
            graphics.RotateTransform(seat.RotationAngle);

            RectangleF rect = new(-SeatWidth / 2f, -SeatHeight / 2f, SeatWidth, SeatHeight);
            Color fillColor = GetSeatColor(seat);
            bool isHovered = _hoveredSeat?.SeatId == seat.SeatId && seat.Status != SeatStatus.Sold;

            using GraphicsPath path = CreateRoundedRectangle(rect, 5f);
            using SolidBrush brush = new(fillColor);
            using Pen borderPen = new(
                isHovered ? Color.FromArgb(38, 60, 88) : Color.FromArgb(60, 0, 0, 0),
                isHovered ? 2.2f : 1f);

            graphics.FillPath(brush, path);
            graphics.DrawPath(borderPen, path);

            Color textColor = seat.Status == SeatStatus.Sold ? Color.FromArgb(60, 60, 60) : Color.White;
            using SolidBrush textBrush = new(textColor);
            graphics.DrawString(seat.SeatNumber, seatFont, textBrush, rect, sf);

            graphics.Restore(seatState);
        }
    }

    public Color GetSeatColor(Seat seat)
    {
        return seat.Status switch
        {
            SeatStatus.Sold => Color.FromArgb(160, 174, 192),       // Gri
            SeatStatus.Locked => Color.FromArgb(47, 133, 90),       // Yeşil
            _ => seat.Type == TicketType.VIP
                ? Color.FromArgb(242, 183, 5)                       // Altın sarısı
                : Color.FromArgb(43, 108, 176)                      // Mavi
        };
    }

    public Seat? FindSeatAtPoint(Point point)
    {
        if (Seats.Count == 0 || MapWidth <= 0 || MapHeight <= 0)
        {
            return null;
        }

        var (scale, offsetX, offsetY) = GetTransform();
        float mapX = (point.X - offsetX) / scale;
        float mapY = (point.Y - offsetY) / scale;

        for (int i = Seats.Count - 1; i >= 0; i--)
        {
            Seat seat = Seats[i];
            float dx = mapX - seat.PositionX;
            float dy = mapY - seat.PositionY;

            double rad = -seat.RotationAngle * Math.PI / 180.0;
            float localX = (float)(dx * Math.Cos(rad) - dy * Math.Sin(rad));
            float localY = (float)(dx * Math.Sin(rad) + dy * Math.Cos(rad));

            if (Math.Abs(localX) <= SeatWidth / 2f && Math.Abs(localY) <= SeatHeight / 2f)
            {
                return seat;
            }
        }

        return null;
    }

    protected override void OnMouseClick(MouseEventArgs e)
    {
        base.OnMouseClick(e);
        if (e.Button != MouseButtons.Left)
        {
            return;
        }

        Seat? clickedSeat = FindSeatAtPoint(e.Location);
        if (clickedSeat == null)
        {
            return;
        }

        SeatClicked?.Invoke(this, clickedSeat);
    }

    protected override void OnMouseMove(MouseEventArgs e)
    {
        base.OnMouseMove(e);

        Seat? seat = FindSeatAtPoint(e.Location);

        if (seat == _hoveredSeat)
        {
            return;
        }

        _hoveredSeat = seat;

        Cursor = seat != null && seat.Status != SeatStatus.Sold
            ? Cursors.Hand
            : Cursors.Default;

        Invalidate();
    }
    protected override void OnMouseLeave(EventArgs e)
    {
        base.OnMouseLeave(e);

        _hoveredSeat = null;
        Cursor = Cursors.Default;

        Invalidate();
    }

    private (float scale, float offsetX, float offsetY) GetTransform()
    {
        float availableWidth = Math.Max(1f, Width - PaddingMargin * 2f);
        float availableHeight = Math.Max(1f, Height - PaddingMargin * 2f);

        float scale = Math.Min(availableWidth / MapWidth, availableHeight / MapHeight);
        float drawnWidth = MapWidth * scale;
        float drawnHeight = MapHeight * scale;

        float offsetX = (Width - drawnWidth) / 2f;
        float offsetY = (Height - drawnHeight) / 2f;

        return (scale, offsetX, offsetY);
    }

    private static GraphicsPath CreateRoundedRectangle(RectangleF rect, float radius)
    {
        float diameter = radius * 2f;
        GraphicsPath path = new();

        path.AddArc(rect.X, rect.Y, diameter, diameter, 180, 90);
        path.AddArc(rect.Right - diameter, rect.Y, diameter, diameter, 270, 90);
        path.AddArc(rect.Right - diameter, rect.Bottom - diameter, diameter, diameter, 0, 90);
        path.AddArc(rect.X, rect.Bottom - diameter, diameter, diameter, 90, 90);
        path.CloseFigure();

        return path;
    }
}
