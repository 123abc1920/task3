namespace Cvadro.Model
{
    public interface Direction
    {
        public const int RADIUS = 8;

        public string Text { get; }

        public Point move(Point p);

        public Point getTestPoint(Point p);

        public Direction getNext();
    }

    public class StopDirection : Direction
    {
        private const string TEXT = "Остановлен";
        public string Text
        {
            get => TEXT;
        }

        public Direction getNext()
        {
            throw new NotImplementedException();
        }

        public Point getTestPoint(Point p)
        {
            throw new NotImplementedException();
        }

        public Point move(Point p)
        {
            return new Point(p.x, p.y);
        }
    }

    public class TopDirection : Direction
    {
        private const string TEXT = "Вверх";
        public string Text
        {
            get => TEXT;
        }

        public Direction getNext()
        {
            return new RightDirection();
        }

        public Point getTestPoint(Point p)
        {
            return new Point(p.x, p.y - Direction.RADIUS);
        }

        public Point move(Point p)
        {
            return new Point(p.x, p.y + 1);
        }
    }

    public class BottomDirection : Direction
    {
        private const string TEXT = "Вниз";
        public string Text
        {
            get => TEXT;
        }

        public Direction getNext()
        {
            return new LeftDirection();
        }

        public Point getTestPoint(Point p)
        {
            return new Point(p.x, p.y + Direction.RADIUS);
        }

        public Point move(Point p)
        {
            return new Point(p.x, p.y - 1);
        }
    }

    public class LeftDirection : Direction
    {
        private const string TEXT = "Влево";
        public string Text
        {
            get => TEXT;
        }

        public Direction getNext()
        {
            return new TopDirection();
        }

        public Point getTestPoint(Point p)
        {
            return new Point(p.x + Direction.RADIUS, p.y);
        }

        public Point move(Point p)
        {
            return new Point(p.x - 1, p.y);
        }
    }

    public class RightDirection : Direction
    {
        private const string TEXT = "Вправо";
        public string Text
        {
            get => TEXT;
        }

        public Direction getNext()
        {
            return new BottomDirection();
        }

        public Point getTestPoint(Point p)
        {
            return new Point(p.x - Direction.RADIUS, p.y);
        }

        public Point move(Point p)
        {
            return new Point(p.x + 1, p.y);
        }
    }
}
