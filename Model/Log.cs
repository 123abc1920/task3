namespace Cvadro.Model;

public class Log : INotifyable
{
    private const int MAX_LENGTH = 15;
    private Queue<string> _texts = new Queue<string>();

    public void AddText(string message)
    {
        _texts.Enqueue(message);
        if (_texts.Count > MAX_LENGTH)
        {
            _texts.Dequeue();
        }

        OnPropertyChanged(nameof(GetLog));
    }

    public string GetLog
    {
        get => string.Join(Environment.NewLine, _texts);
    }
}
