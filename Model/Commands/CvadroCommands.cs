using System.Windows.Input;

namespace Cvadro.Model.Commands;

public class CvadroCommand : ICommand
{
    private readonly CommandDelegate _execute;

    public CvadroCommand(CommandDelegate execute)
    {
        _execute = execute;
    }

    public event EventHandler? CanExecuteChanged;

    public bool CanExecute(object parameter) => true;

    public void Execute(object parameter) => _execute();
}
