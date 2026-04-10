using System.Windows.Controls;
using System.Windows.Media;
using System.Windows.Shapes;

namespace Cvadro.Model;

public class World : INotifyable
{
    public List<Obstacle> obstacles = new List<Obstacle>();

    private const int MAX_OBSTACLES_IN_WORLD = 30;

    private int size;
    private ObstacleFactory obstacleFactory;

    private Random random = new Random();

    private const int RADUIS = 50;
    private const int MIN_OBSTACLES_COUNT = 10;
    private const int MAX_OBSTACLES_COUNT = 20;
    private const int MIN_OBSTACLES_COUNT_IN_ROW = 0;

    private int _max_obstacles_count_in_row = 5;
    public int Max_obstacles_count_in_row
    {
        get => _max_obstacles_count_in_row;
        set
        {
            if (value != _max_obstacles_count_in_row)
            {
                _max_obstacles_count_in_row = value;
                OnPropertyChanged(nameof(Max_obstacles_count_in_row));
            }
        }
    }

    private const int MAX = 100;
    private static readonly int[] CREATE_NEW_OBSTACLE = { 8, 40, 67 };

    public World(ObstacleFactory obstacleFactory, int size)
    {
        this.obstacleFactory = obstacleFactory;
        this.size = size;

        int obstaclesCount = random.Next(MIN_OBSTACLES_COUNT, MAX_OBSTACLES_COUNT);
        for (int i = 0; i < obstaclesCount; i++)
        {
            Obstacle obstacle = obstacleFactory.createObstacle(0, this.size);
            this.obstacles.Add(obstacle);
        }
    }

    public void drawObstacles(Canvas canvas)
    {
        if (canvas == null)
        {
            return;
        }

        var obstaclesCopy = this.obstacles.ToList();

        foreach (Obstacle obstacle in obstaclesCopy)
        {
            Point position = obstacle.pos;
            double width = obstacle.Width;
            double height = obstacle.Height;

            Rectangle rect = new Rectangle
            {
                Width = width,
                Height = height,
                Fill = Brushes.Gray,
            };

            Canvas.SetLeft(rect, position.x);
            Canvas.SetTop(rect, position.y);

            canvas.Children.Add(rect);
        }
    }

    public List<Obstacle> getVisibleObstacle(int size)
    {
        List<Obstacle> result = new List<Obstacle>();

        foreach (Obstacle obstacle in obstacles)
        {
            if (size / 2 - RADUIS < obstacle.pos.x && obstacle.pos.x < size / 2 + RADUIS)
            {
                if (size / 2 - RADUIS < obstacle.pos.y && obstacle.pos.y < size / 2 + RADUIS)
                {
                    result.Add(obstacle);
                }
            }
        }

        return result;
    }

    private void moveObstacles(Direction direction)
    {
        foreach (Obstacle o in obstacles)
        {
            o.move(direction);
        }
    }

    private void addNewObstacles(Direction direction)
    {
        var create = random.Next(MAX);
        if (CREATE_NEW_OBSTACLE.Contains(create) == true)
        {
            var count = random.Next(MIN_OBSTACLES_COUNT_IN_ROW, Max_obstacles_count_in_row);
            for (int i = 0; i < count; i++)
            {
                if (direction is TopDirection)
                {
                    this.obstacles.Add(obstacleFactory.createObstacleInWidth(0, this.size, 0));
                }
                else if (direction is BottomDirection)
                {
                    this.obstacles.Add(
                        obstacleFactory.createObstacleInWidth(0, this.size, this.size)
                    );
                }
                else if (direction is RightDirection)
                {
                    this.obstacles.Add(obstacleFactory.createObstacleInHeight(0, 0, this.size));
                }
                else if (direction is LeftDirection)
                {
                    this.obstacles.Add(
                        obstacleFactory.createObstacleInHeight(this.size, 0, this.size)
                    );
                }
            }
        }
    }

    private void deleteOldObstacles()
    {
        if (obstacles.Count > MAX_OBSTACLES_IN_WORLD)
        {
            obstacles.RemoveAll(o =>
                Math.Abs(o.pos.x - this.size / 2) > this.size / 2
                || Math.Abs(o.pos.y - this.size / 2) > this.size / 2
            );
        }
    }

    public void move(Direction direction)
    {
        moveObstacles(direction);
        addNewObstacles(direction);
        deleteOldObstacles();
    }
}
