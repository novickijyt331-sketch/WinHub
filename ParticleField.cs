using System.Windows;
using System.Windows.Media;

namespace WinHub;

/// <summary>Анимированный фон: двигающиеся точки, соединённые линиями.</summary>
public class ParticleField : FrameworkElement
{
    private class Particle { public double X, Y, Vx, Vy, R; }

    private readonly List<Particle> _particles = new();
    private readonly Random _rnd = new();
    private readonly Brush _background = new SolidColorBrush(Color.FromRgb(0x0F, 0x10, 0x20));
    private readonly Brush _dot = new SolidColorBrush(Color.FromRgb(0x7C, 0x8C, 0xFF));
    private readonly Pen _line = new(new SolidColorBrush(Color.FromRgb(0x2A, 0x31, 0x70)), 1);

    public int Count { get; set; } = 60;

    public ParticleField()
    {
        _background.Freeze();
        _dot.Freeze();
        _line.Freeze();
        Loaded += (_, _) => CompositionTarget.Rendering += OnFrame;
        Unloaded += (_, _) => CompositionTarget.Rendering -= OnFrame;
    }

    private void OnFrame(object? sender, EventArgs e)
    {
        double w = ActualWidth, h = ActualHeight;
        if (w < 1 || h < 1) return;

        if (_particles.Count == 0)
        {
            for (int i = 0; i < Count; i++)
            {
                _particles.Add(new Particle
                {
                    X = _rnd.NextDouble() * w,
                    Y = _rnd.NextDouble() * h,
                    Vx = _rnd.NextDouble() * 2 - 1,
                    Vy = _rnd.NextDouble() * 2 - 1,
                    R = 1 + _rnd.NextDouble() * 2.5
                });
            }
        }

        foreach (var p in _particles)
        {
            p.X += p.Vx;
            p.Y += p.Vy;
            if (p.X < 0) p.X += w; else if (p.X > w) p.X -= w;
            if (p.Y < 0) p.Y += h; else if (p.Y > h) p.Y -= h;
        }

        InvalidateVisual();
    }

    protected override void OnRender(DrawingContext dc)
    {
        dc.DrawRectangle(_background, null, new Rect(0, 0, ActualWidth, ActualHeight));

        for (int i = 0; i < _particles.Count; i++)
        {
            for (int j = i + 1; j < _particles.Count; j++)
            {
                double dx = _particles[i].X - _particles[j].X;
                double dy = _particles[i].Y - _particles[j].Y;
                if (dx * dx + dy * dy < 90 * 90)
                {
                    dc.DrawLine(_line,
                        new Point(_particles[i].X, _particles[i].Y),
                        new Point(_particles[j].X, _particles[j].Y));
                }
            }
        }

        foreach (var p in _particles)
            dc.DrawEllipse(_dot, null, new Point(p.X, p.Y), p.R, p.R);
    }
}
