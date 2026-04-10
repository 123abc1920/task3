using System.Diagnostics;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Threading;
using Cvadro.Model;
using Cvadro.Model.Commands;

namespace Cvadro.ViewModel;

public class MainViewModel : ViewModelBase
{
    public int Size { set; get; } = 500;
    public Canvas canvas;

    private CvadroObj mainCvadro;
    public CvadroObj MainCvadro
    {
        get => mainCvadro;
        set
        {
            if (mainCvadro != value)
            {
                mainCvadro = value;
                OnPropertyChanged(nameof(MainCvadro));
            }
        }
    }

    public Log _log;
    public Log Log
    {
        get => _log;
        set
        {
            if (_log != value)
            {
                _log = value;
                OnPropertyChanged(nameof(Log));
            }
        }
    }

    private bool _simIsRun = true;
    public bool SimIsRun
    {
        get => _simIsRun;
        set
        {
            if (_simIsRun != value)
            {
                _simIsRun = value;
                OnPropertyChanged(nameof(SimIsRun));
            }
        }
    }

    public Operator Operator;
    public World World { get; set; }

    public CvadroCommand RunStopCommand { get; set; }
    public CvadroCommand RunNewCommand { get; set; }

    private DispatcherTimer _updateCanvas;
    private CancellationTokenSource _cts;

    private const int MILLISECONDS_FPS = 16;
    private const int MOVE_FPS = 1;

    public MainViewModel()
    {
        initSim();
        initCommands();
    }

    private void initSim()
    {
        this.Log = new Log();
        this.MainCvadro = new CvadroObj(Size / 2, Size / 2, Log);
        this.Operator = new Operator(this.MainCvadro, Log);
        this.World = new World(new ObstacleFactory(), Size);

        setBaseParams();
        initTimers();

        this.Log.AddText("Симуляция начата.");
    }

    private void initTimers()
    {
        _updateCanvas = new DispatcherTimer();
        _updateCanvas.Interval = TimeSpan.FromMilliseconds(MILLISECONDS_FPS);
        _updateCanvas.Tick += OnDrawTick;
        _updateCanvas.Start();

        _cts = new CancellationTokenSource();
        OnMoveTick(_cts.Token);
    }

    private void setBaseParams()
    {
        SimIsRun = true;
    }

    private void initCommands()
    {
        this.RunStopCommand = new CvadroCommand(() =>
        {
            SimIsRun = !SimIsRun;

            if (SimIsRun == true)
            {
                this.Log.AddText("Симуляция продолжена.");
            }
            else
            {
                this.Log.AddText("Симуляция приостановлена.");
            }
        });
        this.RunNewCommand = new CvadroCommand(() =>
        {
            _updateCanvas.Stop();
            _cts.Cancel();
            initSim();
        });
    }

    private void OnMoveTick(CancellationToken token)
    {
        Task.Run(
            async () =>
            {
                while (!token.IsCancellationRequested)
                {
                    if (SimIsRun)
                    {
                        var startTime = DateTime.Now;

                        mainCvadro.move();
                        World.move(mainCvadro.Condition.Direction);
                        Operator.move(World.getVisibleObstacle(Size));

                        var elapsed = (DateTime.Now - startTime).Milliseconds;
                        var delay = MOVE_FPS - elapsed;
                        if (delay > 0)
                        {
                            await Task.Delay(delay);
                        }
                    }
                    else
                    {
                        await Task.Delay(MOVE_FPS);
                    }
                }
            },
            token
        );
    }

    private void OnDrawTick(object sender, EventArgs e)
    {
        canvas.Children.Clear();

        if (this.mainCvadro.Condition.GPS == true)
        {
            this.World.drawObstacles(canvas);
        }

        this.mainCvadro.drawCvadro(canvas);
    }
}
