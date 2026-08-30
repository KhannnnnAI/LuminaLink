using Avalonia;
using Avalonia.Markup.Xaml.MarkupExtensions;
using Avalonia.Media;
using System;
using System.Collections.Generic;

namespace ui_avalonia.Converters
{
    public static class SvgConvert
    {
        // Helper to set brush or apply dynamic resource binding
        private static void SetBrush(GeometryDrawing drawing, string brushStr)
        {
            if (string.Equals(brushStr, "none", StringComparison.OrdinalIgnoreCase))
            {
                drawing.Brush = Brushes.Transparent;
            }
            else
            {
                drawing.Brush = Brush.Parse(brushStr);
            }
        }

        private static DrawingGroup CreateLogo_google()
        {
            var dg = new DrawingGroup();
            var d0 = new GeometryDrawing();
            d0.Geometry = Geometry.Parse("M533.5 278.4c0-18.5-1.5-37.1-4.7-55.3H272v104.8h147c-6.1 33.8-25.7 63.7-54.4 82.7v68h87.7c51.5-47.4 81.2-117.4 81.2-200.2z");
            SetBrush(d0, "#4285F4");
            dg.Children.Add(d0);

            var d1 = new GeometryDrawing();
            d1.Geometry = Geometry.Parse("M272 544.3c73.4 0 135.3-24.1 180.4-65.7l-87.7-68c-24.4 16.6-55.9 26-92.7 26-71 0-131.2-47.9-152.8-112.3H28.9v70.1c46.2 91.9 140.8 149.9 243.1 149.9z");
            SetBrush(d1, "#34A853");
            dg.Children.Add(d1);

            var d2 = new GeometryDrawing();
            d2.Geometry = Geometry.Parse("M119.2 324.3c-5.5-16.5-8.7-34.1-8.7-52.3s3.2-35.8 8.7-52.3V149.6H28.9C10.5 186.3 0 228 0 272s10.5 85.7 28.9 122.4l90.3-70.1z");
            SetBrush(d2, "#FBBC05");
            dg.Children.Add(d2);

            var d3 = new GeometryDrawing();
            d3.Geometry = Geometry.Parse("M272 107.7c39.9 0 75.8 13.7 104 40.6l78-78C407.1 24.3 345.2 0 272 0 169.7 0 75.1 58 28.9 149.6l90.3 70.1c21.6-64.4 81.8-112 152.8-112z");
            SetBrush(d3, "#EA4335");
            dg.Children.Add(d3);

            return dg;
        }

        private static DrawingGroup CreateLogo_facebook()
        {
            var dg = new DrawingGroup();
            var g0 = new DrawingGroup();
            g0.ClipGeometry = Geometry.Parse("M0 700h700V0H0Z");
            g0.Transform = new MatrixTransform(new Matrix(1.33333, 0.0, 0.0, -1.33333, -133.333, 800.0));
                var d1 = new GeometryDrawing();
                var geom_d1 = Geometry.Parse("M0 0c0 138.071-111.929 250-250 250S-500 138.071-500 0c0-117.245 80.715-215.622 189.606-242.638v166.242h-51.552V0h51.552v32.919c0 85.092 38.508 124.532 122.048 124.532 15.838 0 43.167-3.105 54.347-6.211V81.986c-5.901.621-16.149.932-28.882.932-40.993 0-56.832-15.528-56.832-55.9V0h81.659l-14.028-76.396h-67.631v-171.773C-95.927-233.218 0-127.818 0 0");
                geom_d1.Transform = new MatrixTransform(new Matrix(1.0, 0.0, 0.0, 1.0, 600.0, 350.0));
                d1.Geometry = geom_d1;
                SetBrush(d1, "#0866ff");
                g0.Children.Add(d1);

                var d2 = new GeometryDrawing();
                var geom_d2 = Geometry.Parse("m0 0 14.029 76.396H-67.63v27.019c0 40.372 15.838 55.899 56.831 55.899 12.733 0 22.981-.31 28.882-.931v69.253c-11.18 3.106-38.509 6.212-54.347 6.212-83.539 0-122.048-39.441-122.048-124.533V76.396h-51.552V0h51.552v-166.242a250.559 250.559 0 0 1 60.394-7.362c10.254 0 20.358.632 30.288 1.831V0Z");
                geom_d2.Transform = new MatrixTransform(new Matrix(1.0, 0.0, 0.0, 1.0, 447.918, 273.604));
                d2.Geometry = geom_d2;
                SetBrush(d2, "#fff");
                g0.Children.Add(d2);

            dg.Children.Add(g0);

            return dg;
        }

        private static DrawingGroup CreateLogo_youtube()
        {
            var dg = new DrawingGroup();
            var d0 = new GeometryDrawing();
            d0.Geometry = Geometry.Parse("M250.346 28.075A32.18 32.18 0 0 0 227.69 5.418C207.824 0 127.87 0 127.87 0S47.912.164 28.046 5.582A32.18 32.18 0 0 0 5.39 28.24c-6.009 35.298-8.34 89.084.165 122.97a32.18 32.18 0 0 0 22.656 22.657c19.866 5.418 99.822 5.418 99.822 5.418s79.955 0 99.82-5.418a32.18 32.18 0 0 0 22.657-22.657c6.338-35.348 8.291-89.1-.164-123.134Z");
            SetBrush(d0, "red");
            dg.Children.Add(d0);

            var d1 = new GeometryDrawing();
            d1.Geometry = Geometry.Parse("m102.421 128.06 66.328-38.418-66.328-38.418z");
            SetBrush(d1, "#FFF");
            dg.Children.Add(d1);

            return dg;
        }

        private static DrawingGroup CreateLogo_tiktok()
        {
            var dg = new DrawingGroup();
            var g0 = new DrawingGroup();
                var d1 = new GeometryDrawing();
                d1.Geometry = Geometry.Parse("M137.17 156.98v-15.56c-5.34-.73-10.76-1.18-16.29-1.18C54.23 140.24 0 194.47 0 261.13c0 40.9 20.43 77.09 51.61 98.97-20.12-21.6-32.46-50.53-32.46-82.31 0-65.7 52.69-119.28 118.03-120.81Z");
                SetBrush(d1, "#25f4ee");
                g0.Children.Add(d1);

                var d2 = new GeometryDrawing();
                d2.Geometry = Geometry.Parse("M140.02 333c29.74 0 54-23.66 55.1-53.13l.11-263.2h48.08c-1-5.41-1.55-10.97-1.55-16.67h-65.67l-.11 263.2c-1.1 29.47-25.36 53.13-55.1 53.13-9.24 0-17.95-2.31-25.61-6.34C105.3 323.9 121.6 333 140.02 333ZM333.13 106V91.37c-18.34 0-35.43-5.45-49.76-14.8 12.76 14.65 30.09 25.22 49.76 29.43Z");
                SetBrush(d2, "#25f4ee");
                g0.Children.Add(d2);

                var d3 = new GeometryDrawing();
                d3.Geometry = Geometry.Parse("M283.38 76.57c-13.98-16.05-22.47-37-22.47-59.91h-17.59c4.63 25.02 19.48 46.49 40.06 59.91ZM120.88 205.92c-30.44 0-55.21 24.77-55.21 55.21 0 21.2 12.03 39.62 29.6 48.86-6.55-9.08-10.45-20.18-10.45-32.2 0-30.44 24.77-55.21 55.21-55.21 5.68 0 11.13.94 16.29 2.55v-67.05c-5.34-.73-10.76-1.18-16.29-1.18-.96 0-1.9.05-2.85.07v51.49c-5.16-1.61-10.61-2.55-16.29-2.55Z");
                SetBrush(d3, "#fe2c55");
                g0.Children.Add(d3);

                var d4 = new GeometryDrawing();
                d4.Geometry = Geometry.Parse("M333.13 106v51.04c-34.05 0-65.61-10.89-91.37-29.38v133.47c0 66.66-54.23 120.88-120.88 120.88-25.76 0-49.64-8.12-69.28-21.91 22.08 23.71 53.54 38.57 88.42 38.57 66.66 0 120.88-54.23 120.88-120.88V144.33c25.76 18.49 57.32 29.38 91.37 29.38v-65.68c-6.57 0-12.97-.71-19.14-2.03Z");
                SetBrush(d4, "#fe2c55");
                g0.Children.Add(d4);

                var d5 = new GeometryDrawing();
                d5.Geometry = Geometry.Parse("M241.76 261.13V127.66c25.76 18.49 57.32 29.38 91.37 29.38V106c-19.67-4.21-37-14.77-49.76-29.43-20.58-13.42-35.43-34.88-40.06-59.91h-48.08l-.11 263.2c-1.1 29.47-25.36 53.13-55.1 53.13-18.42 0-34.72-9.1-44.75-23.01-17.57-9.25-29.6-27.67-29.6-48.86 0-30.44 24.77-55.21 55.21-55.21 5.68 0 11.13.94 16.29 2.55v-51.49C71.83 158.5 19.14 212.08 19.14 277.78c0 31.78 12.34 60.71 32.46 82.31C71.23 373.87 95.12 382 120.88 382c66.65 0 120.88-54.23 120.88-120.88Z");
                SetBrush(d5, "#fff");
                g0.Children.Add(d5);

            dg.Children.Add(g0);

            return dg;
        }

        private static DrawingGroup CreateLogo_wikipedia()
        {
            var dg = new DrawingGroup();
            var d0 = new GeometryDrawing();
            d0.Geometry = Geometry.Parse("M12.09 13.119c-.936 1.932-2.217 4.548-2.853 5.728-.616 1.074-1.127.931-1.532.029-1.406-3.321-4.293-9.144-5.651-12.409-.251-.601-.441-.987-.619-1.139-.181-.15-.554-.24-1.122-.271C.103 5.033 0 4.982 0 4.898v-.455l.052-.045c.924-.005 5.401 0 5.401 0l.051.045v.434c0 .119-.075.176-.225.176l-.564.031c-.485.029-.727.164-.727.436 0 .135.053.33.166.601 1.082 2.646 4.818 10.521 4.818 10.521l.136.046 2.411-4.81-.482-1.067-1.658-3.264s-.318-.654-.428-.872c-.728-1.443-.712-1.518-1.447-1.617-.207-.023-.313-.05-.313-.149v-.468l.06-.045h4.292l.113.037v.451c0 .105-.076.15-.227.15l-.308.047c-.792.061-.661.381-.136 1.422l1.582 3.252 1.758-3.504c.293-.64.233-.801.111-.947-.07-.084-.305-.22-.812-.24l-.201-.021c-.052 0-.098-.015-.145-.051-.045-.031-.067-.076-.067-.129v-.427l.061-.045c1.247-.008 4.043 0 4.043 0l.059.045v.436c0 .121-.059.178-.193.178-.646.03-.782.095-1.023.439-.12.186-.375.589-.646 1.039l-2.301 4.273-.065.135 2.792 5.712.17.048 4.396-10.438c.154-.422.129-.722-.064-.895-.197-.172-.346-.273-.857-.295l-.42-.016c-.061 0-.105-.014-.152-.045-.043-.029-.072-.075-.072-.119v-.436l.059-.045h4.961l.041.045v.437c0 .119-.074.18-.209.18-.648.03-1.127.18-1.443.421-.314.255-.557.616-.736 1.067 0 0-4.043 9.258-5.426 12.339-.525 1.007-1.053.917-1.503-.031-.571-1.171-1.773-3.786-2.646-5.71l.053-.036z");
            SetBrush(d0, "#FFFFFF");
            dg.Children.Add(d0);

            return dg;
        }

        private static DrawingGroup CreateLogo_netflix()
        {
            var dg = new DrawingGroup();
            var brush_linearGradient35887 = new LinearGradientBrush
            {
                StartPoint = new RelativePoint(0.0, 0.0, RelativeUnit.Relative),
                EndPoint = new RelativePoint(1.0, 0.0, RelativeUnit.Relative),
                GradientStops = new GradientStops
                {
                    new GradientStop(Color.Parse("#FFb1060f"), 0.0),
                    new GradientStop(Color.Parse("#FF7b010c"), 0.625),
                    new GradientStop(Color.Parse("#00b1060f"), 1.0)
                }
            };

            var brush_linearGradient19332 = new LinearGradientBrush
            {
                StartPoint = new RelativePoint(0.0, 0.0, RelativeUnit.Relative),
                EndPoint = new RelativePoint(1.0, 0.0, RelativeUnit.Relative),
                GradientStops = new GradientStops
                {
                    new GradientStop(Color.Parse("#FFb1060f"), 0.0),
                    new GradientStop(Color.Parse("#FF7b010c"), 0.546),
                    new GradientStop(Color.Parse("#00e50914"), 1.0)
                }
            };

            var brush_linearGradient13368 = new LinearGradientBrush
            {
                StartPoint = new RelativePoint(78.234, 423.767, RelativeUnit.Absolute),
                EndPoint = new RelativePoint(221.663, 365.092, RelativeUnit.Absolute),
                GradientStops = new GradientStops
                {
                    new GradientStop(Color.Parse("#FFb1060f"), 0.0),
                    new GradientStop(Color.Parse("#FF7b010c"), 0.546),
                    new GradientStop(Color.Parse("#00e50914"), 1.0)
                }
            };

            var brush_linearGradient35889 = new LinearGradientBrush
            {
                StartPoint = new RelativePoint(456.365, 521.56, RelativeUnit.Absolute),
                EndPoint = new RelativePoint(309.676, 583.495, RelativeUnit.Absolute),
                GradientStops = new GradientStops
                {
                    new GradientStop(Color.Parse("#FFb1060f"), 0.0),
                    new GradientStop(Color.Parse("#FF7b010c"), 0.625),
                    new GradientStop(Color.Parse("#00b1060f"), 1.0)
                }
            };

            var d0 = new GeometryDrawing();
            d0.Geometry = Geometry.Parse("M-1.152-1.152 2.305 1002.67c73.273-14.111 130.892-12.569 195.924-18.44V0Z");
            d0.Brush = brush_linearGradient13368;
            dg.Children.Add(d0);

            var d1 = new GeometryDrawing();
            d1.Geometry = Geometry.Parse("M353.816 0h199.381l2.305 1000.365-202.839-33.422z");
            d1.Brush = brush_linearGradient35889;
            dg.Children.Add(d1);

            var d2 = new GeometryDrawing();
            d2.Geometry = Geometry.Parse("M1.152 0c4.61 11.525 345.749 981.925 345.749 981.925 56.056-.4 131.219 8.754 205.144 17.288L197.077 0Z");
            SetBrush(d2, "#e50914");
            dg.Children.Add(d2);

            return dg;
        }

        private static DrawingGroup CreateLogo_x()
        {
            var dg = new DrawingGroup();
            var d0 = new GeometryDrawing();
            d0.Geometry = Geometry.Parse("M14.234 10.162 22.977 0h-2.072l-7.591 8.824L7.251 0H.258l9.168 13.343L.258 24H2.33l8.016-9.318L16.749 24h6.993zm-2.837 3.299-.929-1.329L3.076 1.56h3.182l5.965 8.532.929 1.329 7.754 11.09h-3.182z");
            SetBrush(d0, "#FFFFFF");
            dg.Children.Add(d0);

            return dg;
        }

        private static DrawingGroup CreateLogo_instagram()
        {
            var dg = new DrawingGroup();
            var brush_d = new LinearGradientBrush
            {
                StartPoint = new RelativePoint(0.0, 0.0, RelativeUnit.Relative),
                EndPoint = new RelativePoint(1.0, 0.0, RelativeUnit.Relative),
                GradientStops = new GradientStops
                {
                    new GradientStop(Color.Parse("#FFff005f"), 0.0),
                    new GradientStop(Color.Parse("#FFfc01d8"), 1.0)
                }
            };

            var brush_c = new LinearGradientBrush
            {
                StartPoint = new RelativePoint(0.0, 0.0, RelativeUnit.Relative),
                EndPoint = new RelativePoint(1.0, 0.0, RelativeUnit.Relative),
                GradientStops = new GradientStops
                {
                    new GradientStop(Color.Parse("#FF780cff"), 0.0),
                    new GradientStop(Color.Parse("#00820bff"), 1.0)
                }
            };

            var brush_b = new LinearGradientBrush
            {
                StartPoint = new RelativePoint(0.0, 0.0, RelativeUnit.Relative),
                EndPoint = new RelativePoint(1.0, 0.0, RelativeUnit.Relative),
                GradientStops = new GradientStops
                {
                    new GradientStop(Color.Parse("#FFffcc00"), 0.0),
                    new GradientStop(Color.Parse("#00ffcc00"), 1.0)
                }
            };

            var brush_a = new LinearGradientBrush
            {
                StartPoint = new RelativePoint(0.0, 0.0, RelativeUnit.Relative),
                EndPoint = new RelativePoint(1.0, 0.0, RelativeUnit.Relative),
                GradientStops = new GradientStops
                {
                    new GradientStop(Color.Parse("#FFffcc00"), 0.0),
                    new GradientStop(Color.Parse("#FFffcc00"), 0.124),
                    new GradientStop(Color.Parse("#FFfe4a05"), 0.567),
                    new GradientStop(Color.Parse("#FFff0f3f"), 0.694),
                    new GradientStop(Color.Parse("#00fe0657"), 1.0)
                }
            };

            var brush_f = new RadialGradientBrush
            {
                Center = new RelativePoint(158.429, 578.088, RelativeUnit.Absolute),
                GradientOrigin = new RelativePoint(158.429, 578.088, RelativeUnit.Absolute),
                RadiusX = new RelativeScalar(52.352, RelativeUnit.Absolute),
                RadiusY = new RelativeScalar(52.352, RelativeUnit.Absolute),
                GradientStops = new GradientStops
                {
                    new GradientStop(Color.Parse("#FFffcc00"), 0.0),
                    new GradientStop(Color.Parse("#FFffcc00"), 0.124),
                    new GradientStop(Color.Parse("#FFfe4a05"), 0.567),
                    new GradientStop(Color.Parse("#FFff0f3f"), 0.694),
                    new GradientStop(Color.Parse("#00fe0657"), 1.0)
                }
            };
            brush_f.Transform = new MatrixTransform(new Matrix(0.0, -4.03418, 4.28018, 0.0, -2332.227, 942.236));

            var brush_g = new RadialGradientBrush
            {
                Center = new RelativePoint(172.615, 600.692, RelativeUnit.Absolute),
                GradientOrigin = new RelativePoint(172.615, 600.692, RelativeUnit.Absolute),
                RadiusX = new RelativeScalar(65.0, RelativeUnit.Absolute),
                RadiusY = new RelativeScalar(65.0, RelativeUnit.Absolute),
                GradientStops = new GradientStops
                {
                    new GradientStop(Color.Parse("#FFffcc00"), 0.0),
                    new GradientStop(Color.Parse("#00ffcc00"), 1.0)
                }
            };
            brush_g.Transform = new MatrixTransform(new Matrix(0.67441, -1.16203, 1.51283, 0.87801, -814.366, -47.835));

            var brush_h = new RadialGradientBrush
            {
                Center = new RelativePoint(144.012, 51.337, RelativeUnit.Absolute),
                GradientOrigin = new RelativePoint(144.012, 51.337, RelativeUnit.Absolute),
                RadiusX = new RelativeScalar(67.081, RelativeUnit.Absolute),
                RadiusY = new RelativeScalar(67.081, RelativeUnit.Absolute),
                GradientStops = new GradientStops
                {
                    new GradientStop(Color.Parse("#FF780cff"), 0.0),
                    new GradientStop(Color.Parse("#00820bff"), 1.0)
                }
            };
            brush_h.Transform = new MatrixTransform(new Matrix(-2.3989, 0.67549, -0.23008, -0.81732, 464.996, -26.404));

            var brush_e = new RadialGradientBrush
            {
                Center = new RelativePoint(199.788, 628.438, RelativeUnit.Absolute),
                GradientOrigin = new RelativePoint(199.788, 628.438, RelativeUnit.Absolute),
                RadiusX = new RelativeScalar(52.352, RelativeUnit.Absolute),
                RadiusY = new RelativeScalar(52.352, RelativeUnit.Absolute),
                GradientStops = new GradientStops
                {
                    new GradientStop(Color.Parse("#FFff005f"), 0.0),
                    new GradientStop(Color.Parse("#FFfc01d8"), 1.0)
                }
            };
            brush_e.Transform = new MatrixTransform(new Matrix(-3.10797, 0.87652, -0.6315, -2.23914, 1345.65, 1374.198));

            var d0 = new GeometryDrawing();
            var geom_d0 = Geometry.Parse("M204.15 18.143c-55.23 0-71.383.057-74.523.317-11.334.943-18.387 2.728-26.07 6.554-5.922 2.942-10.592 6.351-15.201 11.13-8.394 8.716-13.481 19.439-15.323 32.184-.895 6.188-1.156 7.45-1.209 39.056-.02 10.536 0 24.4 0 42.999 0 55.2.062 71.341.326 74.476.916 11.032 2.645 17.973 6.308 25.565 7 14.533 20.37 25.443 36.12 29.514 5.453 1.404 11.476 2.178 19.208 2.544 3.277.142 36.669.244 70.081.244 33.413 0 66.826-.04 70.02-.203 8.954-.422 14.153-1.12 19.901-2.606 15.852-4.09 28.977-14.838 36.12-29.575 3.591-7.409 5.412-14.614 6.236-25.07.18-2.28.255-38.626.255-74.924 0-36.304-.082-72.583-.26-74.863-.835-10.625-2.656-17.77-6.364-25.32-3.042-6.182-6.42-10.799-11.324-15.519-8.752-8.361-19.455-13.45-32.21-15.29-6.18-.894-7.41-1.158-39.033-1.213z");
            geom_d0.Transform = new MatrixTransform(new Matrix(1.0, 0.0, 0.0, 1.0, -71.816, -18.143));
            d0.Geometry = geom_d0;
            d0.Brush = brush_e;
            dg.Children.Add(d0);

            var d1 = new GeometryDrawing();
            var geom_d1 = Geometry.Parse("M204.15 18.143c-55.23 0-71.383.057-74.523.317-11.334.943-18.387 2.728-26.07 6.554-5.922 2.942-10.592 6.351-15.201 11.13-8.394 8.716-13.481 19.439-15.323 32.184-.895 6.188-1.156 7.45-1.209 39.056-.02 10.536 0 24.4 0 42.999 0 55.2.062 71.341.326 74.476.916 11.032 2.645 17.973 6.308 25.565 7 14.533 20.37 25.443 36.12 29.514 5.453 1.404 11.476 2.178 19.208 2.544 3.277.142 36.669.244 70.081.244 33.413 0 66.826-.04 70.02-.203 8.954-.422 14.153-1.12 19.901-2.606 15.852-4.09 28.977-14.838 36.12-29.575 3.591-7.409 5.412-14.614 6.236-25.07.18-2.28.255-38.626.255-74.924 0-36.304-.082-72.583-.26-74.863-.835-10.625-2.656-17.77-6.364-25.32-3.042-6.182-6.42-10.799-11.324-15.519-8.752-8.361-19.455-13.45-32.21-15.29-6.18-.894-7.41-1.158-39.033-1.213z");
            geom_d1.Transform = new MatrixTransform(new Matrix(1.0, 0.0, 0.0, 1.0, -71.816, -18.143));
            d1.Geometry = geom_d1;
            d1.Brush = brush_f;
            dg.Children.Add(d1);

            var d2 = new GeometryDrawing();
            var geom_d2 = Geometry.Parse("M204.15 18.143c-55.23 0-71.383.057-74.523.317-11.334.943-18.387 2.728-26.07 6.554-5.922 2.942-10.592 6.351-15.201 11.13-8.394 8.716-13.481 19.439-15.323 32.184-.895 6.188-1.156 7.45-1.209 39.056-.02 10.536 0 24.4 0 42.999 0 55.2.062 71.341.326 74.476.916 11.032 2.645 17.973 6.308 25.565 7 14.533 20.37 25.443 36.12 29.514 5.453 1.404 11.476 2.178 19.208 2.544 3.277.142 36.669.244 70.081.244 33.413 0 66.826-.04 70.02-.203 8.954-.422 14.153-1.12 19.901-2.606 15.852-4.09 28.977-14.838 36.12-29.575 3.591-7.409 5.412-14.614 6.236-25.07.18-2.28.255-38.626.255-74.924 0-36.304-.082-72.583-.26-74.863-.835-10.625-2.656-17.77-6.364-25.32-3.042-6.182-6.42-10.799-11.324-15.519-8.752-8.361-19.455-13.45-32.21-15.29-6.18-.894-7.41-1.158-39.033-1.213z");
            geom_d2.Transform = new MatrixTransform(new Matrix(1.0, 0.0, 0.0, 1.0, -71.816, -18.143));
            d2.Geometry = geom_d2;
            d2.Brush = brush_g;
            dg.Children.Add(d2);

            var d3 = new GeometryDrawing();
            var geom_d3 = Geometry.Parse("M204.15 18.143c-55.23 0-71.383.057-74.523.317-11.334.943-18.387 2.728-26.07 6.554-5.922 2.942-10.592 6.351-15.201 11.13-8.394 8.716-13.481 19.439-15.323 32.184-.895 6.188-1.156 7.45-1.209 39.056-.02 10.536 0 24.4 0 42.999 0 55.2.062 71.341.326 74.476.916 11.032 2.645 17.973 6.308 25.565 7 14.533 20.37 25.443 36.12 29.514 5.453 1.404 11.476 2.178 19.208 2.544 3.277.142 36.669.244 70.081.244 33.413 0 66.826-.04 70.02-.203 8.954-.422 14.153-1.12 19.901-2.606 15.852-4.09 28.977-14.838 36.12-29.575 3.591-7.409 5.412-14.614 6.236-25.07.18-2.28.255-38.626.255-74.924 0-36.304-.082-72.583-.26-74.863-.835-10.625-2.656-17.77-6.364-25.32-3.042-6.182-6.42-10.799-11.324-15.519-8.752-8.361-19.455-13.45-32.21-15.29-6.18-.894-7.41-1.158-39.033-1.213z");
            geom_d3.Transform = new MatrixTransform(new Matrix(1.0, 0.0, 0.0, 1.0, -71.816, -18.143));
            d3.Geometry = geom_d3;
            d3.Brush = brush_h;
            dg.Children.Add(d3);

            var d4 = new GeometryDrawing();
            d4.Geometry = Geometry.Parse("M132.345 33.973c-26.716 0-30.07.117-40.563.594-10.472.48-17.62 2.136-23.876 4.567-6.47 2.51-11.958 5.87-17.426 11.335-5.472 5.464-8.834 10.948-11.354 17.412-2.44 6.252-4.1 13.397-4.57 23.858-.47 10.486-.593 13.838-.593 40.535 0 26.697.119 30.037.594 40.522.482 10.465 2.14 17.609 4.57 23.859 2.515 6.465 5.876 11.95 11.346 17.414 5.466 5.468 10.955 8.834 17.42 11.345 6.26 2.431 13.41 4.088 23.881 4.567 10.493.477 13.844.594 40.559.594 26.719 0 30.061-.117 40.555-.594 10.472-.48 17.63-2.136 23.888-4.567 6.468-2.51 11.948-5.877 17.414-11.345 5.472-5.464 8.834-10.949 11.354-17.412 2.419-6.252 4.079-13.398 4.57-23.858.472-10.486.595-13.828.595-40.525s-.123-30.047-.594-40.533c-.492-10.465-2.152-17.608-4.57-23.858-2.521-6.466-5.883-11.95-11.355-17.414-5.472-5.468-10.944-8.827-17.42-11.335-6.271-2.431-13.424-4.088-23.897-4.567-10.493-.477-13.834-.594-40.558-.594zm-8.825 17.715c2.62-.004 5.542 0 8.825 0 26.266 0 29.38.094 39.752.565 9.591.438 14.797 2.04 18.264 3.385 4.591 1.782 7.864 3.912 11.305 7.352 3.443 3.44 5.575 6.717 7.362 11.305 1.346 3.46 2.951 8.663 3.388 18.247.47 10.363.573 13.475.573 39.71 0 26.233-.102 29.346-.573 39.709-.44 9.584-2.042 14.786-3.388 18.247-1.783 4.587-3.919 7.854-7.362 11.292-3.443 3.441-6.712 5.57-11.305 7.352-3.463 1.352-8.673 2.95-18.264 3.388-10.37.47-13.486.573-39.752.573-26.268 0-29.38-.102-39.751-.573-9.592-.443-14.797-2.044-18.267-3.39-4.59-1.781-7.87-3.911-11.313-7.352-3.443-3.44-5.574-6.709-7.362-11.298-1.346-3.461-2.95-8.663-3.387-18.247-.472-10.363-.566-13.476-.566-39.726s.094-29.347.566-39.71c.438-9.584 2.04-14.786 3.387-18.25 1.783-4.588 3.919-7.865 7.362-11.305 3.443-3.441 6.722-5.57 11.313-7.357 3.468-1.351 8.675-2.949 18.267-3.389 9.075-.41 12.592-.532 30.926-.553zm61.337 16.322c-6.518 0-11.805 5.277-11.805 11.792 0 6.512 5.287 11.796 11.805 11.796 6.517 0 11.804-5.284 11.804-11.796 0-6.513-5.287-11.796-11.805-11.796zm-52.512 13.782c-27.9 0-50.519 22.603-50.519 50.482 0 27.879 22.62 50.471 50.52 50.471s50.51-22.592 50.51-50.471c0-27.879-22.613-50.482-50.513-50.482zm0 17.715c18.11 0 32.792 14.67 32.792 32.767 0 18.096-14.683 32.767-32.792 32.767-18.11 0-32.791-14.671-32.791-32.767 0-18.098 14.68-32.767 32.791-32.767z");
            SetBrush(d4, "#fff");
            dg.Children.Add(d4);

            return dg;
        }

        private static DrawingGroup CreateLogo_steam()
        {
            var dg = new DrawingGroup();
            var brush_A = new LinearGradientBrush
            {
                StartPoint = new RelativePoint(0.5, 0.0, RelativeUnit.Relative),
                EndPoint = new RelativePoint(0.5, 1.0, RelativeUnit.Relative),
                GradientStops = new GradientStops
                {
                    new GradientStop(Color.Parse("#FF111d2e"), 0.0),
                    new GradientStop(Color.Parse("#FF051839"), 0.212),
                    new GradientStop(Color.Parse("#FF0a1b48"), 0.40700000000000003),
                    new GradientStop(Color.Parse("#FF132e62"), 0.581),
                    new GradientStop(Color.Parse("#FF144b7e"), 0.738),
                    new GradientStop(Color.Parse("#FF136497"), 0.873),
                    new GradientStop(Color.Parse("#FF1387b8"), 1.0)
                }
            };

            var use_0 = new DrawingGroup();
            use_0.Transform = new TranslateTransform(0.5, 0.5);
                var g1 = new DrawingGroup();
                    var d2 = new GeometryDrawing();
                    d2.Geometry = Geometry.Parse("M1.305 41.202C5.259 54.386 17.488 64 31.959 64c17.673 0 32-14.327 32-32s-14.327-32-32-32C15.001 0 1.124 13.193.028 29.874c2.074 3.477 2.879 5.628 1.275 11.328z");
                    d2.Brush = brush_A;
                    g1.Children.Add(d2);

                    var d3 = new GeometryDrawing();
                    d3.Geometry = Geometry.Parse("M30.31 23.985l.003.158-7.83 11.375c-1.268-.058-2.54.165-3.748.662a8.14 8.14 0 0 0-1.498.8L.042 29.893s-.398 6.546 1.26 11.424l12.156 5.016c.6 2.728 2.48 5.12 5.242 6.27a8.88 8.88 0 0 0 11.603-4.782 8.89 8.89 0 0 0 .684-3.656L42.18 36.16l.275.005c6.705 0 12.155-5.466 12.155-12.18s-5.44-12.16-12.155-12.174c-6.702 0-12.155 5.46-12.155 12.174zm-1.88 23.05c-1.454 3.5-5.466 5.147-8.953 3.694a6.84 6.84 0 0 1-3.524-3.362l3.957 1.64a5.04 5.04 0 0 0 6.591-2.719 5.05 5.05 0 0 0-2.715-6.601l-4.1-1.695c1.578-.6 3.372-.62 5.05.077 1.7.703 3 2.027 3.696 3.72s.692 3.56-.01 5.246M42.466 32.1a8.12 8.12 0 0 1-8.098-8.113 8.12 8.12 0 0 1 8.098-8.111 8.12 8.12 0 0 1 8.1 8.111 8.12 8.12 0 0 1-8.1 8.113m-6.068-8.126a6.09 6.09 0 0 1 6.08-6.095c3.355 0 6.084 2.73 6.084 6.095a6.09 6.09 0 0 1-6.084 6.093 6.09 6.09 0 0 1-6.081-6.093z");
                    SetBrush(d3, "#fff");
                    g1.Children.Add(d3);

                use_0.Children.Add(g1);

            dg.Children.Add(use_0);

            return dg;
        }

        private static DrawingGroup CreateLogo_cloudflare()
        {
            var dg = new DrawingGroup();
            var d0 = new GeometryDrawing();
            d0.Geometry = Geometry.Parse("m202.357 49.394-5.311-2.124C172.085 103.434 72.786 69.289 66.81 85.997c-.996 11.286 54.227 2.146 93.706 4.059 12.039.583 18.076 9.671 12.964 24.484l10.069.031c11.615-36.209 48.683-17.73 50.232-29.68-2.545-7.857-42.601 0-31.425-35.497Z");
            SetBrush(d0, "#FFF");
            dg.Children.Add(d0);

            var d1 = new GeometryDrawing();
            d1.Geometry = Geometry.Parse("M176.332 108.348c1.593-5.31 1.062-10.622-1.593-13.809-2.656-3.187-6.374-5.31-11.154-5.842L71.17 87.634c-.531 0-1.062-.53-1.593-.53-.531-.532-.531-1.063 0-1.594.531-1.062 1.062-1.594 2.124-1.594l92.946-1.062c11.154-.53 22.839-9.56 27.087-20.182l5.312-13.809c0-.532.531-1.063 0-1.594C191.203 20.182 166.772 0 138.091 0 111.535 0 88.697 16.995 80.73 40.896c-5.311-3.718-11.684-5.843-19.12-5.31-12.747 1.061-22.838 11.683-24.432 24.43-.531 3.187 0 6.374.532 9.56C16.996 70.107 0 87.103 0 108.348c0 2.124 0 3.718.531 5.842 0 1.063 1.062 1.594 1.594 1.594h170.489c1.062 0 2.125-.53 2.125-1.594l1.593-5.842Z");
            SetBrush(d1, "#F4811F");
            dg.Children.Add(d1);

            var d2 = new GeometryDrawing();
            d2.Geometry = Geometry.Parse("M205.544 48.863h-2.656c-.531 0-1.062.53-1.593 1.062l-3.718 12.747c-1.593 5.31-1.062 10.623 1.594 13.809 2.655 3.187 6.373 5.31 11.153 5.843l19.652 1.062c.53 0 1.062.53 1.593.53.53.532.53 1.063 0 1.594-.531 1.063-1.062 1.594-2.125 1.594l-20.182 1.062c-11.154.53-22.838 9.56-27.087 20.182l-1.063 4.78c-.531.532 0 1.594 1.063 1.594h70.108c1.062 0 1.593-.531 1.593-1.593 1.062-4.25 2.124-9.03 2.124-13.81 0-27.618-22.838-50.456-50.456-50.456");
            SetBrush(d2, "#FAAD3F");
            dg.Children.Add(d2);

            return dg;
        }

        private static DrawingGroup CreateLogo_openai()
        {
            var dg = new DrawingGroup();
            var d0 = new GeometryDrawing();
            d0.Geometry = Geometry.Parse("M9.205 8.658v-2.26c0-.19.072-.333.238-.428l4.543-2.616c.619-.357 1.356-.523 2.117-.523 2.854 0 4.662 2.212 4.662 4.566 0 .167 0 .357-.024.547l-4.71-2.759a.797.797 0 00-.856 0l-5.97 3.473zm10.609 8.8V12.06c0-.333-.143-.57-.429-.737l-5.97-3.473 1.95-1.118a.433.433 0 01.476 0l4.543 2.617c1.309.76 2.189 2.378 2.189 3.948 0 1.808-1.07 3.473-2.76 4.163zM7.802 12.703l-1.95-1.142c-.167-.095-.239-.238-.239-.428V5.899c0-2.545 1.95-4.472 4.591-4.472 1 0 1.927.333 2.712.928L8.23 5.067c-.285.166-.428.404-.428.737v6.898zM12 15.128l-2.795-1.57v-3.33L12 8.658l2.795 1.57v3.33L12 15.128zm1.796 7.23c-1 0-1.927-.332-2.712-.927l4.686-2.712c.285-.166.428-.404.428-.737v-6.898l1.974 1.142c.167.095.238.238.238.428v5.233c0 2.545-1.974 4.472-4.614 4.472zm-5.637-5.303l-4.544-2.617c-1.308-.761-2.188-2.378-2.188-3.948A4.482 4.482 0 014.21 6.327v5.423c0 .333.143.571.428.738l5.947 3.449-1.95 1.118a.432.432 0 01-.476 0zm-.262 3.9c-2.688 0-4.662-2.021-4.662-4.519 0-.19.024-.38.047-.57l4.686 2.71c.286.167.571.167.856 0l5.97-3.448v2.26c0 .19-.07.333-.237.428l-4.543 2.616c-.619.357-1.356.523-2.117.523zm5.899 2.83a5.947 5.947 0 005.827-4.756C22.287 18.339 24 15.84 24 13.296c0-1.665-.713-3.282-1.998-4.448.119-.5.19-.999.19-1.498 0-3.401-2.759-5.947-5.946-5.947-.642 0-1.26.095-1.88.31A5.962 5.962 0 0010.205 0a5.947 5.947 0 00-5.827 4.757C1.713 5.447 0 7.945 0 10.49c0 1.666.713 3.283 1.998 4.448-.119.5-.19 1-.19 1.499 0 3.401 2.759 5.946 5.946 5.946.642 0 1.26-.095 1.88-.309a5.96 5.96 0 004.162 1.713z");
            SetBrush(d0, "#FFFFFF");
            dg.Children.Add(d0);

            return dg;
        }

        private static DrawingGroup CreateLogo_gemini()
        {
            var dg = new DrawingGroup();
            var brush_geminiGrad = new LinearGradientBrush
            {
                StartPoint = new RelativePoint(0.0, 0.0, RelativeUnit.Relative),
                EndPoint = new RelativePoint(1.0, 1.0, RelativeUnit.Relative),
                GradientStops = new GradientStops
                {
                    new GradientStop(Color.Parse("#FF1B72E8"), 0.0),
                    new GradientStop(Color.Parse("#FF8E75D7"), 0.35),
                    new GradientStop(Color.Parse("#FFE96A8D"), 0.7),
                    new GradientStop(Color.Parse("#FFF4B400"), 1.0)
                }
            };

            var d0 = new GeometryDrawing();
            d0.Geometry = Geometry.Parse("M141.201 4.886c2.282-6.17 11.042-6.071 13.184.148l5.985 17.37a184.004 184.004 0 0 0 111.257 113.049l19.304 6.997c6.143 2.227 6.156 10.91.02 13.155l-19.35 7.082a184.001 184.001 0 0 0-109.495 109.385l-7.573 20.629c-2.241 6.105-10.869 6.121-13.133.025l-7.908-21.296a184 184 0 0 0-109.02-108.658l-19.698-7.239c-6.102-2.243-6.118-10.867-.025-13.132l20.083-7.467A183.998 183.998 0 0 0 133.291 26.28l7.91-21.394Z");
            d0.Brush = brush_geminiGrad;
            dg.Children.Add(d0);

            return dg;
        }

        private static DrawingGroup CreateLogo_claude()
        {
            var dg = new DrawingGroup();
            var d0 = new GeometryDrawing();
            d0.Geometry = Geometry.Parse("m4.7144 15.9555 4.7174-2.6471.079-.2307-.079-.1275h-.2307l-.7893-.0486-2.6956-.0729-2.3375-.0971-2.2646-.1214-.5707-.1215-.5343-.7042.0546-.3522.4797-.3218.686.0608 1.5179.1032 2.2767.1578 1.6514.0972 2.4468.255h.3886l.0546-.1579-.1336-.0971-.1032-.0972L6.973 9.8356l-2.55-1.6879-1.3356-.9714-.7225-.4918-.3643-.4614-.1578-1.0078.6557-.7225.8803.0607.2246.0607.8925.686 1.9064 1.4754 2.4893 1.8336.3643.3035.1457-.1032.0182-.0728-.164-.2733-1.3539-2.4467-1.445-2.4893-.6435-1.032-.17-.6194c-.0607-.255-.1032-.4674-.1032-.7285L6.287.1335 6.6997 0l.9957.1336.419.3642.6192 1.4147 1.0018 2.2282 1.5543 3.0296.4553.8985.2429.8318.091.255h.1579v-.1457l.1275-1.706.2368-2.0947.2307-2.6957.0789-.7589.3764-.9107.7468-.4918.5828.2793.4797.686-.0668.4433-.2853 1.8517-.5586 2.9021-.3643 1.9429h.2125l.2429-.2429.9835-1.3053 1.6514-2.0643.7286-.8196.85-.9046.5464-.4311h1.0321l.759 1.1293-.34 1.1657-1.0625 1.3478-.8804 1.1414-1.2628 1.7-.7893 1.36.0729.1093.1882-.0183 2.8535-.607 1.5421-.2794 1.8396-.3157.8318.3886.091.3946-.3278.8075-1.967.4857-2.3072.4614-3.4364.8136-.0425.0304.0486.0607 1.5482.1457.6618.0364h1.621l3.0175.2247.7892.522.4736.6376-.079.4857-1.2142.6193-1.6393-.3886-3.825-.9107-1.3113-.3279h-.1822v.1093l1.0929 1.0686 2.0035 1.8092 2.5075 2.3314.1275.5768-.3218.4554-.34-.0486-2.2039-1.6575-.85-.7468-1.9246-1.621h-.1275v.17l.4432.6496 2.3436 3.5214.1214 1.0807-.17.3521-.6071.2125-.6679-.1214-1.3721-1.9246L14.38 17.959l-1.1414-1.9428-.1397.079-.674 7.2552-.3156.3703-.7286.2793-.6071-.4614-.3218-.7468.3218-1.4753.3886-1.9246.3157-1.53.2853-1.9004.17-.6314-.0121-.0425-.1397.0182-1.4328 1.9672-2.1796 2.9446-1.7243 1.8456-.4128.164-.7164-.3704.0667-.6618.4008-.5889 2.386-3.0357 1.4389-1.882.929-1.0868-.0062-.1579h-.0546l-6.3385 4.1164-1.1293.1457-.4857-.4554.0608-.7467.2307-.2429 1.9064-1.3114Z");
            SetBrush(d0, "#D97757");
            dg.Children.Add(d0);

            return dg;
        }

        private static DrawingGroup CreateLogo_cursor()
        {
            var dg = new DrawingGroup();
            var d0 = new GeometryDrawing();
            d0.Geometry = Geometry.Parse("M457.43,125.94L244.42,2.96c-6.84-3.95-15.28-3.95-22.12,0L9.3,125.94c-5.75,3.32-9.3,9.46-9.3,16.11v247.99c0,6.65,3.55,12.79,9.3,16.11l213.01,122.98c6.84,3.95,15.28,3.95,22.12,0l213.01-122.98c5.75-3.32,9.3-9.46,9.3-16.11v-247.99c0-6.65-3.55-12.79-9.3-16.11h-.01ZM444.05,151.99l-205.63,356.16c-1.39,2.4-5.06,1.42-5.06-1.36v-233.21c0-4.66-2.49-8.97-6.53-11.31L24.87,145.67c-2.4-1.39-1.42-5.06,1.36-5.06h411.26c5.84,0,9.49,6.33,6.57,11.39h-.01Z");
            SetBrush(d0, "#edecec");
            dg.Children.Add(d0);

            return dg;
        }

        private static DrawingGroup CreateLogo_github_copilot()
        {
            var dg = new DrawingGroup();
            var d0 = new GeometryDrawing();
            d0.Geometry = Geometry.Parse("M205.3 31.4c14 14.8 20 35.2 22.5 63.6 6.6 0 12.8 1.5 17 7.2l7.8 10.6c2.2 3 3.4 6.6 3.4 10.4v28.7a12 12 0 0 1-4.8 9.5C215.9 187.2 172.3 208 128 208c-49 0-98.2-28.3-123.2-46.6a12 12 0 0 1-4.8-9.5v-28.7c0-3.8 1.2-7.4 3.4-10.5l7.8-10.5c4.2-5.7 10.4-7.2 17-7.2 2.5-28.4 8.4-48.8 22.5-63.6C77.3 3.2 112.6 0 127.6 0h.4c14.7 0 50.4 2.9 77.3 31.4ZM128 78.7c-3 0-6.5.2-10.3.6a27.1 27.1 0 0 1-6 12.1 45 45 0 0 1-32 13c-6.8 0-13.9-1.5-19.7-5.2-5.5 1.9-10.8 4.5-11.2 11-.5 12.2-.6 24.5-.6 36.8 0 6.1 0 12.3-.2 18.5 0 3.6 2.2 6.9 5.5 8.4C79.9 185.9 105 192 128 192s48-6 74.5-18.1a9.4 9.4 0 0 0 5.5-8.4c.3-18.4 0-37-.8-55.3-.4-6.6-5.7-9.1-11.2-11-5.8 3.7-13 5.1-19.7 5.1a45 45 0 0 1-32-12.9 27.1 27.1 0 0 1-6-12.1c-3.4-.4-6.9-.5-10.3-.6Zm-27 44c5.8 0 10.5 4.6 10.5 10.4v19.2a10.4 10.4 0 0 1-20.8 0V133c0-5.8 4.6-10.4 10.4-10.4Zm53.4 0c5.8 0 10.4 4.6 10.4 10.4v19.2a10.4 10.4 0 0 1-20.8 0V133c0-5.8 4.7-10.4 10.4-10.4Zm-73-94.4c-11.2 1.1-20.6 4.8-25.4 10-10.4 11.3-8.2 40.1-2.2 46.2A31.2 31.2 0 0 0 75 91.7c6.8 0 19.6-1.5 30.1-12.2 4.7-4.5 7.5-15.7 7.2-27-.3-9.1-2.9-16.7-6.7-19.9-4.2-3.6-13.6-5.2-24.2-4.3Zm69 4.3c-3.8 3.2-6.4 10.8-6.7 19.9-.3 11.3 2.5 22.5 7.2 27a41.7 41.7 0 0 0 30 12.2c8.9 0 17-2.9 21.3-7.2 6-6.1 8.2-34.9-2.2-46.3-4.8-5-14.2-8.8-25.4-9.9-10.6-1-20 .7-24.2 4.3ZM128 56c-2.6 0-5.6.2-9 .5.4 1.7.5 3.7.7 5.7 0 1.5 0 3-.2 4.5 3.2-.3 6-.3 8.5-.3 2.6 0 5.3 0 8.5.3-.2-1.6-.2-3-.2-4.5.2-2 .3-4 .7-5.7-3.4-.3-6.4-.5-9-.5Z");
            SetBrush(d0, "#fff");
            dg.Children.Add(d0);

            return dg;
        }

        private static DrawingGroup CreateLogo_hugging_face()
        {
            var dg = new DrawingGroup();
            var g0 = new DrawingGroup();
                var g1 = new DrawingGroup();
                    var g2 = new DrawingGroup();
                        var g3 = new DrawingGroup();
                            var g4 = new DrawingGroup();
                                var g5 = new DrawingGroup();
                                    var d6 = new GeometryDrawing();
                                    d6.Geometry = Geometry.Parse("M93.7930402,70.08 C94.5430402,72.24 94.3630402,74.54 93.3630402,76.54 C92.6430402,78 91.6130402,79.13 90.3530402,80.14 C88.8330402,81.34 86.9430402,82.36 84.6630402,83.34 C81.9430402,84.5 78.6230402,85.59 77.1030402,85.99 C73.2130402,87 69.4730402,87.64 65.6830402,87.67 C60.2630402,87.72 55.5930402,86.44 52.2730402,83.17 C50.5530402,83.38 48.8130402,83.5 47.0630402,83.5 C45.4030402,83.5 43.7630402,83.4 42.1330402,83.2 C38.8030402,86.45 34.1530402,87.72 28.7530402,87.67 C24.9630402,87.64 21.2230402,87 17.3230402,85.99 C15.8130402,85.59 12.4930402,84.5 9.77304019,83.34 C7.49304019,82.36 5.60304019,81.34 4.09304019,80.14 C2.82304019,79.13 1.79304019,78 1.07304019,76.54 C0.0830401858,74.54 -0.106959814,72.24 0.653040186,70.08 C-0.0469598142,68.43 -0.226959814,66.54 0.323040186,64.45 C0.573040186,63.5 0.983040186,62.62 1.50304019,61.84 C1.39304019,61.43 1.30304019,61.01 1.24304019,60.55 C0.863040186,57.81 1.81304019,55.31 3.60304019,53.37 C4.48304019,52.4 5.43304019,51.73 6.42304019,51.3 C5.69304019,48.2 5.31304019,45.01 5.31304019,41.75 C5.31304019,18.69 24.0030402,0 47.0630402,0 C54.9830402,0 62.3930402,2.2 68.7130402,6.04 C69.8530402,6.74 70.9730402,7.49 72.0430402,8.29 C72.5730402,8.69 73.1030402,9.1 73.6130402,9.53 C74.1330402,9.95 74.6430402,10.39 75.1330402,10.84 C76.6130402,12.19 78.0030402,13.64 79.2730402,15.19 C79.7030402,15.7 80.1130402,16.23 80.5130402,16.77 C81.3230402,17.84 82.0730402,18.95 82.7630402,20.1 C83.8130402,21.82 84.7330402,23.62 85.5330402,25.49 C86.0630402,26.74 86.5230402,28.02 86.9330402,29.33 C87.5430402,31.29 88.0130402,33.31 88.3330402,35.39 C88.4330402,36.08 88.5230402,36.78 88.5930402,37.48 C88.7330402,38.88 88.8130402,40.3 88.8130402,41.75 C88.8130402,44.97 88.4330402,48.13 87.7230402,51.18 C88.8230402,51.61 89.8630402,52.31 90.8330402,53.37 C92.6230402,55.31 93.5730402,57.82 93.1930402,60.56 C93.1330402,61.01 93.0430402,61.43 92.9330402,61.84 C93.4530402,62.62 93.8630402,63.5 94.1130402,64.45 C94.6630402,66.54 94.4830402,68.43 93.7930402,70.08");
                                    SetBrush(d6, "#FFFFFF");
                                    g5.Children.Add(d6);

                                    var d7 = new GeometryDrawing();
                                    d7.Geometry = new EllipseGeometry { Center = new Point(46.75, 41.75), RadiusX = 34.75, RadiusY = 34.75 };
                                    SetBrush(d7, "#FFD21E");
                                    g5.Children.Add(d7);

                                    var d8 = new GeometryDrawing();
                                    d8.Geometry = Geometry.Parse("M81.5,41.75 C81.5,22.5581049 65.9418951,7 46.75,7 C27.5581049,7 12,22.5581049 12,41.75 C12,60.9418951 27.5581049,76.5 46.75,76.5 C65.9418951,76.5 81.5,60.9418951 81.5,41.75 Z M8,41.75 C8,20.3489659 25.3489659,3 46.75,3 C68.1510341,3 85.5,20.3489659 85.5,41.75 C85.5,63.1510341 68.1510341,80.5 46.75,80.5 C25.3489659,80.5 8,63.1510341 8,41.75 Z");
                                    SetBrush(d8, "#FFAC03");
                                    g5.Children.Add(d8);

                                    var d9 = new GeometryDrawing();
                                    var geom_d9 = Geometry.Parse("M57.1723547,31.7151181 C58.0863134,32.7107502 57.3040427,35.2620959 58.7620957,35.2620959 C61.5235194,35.2620959 63.7620957,33.0235196 63.7620957,30.2620959 C63.7620957,27.5006721 61.5235194,25.2620959 58.7620957,25.2620959 C56.0006719,25.2620959 53.7620957,27.5006721 53.7620957,30.2620959 C53.7620957,31.5654666 56.3553563,30.8251108 57.1723547,31.7151181 Z");
                                    geom_d9.Transform = new MatrixTransform(new Matrix(1.0, 0.0, 0.0, 1.0, 58.762096, 30.262096));
                                    d9.Geometry = geom_d9;
                                    SetBrush(d9, "#3A3B45");
                                    g5.Children.Add(d9);

                                    var d10 = new GeometryDrawing();
                                    var geom_d10 = Geometry.Parse("M32.1723553,31.7151181 C33.086314,32.7107502 32.3040433,35.2620959 33.7620963,35.2620959 C36.52352,35.2620959 38.7620963,33.0235196 38.7620963,30.2620959 C38.7620963,27.5006721 36.52352,25.2620959 33.7620963,25.2620959 C31.0006725,25.2620959 28.7620963,27.5006721 28.7620963,30.2620959 C28.7620963,31.5654666 31.3553569,30.8251108 32.1723553,31.7151181 Z");
                                    geom_d10.Transform = new MatrixTransform(new Matrix(1.0, 0.0, 0.0, 1.0, 33.762096, 30.262096));
                                    d10.Geometry = geom_d10;
                                    SetBrush(d10, "#3A3B45");
                                    g5.Children.Add(d10);

                                    var g11 = new DrawingGroup();
                                    g11.Transform = new MatrixTransform(new Matrix(1.0, 0.0, 0.0, 1.0, 33.5, 41.5));
                                        var g12 = new DrawingGroup();
                                            var d13 = new GeometryDrawing();
                                            d13.Geometry = Geometry.Parse("M13,14.7890193 C22.8284801,14.7890193 26,6.02605902 26,1.5261751 C26,-0.812484109 24.4279133,-0.0763570998 21.9099482,1.17020987 C19.5830216,2.32219957 16.4482998,3.91011313 13,3.91011313 C5.82029825,3.91011313 0,-2.97370882 0,1.5261751 C0,6.02605902 3.17151989,14.7890193 13,14.7890193 Z");
                                            SetBrush(d13, "#FFFFFF");
                                            g12.Children.Add(d13);

                                        g11.Children.Add(g12);

                                        var g14 = new DrawingGroup();
                                            var g15 = new DrawingGroup();
                                            g14.Children.Add(g15);

                                            var d16 = new GeometryDrawing();
                                            d16.Geometry = Geometry.Parse("M13.25,25 C18.0399291,25 21.9229338,21.1169953 21.9229338,16.3270662 C21.9229338,12.5962324 19.5672252,9.41560375 16.2620987,8.19147116 C16.1404592,8.14641904 16.0175337,8.10401696 15.8933923,8.06433503 C15.0599892,7.79793679 14.1717882,10.6623144 13.25,10.6623144 C12.3886883,10.6623144 11.5567012,7.77968641 10.7713426,8.01349068 C7.18916268,9.07991937 4.57706621,12.3984489 4.57706621,16.3270662 C4.57706621,21.1169953 8.46007093,25 13.25,25 Z");
                                            SetBrush(d16, "#EF4E4E");
                                            g14.Children.Add(d16);

                                        g11.Children.Add(g14);

                                    g5.Children.Add(g11);

                                    var d17 = new GeometryDrawing();
                                    d17.Geometry = new EllipseGeometry { Center = new Point(70.25, 33.75), RadiusX = 3.25, RadiusY = 3.25 };
                                    SetBrush(d17, "#FFD21E");
                                    g5.Children.Add(d17);

                                    var d18 = new GeometryDrawing();
                                    d18.Geometry = new EllipseGeometry { Center = new Point(23.75, 33.75), RadiusX = 3.25, RadiusY = 3.25 };
                                    SetBrush(d18, "#FFD21E");
                                    g5.Children.Add(d18);

                                g4.Children.Add(g5);

                            g3.Children.Add(g4);

                        g2.Children.Add(g3);

                        var g19 = new DrawingGroup();
                        g19.Transform = new MatrixTransform(new Matrix(1.0, 0.0, 0.0, 1.0, 3.0, 48.0));
                            var d20 = new GeometryDrawing();
                            d20.Geometry = Geometry.Parse("M14.0619453,0 L14.0619453,0 C12.4429453,0 10.9959453,0.665 9.98694534,1.871 C9.36294534,2.618 8.71094534,3.822 8.65794534,5.625 C7.97894534,5.43 7.32594534,5.321 6.71594534,5.321 C5.16594534,5.321 3.76594534,5.915 2.77594534,6.994 C1.50394534,8.379 0.938945345,10.081 1.18494534,11.784 C1.30194534,12.595 1.57294534,13.322 1.97794534,13.995 C1.12394534,14.686 0.494945345,15.648 0.190945345,16.805 C-0.0470546551,17.712 -0.291054655,19.601 0.982945345,21.547 C0.901945345,21.674 0.825945345,21.806 0.754945345,21.941 C-0.0110546551,23.395 -0.0600546551,25.038 0.615945345,26.568 C1.64094534,28.887 4.18794534,30.714 9.13394534,32.675 C12.2109453,33.895 15.0259453,34.675 15.0509453,34.682 C19.1189453,35.737 22.7979453,36.273 25.9829453,36.273 C31.8369453,36.273 36.0279453,34.48 38.4399453,30.944 C42.3219453,25.25 41.7669453,20.042 36.7439453,15.022 C33.9639453,12.244 32.1159453,8.148 31.7309453,7.249 C30.9549453,4.587 28.9029453,1.628 25.4919453,1.628 L25.4909453,1.628 C25.2039453,1.628 24.9139453,1.651 24.6279453,1.696 C23.1339453,1.931 21.8279453,2.791 20.8949453,4.085 C19.8879453,2.833 18.9099453,1.837 18.0249453,1.275 C16.6909453,0.429 15.3579453,0 14.0619453,0 M14.0619453,4 C14.5719453,4 15.1949453,4.217 15.8819453,4.653 C18.0149453,6.006 22.1309453,13.081 23.6379453,15.833 C24.1429453,16.755 25.0059453,17.145 25.7829453,17.145 C27.3249453,17.145 28.5289453,15.612 25.9239453,13.664 C22.0069453,10.733 23.3809453,5.942 25.2509453,5.647 C25.3329453,5.634 25.4139453,5.628 25.4919453,5.628 C27.1919453,5.628 27.9419453,8.558 27.9419453,8.558 C27.9419453,8.558 30.1399453,14.078 33.9159453,17.851 C37.6919453,21.625 37.8869453,24.654 35.1349453,28.69 C33.2579453,31.442 29.6649453,32.273 25.9829453,32.273 C22.1639453,32.273 18.2489453,31.379 16.0549453,30.81 C15.9469453,30.782 2.60394534,27.013 4.29394534,23.805 C4.57794534,23.266 5.04594534,23.05 5.63494534,23.05 C8.01494534,23.05 12.3439453,26.592 14.2049453,26.592 C14.6209453,26.592 14.9139453,26.415 15.0339453,25.983 C15.8269453,23.138 2.97694534,21.942 4.05994534,17.821 C4.25094534,17.092 4.76894534,16.796 5.49694534,16.797 C8.64194534,16.797 15.6979453,22.328 17.1769453,22.328 C17.2899453,22.328 17.3709453,22.295 17.4149453,22.225 C18.1559453,21.029 17.7499453,20.194 12.5269453,17.033 C7.30394534,13.871 3.63794534,11.969 5.72294534,9.699 C5.96294534,9.437 6.30294534,9.321 6.71594534,9.321 C9.88694534,9.322 17.3789453,16.14 17.3789453,16.14 C17.3789453,16.14 19.4009453,18.243 20.6239453,18.243 C20.9049453,18.243 21.1439453,18.132 21.3059453,17.858 C22.1729453,16.396 13.2529453,9.636 12.7499453,6.847 C12.4089453,4.957 12.9889453,4 14.0619453,4");
                            SetBrush(d20, "#FFAC03");
                            g19.Children.Add(d20);

                            var d21 = new GeometryDrawing();
                            d21.Geometry = Geometry.Parse("M35.1348,28.6899 C37.8868,24.6539 37.6918,21.6249 33.9158,17.8509 C30.1398,14.0779 27.9418,8.5579 27.9418,8.5579 C27.9418,8.5579 27.1208,5.3519 25.2508,5.6469 C23.3808,5.9419 22.0078,10.7329 25.9248,13.6639 C29.8418,16.5939 25.1448,18.5849 23.6378,15.8329 C22.1308,13.0809 18.0158,6.0059 15.8818,4.6529 C13.7488,3.2999 12.2468,4.0579 12.7498,6.8469 C13.2528,9.6359 22.1738,16.3959 21.3058,17.8589 C20.4378,19.3209 17.3788,16.1399 17.3788,16.1399 C17.3788,16.1399 7.8068,7.4289 5.7228,9.6989 C3.6388,11.9689 7.3038,13.8709 12.5268,17.0329 C17.7508,20.1939 18.1558,21.0289 17.4148,22.2249 C16.6728,23.4209 5.1428,13.6999 4.0598,17.8209 C2.9778,21.9419 15.8268,23.1379 15.0338,25.9829 C14.2408,28.8289 5.9828,20.5979 4.2938,23.8049 C2.6038,27.0129 15.9468,30.7819 16.0548,30.8099 C20.3648,31.9279 31.3108,34.2969 35.1348,28.6899");
                            SetBrush(d21, "#FFD21E");
                            g19.Children.Add(d21);

                        g2.Children.Add(g19);

                        var g22 = new DrawingGroup();
                        g22.Transform = new MatrixTransform(new Matrix(1.0, 0.0, 0.0, 1.0, 70.5, 66.5));
                            var d23 = new GeometryDrawing();
                            d23.Geometry = Geometry.Parse("M14.0619453,0 L14.0619453,0 C12.4429453,0 10.9959453,0.665 9.98694534,1.871 C9.36294534,2.618 8.71094534,3.822 8.65794534,5.625 C7.97894534,5.43 7.32594534,5.321 6.71594534,5.321 C5.16594534,5.321 3.76594534,5.915 2.77594534,6.994 C1.50394534,8.379 0.938945345,10.081 1.18494534,11.784 C1.30194534,12.595 1.57294534,13.322 1.97794534,13.995 C1.12394534,14.686 0.494945345,15.648 0.190945345,16.805 C-0.0470546551,17.712 -0.291054655,19.601 0.982945345,21.547 C0.901945345,21.674 0.825945345,21.806 0.754945345,21.941 C-0.0110546551,23.395 -0.0600546551,25.038 0.615945345,26.568 C1.64094534,28.887 4.18794534,30.714 9.13394534,32.675 C12.2109453,33.895 15.0259453,34.675 15.0509453,34.682 C19.1189453,35.737 22.7979453,36.273 25.9829453,36.273 C31.8369453,36.273 36.0279453,34.48 38.4399453,30.944 C42.3219453,25.25 41.7669453,20.042 36.7439453,15.022 C33.9639453,12.244 32.1159453,8.148 31.7309453,7.249 C30.9549453,4.587 28.9029453,1.628 25.4919453,1.628 L25.4909453,1.628 C25.2039453,1.628 24.9139453,1.651 24.6279453,1.696 C23.1339453,1.931 21.8279453,2.791 20.8949453,4.085 C19.8879453,2.833 18.9099453,1.837 18.0249453,1.275 C16.6909453,0.429 15.3579453,0 14.0619453,0 M14.0619453,4 C14.5719453,4 15.1949453,4.217 15.8819453,4.653 C18.0149453,6.006 22.1309453,13.081 23.6379453,15.833 C24.1429453,16.755 25.0059453,17.145 25.7829453,17.145 C27.3249453,17.145 28.5289453,15.612 25.9239453,13.664 C22.0069453,10.733 23.3809453,5.942 25.2509453,5.647 C25.3329453,5.634 25.4139453,5.628 25.4919453,5.628 C27.1919453,5.628 27.9419453,8.558 27.9419453,8.558 C27.9419453,8.558 30.1399453,14.078 33.9159453,17.851 C37.6919453,21.625 37.8869453,24.654 35.1349453,28.69 C33.2579453,31.442 29.6649453,32.273 25.9829453,32.273 C22.1639453,32.273 18.2489453,31.379 16.0549453,30.81 C15.9469453,30.782 2.60394534,27.013 4.29394534,23.805 C4.57794534,23.266 5.04594534,23.05 5.63494534,23.05 C8.01494534,23.05 12.3439453,26.592 14.2049453,26.592 C14.6209453,26.592 14.9139453,26.415 15.0339453,25.983 C15.8269453,23.138 2.97694534,21.942 4.05994534,17.821 C4.25094534,17.092 4.76894534,16.796 5.49694534,16.797 C8.64194534,16.797 15.6979453,22.328 17.1769453,22.328 C17.2899453,22.328 17.3709453,22.295 17.4149453,22.225 C18.1559453,21.029 17.7499453,20.194 12.5269453,17.033 C7.30394534,13.871 3.63794534,11.969 5.72294534,9.699 C5.96294534,9.437 6.30294534,9.321 6.71594534,9.321 C9.88694534,9.322 17.3789453,16.14 17.3789453,16.14 C17.3789453,16.14 19.4009453,18.243 20.6239453,18.243 C20.9049453,18.243 21.1439453,18.132 21.3059453,17.858 C22.1729453,16.396 13.2529453,9.636 12.7499453,6.847 C12.4089453,4.957 12.9889453,4 14.0619453,4");
                            SetBrush(d23, "#FFAC03");
                            g22.Children.Add(d23);

                            var d24 = new GeometryDrawing();
                            d24.Geometry = Geometry.Parse("M35.1348,28.6899 C37.8868,24.6539 37.6918,21.6249 33.9158,17.8509 C30.1398,14.0779 27.9418,8.5579 27.9418,8.5579 C27.9418,8.5579 27.1208,5.3519 25.2508,5.6469 C23.3808,5.9419 22.0078,10.7329 25.9248,13.6639 C29.8418,16.5939 25.1448,18.5849 23.6378,15.8329 C22.1308,13.0809 18.0158,6.0059 15.8818,4.6529 C13.7488,3.2999 12.2468,4.0579 12.7498,6.8469 C13.2528,9.6359 22.1738,16.3959 21.3058,17.8589 C20.4378,19.3209 17.3788,16.1399 17.3788,16.1399 C17.3788,16.1399 7.8068,7.4289 5.7228,9.6989 C3.6388,11.9689 7.3038,13.8709 12.5268,17.0329 C17.7508,20.1939 18.1558,21.0289 17.4148,22.2249 C16.6728,23.4209 5.1428,13.6999 4.0598,17.8209 C2.9778,21.9419 15.8268,23.1379 15.0338,25.9829 C14.2408,28.8289 5.9828,20.5979 4.2938,23.8049 C2.6038,27.0129 15.9468,30.7819 16.0548,30.8099 C20.3648,31.9279 31.3108,34.2969 35.1348,28.6899");
                            SetBrush(d24, "#FFD21E");
                            g22.Children.Add(d24);

                        g2.Children.Add(g22);

                    g1.Children.Add(g2);

                g0.Children.Add(g1);

            dg.Children.Add(g0);

            return dg;
        }

        private static DrawingGroup CreateLogo_perplexity()
        {
            var dg = new DrawingGroup();
            var d0 = new GeometryDrawing();
            d0.Geometry = Geometry.Parse("M22.3977 7.0896h-2.3106V.0676l-7.5094 6.3542V.1577h-1.1554v6.1966L4.4904 0v7.0896H1.6023v10.3976h2.8882V24l6.932-6.3591v6.2005h1.1554v-6.0469l6.9318 6.1807v-6.4879h2.8882V7.0896zm-3.4657-4.531v4.531h-5.355l5.355-4.531zm-13.2862.0676 4.8691 4.4634H5.6458V2.6262zM2.7576 16.332V8.245h7.8476l-6.1149 6.1147v1.9723H2.7576zm2.8882 5.0404v-3.8852h.0001v-2.6488l5.7763-5.7764v7.0111l-5.7764 5.2993zm12.7086.0248-5.7766-5.1509V9.0618l5.7766 5.7766v6.5588zm2.8882-5.0652h-1.733v-1.9723L13.3948 8.245h7.8478v8.087z");
            SetBrush(d0, "#1FB8CD");
            dg.Children.Add(d0);

            return dg;
        }

        private static DrawingGroup CreateLogo_elevenlabs()
        {
            var dg = new DrawingGroup();
            var d0 = new GeometryDrawing();
            d0.Geometry = Geometry.Parse("M4.6035 0v24h4.9317V0zm9.8613 0v24h4.9317V0z");
            SetBrush(d0, "#FFFFFF");
            dg.Children.Add(d0);

            return dg;
        }

        private static DrawingGroup CreateLogo_poe()
        {
            var dg = new DrawingGroup();
            var d0 = new GeometryDrawing();
            d0.Geometry = Geometry.Parse("M24 12.513V8.36c0-.888-.717-1.608-1.603-1.615h-.013c-.498-.009-1.194-.123-1.688-.619-.44-.439-.584-1.172-.622-1.783l-.001.003c-.002-.014-.002-.03-.003-.044l-.001-.03a1.616 1.616 0 0 0-1.607-1.45H5.54a1.59 1.59 0 0 0-.164.008l-.055.009c-.034.004-.068.008-.102.015l-.069.017c-.028.008-.056.013-.083.022-.024.007-.045.015-.07.024-.026.01-.053.018-.08.03-.021.008-.042.02-.063.029-.027.013-.054.024-.08.038l-.059.034c-.025.015-.052.03-.077.047a.967.967 0 0 0-.061.045c-.021.015-.044.03-.065.05a1.21 1.21 0 0 0-.099.09c-.006.005-.013.01-.018.016l-.014.016a1.59 1.59 0 0 0-.094.102c-.017.02-.03.042-.046.062-.016.021-.033.042-.047.063l-.045.074-.037.062-.036.076a.682.682 0 0 0-.058.143l-.027.075-.02.074a.773.773 0 0 0-.018.078c-.006.03-.009.058-.013.088-.003.022-.008.045-.01.069-.003.022-.003.045-.004.068l-.002-.002c-.036.61-.182 1.345-.62 1.784-.496.495-1.191.61-1.69.618h-.012c-.05 0-.1.003-.147.007a1.27 1.27 0 0 0-.072.012c-.029.004-.057.007-.084.012l-.082.02-.072.018c-.026.009-.052.019-.079.027-.024.009-.048.016-.07.026-.024.01-.048.022-.072.034a.767.767 0 0 0-.072.033l-.068.04-.068.041a1.228 1.228 0 0 0-.072.054c-.018.014-.037.026-.053.04a1.627 1.627 0 0 0-.226.227c-.015.016-.027.036-.041.053a1.398 1.398 0 0 0-.054.074c-.016.022-.028.045-.041.067L.19 7.6c-.012.023-.022.047-.033.07l-.034.073c-.01.024-.017.046-.026.07-.01.027-.02.053-.027.08-.007.023-.012.047-.018.071l-.02.082-.012.084c-.003.024-.009.048-.01.072-.007.052-.01.106-.01.16v4.152c0 .888.717 1.609 1.603 1.616h.01c.5.008 1.196.123 1.69.618.43.43.577 1.143.618 1.746v4.13c0 .524.66.754.986.346l2.333-2.92h11.22c.861 0 1.563-.675 1.611-1.524l.001.003c.037-.61.183-1.344.622-1.783.495-.496 1.19-.61 1.689-.619h.012c.044 0 .088-.003.132-.007l.022-.001A1.613 1.613 0 0 0 24 12.513zm-3.85 1.69c-.502.503-1.215.613-1.717.619H5.566c-.501-.006-1.215-.114-1.717-.618-.408-.409-.565-1.117-.618-1.744V8.415c.052-.627.209-1.337.618-1.745.503-.503 1.216-.613 1.717-.619h12.867c.502.006 1.216.115 1.718.619.409.41.564 1.117.618 1.744v4.041c-.052.63-.209 1.339-.618 1.749zM8.424 7.99c-.892 0-1.615.723-1.615 1.615v1.616a1.615 1.615 0 1 0 3.23 0V9.604c0-.892-.723-1.615-1.615-1.615Zm7.154 0c-.893 0-1.616.723-1.616 1.615v1.616a1.615 1.615 0 1 0 3.231 0V9.604c0-.892-.723-1.615-1.615-1.615z");
            SetBrush(d0, "#5D5CDE");
            dg.Children.Add(d0);

            return dg;
        }

        private static DrawingGroup CreateLogo_suno()
        {
            var dg = new DrawingGroup();
            var d0 = new GeometryDrawing();
            d0.Geometry = Geometry.Parse("M1.773 8.882C0 12.362 0 16.916 0 26.027v69.946c0 9.111 0 13.666 1.773 17.145a16.27 16.27 0 0 0 7.109 7.109C12.362 122 16.916 122 26.027 122h69.946c9.111 0 13.666 0 17.145-1.773a16.27 16.27 0 0 0 7.109-7.109C122 109.639 122 105.084 122 95.973V26.027c0-9.11 0-13.666-1.773-17.145a16.27 16.27 0 0 0-7.109-7.109C109.639 0 105.084 0 95.973 0H26.027C16.917 0 12.36 0 8.882 1.773a16.27 16.27 0 0 0-7.109 7.109M105.733 61c0-24.705-12.517-44.733-27.958-44.733S49.817 36.295 49.817 61h-33.55c0 24.706 12.517 44.733 27.958 44.733S72.183 85.705 72.183 61z");
            SetBrush(d0, "#FFFFFF");
            dg.Children.Add(d0);

            return dg;
        }

        private static DrawingGroup CreateLogo_aws()
        {
            var dg = new DrawingGroup();
            var d0 = new GeometryDrawing();
            d0.Geometry = Geometry.Parse("M6.763 11.212c0 .296.032.535.088.71.064.176.144.368.256.576.04.063.056.127.056.183 0 .08-.048.16-.152.24l-.503.335a.383.383 0 01-.208.072c-.08 0-.16-.04-.239-.112a2.47 2.47 0 01-.287-.375 6.18 6.18 0 01-.248-.471c-.622.734-1.405 1.101-2.347 1.101-.67 0-1.205-.191-1.596-.574-.39-.384-.59-.894-.59-1.533 0-.678.24-1.23.726-1.644.487-.415 1.133-.623 1.955-.623.272 0 .551.024.846.064.296.04.6.104.918.176v-.583c0-.607-.127-1.03-.375-1.277-.255-.248-.686-.367-1.3-.367-.28 0-.568.031-.863.103-.295.072-.583.16-.862.272a2.4 2.4 0 01-.28.104.488.488 0 01-.127.023c-.112 0-.168-.08-.168-.247v-.391c0-.128.016-.224.056-.28a.597.597 0 01.224-.167 4.577 4.577 0 011.005-.36 4.84 4.84 0 011.246-.151c.95 0 1.644.216 2.091.647.44.43.662 1.085.662 1.963v2.586h.016zm-3.24 1.214c.263 0 .534-.048.822-.144a1.78 1.78 0 00.758-.51 1.27 1.27 0 00.272-.512c.047-.191.08-.423.08-.694v-.335a6.66 6.66 0 00-.735-.136 6.02 6.02 0 00-.75-.048c-.535 0-.926.104-1.19.32-.263.215-.39.518-.39.917 0 .375.095.655.295.846.191.2.47.296.838.296zm6.41.862c-.144 0-.24-.024-.304-.08-.064-.048-.12-.16-.168-.311L7.586 6.726a1.398 1.398 0 01-.072-.32c0-.128.064-.2.191-.2h.783c.151 0 .255.025.31.08.065.048.113.16.16.312l1.342 5.284 1.245-5.284c.04-.16.088-.264.151-.312a.549.549 0 01.32-.08h.638c.152 0 .256.025.32.08.063.048.12.16.151.312l1.261 5.348 1.381-5.348c.048-.16.104-.264.16-.312a.52.52 0 01.311-.08h.743c.127 0 .2.065.2.2 0 .04-.009.08-.017.128a1.137 1.137 0 01-.056.2l-1.923 6.17c-.048.16-.104.263-.168.311a.51.51 0 01-.303.08h-.687c-.15 0-.255-.024-.32-.08-.063-.056-.119-.16-.15-.32L12.32 7.747l-1.23 5.14c-.04.16-.087.264-.15.32-.065.056-.177.08-.32.08l-.686.001zm10.256.215c-.415 0-.83-.048-1.229-.143-.399-.096-.71-.2-.918-.32-.128-.071-.215-.151-.247-.223a.563.563 0 01-.048-.224v-.407c0-.167.064-.247.183-.247.048 0 .096.008.144.024.048.016.12.048.2.08.271.12.566.215.878.279.32.064.63.096.95.096.502 0 .894-.088 1.165-.264a.86.86 0 00.415-.758.777.777 0 00-.215-.559c-.144-.151-.416-.287-.807-.415l-1.157-.36c-.583-.183-1.014-.454-1.277-.813a1.902 1.902 0 01-.4-1.158c0-.335.073-.63.216-.886.144-.255.335-.479.575-.654.24-.184.51-.32.83-.415.32-.096.655-.136 1.006-.136.175 0 .36.008.535.032.183.024.35.056.518.088.16.04.312.08.455.127.144.048.256.096.336.144a.69.69 0 01.24.2.43.43 0 01.071.263v.375c0 .168-.064.256-.184.256a.83.83 0 01-.303-.096 3.652 3.652 0 00-1.532-.311c-.455 0-.815.071-1.062.223-.248.152-.375.383-.375.71 0 .224.08.416.24.567.16.152.454.304.877.44l1.134.358c.574.184.99.44 1.237.767.247.327.367.702.367 1.117 0 .343-.072.655-.207.926a2.157 2.157 0 01-.583.703c-.248.2-.543.343-.886.447-.36.111-.734.167-1.142.167z");
            SetBrush(d0, "#FFFFFF");
            dg.Children.Add(d0);

            var d1 = new GeometryDrawing();
            d1.Geometry = Geometry.Parse("M.378 15.475c3.384 1.963 7.56 3.153 11.877 3.153 2.914 0 6.114-.607 9.06-1.852.44-.2.814.287.383.607-2.626 1.94-6.442 2.969-9.722 2.969-4.598 0-8.74-1.7-11.87-4.526-.247-.223-.024-.527.272-.351zm23.531-.2c.287.36-.08 2.826-1.485 4.007-.215.184-.423.088-.327-.151l.175-.439c.343-.88.802-2.198.52-2.555-.336-.43-2.22-.207-3.074-.103-.255.032-.295-.192-.063-.36 1.5-1.053 3.967-.75 4.254-.399z");
            SetBrush(d1, "#F90");
            dg.Children.Add(d1);

            return dg;
        }

        private static DrawingGroup CreateLogo_google_cloud()
        {
            var dg = new DrawingGroup();
            var d0 = new GeometryDrawing();
            d0.Geometry = Geometry.Parse("m170.252 56.819 22.253-22.253 1.483-9.37C153.437-11.677 88.976-7.496 52.42 33.92 42.267 45.423 34.734 59.764 30.717 74.573l7.97-1.123 44.505-7.34 3.436-3.513c19.797-21.742 53.27-24.667 76.128-6.168l7.496.39Z");
            SetBrush(d0, "#EA4335");
            dg.Children.Add(d0);

            var d1 = new GeometryDrawing();
            d1.Geometry = Geometry.Parse("M224.205 73.918a100.249 100.249 0 0 0-30.217-48.722l-31.232 31.232a55.515 55.515 0 0 1 20.379 44.037v5.544c15.35 0 27.797 12.445 27.797 27.796 0 15.352-12.446 27.485-27.797 27.485h-55.671l-5.466 5.934v33.34l5.466 5.231h55.67c39.93.311 72.553-31.494 72.864-71.424a72.303 72.303 0 0 0-31.793-60.453");
            SetBrush(d1, "#4285F4");
            dg.Children.Add(d1);

            var d2 = new GeometryDrawing();
            d2.Geometry = Geometry.Parse("M71.87 205.796h55.593V161.29H71.87a27.275 27.275 0 0 1-11.399-2.498l-7.887 2.42-22.409 22.253-1.952 7.574c12.567 9.489 27.9 14.825 43.647 14.757");
            SetBrush(d2, "#34A853");
            dg.Children.Add(d2);

            var d3 = new GeometryDrawing();
            d3.Geometry = Geometry.Parse("M71.87 61.425C31.94 61.664-.237 94.228.001 134.159a72.301 72.301 0 0 0 28.222 56.88l32.248-32.246c-13.99-6.322-20.208-22.786-13.887-36.776 6.32-13.99 22.786-20.208 36.775-13.888a27.796 27.796 0 0 1 13.887 13.888l32.248-32.248A72.224 72.224 0 0 0 71.87 61.425");
            SetBrush(d3, "#FBBC05");
            dg.Children.Add(d3);

            return dg;
        }

        private static DrawingGroup CreateLogo_azure_azure_a()
        {
            var dg = new DrawingGroup();
            var brush_paint0_linear_6102_134469 = new LinearGradientBrush
            {
                StartPoint = new RelativePoint(6.07512, 1.38476, RelativeUnit.Absolute),
                EndPoint = new RelativePoint(0.738178, 17.1514, RelativeUnit.Absolute),
                GradientStops = new GradientStops
                {
                    new GradientStop(Color.Parse("#FF114A8B"), 0.0),
                    new GradientStop(Color.Parse("#FF0669BC"), 1.0)
                }
            };

            var brush_paint1_linear_6102_134469 = new LinearGradientBrush
            {
                StartPoint = new RelativePoint(10.3402, 11.4564, RelativeUnit.Absolute),
                EndPoint = new RelativePoint(9.107, 11.8734, RelativeUnit.Absolute),
                GradientStops = new GradientStops
                {
                    new GradientStop(Color.Parse("#4C000000"), 0.0),
                    new GradientStop(Color.Parse("#33000000"), 0.0711768),
                    new GradientStop(Color.Parse("#19000000"), 0.321031),
                    new GradientStop(Color.Parse("#0C000000"), 0.623053),
                    new GradientStop(Color.Parse("#00000000"), 1.0)
                }
            };

            var brush_paint2_linear_6102_134469 = new LinearGradientBrush
            {
                StartPoint = new RelativePoint(9.45858, 1.38467, RelativeUnit.Absolute),
                EndPoint = new RelativePoint(15.3168, 16.9926, RelativeUnit.Absolute),
                GradientStops = new GradientStops
                {
                    new GradientStop(Color.Parse("#FF3CCBF4"), 0.0),
                    new GradientStop(Color.Parse("#FF2892DF"), 1.0)
                }
            };

            var d0 = new GeometryDrawing();
            d0.Geometry = Geometry.Parse("M5.33492 1.37491C5.44717 1.04229 5.75909 0.818359 6.11014 0.818359H11.25L5.91513 16.6255C5.80287 16.9581 5.49095 17.182 5.13991 17.182H1.13968C0.579936 17.182 0.185466 16.6325 0.364461 16.1022L5.33492 1.37491Z");
            d0.Brush = brush_paint0_linear_6102_134469;
            dg.Children.Add(d0);

            var d1 = new GeometryDrawing();
            d1.Geometry = Geometry.Parse("M13.5517 11.4546H5.45126C5.1109 11.4546 4.94657 11.8715 5.19539 12.1037L10.4005 16.9618C10.552 17.1032 10.7515 17.1819 10.9587 17.1819H15.5453L13.5517 11.4546Z");
            SetBrush(d1, "#0078D4");
            dg.Children.Add(d1);

            var d2 = new GeometryDrawing();
            d2.Geometry = Geometry.Parse("M6.11014 0.818359C5.75909 0.818359 5.44717 1.04229 5.33492 1.37491L0.364461 16.1022C0.185466 16.6325 0.579936 17.182 1.13968 17.182H5.13991C5.49095 17.182 5.80287 16.9581 5.91513 16.6255L6.90327 13.6976L10.4005 16.9617C10.552 17.1032 10.7515 17.1818 10.9588 17.1818H15.5454L13.5517 11.4545H7.66032L11.25 0.818359H6.11014Z");
            d2.Brush = brush_paint1_linear_6102_134469;
            dg.Children.Add(d2);

            var d3 = new GeometryDrawing();
            d3.Geometry = Geometry.Parse("M12.665 1.37478C12.5528 1.04217 12.2409 0.818237 11.8898 0.818237H6.13629H6.16254C6.51358 0.818237 6.82551 1.04217 6.93776 1.37478L11.9082 16.1021C12.0872 16.6324 11.6927 17.1819 11.133 17.1819H11.0454H16.8603C17.42 17.1819 17.8145 16.6324 17.6355 16.1021L12.665 1.37478Z");
            d3.Brush = brush_paint2_linear_6102_134469;
            dg.Children.Add(d3);

            return dg;
        }

        private static DrawingGroup CreateLogo_digitalocean()
        {
            var dg = new DrawingGroup();
            var d0 = new GeometryDrawing();
            d0.Geometry = Geometry.Parse("M12.04 0C5.408-.02.005 5.37.005 11.992h4.638c0-4.923 4.882-8.731 10.064-6.855a6.95 6.95 0 014.147 4.148c1.889 5.177-1.924 10.055-6.84 10.064v-4.61H7.391v4.623h4.61V24c7.86 0 13.967-7.588 11.397-15.83-1.115-3.59-3.985-6.446-7.575-7.575A12.8 12.8 0 0012.039 0zM7.39 19.362H3.828v3.564H7.39zm-3.563 0v-2.978H.85v2.978z");
            SetBrush(d0, "#0080FF");
            dg.Children.Add(d0);

            return dg;
        }

        private static DrawingGroup CreateLogo_github()
        {
            var dg = new DrawingGroup();
            var d0 = new GeometryDrawing();
            d0.Geometry = Geometry.Parse("M8 0C3.58 0 0 3.58 0 8C0 11.54 2.29 14.53 5.47 15.59C5.87 15.66 6.02 15.42 6.02 15.21C6.02 15.02 6.01 14.39 6.01 13.72C4 14.09 3.48 13.23 3.32 12.78C3.23 12.55 2.84 11.84 2.5 11.65C2.22 11.5 1.82 11.13 2.49 11.12C3.12 11.11 3.57 11.7 3.72 11.94C4.44 13.15 5.59 12.81 6.05 12.6C6.12 12.08 6.33 11.73 6.56 11.53C4.78 11.33 2.92 10.64 2.92 7.58C2.92 6.71 3.23 5.99 3.74 5.43C3.66 5.23 3.38 4.41 3.82 3.31C3.82 3.31 4.49 3.1 6.02 4.13C6.66 3.95 7.34 3.86 8.02 3.86C8.7 3.86 9.38 3.95 10.02 4.13C11.55 3.09 12.22 3.31 12.22 3.31C12.66 4.41 12.38 5.23 12.3 5.43C12.81 5.99 13.12 6.7 13.12 7.58C13.12 10.65 11.25 11.33 9.47 11.53C9.76 11.78 10.01 12.26 10.01 13.01C10.01 14.08 10 14.94 10 15.21C10 15.42 10.15 15.67 10.55 15.59C13.71 14.53 16 11.53 16 8C16 3.58 12.42 0 8 0Z");
            SetBrush(d0, "#FFFFFF");
            dg.Children.Add(d0);

            return dg;
        }

        private static DrawingGroup CreateLogo_gitlab()
        {
            var dg = new DrawingGroup();
            var d0 = new GeometryDrawing();
            d0.Geometry = Geometry.Parse("m31.46 12.78-.04-.12-4.35-11.35A1.14 1.14 0 0 0 25.94.6c-.24 0-.47.1-.66.24-.19.15-.33.36-.39.6l-2.94 9h-11.9l-2.94-9A1.14 1.14 0 0 0 6.07.58a1.15 1.15 0 0 0-1.14.72L.58 12.68l-.05.11a8.1 8.1 0 0 0 2.68 9.34l.02.01.04.03 6.63 4.97 3.28 2.48 2 1.52a1.35 1.35 0 0 0 1.62 0l2-1.52 3.28-2.48 6.67-5h.02a8.09 8.09 0 0 0 2.7-9.36Z");
            SetBrush(d0, "#E24329");
            dg.Children.Add(d0);

            var d1 = new GeometryDrawing();
            d1.Geometry = Geometry.Parse("m31.46 12.78-.04-.12a14.75 14.75 0 0 0-5.86 2.64l-9.55 7.24 6.09 4.6 6.67-5h.02a8.09 8.09 0 0 0 2.67-9.36Z");
            SetBrush(d1, "#FC6D26");
            dg.Children.Add(d1);

            var d2 = new GeometryDrawing();
            d2.Geometry = Geometry.Parse("m9.9 27.14 3.28 2.48 2 1.52a1.35 1.35 0 0 0 1.62 0l2-1.52 3.28-2.48-6.1-4.6-6.07 4.6Z");
            SetBrush(d2, "#FCA326");
            dg.Children.Add(d2);

            var d3 = new GeometryDrawing();
            d3.Geometry = Geometry.Parse("M6.44 15.3a14.71 14.71 0 0 0-5.86-2.63l-.05.12a8.1 8.1 0 0 0 2.68 9.34l.02.01.04.03 6.63 4.97 6.1-4.6-9.56-7.24Z");
            SetBrush(d3, "#FC6D26");
            dg.Children.Add(d3);

            return dg;
        }

        private static DrawingGroup CreateLogo_vercel()
        {
            var dg = new DrawingGroup();
            var d0 = new GeometryDrawing();
            d0.Geometry = Geometry.Parse("m128 0 128 221.705H0z");
            SetBrush(d0, "#fff");
            dg.Children.Add(d0);

            return dg;
        }

        private static DrawingGroup CreateLogo_netlify()
        {
            var dg = new DrawingGroup();
            var d0 = new GeometryDrawing();
            d0.Geometry = Geometry.Parse("M69.181 188.087h-2.417l-12.065-12.065v-2.417l18.444-18.444h12.778l1.704 1.704v12.778zM54.699 51.628v-2.417l12.065-12.065h2.417L87.625 55.59v12.778l-1.704 1.704H73.143z");
            SetBrush(d0, "#05BDBA");
            dg.Children.Add(d0);

            var d1 = new GeometryDrawing();
            d1.Geometry = Geometry.Parse("M160.906 149.198h-17.552l-1.466-1.466v-41.089c0-7.31-2.873-12.976-11.689-13.174-4.537-.119-9.727 0-15.274.218l-.833.852v53.173l-1.466 1.466H95.074l-1.466-1.466v-70.19l1.466-1.467h39.503c15.354 0 27.795 12.441 27.795 27.795v43.882l-1.466 1.466Z");
            SetBrush(d1, "#014847");
            dg.Children.Add(d1);

            var d2 = new GeometryDrawing();
            d2.Geometry = Geometry.Parse("M71.677 122.889H1.466L0 121.423V103.83l1.466-1.466h70.211l1.466 1.466v17.593zM254.534 122.889h-70.211l-1.466-1.466V103.83l1.466-1.466h70.211L256 103.83v17.593zM117.876 54.124V1.466L119.342 0h17.593l1.466 1.466v52.658l-1.466 1.466h-17.593zM117.876 223.787v-52.658l1.466-1.466h17.593l1.466 1.466v52.658l-1.466 1.465h-17.593z");
            SetBrush(d2, "#05BDBA");
            dg.Children.Add(d2);

            return dg;
        }

        private static DrawingGroup CreateLogo_firebase()
        {
            var dg = new DrawingGroup();
            var d0 = new GeometryDrawing();
            d0.Geometry = Geometry.Parse("M213.918 560.499c23.248 9.357 48.469 14.909 74.952 15.834 35.84 1.252 69.922-6.158 100.391-20.234-36.537-14.355-69.627-35.348-97.869-61.448-18.306 29.31-45.382 52.462-77.474 65.848Z");
            SetBrush(d0, "#FF9100");
            dg.Children.Add(d0);

            var d1 = new GeometryDrawing();
            d1.Geometry = Geometry.Parse("M291.389 494.66c-64.466-59.622-103.574-145.917-100.269-240.568.108-3.073.27-6.145.46-9.216a166.993 166.993 0 0 0-36.004-5.241 167.001 167.001 0 0 0-51.183 6.153c-17.21 30.145-27.594 64.733-28.888 101.781-3.339 95.611 54.522 179.154 138.409 212.939 32.093-13.387 59.168-36.51 77.475-65.848Z");
            SetBrush(d1, "#FFC400");
            dg.Children.Add(d1);

            var d2 = new GeometryDrawing();
            d2.Geometry = Geometry.Parse("M291.39 494.657c14.988-23.986 24.075-52.106 25.133-82.403 2.783-79.695-50.792-148.251-124.942-167.381-.19 3.071-.352 6.143-.46 9.216-3.305 94.651 35.803 180.946 100.269 240.568Z");
            SetBrush(d2, "#FF9100");
            dg.Children.Add(d2);

            var d3 = new GeometryDrawing();
            d3.Geometry = Geometry.Parse("M308.231 20.858C266 54.691 232.652 99.302 212.475 150.693c-11.551 29.436-18.81 61.055-20.929 94.2 74.15 19.13 127.726 87.686 124.943 167.38-1.058 30.297-10.172 58.39-25.134 82.404 28.24 26.127 61.331 47.093 97.868 61.447 73.337-33.9 125.37-106.846 128.383-193.127 1.952-55.901-19.526-105.724-49.875-147.778-32.051-44.477-159.5-194.36-159.5-194.36Z");
            SetBrush(d3, "#DD2C00");
            dg.Children.Add(d3);

            return dg;
        }

        public static DrawingGroup? GetLogo(string key)
        {
            if (string.IsNullOrEmpty(key)) return null;
            return key switch
            {
                "Logo_aws" => CreateLogo_aws(),
                "Logo_azure-azure-a" => CreateLogo_azure_azure_a(),
                "Logo_claude" => CreateLogo_claude(),
                "Logo_cloudflare" => CreateLogo_cloudflare(),
                "Logo_cursor" => CreateLogo_cursor(),
                "Logo_digitalocean" => CreateLogo_digitalocean(),
                "Logo_elevenlabs" => CreateLogo_elevenlabs(),
                "Logo_facebook" => CreateLogo_facebook(),
                "Logo_firebase" => CreateLogo_firebase(),
                "Logo_gemini" => CreateLogo_gemini(),
                "Logo_github" => CreateLogo_github(),
                "Logo_github-copilot" => CreateLogo_github_copilot(),
                "Logo_gitlab" => CreateLogo_gitlab(),
                "Logo_google" => CreateLogo_google(),
                "Logo_google-cloud" => CreateLogo_google_cloud(),
                "Logo_hugging-face" => CreateLogo_hugging_face(),
                "Logo_instagram" => CreateLogo_instagram(),
                "Logo_netflix" => CreateLogo_netflix(),
                "Logo_netlify" => CreateLogo_netlify(),
                "Logo_openai" => CreateLogo_openai(),
                "Logo_perplexity" => CreateLogo_perplexity(),
                "Logo_poe" => CreateLogo_poe(),
                "Logo_steam" => CreateLogo_steam(),
                "Logo_suno" => CreateLogo_suno(),
                "Logo_tiktok" => CreateLogo_tiktok(),
                "Logo_vercel" => CreateLogo_vercel(),
                "Logo_wikipedia" => CreateLogo_wikipedia(),
                "Logo_x" => CreateLogo_x(),
                "Logo_youtube" => CreateLogo_youtube(),
                _ => null
            };
        }
    }
}