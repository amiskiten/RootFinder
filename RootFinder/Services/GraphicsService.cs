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

public class GraphicsService(int pixelsX, int pixelsY)
{
    public async Task<(Control, IDisposable)> BuildComplexGraph(
        Expression expr,
        double xmin, double xmax,
        double ymin, double ymax)
    {
        double dx = (xmax - xmin) / (pixelsX - 1);
        double dy = (ymax - ymin) / (pixelsY - 1);

        var bitmap = new WriteableBitmap(
            new PixelSize(pixelsX, pixelsY),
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

                Parallel.For(0, pixelsY, py =>
                {
                    for (int px = 0; px < pixelsX; px++)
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

        return (new Image { Source = bitmap, Width = pixelsX, Height = pixelsY }, bitmap);
    }

    public async Task<Control> BuildRealGraph(
        Expression expr,
        double xmin, double xmax,
        double ymin, double ymax)
    {
        double dx = (xmax - xmin) / (pixelsX - 1);

        var segments = await Task.Run(() =>
        {
            var result = new List<List<Point>>();
            var current = new List<Point>();

            for (int px = 0; px < pixelsX; px++)
            {
                double x = xmin + (px * dx);
                var w = expr.Evaluate(new Complex(x, 0), NumberDomain.Real);

                if (!Complex.IsFinite(w) || double.IsNaN(w.Real) || double.IsInfinity(w.Real))
                {
                    if (current.Count > 0) { result.Add(current); current = []; }
                    continue;
                }

                double y = w.Real;
                int py = (int)((ymax - y) / (ymax - ymin) * (pixelsY - 1));

                if (py < 0 || py >= pixelsY)
                {
                    if (current.Count > 0) { result.Add(current); current = []; }
                    continue;
                }

                current.Add(new Point(px, py));
            }

            if (current.Count > 0) result.Add(current);
            return result;
        });

        var canvas = new Canvas
        {
            Width = pixelsX,
            Height = pixelsY,
            Background = new SolidColorBrush(Color.Parse("#1a1a2e"))
        };

        DrawAxes(canvas, xmin, xmax, ymin, ymax);

        foreach (var segment in segments)
        {
            if (segment.Count < 2) continue;

            canvas.Children.Add(new Polyline
            {
                Points = [..segment],
                Stroke = Brushes.Cyan,
                StrokeThickness = 2
            });
        }

        return canvas;
    }
    private static readonly Brush AxisBrush = new SolidColorBrush(Color.FromArgb(128, 255, 255, 255));

    private void DrawAxes(Canvas canvas, double xmin, double xmax, double ymin, double ymax)
    {
        int py0 = (int)((ymax - 0) / (ymax - ymin) * (pixelsY - 1));
        if (py0 >= 0 && py0 < pixelsY)
        {
            canvas.Children.Add(new Line
            {
                StartPoint = new Point(0, py0),
                EndPoint = new Point(pixelsX, py0),
                Stroke = AxisBrush,
                StrokeThickness = 1
            });
        }

        int px0 = (int)((0 - xmin) / (xmax - xmin) * (pixelsX - 1));
        if (px0 >= 0 && px0 < pixelsX)
        {
            canvas.Children.Add(new Line
            {
                StartPoint = new Point(px0, 0),
                EndPoint = new Point(px0, pixelsY),
                Stroke = AxisBrush,
                StrokeThickness = 1
            });
        }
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