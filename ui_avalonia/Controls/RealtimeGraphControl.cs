using Avalonia;
using Avalonia.Controls;
using Avalonia.Media;
using Avalonia.Threading;
using System;

namespace ui_avalonia.Controls
{
    public class RealtimeGraphControl : Control
    {
        public static readonly StyledProperty<double> TargetSpeedProperty =
            AvaloniaProperty.Register<RealtimeGraphControl, double>(nameof(TargetSpeed));

        public static readonly StyledProperty<IBrush?> LineBrushProperty =
            AvaloniaProperty.Register<RealtimeGraphControl, IBrush?>(nameof(LineBrush));

        public static readonly StyledProperty<IBrush?> AreaBrushProperty =
            AvaloniaProperty.Register<RealtimeGraphControl, IBrush?>(nameof(AreaBrush));

        public double TargetSpeed
        {
            get => GetValue(TargetSpeedProperty);
            set => SetValue(TargetSpeedProperty, value);
        }

        public IBrush? LineBrush
        {
            get => GetValue(LineBrushProperty);
            set => SetValue(LineBrushProperty, value);
        }

        public IBrush? AreaBrush
        {
            get => GetValue(AreaBrushProperty);
            set => SetValue(AreaBrushProperty, value);
        }

        private readonly double[] _history = new double[60];
        private double _currentVal = 0;
        private readonly DispatcherTimer _timer;
        private Pen? _linePen;
        private readonly Point[] _points = new Point[60];

        public RealtimeGraphControl()
        {
            for (int i = 0; i < 60; i++) _history[i] = 0;

            _timer = new DispatcherTimer
            {
                Interval = TimeSpan.FromMilliseconds(100)
            };
            _timer.Tick += (s, e) => UpdateGraph();
        }

        protected override void OnAttachedToVisualTree(VisualTreeAttachmentEventArgs e)
        {
            base.OnAttachedToVisualTree(e);
            _timer.Start();
        }

        protected override void OnDetachedFromVisualTree(VisualTreeAttachmentEventArgs e)
        {
            base.OnDetachedFromVisualTree(e);
            _timer.Stop();
        }

        protected override void OnPropertyChanged(AvaloniaPropertyChangedEventArgs change)
        {
            base.OnPropertyChanged(change);
            if (change.Property == LineBrushProperty)
            {
                _linePen = new Pen(LineBrush, 2, lineCap: PenLineCap.Round, lineJoin: PenLineJoin.Round);
                InvalidateVisual();
            }
        }

        private void UpdateGraph()
        {
            double target = TargetSpeed;
            _currentVal = _currentVal + (target - _currentVal) * 0.15;
            
            if (target < 0.1 && _currentVal < 0.1)
            {
                _currentVal += (Random.Shared.NextDouble() * 1.5 - 0.75);
                if (_currentVal < 0) _currentVal = 0;
            }

            Array.Copy(_history, 1, _history, 0, 59);
            _history[59] = _currentVal;

            InvalidateVisual();
        }

        public override void Render(DrawingContext context)
        {
            base.Render(context);

            if (_linePen == null || Bounds.Width <= 0 || Bounds.Height <= 0)
                return;

            double width = Bounds.Width;
            double height = Bounds.Height;
            double stepX = width / 59.0;

            for (int i = 0; i < 60; i++)
            {
                _points[i] = new Point(i * stepX, CalculateY(_history[i], height));
            }

            if (AreaBrush != null)
            {
                var areaGeometry = new StreamGeometry();
                using (var ctx = areaGeometry.Open())
                {
                    ctx.BeginFigure(new Point(0, height), true);
                    for (int i = 0; i < 60; i++)
                    {
                        ctx.LineTo(_points[i]);
                    }
                    ctx.LineTo(new Point(width, height));
                    ctx.EndFigure(true);
                }
                context.DrawGeometry(AreaBrush, null, areaGeometry);
            }

            for (int i = 0; i < 59; i++)
            {
                context.DrawLine(_linePen, _points[i], _points[i + 1]);
            }
        }

        private double CalculateY(double speed, double canvasHeight)
        {
            if (speed <= 0) return canvasHeight;
            if (speed < 10.0)
            {
                double p = speed / 10.0;
                return canvasHeight - p * 30.0;
            }
            if (speed >= 10000.0) return 0.0;
            
            double logMin = 1.0; 
            double logMax = 4.0; 
            double logVal = Math.Log10(speed);
            double ratio = (logVal - logMin) / (logMax - logMin);
            return (canvasHeight - 30.0) * (1.0 - ratio);
        }
    }
}
