using Avalonia;
using Avalonia.Controls;
using Avalonia.Media;

namespace ui_avalonia.Controls
{
    /// <summary>
    /// Custom control to render a DrawingGroup directly in the visual tree.
    /// This allows any DynamicResource bindings inside the DrawingGroup to resolve correctly
    /// based on the control's position in the visual/logical tree.
    /// </summary>
    public class VectorLogo : Control
    {
        public static readonly StyledProperty<DrawingGroup?> DrawingProperty =
            AvaloniaProperty.Register<VectorLogo, DrawingGroup?>(nameof(Drawing));

        public DrawingGroup? Drawing
        {
            get => GetValue(DrawingProperty);
            set => SetValue(DrawingProperty, value);
        }

        static VectorLogo()
        {
            AffectsRender<VectorLogo>(DrawingProperty);
            AffectsMeasure<VectorLogo>(DrawingProperty);
        }

        protected override Size MeasureOverride(Size availableSize)
        {
            if (Drawing == null)
                return new Size(0, 0);

            var bounds = Drawing.GetBounds();
            // Return the natural bounds of the vector drawing
            return new Size(bounds.Width, bounds.Height);
        }

        public override void Render(DrawingContext context)
        {
            if (Drawing != null)
            {
                var bounds = Drawing.GetBounds();
                if (bounds.Width > 0 && bounds.Height > 0)
                {
                    using (context.PushTransform(Matrix.CreateTranslation(-bounds.X, -bounds.Y)))
                    {
                        Drawing.Draw(context);
                    }
                }
            }
        }
    }
}
