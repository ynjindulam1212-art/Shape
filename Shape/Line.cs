using System.Drawing;

namespace ShapeApp
{
    public class Line : Shape
    {
        public Point Start { get; }
        public Point End { get; }

        public double Length
        {
            get
            {
                double dx = End.X - Start.X;
                double dy = End.Y - Start.Y;
                return Math.Sqrt(dx * dx + dy * dy);
            }
        }

        public Line(Point start, Point end) : base("Шулуун")
        {
            Start = start;
            End = end;
        }

        // Шулуун талбайгүй
        public override double Area() => 0;

        // Периметр гэж шулууны уртыг авна
        public override double Perimeter() => Length;

        // Цэгүүд абсолют координаттай тул x, y ашиглахгүй
        public override void Draw(Graphics g, int x, int y)
        {
            using var pen = new Pen(FillColor, 3);
            g.DrawLine(pen, Start, End);
        }

        // Цэгээс хэрчим хүртэлх хамгийн богино зай
        public static double DistanceToSegment(Point p, Point a, Point b)
        {
            double dx = b.X - a.X;
            double dy = b.Y - a.Y;
            double lenSq = dx * dx + dy * dy;
            double t = lenSq == 0 ? 0 : ((p.X - a.X) * dx + (p.Y - a.Y) * dy) / lenSq;
            t = Math.Max(0, Math.Min(1, t));
            double ex = p.X - (a.X + t * dx);
            double ey = p.Y - (a.Y + t * dy);
            return Math.Sqrt(ex * ex + ey * ey);
        }

        // Шулуунаас 6 пиксел дотор дарсан бол сонгогдоно
        public override bool HitTest(Point p, Point location)
            => DistanceToSegment(p, Start, End) <= 6;

        public override System.Drawing.Rectangle GetBounds(Point location)
        {
            int x = Math.Min(Start.X, End.X);
            int y = Math.Min(Start.Y, End.Y);
            return new System.Drawing.Rectangle(x, y, Math.Abs(Start.X - End.X), Math.Abs(Start.Y - End.Y));
        }

        // Шулуунд талбай байхгүй тул мэдээллийг өөрчилнө
        public override string Info()
        {
            return $"{Name}: урт = {Length:F2}";
        }
    }
}