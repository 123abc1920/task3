namespace Cvadro.Model;

public class Operator
{
    private int MAX_CHANGE_DIR = 100;
    private static readonly int[] CHANGE_DIR = { 10 };

    private Random random = new Random();

    public Direction purpose = new TopDirection();

    private CvadroObj cvadro;
    private Log log;

    public Operator(CvadroObj cvadro, Log log)
    {
        this.cvadro = cvadro;
        this.log = log;
    }

    private void testPurposeDir(List<Obstacle> visibleObstacles)
    {
        var testDirection = purpose.getTestPoint(this.cvadro.getFace());
        foreach (Obstacle obstacle in visibleObstacles)
        {
            int[] array = obstacle.getBounds();
            if (array[0] < testDirection.x && testDirection.x < array[1])
            {
                if (array[2] < testDirection.y && testDirection.y < array[3])
                {
                    return;
                }
            }
        }
        this.cvadro.Condition.Direction = purpose;
    }

    private void watchAll(List<Obstacle> visibleObstacles)
    {
        foreach (Obstacle obstacle in visibleObstacles)
        {
            var testPoint = this.cvadro.Condition.Direction.getTestPoint(this.cvadro.getFace());
            int[] array = obstacle.getBounds();
            if (
                testPoint.x > array[0]
                && testPoint.x < array[1]
                && testPoint.y > array[2]
                && testPoint.y < array[3]
            )
            {
                this.cvadro.Condition.Direction = this.cvadro.Condition.Direction.getNext();
                this.log.AddText("Оператор отклонился от цели, чтобы обойти препятствие.");
                return;
            }
        }
    }

    private void changeDir()
    {
        var num = random.Next(0, MAX_CHANGE_DIR);
        if (CHANGE_DIR.Contains(num))
        {
            var dir = random.Next(0, 4);
            if (dir == 0)
            {
                purpose = new TopDirection();
            }
            else if (dir == 1)
            {
                purpose = new RightDirection();
            }
            else if (dir == 2)
            {
                purpose = new BottomDirection();
            }
            else if (dir == 3)
            {
                purpose = new LeftDirection();
            }

            this.log.AddText($"Оператор сменил целевое направление на {purpose.Text}.");
        }
    }

    private void repair(Condition condition)
    {
        if (condition.GPS == false)
        {
            if (!(condition.Direction is StopDirection))
            {
                this.cvadro.onOff();

                this.log.AddText("Оператор остановил квадрокоптер.");
            }

            this.cvadro.repair();

            if (condition.GPS == true)
            {
                this.cvadro.onOff();

                this.log.AddText("Оператор восстановил работу.");
            }
        }
    }

    public void move(List<Obstacle> visibleObstacles)
    {
        changeDir();

        var condition = this.cvadro.Condition;
        repair(condition);

        if (!(condition.Direction is StopDirection))
        {
            testPurposeDir(visibleObstacles);
            watchAll(visibleObstacles);
        }
    }
}
