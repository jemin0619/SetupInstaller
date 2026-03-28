using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;

namespace SetupInstaller.Presentation.Controls;

/// <summary>
/// A panel that arranges child elements in a snake pattern:
/// even rows go left-to-right, odd rows go right-to-left.
/// Connecting lines are drawn between consecutive children.
/// </summary>
public class SnakeStepsPanel : Panel
{
    #region Dependency Properties

    public static readonly DependencyProperty ItemSizeProperty =
        DependencyProperty.Register(
            nameof(ItemSize), typeof(double), typeof(SnakeStepsPanel),
            new FrameworkPropertyMetadata(52.0,
                FrameworkPropertyMetadataOptions.AffectsMeasure |
                FrameworkPropertyMetadataOptions.AffectsArrange |
                FrameworkPropertyMetadataOptions.AffectsRender));

    public static readonly DependencyProperty ItemGapProperty =
        DependencyProperty.Register(
            nameof(ItemGap), typeof(double), typeof(SnakeStepsPanel),
            new FrameworkPropertyMetadata(20.0,
                FrameworkPropertyMetadataOptions.AffectsMeasure |
                FrameworkPropertyMetadataOptions.AffectsArrange |
                FrameworkPropertyMetadataOptions.AffectsRender));

    public static readonly DependencyProperty RowGapProperty =
        DependencyProperty.Register(
            nameof(RowGap), typeof(double), typeof(SnakeStepsPanel),
            new FrameworkPropertyMetadata(20.0,
                FrameworkPropertyMetadataOptions.AffectsMeasure |
                FrameworkPropertyMetadataOptions.AffectsArrange |
                FrameworkPropertyMetadataOptions.AffectsRender));

    public static readonly DependencyProperty ConnectorThicknessProperty =
        DependencyProperty.Register(
            nameof(ConnectorThickness), typeof(double), typeof(SnakeStepsPanel),
            new FrameworkPropertyMetadata(2.5,
                FrameworkPropertyMetadataOptions.AffectsRender));

    public static readonly DependencyProperty ConnectorBrushProperty =
        DependencyProperty.Register(
            nameof(ConnectorBrush), typeof(Brush), typeof(SnakeStepsPanel),
            new FrameworkPropertyMetadata(
                new SolidColorBrush(Color.FromRgb(160, 160, 160)),
                FrameworkPropertyMetadataOptions.AffectsRender));

    #endregion

    public double ItemSize
    {
        get => (double)GetValue(ItemSizeProperty);
        set => SetValue(ItemSizeProperty, value);
    }

    public double ItemGap
    {
        get => (double)GetValue(ItemGapProperty);
        set => SetValue(ItemGapProperty, value);
    }

    public double RowGap
    {
        get => (double)GetValue(RowGapProperty);
        set => SetValue(RowGapProperty, value);
    }

    public double ConnectorThickness
    {
        get => (double)GetValue(ConnectorThicknessProperty);
        set => SetValue(ConnectorThicknessProperty, value);
    }

    public Brush ConnectorBrush
    {
        get => (Brush)GetValue(ConnectorBrushProperty);
        set => SetValue(ConnectorBrushProperty, value);
    }

    // ── Layout helpers ────────────────────────────────────────────────────────

    /// <summary>
    /// Computes the number of items that fit per row given the available width.
    /// Returns at least 1 and at most <c>count</c>.  Returns <c>count</c> when
    /// <paramref name="availableWidth"/> is infinite or NaN (e.g. during initial measure
    /// inside a ScrollViewer or StackPanel without a bounded width).
    /// </summary>
    private int ComputeItemsPerRow(double availableWidth)
    {
        int count = InternalChildren.Count;
        if (count == 0) return 1;
        if (double.IsInfinity(availableWidth) || double.IsNaN(availableWidth))
            return count;

        double step = ItemSize + ItemGap;
        int n = (int)((availableWidth + ItemGap) / step);
        return Math.Max(1, Math.Min(n, count));
    }

    /// <summary>Returns the top-left corner for item at logical <paramref name="index"/>.</summary>
    private (double x, double y) ItemTopLeft(int index, int itemsPerRow)
    {
        int row = index / itemsPerRow;
        int col = index % itemsPerRow;
        double visualCol = (row % 2 == 0) ? col : (itemsPerRow - 1 - col);
        return (visualCol * (ItemSize + ItemGap), row * (ItemSize + RowGap));
    }

    // ── Panel overrides ───────────────────────────────────────────────────────

    protected override Size MeasureOverride(Size availableSize)
    {
        int count = InternalChildren.Count;
        if (count == 0) return Size.Empty;

        int ipr = ComputeItemsPerRow(availableSize.Width);
        var childSize = new Size(ItemSize, ItemSize);
        foreach (UIElement child in InternalChildren)
            child.Measure(childSize);

        int rows = (int)Math.Ceiling((double)count / ipr);
        double w = ipr * ItemSize + (ipr - 1) * ItemGap;
        double h = rows * ItemSize + (rows - 1) * RowGap;
        return new Size(w, h);
    }

    protected override Size ArrangeOverride(Size finalSize)
    {
        int count = InternalChildren.Count;
        if (count == 0) return finalSize;

        int ipr = ComputeItemsPerRow(finalSize.Width);
        for (int i = 0; i < count; i++)
        {
            var (x, y) = ItemTopLeft(i, ipr);
            InternalChildren[i].Arrange(new Rect(x, y, ItemSize, ItemSize));
        }
        return finalSize;
    }

    // ── Connector rendering ───────────────────────────────────────────────────

    protected override void OnRender(DrawingContext dc)
    {
        base.OnRender(dc);

        int count = InternalChildren.Count;
        if (count < 2) return;

        int ipr = ComputeItemsPerRow(ActualWidth);
        double size = ItemSize;
        double gap = ItemGap;
        double rowGap = RowGap;
        double step = size + gap;
        double rowStep = size + rowGap;

        var pen = new Pen(ConnectorBrush, ConnectorThickness)
        {
            LineJoin = PenLineJoin.Round,
            StartLineCap = PenLineCap.Round,
            EndLineCap = PenLineCap.Round
        };
        pen.Freeze();

        for (int i = 0; i < count - 1; i++)
        {
            int rowI = i / ipr;
            int colI = i % ipr;
            int rowNext = (i + 1) / ipr;
            int colNext = (i + 1) % ipr;

            double vcI = (rowI % 2 == 0) ? colI : (ipr - 1 - colI);
            double vcNext = (rowNext % 2 == 0) ? colNext : (ipr - 1 - colNext);

            double cx = vcI * step + size / 2;
            double cy = rowI * rowStep + size / 2;
            double nx = vcNext * step + size / 2;
            double ny = rowNext * rowStep + size / 2;

            if (rowI == rowNext)
            {
                // Same row — draw a horizontal line between the two box edges.
                double x1 = Math.Min(cx, nx) + size / 2;
                double x2 = Math.Max(cx, nx) - size / 2;
                dc.DrawLine(pen, new Point(x1, cy), new Point(x2, cy));
            }
            else
            {
                // Row transition — cx == nx (same column); draw a rounded elbow.
                // The elbow sits entirely in the RowGap between the two rows.
                bool rightSide = (rowI % 2 == 0); // even row ends on the right
                double elbowX = cx; // shared column center-x

                double topEdge = rowI * rowStep + size;      // bottom of upper item
                double botEdge = rowNext * rowStep;           // top of lower item
                // r = half the row-gap → forms a semicircle that bridges the gap;
                // it protrudes r pixels outside the bounding box (left or right).
                double r = Math.Max(1.0, rowGap / 2.0);

                if (rightSide)
                {
                    // Arc bulges to the right: start at (elbowX, topEdge) → right → (elbowX, botEdge)
                    var geo = new StreamGeometry();
                    using (var ctx = geo.Open())
                    {
                        ctx.BeginFigure(new Point(elbowX, topEdge), false, false);
                        ctx.ArcTo(
                            new Point(elbowX, botEdge),
                            new Size(r, r),
                            rotationAngle: 0,
                            isLargeArc: false,
                            sweepDirection: SweepDirection.Clockwise,
                            isStroked: true,
                            isSmoothJoin: true);
                    }
                    geo.Freeze();
                    dc.DrawGeometry(null, pen, geo);
                }
                else
                {
                    // Arc bulges to the left: start at (elbowX, topEdge) → left → (elbowX, botEdge)
                    var geo = new StreamGeometry();
                    using (var ctx = geo.Open())
                    {
                        ctx.BeginFigure(new Point(elbowX, topEdge), false, false);
                        ctx.ArcTo(
                            new Point(elbowX, botEdge),
                            new Size(r, r),
                            rotationAngle: 0,
                            isLargeArc: false,
                            sweepDirection: SweepDirection.Counterclockwise,
                            isStroked: true,
                            isSmoothJoin: true);
                    }
                    geo.Freeze();
                    dc.DrawGeometry(null, pen, geo);
                }
            }
        }
    }
}
