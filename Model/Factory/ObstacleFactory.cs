namespace Cvadro.Model;

public class ObstacleFactory
{
    private Random random = new Random();

    private int getCoord(int start, int end)
    {
        return random.Next(start, end);
    }

    public Obstacle createObstacleInWidth(int x_start, int x_end, int y)
    {
        return new Obstacle(getCoord(x_start, x_end), y);
    }

    public Obstacle createObstacleInHeight(int x, int y_start, int y_end)
    {
        return new Obstacle(x, getCoord(y_start, y_end));
    }

    public Obstacle createObstacle(int start, int end)
    {
        return new Obstacle(getCoord(start, end), getCoord(start, end));
    }
}
