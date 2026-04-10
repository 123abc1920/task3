using System.Security.Cryptography.X509Certificates;

namespace Cvadro.Model;

public class Obstacle
{
    private Random random = new Random();

    public Point pos;

    private int _width = 10;
    public int Width
    {
        set { _width = value; }
        get => _width;
    }

    private int _height = 10;
    public int Height
    {
        set { _height = value; }
        get => _height;
    }

    private const int MIN_SIZE = 40;
    private const int MAX_SIZE = 60;

    public Obstacle(int x, int y)
    {
        pos = new Point(x, y);

        Width = random.Next(MIN_SIZE, MAX_SIZE);
        Height = random.Next(MIN_SIZE, MAX_SIZE);
    }

    public int[] getBounds()
    {
        return new int[] { pos.x, pos.x + Width, pos.y, pos.y + Height };
    }

    public void move(Direction direction)
    {
        this.pos = direction.move(this.pos);
    }
}
