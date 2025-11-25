using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.Linq;
using System.Numerics;
using System.Windows.Forms;
using System.Windows.Forms.DataVisualization.Charting;

namespace ProjectETS
{
    public class MultiSensorAnalysisControl : UserControl
    {
        // UI
        private GroupBox groupLeft;
        private GroupBox groupDomainChoice;
        private RadioButton rbTime, rbFreq, rbS, rbZ;
        private Button btnStart, btnStop, btnReset;
        private Label lblWeightInfo;
        private TrackBar[] weightSliders = new TrackBar[5];
        private Label[] weightLabels = new Label[5];
        private DataGridView dgvSistemData;

        public Label WeightInfoLabel => lblWeightInfo;

        // Panel stacked views on the right
        private Panel panelRight;
        private TableLayoutPanel tlpTime;      // 5 time charts (3x2 grid with one empty)
        private TableLayoutPanel tlpFreq;      // 5 freq charts
        private Chart chartDomainS;            // Combined S domain (Bode-like)
        private Chart chartDomainZ;            // Pole-zero plot (combined)

        // Charts arrays
        private Chart[] timeCharts = new Chart[5];
        private Chart[] freqCharts = new Chart[5];

        // Timer for updates
        private Timer updateTimer;

        // Settings
        private int displaySamples = 512;
        private double samplingRate = 1000.0;

        public MultiSensorAnalysisControl()
        {
            InitializeComponent();
            InitializeCharts();
            HookEvents();
            updateTimer = new Timer { Interval = 200 };
            updateTimer.Tick += UpdateTimer_Tick;
        }

        // Public control methods (callable from Form1)
        public void Start() => updateTimer.Start();
        public void Stop() => updateTimer.Stop();
        public void Reset()
        {
            foreach (var c in timeCharts) ClearChartSeries(c);
            foreach (var c in freqCharts) ClearChartSeries(c);
            ClearChartSeries(chartDomainS);
            ClearChartSeries(chartDomainZ);
            if (dgvSistemData != null) dgvSistemData.Rows.Clear();
        }

        private void InitializeComponent()
        {
            // Left group box
            groupLeft = new GroupBox { Text = "Kontrol Simulasi Sistem", Dock = DockStyle.Left, Width = 420, Padding = new Padding(10) };
            this.Controls.Add(groupLeft);

            // Domain choice group
            groupDomainChoice = new GroupBox { Text = "Pilih Tampilan Domain", Dock = DockStyle.Top, Height = 120 };
            rbTime = new RadioButton { Text = "Domain Waktu (5 sensor)", Checked = true, Dock = DockStyle.Top };
            rbFreq = new RadioButton { Text = "Domain Frekuensi (5 sensor)", Dock = DockStyle.Top };
            rbS = new RadioButton { Text = "Domain S (Gabungan)", Dock = DockStyle.Top };
            rbZ = new RadioButton { Text = "Domain Z (Gabungan)", Dock = DockStyle.Top };
            groupDomainChoice.Controls.Add(rbZ);
            groupDomainChoice.Controls.Add(rbS);
            groupDomainChoice.Controls.Add(rbFreq);
            groupDomainChoice.Controls.Add(rbTime);
            groupLeft.Controls.Add(groupDomainChoice);

            // Start/Stop/Reset
            var btnPanel = new FlowLayoutPanel { Dock = DockStyle.Top, Height = 40, FlowDirection = FlowDirection.LeftToRight };
            btnStart = new Button { Text = "Start", Width = 100 }; btnStop = new Button { Text = "Stop", Width = 100 }; btnReset = new Button { Text = "Reset", Width = 100 };
            btnPanel.Controls.AddRange(new Control[] { btnStart, btnStop, btnReset });
            groupLeft.Controls.Add(btnPanel);

            // Weight sliders
            var gbWeights = new GroupBox { Text = "Bobot Sensor (a1..a5)", Dock = DockStyle.Top, Height = 260 };
            for (int i = 0; i < 5; i++)
            {
                var p = new Panel { Height = 44, Dock = DockStyle.Top };
                weightLabels[i] = new Label { Text = $"Sensor {i + 1}: 0.20", Width = 120, Dock = DockStyle.Left, TextAlign = ContentAlignment.MiddleLeft };
                weightSliders[i] = new TrackBar { Minimum = 0, Maximum = 100, Value = 20, TickFrequency = 10, SmallChange = 1, LargeChange = 10, Width = 240, Dock = DockStyle.Right };
                int idx = i;
                weightSliders[i].Scroll += (s, e) => { weightLabels[idx].Text = $"Sensor {idx + 1}: {(weightSliders[idx].Value / 100.0):F2}"; };
                p.Controls.Add(weightSliders[i]);
                p.Controls.Add(weightLabels[i]);
                gbWeights.Controls.Add(p);
            }
            groupLeft.Controls.Add(gbWeights);

            // DataGridView bottom
            dgvSistemData = new DataGridView { Dock = DockStyle.Fill, Height = 120 };
            dgvSistemData.Columns.Add("time", "Time (ms)");
            dgvSistemData.Columns.Add("value", "S_total");
            dgvSistemData.Columns.Add("keterangan", "Keterangan");
            groupLeft.Controls.Add(dgvSistemData);

            // Right area (stacked panels)
            panelRight = new Panel { Dock = DockStyle.Fill, Padding = new Padding(6) };
            this.Controls.Add(panelRight);

            // TableLayoutPanel for time (3 columns x 2 rows)
            tlpTime = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 3, RowCount = 2, Visible = true };
            tlpTime.ColumnStyles.Clear();
            tlpTime.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 33.33f));
            tlpTime.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 33.33f));
            tlpTime.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 33.33f));
            tlpTime.RowStyles.Clear();
            tlpTime.RowStyles.Add(new RowStyle(SizeType.Percent, 50f));
            tlpTime.RowStyles.Add(new RowStyle(SizeType.Percent, 50f));
            panelRight.Controls.Add(tlpTime);

            // TableLayoutPanel for freq (same dims) — initially hidden
            tlpFreq = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 3, RowCount = 2, Visible = false };
            tlpFreq.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 33.33f));
            tlpFreq.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 33.33f));
            tlpFreq.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 33.33f));
            tlpFreq.RowStyles.Add(new RowStyle(SizeType.Percent, 50f));
            tlpFreq.RowStyles.Add(new RowStyle(SizeType.Percent, 50f));
            panelRight.Controls.Add(tlpFreq);

            // Chart S (hidden)
            chartDomainS = CreateSimpleChart("Domain S (Gabungan)"); chartDomainS.Visible = false;
            panelRight.Controls.Add(chartDomainS);

            // Chart Z (hidden)
            chartDomainZ = CreateSimpleChart("Domain Z (Pole-Zero)"); chartDomainZ.Visible = false;
            panelRight.Controls.Add(chartDomainZ);

            // Create 5 time & 5 freq charts and add to layout cells
            for (int i = 0; i < 5; i++)
            {
                timeCharts[i] = CreateSimpleChart($"Waktu - Sensor {i + 1}");
                freqCharts[i] = CreateSimpleChart($"Frekuensi - Sensor {i + 1}");
                int col = i % 3;
                int row = i / 3;
                tlpTime.Controls.Add(timeCharts[i], col, row);
                tlpFreq.Controls.Add(freqCharts[i], col, row);
            }

            tlpTime.BringToFront();
        }

        private Chart CreateSimpleChart(string titleText)
        {
            var ch = new Chart { Dock = DockStyle.Fill };
            var ca = new ChartArea("CA"); ch.ChartAreas.Add(ca);
            var s = new Series("Series1") { ChartType = SeriesChartType.FastLine, BorderWidth = 2 };
            ch.Series.Add(s);
            ch.Titles.Add(new Title(titleText, Docking.Top, new Font("Segoe UI", 10, FontStyle.Bold), Color.Black));
            return ch;
        }

        private void InitializeCharts()
        {
            foreach (var c in timeCharts.Concat(freqCharts).Concat(new[] { chartDomainS, chartDomainZ }))
            {
                if (c == null) continue;
                var area = c.ChartAreas[0];
                area.AxisX.MajorGrid.LineDashStyle = ChartDashStyle.Dash;
                area.AxisY.MajorGrid.LineDashStyle = ChartDashStyle.Dash;
            }

            var aZ = chartDomainZ.ChartAreas[0];
            aZ.AxisX.Minimum = -1.5; aZ.AxisX.Maximum = 1.5; aZ.AxisY.Minimum = -1.5; aZ.AxisY.Maximum = 1.5;
        }

        private void HookEvents()
        {
            rbTime.CheckedChanged += DomainRadioChanged;
            rbFreq.CheckedChanged += DomainRadioChanged;
            rbS.CheckedChanged += DomainRadioChanged;
            rbZ.CheckedChanged += DomainRadioChanged;

            btnStart.Click += (s, e) => Start();
            btnStop.Click += (s, e) => Stop();
            btnReset.Click += (s, e) => Reset();
        }

        private void DomainRadioChanged(object sender, EventArgs e)
        {
            if (rbTime.Checked)
            {
                tlpTime.Visible = true; tlpFreq.Visible = false; chartDomainS.Visible = false; chartDomainZ.Visible = false;
                tlpTime.BringToFront();
            }
            else if (rbFreq.Checked)
            {
                tlpTime.Visible = false; tlpFreq.Visible = true; chartDomainS.Visible = false; chartDomainZ.Visible = false;
                tlpFreq.BringToFront();
            }
            else if (rbS.Checked)
            {
                tlpTime.Visible = false; tlpFreq.Visible = false; chartDomainS.Visible = true; chartDomainZ.Visible = false;
                chartDomainS.BringToFront();
            }
            else if (rbZ.Checked)
            {
                tlpTime.Visible = false; tlpFreq.Visible = false; chartDomainS.Visible = false; chartDomainZ.Visible = true;
                chartDomainZ.BringToFront();
            }
        }

        private void UpdateTimer_Tick(object sender, EventArgs e)
        {
            var frm = this.FindForm() as Form1;
            if (frm == null) return;

            var acoustic = GetLatestSamples(frm.acousticDataQueue, displaySamples);
            var vibration = GetLatestSamples(frm.vibrationDataQueue, displaySamples);
            var flow = GetLatestSamples(frm.flowRateDataQueue, displaySamples);
            var pressure = GetLatestSamples(frm.pressureDataQueue, displaySamples);
            var neutron = GetLatestSamples(frm.neutronFluxDataQueue, displaySamples);

            acoustic = PadLeft(acoustic, displaySamples);
            vibration = PadLeft(vibration, displaySamples);
            flow = PadLeft(flow, displaySamples);
            pressure = PadLeft(pressure, displaySamples);
            neutron = PadLeft(neutron, displaySamples);

            if (rbTime.Checked)
                UpdateTimeCharts(new[] { acoustic, vibration, flow, pressure, neutron });
            else if (rbFreq.Checked)
                UpdateFreqCharts(new[] { acoustic, vibration, flow, pressure, neutron });
            else if (rbS.Checked)
                UpdateDomainS(new[] { acoustic, vibration, flow, pressure, neutron });
            else if (rbZ.Checked)
                UpdateDomainZ(new[] { acoustic, vibration, flow, pressure, neutron });

            double combinedLast = ComputeCombinedAtIndex(new[] { acoustic, vibration, flow, pressure, neutron }, displaySamples - 1);
            if (dgvSistemData != null)
            {
                dgvSistemData.Rows.Insert(0, DateTime.Now.ToString("HH:mm:ss.fff"), combinedLast.ToString("F4"), "Realtime");
                if (dgvSistemData.Rows.Count > 200) dgvSistemData.Rows.RemoveAt(200);
            }
        }

        private double[] GetLatestSamples(Queue<double> q, int maxSamples)
        {
            if (q == null) return new double[0];
            lock (q) { return q.ToArray(); }
        }

        private double[] PadLeft(double[] arr, int length)
        {
            if (arr == null) arr = new double[0];
            if (arr.Length >= length) return arr.Skip(Math.Max(0, arr.Length - length)).Take(length).ToArray();
            var res = new double[length];
            int offset = length - arr.Length;
            for (int i = 0; i < arr.Length; i++) res[offset + i] = arr[i];
            return res;
        }

        private void UpdateTimeCharts(double[][] signals)
        {
            for (int i = 0; i < 5; i++)
            {
                var ch = timeCharts[i];
                var s = ch.Series[0];
                s.Points.Clear();
                var sig = signals[i];
                for (int k = 0; k < sig.Length; k += Math.Max(1, sig.Length / 200))
                    s.Points.AddXY(k, sig[k]);
            }
        }

        private void UpdateFreqCharts(double[][] signals)
        {
            for (int i = 0; i < 5; i++)
            {
                var ch = freqCharts[i];
                var s = ch.Series[0];
                s.Points.Clear();
                var sig = signals[i];
                if (sig == null || sig.Length == 0) continue;
                var (freqAxis, mag) = ComputeFFTMag(sig);
                int dec = Math.Max(1, freqAxis.Length / 200);
                for (int k = 0; k < freqAxis.Length; k += dec)
                    s.Points.AddXY(freqAxis[k], mag[k]);
                ch.ChartAreas[0].AxisX.Title = "Hz";
                ch.ChartAreas[0].AxisY.Title = "Magnitude";
            }
        }

        private void UpdateDomainS(double[][] signals)
        {
            int N = signals[0].Length;
            double[] combined = new double[N];
            double[] weights = weightSliders.Select(w => w.Value / 100.0).ToArray();
            for (int i = 0; i < 5; i++)
                for (int k = 0; k < N; k++)
                    combined[k] += weights[i] * signals[i][k];

            var s = chartDomainS.Series.Count > 0 ? chartDomainS.Series[0] : chartDomainS.Series.Add("S(t)");
            s.ChartType = SeriesChartType.Line;
            s.Points.Clear();
            int step = Math.Max(1, N / 400);
            for (int k = 0; k < N; k += step) s.Points.AddXY(k, combined[k]);

            var (freqAxis, mag) = ComputeFFTMag(combined);
            Series magSeries;
            if (chartDomainS.Series.Count < 2) { magSeries = chartDomainS.Series.Add("Magnitude"); magSeries.ChartType = SeriesChartType.Line; magSeries.YAxisType = AxisType.Secondary; }
            else magSeries = chartDomainS.Series[1];
            magSeries.Points.Clear();
            int dec = Math.Max(1, freqAxis.Length / 400);
            for (int k = 0; k < freqAxis.Length; k += dec) magSeries.Points.AddXY(freqAxis[k], mag[k]);

            chartDomainS.ChartAreas[0].AxisX.Title = "Sample Index / Hz (secondary)";
            chartDomainS.ChartAreas[0].AxisY.Title = "Amplitude";
            chartDomainS.ChartAreas[0].AxisY2.Title = "Magnitude (FFT)";
        }

        private void UpdateDomainZ(double[][] signals)
        {
            int N = signals[0].Length;
            double[] combined = new double[N];
            double[] weights = weightSliders.Select(w => w.Value / 100.0).ToArray();
            for (int i = 0; i < 5; i++)
                for (int k = 0; k < N; k++)
                    combined[k] += weights[i] * signals[i][k];

            var (freqAxis, mag) = ComputeFFTMag(combined);
            int peakIndex = 0; double peakVal = 0;
            for (int i = 1; i < mag.Length; i++) if (mag[i] > peakVal) { peakVal = mag[i]; peakIndex = i; }
            double peakFreq = freqAxis.Length > 0 ? freqAxis[peakIndex] : 1.0;
            double radius = Math.Min(0.99, 0.6 + (peakVal / (peakVal + 10.0)));
            double angle = 2.0 * Math.PI * peakFreq / samplingRate;

            var poles = new List<Complex> {
                Complex.FromPolarCoordinates(radius, angle),
                Complex.FromPolarCoordinates(radius, -angle),
                new Complex(0.85,0),
                new Complex(0.5,0)
            };
            var zeros = new List<Complex> {
                new Complex(0.2,0.1),
                new Complex(0.2,-0.1)
            };

            chartDomainZ.Series.Clear();
            var poleSeries = new Series("Poles") { ChartType = SeriesChartType.Point, MarkerStyle = MarkerStyle.Cross, MarkerSize = 12, Color = Color.Red };
            var zeroSeries = new Series("Zeros") { ChartType = SeriesChartType.Point, MarkerStyle = MarkerStyle.Circle, MarkerSize = 10, Color = Color.Blue };
            var unitSeries = new Series("UnitCircle") { ChartType = SeriesChartType.Line, Color = Color.Gray, BorderDashStyle = ChartDashStyle.Dash };

            foreach (var p in poles) poleSeries.Points.AddXY(p.Real, p.Imaginary);
            foreach (var z in zeros) zeroSeries.Points.AddXY(z.Real, z.Imaginary);
            for (double a = 0; a <= 2 * Math.PI + 0.01; a += 0.05) unitSeries.Points.AddXY(Math.Cos(a), Math.Sin(a));

            chartDomainZ.Series.Add(poleSeries);
            chartDomainZ.Series.Add(zeroSeries);
            chartDomainZ.Series.Add(unitSeries);
        }

        private double ComputeCombinedAtIndex(double[][] signals, int idx)
        {
            double[] weights = weightSliders.Select(w => w.Value / 100.0).ToArray();
            double sum = 0;
            for (int i = 0; i < 5; i++)
            {
                var sig = signals[i];
                int safeIdx = Math.Min(sig.Length - 1, Math.Max(0, idx));
                sum += weights[i] * sig[safeIdx];
            }
            return sum;
        }

        private (double[] freqAxis, double[] magnitude) ComputeFFTMag(double[] signal)
        {
            int n = 1; while (n < signal.Length) n <<= 1;
            Complex[] data = new Complex[n];
            for (int i = 0; i < n; i++) data[i] = i < signal.Length ? new Complex(signal[i], 0) : Complex.Zero;
            FFTTransform(data);
            int half = n / 2;
            double[] mag = new double[half]; double[] freq = new double[half];
            for (int i = 0; i < half; i++) { mag[i] = data[i].Magnitude; freq[i] = i * samplingRate / n; }
            return (freq, mag);
        }

        private void FFTTransform(Complex[] buffer)
        {
            int n = buffer.Length;
            if (n <= 1) return;
            int half = n / 2;
            Complex[] even = new Complex[half]; Complex[] odd = new Complex[half];
            for (int i = 0; i < half; i++) { even[i] = buffer[2 * i]; odd[i] = buffer[2 * i + 1]; }
            FFTTransform(even); FFTTransform(odd);
            for (int k = 0; k < half; k++)
            {
                Complex t = Complex.Exp(-2.0 * Complex.ImaginaryOne * Math.PI * k / n) * odd[k];
                buffer[k] = even[k] + t;
                buffer[k + half] = even[k] - t;
            }
        }

        private void ClearChartSeries(Chart ch)
        {
            if (ch == null) return;
            foreach (var s in ch.Series) s.Points.Clear();
        }
    }
}
