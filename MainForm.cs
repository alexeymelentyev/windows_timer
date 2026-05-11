using System;
using System.Diagnostics;
using System.Drawing;
using System.Windows.Forms;

namespace ShutdownTimer;

public sealed class MainForm : Form
{
    private readonly NumericUpDown _hours;
    private readonly NumericUpDown _minutes;
    private readonly NumericUpDown _seconds;
    private readonly Button _startButton;
    private readonly CheckBox _forceShutdown;
    private readonly System.Windows.Forms.Timer _ticker;

    private DateTime _deadline;
    private bool _running;
    private bool _suppressFieldEvents;

    public MainForm()
    {
        Text = "Shutdown Timer";
        FormBorderStyle = FormBorderStyle.FixedSingle;
        MaximizeBox = false;
        StartPosition = FormStartPosition.CenterScreen;
        ClientSize = new Size(360, 180);
        Font = new Font("Segoe UI", 10F);

        _hours = MakeField(23);
        _minutes = MakeField(59);
        _seconds = MakeField(59);

        var hLabel = MakeLabel("Hours");
        var mLabel = MakeLabel("Minutes");
        var sLabel = MakeLabel("Seconds");

        var grid = new TableLayoutPanel
        {
            Location = new Point(20, 15),
            Size = new Size(320, 70),
            ColumnCount = 3,
            RowCount = 2,
        };
        grid.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 33.3F));
        grid.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 33.3F));
        grid.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 33.3F));
        grid.Controls.Add(hLabel, 0, 0);
        grid.Controls.Add(mLabel, 1, 0);
        grid.Controls.Add(sLabel, 2, 0);
        grid.Controls.Add(_hours, 0, 1);
        grid.Controls.Add(_minutes, 1, 1);
        grid.Controls.Add(_seconds, 2, 1);

        _forceShutdown = new CheckBox
        {
            Text = "Force shutdown",
            Checked = true,
            Location = new Point(20, 95),
            AutoSize = true,
        };

        _startButton = new Button
        {
            Text = "Start",
            Location = new Point(20, 125),
            Size = new Size(320, 36),
        };
        _startButton.Click += OnStartClicked;

        Controls.Add(grid);
        Controls.Add(_forceShutdown);
        Controls.Add(_startButton);

        _hours.ValueChanged += OnFieldChanged;
        _minutes.ValueChanged += OnFieldChanged;
        _seconds.ValueChanged += OnFieldChanged;

        _ticker = new System.Windows.Forms.Timer { Interval = 200 };
        _ticker.Tick += OnTick;
    }

    private static NumericUpDown MakeField(int max) => new()
    {
        Minimum = 0,
        Maximum = max,
        TextAlign = HorizontalAlignment.Center,
        Dock = DockStyle.Fill,
        Margin = new Padding(4, 2, 4, 2),
    };

    private static Label MakeLabel(string text) => new()
    {
        Text = text,
        TextAlign = ContentAlignment.MiddleCenter,
        Dock = DockStyle.Fill,
    };

    private void OnStartClicked(object? sender, EventArgs e)
    {
        if (_running)
        {
            StopTimer();
        }
        else
        {
            StartTimer();
        }
    }

    private void StartTimer()
    {
        var remaining = CurrentDuration();
        if (remaining <= TimeSpan.Zero) return;

        _deadline = DateTime.UtcNow + remaining;
        _running = true;
        _startButton.Text = "Cancel";
        _ticker.Start();
    }

    private void StopTimer()
    {
        _ticker.Stop();
        _running = false;
        _startButton.Text = "Start";
    }

    private void OnFieldChanged(object? sender, EventArgs e)
    {
        if (_suppressFieldEvents) return;
        if (!_running) return;

        var remaining = CurrentDuration();
        if (remaining <= TimeSpan.Zero)
        {
            StopTimer();
            return;
        }
        _deadline = DateTime.UtcNow + remaining;
    }

    private void OnTick(object? sender, EventArgs e)
    {
        var remaining = _deadline - DateTime.UtcNow;
        if (remaining <= TimeSpan.Zero)
        {
            StopTimer();
            UpdateFields(TimeSpan.Zero);
            Shutdown();
            return;
        }
        UpdateFields(remaining);
    }

    private TimeSpan CurrentDuration() =>
        TimeSpan.FromHours((double)_hours.Value)
        + TimeSpan.FromMinutes((double)_minutes.Value)
        + TimeSpan.FromSeconds((double)_seconds.Value);

    private void UpdateFields(TimeSpan t)
    {
        var totalSeconds = (long)Math.Ceiling(t.TotalSeconds);
        var h = totalSeconds / 3600;
        var m = (totalSeconds % 3600) / 60;
        var s = totalSeconds % 60;

        _suppressFieldEvents = true;
        try
        {
            _hours.Value = Math.Min(_hours.Maximum, h);
            _minutes.Value = Math.Min(_minutes.Maximum, m);
            _seconds.Value = Math.Min(_seconds.Maximum, s);
        }
        finally
        {
            _suppressFieldEvents = false;
        }
    }

    private void Shutdown()
    {
        var args = _forceShutdown.Checked ? "/s /f /t 0" : "/s /t 0";
        try
        {
            Process.Start(new ProcessStartInfo("shutdown", args)
            {
                CreateNoWindow = true,
                UseShellExecute = false,
            });
        }
        catch (Exception ex)
        {
            MessageBox.Show(this, $"Failed to invoke shutdown: {ex.Message}",
                "Shutdown Timer", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

    protected override void Dispose(bool disposing)
    {
        if (disposing) _ticker.Dispose();
        base.Dispose(disposing);
    }
}
