using Avalonia;
using Avalonia.Controls;
using Avalonia.Controls.Shapes;
using Avalonia.Media;
using Avalonia.Media.Imaging;
using Avalonia.Platform;
using RootFinder.Math;
using System;
using System.Collections.Generic;
using System.Numerics;
using System.Threading.Tasks;

namespace RootFinder.Services;

public class GraphicsService(ushort pixelsX, ushort pixelsY)
{
    public ushort PixelsX { get; set; } = pixelsX;
    public ushort PixelsY { get; set; } = pixelsY;


    public async Task<(Control, IDisposable)> BuildComplexGraph(
        Expression expr,
        double xmin, double xmax,
        double ymin, double ymax)
    {
        double dx = (xmax - xmin) / (PixelsX - 1);
        double dy = (ymax - ymin) / (PixelsY - 1);

        var bitmap = new WriteableBitmap(
            new PixelSize(PixelsX, PixelsY),
            new Avalonia.Vector(96, 96),
            PixelFormat.Bgra8888,
            AlphaFormat.Opaque);

        await Task.Run(() =>
        {
            using var fb = bitmap.Lock();
            var stride = fb.RowBytes;

            unsafe
            {
                byte* ptr = (byte*)fb.Address.ToPointer();

                Parallel.For(0, PixelsY, py =>
                {
                    for (int px = 0; px < PixelsX; px++)
                    {
                        double x = xmin + (px * dx);
                        double y = ymax - (py * dy);
                        var w = expr.Evaluate(new Complex(x, y), NumberDomain.Complex);

                        double hue = (w.Phase + System.Math.PI) / (2 * System.Math.PI);

                        double mod = Complex.Abs(w);
                        double light = mod == 0
                            ? 0
                            : 1 - (1 / (1 + (System.Math.Log10(1 + mod) / 3)));

                        var (r, g, b) = HsvToRgb(hue, 1, System.Math.Max(0.05, light));

                        int offset = (py * stride) + (px * 4);
                        ptr[offset] = (byte)(b * 255);
                        ptr[offset + 1] = (byte)(g * 255);
                        ptr[offset + 2] = (byte)(r * 255);
                        ptr[offset + 3] = 255;
                    }
                });
            }
        });

        var grid = new Grid
        {
            Width = PixelsX + 40,
            Height = PixelsY + 30,
            ColumnDefinitions = [with("40,*")],
            RowDefinitions = [with("*,30")]
        };

        var image = new Image { Source = bitmap, Width = PixelsX, Height = PixelsY };
        Grid.SetColumn(image, 1);
        Grid.SetRow(image, 0);

        var yLabels = new Canvas
        {
            Background = new SolidColorBrush(Color.Parse("#1a1a2e"))
        };
        Grid.SetColumn(yLabels, 0);
        Grid.SetRow(yLabels, 0);

        var xLabels = new Canvas
        {
            Background = new SolidColorBrush(Color.Parse("#1a1a2e"))
        };
        Grid.SetColumn(xLabels, 1);
        Grid.SetRow(xLabels, 1);

        var backCanvas = new Canvas()
        {
            Background = new SolidColorBrush(Color.Parse("#1a1a2e"))
        };
        Grid.SetColumn(backCanvas, 0);
        Grid.SetRow(backCanvas, 1);

        grid.Children.Add(image);
        grid.Children.Add(yLabels);
        grid.Children.Add(xLabels);
        grid.Children.Add(backCanvas);

        DrawLabels(xLabels, yLabels, xmin, xmax, ymin, ymax, true);
        return (grid, bitmap);
    }

    public async Task<Control> BuildRealGraph(
       Expression expr,
       double xmin, double xmax,
       double ymin, double ymax)
    {
        double dx = (xmax - xmin) / (PixelsX - 1);

        var chains = await Task.Run(() =>
        {
            var result = new List<List<(double px, double py)>>();
            var current = new List<(double, double)>();

            for (int px = 0; px < PixelsX; px++)
            {
                double x = xmin + (px * dx);
                var w = expr.Evaluate(new Complex(x, 0), NumberDomain.Real);

                if (!Complex.IsFinite(w) || double.IsNaN(w.Real) || double.IsInfinity(w.Real))
                {
                    if (current.Count > 0) { result.Add(current); current = []; }
                    continue;
                }

                double py = (ymax - w.Real) / (ymax - ymin) * (PixelsY - 1);
                const double cap = 1e6;
                if (py > cap) py = cap;
                if (py < -cap) py = -cap;

                current.Add((px, py));
            }
            if (current.Count > 0) result.Add(current);
            return result;
        });
        var grid = new Grid
        {
            Width = PixelsX + 40,
            Height = PixelsY + 30,
            ColumnDefinitions = [with("40,*")],
            RowDefinitions = [with("*,30")]
        };

        var plotCanvas = new Canvas
        {
            Width = PixelsX,
            Height = PixelsY,
            Background = new SolidColorBrush(Color.Parse("#1a1a2e"))
        };
        Grid.SetColumn(plotCanvas, 1);
        Grid.SetRow(plotCanvas, 0);

        var yLabels = new Canvas
        {
            Background = new SolidColorBrush(Color.Parse("#1a1a2e"))
        };
        Grid.SetColumn(yLabels, 0);
        Grid.SetRow(yLabels, 0);

        var xLabels = new Canvas
        {
            Background = new SolidColorBrush(Color.Parse("#1a1a2e"))
        };
        Grid.SetColumn(xLabels, 1);
        Grid.SetRow(xLabels, 1);

        var backCanvas = new Canvas()
        {
            Background = new SolidColorBrush(Color.Parse("#1a1a2e"))
        };
        Grid.SetColumn(backCanvas, 0);
        Grid.SetRow(backCanvas, 1);

        grid.Children.Add(plotCanvas);
        grid.Children.Add(yLabels);
        grid.Children.Add(xLabels);
        grid.Children.Add(backCanvas);


        DrawAxes(plotCanvas, xmin, xmax, ymin, ymax);
        DrawLabels(xLabels, yLabels, xmin, xmax, ymin, ymax, false);

        double left = 0, top = 0, right = PixelsX - 1, bottom = PixelsY - 1;
        var stroke = Brushes.Cyan;

        foreach (var chain in chains)
        {
            var seg = new List<Point>();
            for (int i = 0; i < chain.Count - 1; i++)
            {
                var (x0, y0) = chain[i];
                var (x1, y1) = chain[i + 1];

                if (!ClipLiangBarsky(x0, y0, x1, y1, left, top, right, bottom,
                                     out double ax, out double ay, out double bx, out double by))
                {
                    if (seg.Count >= 2)
                        plotCanvas.Children.Add(new Polyline { Points = seg, Stroke = stroke, StrokeThickness = 2 });
                    seg = [];
                    continue;
                }

                if (seg.Count == 0 ||
                    System.Math.Abs(seg[^1].X - ax) > 1e-6 || System.Math.Abs(seg[^1].Y - ay) > 1e-6)
                {
                    seg.Add(new Point(ax, ay));
                }

                seg.Add(new Point(bx, by));
            }
            if (seg.Count >= 2)
                plotCanvas.Children.Add(new Polyline { Points = seg, Stroke = stroke, StrokeThickness = 2 });
        }

        return grid;
    }

    private static bool ClipLiangBarsky(
        double x0, double y0, double x1, double y1,
        double left, double top, double right, double bottom,
        out double ax, out double ay, out double bx, out double by)
    {
        ax = ay = bx = by = 0;
        double ddx = x1 - x0, ddy = y1 - y0;
        double t0 = 0, t1 = 1;
        double[] p = [-ddx, ddx, -ddy, ddy];
        double[] q = [x0 - left, right - x0, y0 - top, bottom - y0];

        for (int i = 0; i < 4; i++)
        {
            if (p[i] == 0)
            {
                if (q[i] < 0) return false;
            }
            else
            {
                double r = q[i] / p[i];
                if (p[i] < 0)
                {
                    if (r > t1) return false;
                    if (r > t0) t0 = r;
                }
                else
                {
                    if (r < t0) return false;
                    if (r < t1) t1 = r;
                }
            }
        }
        ax = x0 + (t0 * ddx); ay = y0 + (t0 * ddy);
        bx = x0 + (t1 * ddx); by = y0 + (t1 * ddy);
        return true;
    }
    private static readonly Brush AxisBrush = new SolidColorBrush(Color.FromArgb(128, 255, 255, 255));

    private void DrawAxes(
        Canvas mainCanvas,
        double xmin, double xmax,
        double ymin, double ymax)
    {
        double left = 0, top = 0, right = PixelsX - 1, bottom = PixelsY - 1;

        int py0 = (int)((ymax - 0) / (ymax - ymin) * (PixelsY - 1));
        if (py0 >= 0 && py0 < PixelsY)
        {
            mainCanvas.Children.Add(new Line
            {
                StartPoint = new Point(left, py0),
                EndPoint = new Point(right, py0),
                Stroke = AxisBrush,
                StrokeThickness = 1
            });
        }
        int px0 = (int)((0 - xmin) / (xmax - xmin) * (PixelsX - 1));
        if (px0 >= 0 && px0 < PixelsX)
        {
            mainCanvas.Children.Add(new Line
            {
                StartPoint = new Point(px0, top),
                EndPoint = new Point(px0, bottom),
                Stroke = AxisBrush,
                StrokeThickness = 1
            });
        }
    }


    private void DrawLabels(
        Canvas xCanvas,
        Canvas yCanvas,
        double xmin, double xmax,
        double ymin, double ymax, bool complexMode)
    {
        double stepX = NiceStep(xmax - xmin, 5);
        double xStart = System.Math.Ceiling(xmin / stepX) * stepX;
        for (double x = xStart; x <= xmax + (stepX * 1e-9); x += stepX)
        {
            int px = (int)((x - xmin) / (xmax - xmin) * (PixelsX - 1));
            if (px < 0 || px > PixelsX - 1) continue;

            xCanvas.Children.Add(new Line
            {
                StartPoint = new Point(px, 0),
                EndPoint = new Point(px, 5),
                Stroke = AxisBrush,
                StrokeThickness = 1
            });

            const double box = 44;
            double lx = px - (box / 2);
            var align = TextAlignment.Center;
            if (lx < 0) { lx = 0; align = TextAlignment.Left; }
            else if (lx > PixelsX - box) { lx = PixelsX - box; align = TextAlignment.Right; }

            var tb = new TextBlock
            {
                Text = FormatNumber(x),
                Foreground = Brushes.White,
                FontSize = 10,
                Width = box,
                TextAlignment = align
            };
            Canvas.SetLeft(tb, lx);
            Canvas.SetTop(tb, 8);
            xCanvas.Children.Add(tb);
        }

        double stepY = NiceStep(ymax - ymin, 5);
        double yStart = System.Math.Ceiling(ymin / stepY) * stepY;
        for (double y = yStart; y <= ymax + (stepY * 1e-9); y += stepY)
        {
            int py = (int)((ymax - y) / (ymax - ymin) * (PixelsY - 1));
            if (py < 0 || py > PixelsY - 1) continue;

            yCanvas.Children.Add(new Line
            {
                StartPoint = new Point(34, py),
                EndPoint = new Point(40, py),
                Stroke = AxisBrush,
                StrokeThickness = 1
            });

            var tb = new TextBlock
            {
                Text = FormatNumber(y) + (complexMode ? "i" : ""),
                Foreground = Brushes.White,
                FontSize = 10,
                Width = 30,
                TextAlignment = TextAlignment.Center
            };
            Canvas.SetLeft(tb, 0);
            Canvas.SetTop(tb, System.Math.Clamp(py - 6, 0, PixelsY - 12));
            yCanvas.Children.Add(tb);
        }
    }

    private static string FormatNumber(double v)
    {
        if (v == 0) return "0";

        var a = System.Math.Abs(v);
        if (a >= 10000 || a < 0.001)
            return v.ToString("0.###E0", System.Globalization.CultureInfo.InvariantCulture);

        string s = v.ToString("0.######", System.Globalization.CultureInfo.InvariantCulture);

        if (s.Contains('.'))
            s = s.TrimEnd('0').TrimEnd('.');

        return s;
    }

    private static double NiceStep(double range, int targetTicks)
    {
        if (range <= 0) return 1;
        double rough = range / targetTicks;
        double mag = System.Math.Pow(10, System.Math.Floor(System.Math.Log10(rough)));
        double norm = rough / mag;
        double nice = norm < 1.5 ? 1 : norm < 3.5 ? 2 : norm < 7.5 ? 5 : 10;
        return nice * mag;
    }

    private static (double r, double g, double b) HsvToRgb(double h, double s, double v)
    {
        h %= 1.0;
        if (h < 0) h++;

        double c = v * s;
        double x = c * (1 - System.Math.Abs((h * 6 % 2) - 1));
        double m = v - c;
        double r, g, b;

        if (h < 1.0 / 6) { r = c; g = x; b = 0; }
        else if (h < 2.0 / 6) { r = x; g = c; b = 0; }
        else if (h < 3.0 / 6) { r = 0; g = c; b = x; }
        else if (h < 4.0 / 6) { r = 0; g = x; b = c; }
        else if (h < 5.0 / 6) { r = x; g = 0; b = c; }
        else { r = c; g = 0; b = x; }

        return (r + m, g + m, b + m);
    }
}