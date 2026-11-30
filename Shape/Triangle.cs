using System.Drawing;

namespace ShapeApp
{
    public class Triangle : Shape
    {
        public double Base { get; }
        public double Height { get; }

        public Triangle(double baseLength, double height) : base("Гурвалжин")
        {
            Base = baseLength;
            Height = height;
        }

        public override double Area() => 0.5 * Base * Height;

        public override double Perimeter()
        {
            double hypotenuse = Math.Sqrt(Base * Base + Height * Height);
            return Base + Height + hypotenuse;
        }

        public override void Draw(Graphics g, int x, int y)
        {
            Point[] points =
            {
        new Point(x, y + (int)Height),
        new Point(x + (int)Base, y + (int)Height),
        new Point(x, y)
        };
            using var brush = new SolidBrush(FillColor);
            g.FillPolygon(brush, points);
            g.DrawPolygon(Pens.Black, points);
        }

        public override bool HitTest(Point p, Point location)
        {
            // Тэгш өнцөг нь зүүн доод буланд байна
            if (p.X < location.X || p.Y > location.Y + Height) return false;
            return (p.X - location.X) / Base + (location.Y + Height - p.Y) / Height <= 1;
        }

        public override System.Drawing.Rectangle GetBounds(Point location)
            => new System.Drawing.Rectangle(location.X, location.Y, (int)Base, (int)Height);
    }
}