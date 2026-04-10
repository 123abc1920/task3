namespace Cvadro.Model;

public class Condition : INotifyable
{
    private bool _gps = true;
    public bool GPS
    {
        get => _gps;
        set
        {
            if (_gps != value)
            {
                _gps = value;
                OnPropertyChanged(nameof(GPS));
            }
        }
    }

    private Direction _direction = new TopDirection();
    public Direction Direction
    {
        get => _direction;
        set
        {
            if (_direction != value)
            {
                _direction = value;
                OnPropertyChanged(nameof(Direction));
            }
        }
    }
}
