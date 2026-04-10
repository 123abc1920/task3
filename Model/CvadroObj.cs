using System.Windows.Controls;
using System.Windows.Media;
using System.Windows.Shapes;

namespace Cvadro.Model;

public class CvadroObj : INotifyable
{
    private Point _pos = new Point(0, 0);
    public Point Pos
    {
        get => this._pos;
        set
        {
            if (value != _pos)
            {
                _pos = value;
                OnPropertyChanged(nameof(Pos));
            }
        }
    }

    public Condition Condition { get; set; } = new Condition();

    private const int SIZE = 5;
    private const int MAX = 600;
    private const int MAX_REPAIRING = 300;
    private static readonly int[] BREAK_GPS = { 245 };
    private int repairing = 0;
    private Direction oldDirection = new TopDirection();

    private Log log;

    private Random random = new Random();

    public CvadroObj(int x, int y, Log log)
    {
        Pos = new Point(x, y);
        this.log = log;
    }

    public Point getFace()
    {
        if (this.Condition.Direction is TopDirection)
        {
            return new Point(Pos.x + SIZE / 2, Pos.y);
        }
        if (this.Condition.Direction is BottomDirection)
        {
            return new Point(Pos.x + SIZE / 2, Pos.y + SIZE);
        }
        if (this.Condition.Direction is RightDirection)
        {
            return new Point(Pos.x, Pos.y + SIZE / 2);
        }
        if (this.Condition.Direction is LeftDirection)
        {
            return new Point(Pos.x, Pos.y + SIZE / 2);
        }
        return new Point(Pos.x + SIZE / 2, Pos.y + SIZE / 2);
    }

    public void move()
    {
        int num = random.Next(0, MAX);
        if (this.Condition.GPS == true && BREAK_GPS.Contains(num) == true)
        {
            this.Condition.GPS = false;
            this.repairing = random.Next(50, MAX_REPAIRING);
            this.log.AddText("Квадрокоптер сломался.");
        }
    }

    public void onOff()
    {
        if (this.Condition.Direction is StopDirection)
        {
            this.Condition.Direction = oldDirection;
        }
        else
        {
            oldDirection = this.Condition.Direction;
            this.Condition.Direction = new StopDirection();
        }
    }

    public void repair()
    {
        this.repairing--;
        if (this.repairing <= 0)
        {
            this.Condition.GPS = true;
        }
    }

    public void drawCvadro(Canvas canvas)
    {
        Point position = this.Pos;

        Rectangle rect = new Rectangle
        {
            Width = SIZE,
            Height = SIZE,
            Fill = Brushes.Red,
        };

        Canvas.SetLeft(rect, position.x);
        Canvas.SetTop(rect, position.y);

        canvas.Children.Add(rect);
    }
}
