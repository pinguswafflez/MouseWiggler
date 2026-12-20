using System;
using System.Drawing;
using System.Runtime.InteropServices;
using System.Windows.Forms;

class MouseWiggler : Form {
    [StructLayout(LayoutKind.Sequential)] struct INPUT { public uint type; public MOUSEINPUT mi; }
    [StructLayout(LayoutKind.Sequential)] struct MOUSEINPUT { public int dx, dy; public uint mouseData, dwFlags, time; public UIntPtr dwExtraInfo; }
    [DllImport("user32.dll", SetLastError=true)] static extern uint SendInput(uint count, INPUT[] inputs, int size);
    Timer timer = new Timer();
    Label status = new Label();
    Button toggle = new Button();
    NumericUpDown interval = new NumericUpDown();
    NumericUpDown distance = new NumericUpDown();
    CheckBox randomDirection = new CheckBox();
    CheckBox curved = new CheckBox();
    Random random = new Random();
    Timer animation = new Timer();
    int step, lastX, lastY;
    double endX, endY, bend;
    bool running;
    bool direction;
    MouseWiggler() {
        Icon = Icon.ExtractAssociatedIcon(Application.ExecutablePath);
        Text = "Mouse Wiggler"; ClientSize = new Size(330, 310); FormBorderStyle = FormBorderStyle.FixedSingle;
        MaximizeBox = false; StartPosition = FormStartPosition.CenterScreen; Font = new Font("Segoe UI", 10);
        var title = new Label { Text = "Mouse Wiggler", Font = new Font("Segoe UI", 16, FontStyle.Bold), AutoSize = true, Location = new Point(20, 15) };
        status.Text = "Stopped"; status.ForeColor = Color.DimGray; status.AutoSize = true; status.Location = new Point(23, 58);
        var intervalLabel = new Label { Text = "Interval (seconds)", AutoSize = true, Location = new Point(23, 91) };
        interval.Minimum = 1; interval.Maximum = 3600; interval.Value = 30; interval.Location = new Point(200, 88); interval.Width = 100;
        interval.ValueChanged += delegate { timer.Interval = (int)interval.Value * 1000; };
        var distanceLabel = new Label { Text = "Wiggle distance (pixels)", AutoSize = true, Location = new Point(23, 130) };
        distance.Minimum = 1; distance.Maximum = 100; distance.Value = 1; distance.Location = new Point(200, 127); distance.Width = 100;
        randomDirection.Text = "Random directions"; randomDirection.AutoSize = true; randomDirection.Location = new Point(23, 165);
        curved.Text = "Random curves"; curved.AutoSize = true; curved.Location = new Point(23, 195);
        toggle.Text = "Start"; toggle.Location = new Point(23, 244); toggle.Size = new Size(280, 42); toggle.Click += delegate { SetRunning(!running); };
        Controls.AddRange(new Control[] { title, status, intervalLabel, interval, distanceLabel, distance, randomDirection, curved, toggle });
        timer.Interval = 30000; timer.Tick += delegate { Wiggle(); };
        animation.Interval = 20; animation.Tick += delegate { Animate(); };
    }
    void SetRunning(bool value) {
        running = value; timer.Enabled = value; if (!value) animation.Stop(); status.Text = value ? "Running" : "Stopped";
        status.ForeColor = value ? Color.ForestGreen : Color.DimGray; toggle.Text = value ? "Stop" : "Start";
    }
    void Wiggle() {
        if (animation.Enabled) return;
        direction = !direction;
        double angle = randomDirection.Checked ? random.NextDouble() * Math.PI * 2 : (direction ? 0 : Math.PI);
        double length = (double)distance.Value;
        endX = Math.Cos(angle) * length; endY = Math.Sin(angle) * length;
        bend = curved.Checked ? (random.NextDouble() * 0.8 + 0.3) * length * (random.Next(2) == 0 ? -1 : 1) : 0;
        step = 0; lastX = 0; lastY = 0;
        if (curved.Checked) animation.Start();
        else MovePointer((int)Math.Round(endX), (int)Math.Round(endY));
    }
    void Animate() {
        step++;
        double t = step / 20.0;
        double length = Math.Sqrt(endX * endX + endY * endY);
        double offset = Math.Sin(Math.PI * t) * bend;
        int x = (int)Math.Round(endX * t - endY / length * offset);
        int y = (int)Math.Round(endY * t + endX / length * offset);
        if (!MovePointer(x - lastX, y - lastY)) return;
        lastX = x; lastY = y;
        if (step >= 20) animation.Stop();
    }
    bool MovePointer(int x, int y) {
        if (x == 0 && y == 0) return true;
        INPUT input = new INPUT(); input.type = 0; input.mi.dx = x; input.mi.dy = y; input.mi.dwFlags = 1;
        if (SendInput(1, new INPUT[] { input }, Marshal.SizeOf(typeof(INPUT))) != 1) {
            SetRunning(false); MessageBox.Show("Windows could not move the pointer. Try running the app normally on your desktop.", "Mouse Wiggler", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return false;
        }
        return true;
    }
    [STAThread] static void Main() { Application.EnableVisualStyles(); Application.SetCompatibleTextRenderingDefault(false); Application.Run(new MouseWiggler()); }
}




