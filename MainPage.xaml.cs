namespace BreakReminder;

public partial class MainPage : ContentPage
{
    private int _intSec;
    private int _intMin;
    private bool isRunning = false;
    private bool ison = true;
    
    public MainPage()
    {
        InitializeComponent();
    }

    private void BtnTake5_OnClicked(object sender, EventArgs e)
    {
        isRunning = true;
        _intMin = 5;
        _intSec = 60;
        Application.Current.Dispatcher.StartTimer(TimeSpan.FromSeconds(1), () =>
        {
            if (isRunning)
            {
                --_intSec;
                lblDisplay.Text = "There are " + _intMin.ToString() + " minutes remaining";
                if (_intMin <= 0)
                {
                    lblDisplay.Text = "Time's Up!";
                    if (ison)
                    {
                        ftmMain.Background = Colors.Red;
                        ison = false;
                    }
                    else
                    {
                        ison = true;
                        ftmMain.Background = Colors.White;
                    }
                }
                else if (_intSec == 0)
                {
                    --_intMin;
                    _intSec = 60;
                }
            }

            return isRunning;
        });
        
    }

    private void BtnTake10_OnClicked(object sender, EventArgs e)
    {
        isRunning = true;
        _intMin = 10;
        _intSec = 60;
        Application.Current.Dispatcher.StartTimer(TimeSpan.FromSeconds(1), () =>
        {
            if (isRunning)
            {
                --_intSec;
                lblDisplay.Text = "There are " + _intMin.ToString() + " minutes remaining";
                if (_intMin <= 0)
                {
                    lblDisplay.Text = "Time's Up!";
                    if (ison)
                    {
                        ftmMain.Background = Colors.Red;
                        ison = false;
                    }
                    else
                    {
                        ison = true;
                        ftmMain.Background = Colors.White;
                    }
                }
                else if (_intSec == 0)
                {
                    --_intMin;
                    _intSec = 60;
                }
            }

            return isRunning;
        });
    }

    private void BtnTake15_OnClicked(object sender, EventArgs e)
    {
        isRunning = true;
        _intMin = 15;
        _intSec = 60;
        Application.Current.Dispatcher.StartTimer(TimeSpan.FromSeconds(1), () =>
        {
            if (isRunning)
            {
                --_intSec;
                lblDisplay.Text = "There are " + _intMin.ToString() + " minutes remaining";
                if (_intMin <= 0)
                {
                    lblDisplay.Text = "Time's Up!";
                    if (ison)
                    {
                        ftmMain.Background = Colors.Red;
                        ison = false;
                    }
                    else
                    {
                        ison = true;
                        ftmMain.Background = Colors.White;
                    }
                }
                else if (_intSec == 0)
                {
                    --_intMin;
                    _intSec = 60;
                }
            }

            return isRunning;
        });
    }
}