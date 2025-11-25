using MathNet.Numerics.IntegralTransforms;
using System;
using System.Collections.Generic;   
using System.Drawing;
using System.Linq;
using System.Numerics;
using System.Windows.Forms;
using System.Windows.Forms.DataVisualization.Charting;
using System.Diagnostics; // using System.Diagnostics added

namespace ProjectETS
{
    public partial class Form1 : Form
    {
        // === Variabel Internal ===
        internal Timer simulationTimer;
        internal Timer uiTimer;
        internal Random random = new Random();
        internal int sampleCounter = 0;
        internal const int NUM_SAMPLES_DISPLAY = 512;
        internal Queue<double> vibrationDataQueue = new Queue<double>();
        internal Queue<double> acousticDataQueue = new Queue<double>();
        internal Queue<double> flowRateDataQueue = new Queue<double>();
        internal Queue<double> pressureDataQueue = new Queue<double>();
        internal Queue<double> neutronFluxDataQueue = new Queue<double>();
        internal double vibrationNoiseLevel = 0.02, vibrationEventRate = 0.01, vibrationMisalignmentLevel = 0.0;
        internal int vibrationDecayCounter = 0; internal double vibrationLastPulseAmplitude = 0;
        internal double acousticBgNoiseLevel = 0.04, acousticSensitivity = 0.5, acousticEventIntensity = 0.0, acousticEventRate = 0.005;
        internal int acousticEventDuration = 0;
        internal double flowRateBase = 15.0, flowRateIGVF = 0.0, flowRateInstability = 0.0;
        internal double pressureBase = 1.0, pressureIGVF = 0.0, pressurePulsation = 0.0;
        internal double neutronPowerLevel = 100.0, neutronSensorPosition = 0.0, neutronFluctuation = 0.0;
        private double prevLowFreqNoiseVib = 0;
        private double prevLowFreqNoisePress = 0;

        // === VARIABEL TAMBAHAN UNTUK RUMUS REALISTIS ===
        private double timeAccumulator = 0;
        private const double SAMPLING_RATE = 1200.0;
        private const double TIME_STEP = 1.0 / SAMPLING_RATE;
        private double omega_high = 2 * Math.PI * 500;
        private double omega_rot = 2 * Math.PI * 25;
        private double tFault = 5.0;
        private bool faultInjected = false;
        private double omega_reac = 2 * Math.PI * 0.5;

        // === Akhir Variabel Internal ===
        public Form1()
        {
            InitializeComponent(); // Buat kontrol dari Designer

            // === 1. (TAMBAHAN) AKTIFKAN GAMBAR GIF KAMU ===
            if (pictureBox1 != null)
            {
                try
                {
                    pictureBox1.Image = global::ProjectETS.Properties.Resources.Recording_2025_11_14_024002;
                    pictureBox1.SizeMode = PictureBoxSizeMode.Zoom; // Biar pas
                }
                catch (Exception ex) { Debug.WriteLine($"Error memuat GIF: {ex.Message}"); }
            }
            // ===================================

            // 2. Perbaiki DGV error (dataGridView1 DIHAPUS)
            if (dgvRawData != null) dgvRawData.AllowUserToAddRows = false;
            if (dgvAcousticData != null) dgvAcousticData.AllowUserToAddRows = false;
            if (dgvFlowRateData != null) dgvFlowRateData.AllowUserToAddRows = false;
            if (dgvPressureData != null) dgvPressureData.AllowUserToAddRows = false;
            if (dgvNeutronData != null) dgvNeutronData.AllowUserToAddRows = false;
            // if (dataGridView1 != null) dataGridView1.AllowUserToAddRows = false; // <-- DIHAPUS

            // 3. Perbaiki error Logaritmik saat startup
            Chart[] allCharts = new Chart[] {
                chartTime, chartFrequency, chartAcousticTime, chartAcousticFrequency,
                chartFlowRateTime, chartFlowRateFrequency, chartPressureTime, chartPressureFrequency,
                chartNeutronTime, chartNeutronFrequency, chartSistemWaktu_Akustik, chartSistemWaktu_Vibrasi, chartSistemWaktu_FlowRate,
                chartSistemWaktu_Pressure, chartSistemWaktu_Neutron, chartSistemFreq_Akustik, chartSistemFreq_Vibrasi, chartSistemFreq_FlowRate, chartSistemFreq_Pressure,
                chartSistemFreq_Neutron, chart_S_Gabungan, chart_Z_Gabungan
            };
            foreach (Chart chart in allCharts) { if (chart != null && chart.ChartAreas.Count > 0) { try { ChartArea ca = chart.ChartAreas[0]; if (ca != null && ca.AxisX != null && ca.AxisY != null) { ca.AxisX.IsLogarithmic = false; ca.AxisY.IsLogarithmic = false; } } catch (Exception) { Debug.WriteLine($"Warning: Could not set IsLogarithmic for chart {chart?.Name}"); } } }

            // 4. (FOKUSAN) Sembunyikan Kontrol S/Z/ComboBox di Tab Individu
            SembunyikanKontrolTabIndividu();

            // 5. (FOKUSAN) Tambahkan Label Rumus (VERSI STATIS)
            TambahkanLabelRumus();

            // 6. Panggil fungsi setup
            SetupApplication();
            SetupIndividualSensorTabs();
            InitializeMultiSensorAnalysis();
        }
        // === Akhir Constructor ===

        // === FUNGSI BARU UNTUK FOKUSAN ===
        private void SembunyikanKontrolTabIndividu()
        {
            try
            {
                // Tab 1: Vibration
                if (chartS != null) chartS.Visible = false;
                if (chartZ != null) chartZ.Visible = false;
                if (comboDomain != null) comboDomain.Visible = false;
                if (label1 != null) label1.Visible = false;
                if (label4 != null) label4.Visible = false;
                if (label5 != null) label5.Visible = false;

                // Tab 2: Acoustic
                if (chartAcousticS != null) chartAcousticS.Visible = false;
                if (chartAcousticZ != null) chartAcousticZ.Visible = false;
                if (comboAcousticDomain != null) comboAcousticDomain.Visible = false;
                if (label9 != null) label9.Visible = false;
                if (lblAcousticSTitle != null) lblAcousticSTitle.Visible = false;
                if (lblAcousticZTitle != null) lblAcousticZTitle.Visible = false;

                // Tab 3: Flow Rate
                if (chartFlowRateS != null) chartFlowRateS.Visible = false;
                if (chartFlowRateZ != null) chartFlowRateZ.Visible = false;
                if (comboFlowRateDomain != null) comboFlowRateDomain.Visible = false;
                if (lblFlowRateDomainTitle != null) lblFlowRateDomainTitle.Visible = false;
                if (lblFlowRateSTitle != null) lblFlowRateSTitle.Visible = false;
                if (lblFlowRateZTitle != null) lblFlowRateZTitle.Visible = false;

                // Tab 4: Pressure
                if (chartPressureS != null) chartPressureS.Visible = false;
                if (chartPressureZ != null) chartPressureZ.Visible = false;
                if (comboPressureDomain != null) comboPressureDomain.Visible = false;
                if (lblPressureDomainTitle != null) lblPressureDomainTitle.Visible = false;
                if (lblPressureSTitle != null) lblPressureSTitle.Visible = false;
                if (lblPressureZTitle != null) lblPressureZTitle.Visible = false;

                // Tab 5: Neutron Flux
                if (chartNeutronS != null) chartNeutronS.Visible = false;
                if (chartNeutronZ != null) chartNeutronZ.Visible = false;
                if (comboNeutronDomain != null) comboNeutronDomain.Visible = false;
                if (lblNeutronDomainTitle != null) lblNeutronDomainTitle.Visible = false;
                if (lblNeutronSTitle != null) lblNeutronSTitle.Visible = false;
                if (lblNeutronZTitle != null) lblNeutronZTitle.Visible = false;

                // Tampilkan chart Waktu & Frekuensi (pastikan visible)
                if (chartTime != null) chartTime.Visible = true;
                if (chartFrequency != null) chartFrequency.Visible = true;
                if (chartAcousticTime != null) chartAcousticTime.Visible = true;
                if (chartAcousticFrequency != null) chartAcousticFrequency.Visible = true;
                if (chartFlowRateTime != null) chartFlowRateTime.Visible = true;
                if (chartFlowRateFrequency != null) chartFlowRateFrequency.Visible = true;
                if (chartPressureTime != null) chartPressureTime.Visible = true;
                if (chartPressureFrequency != null) chartPressureFrequency.Visible = true;
                if (chartNeutronTime != null) chartNeutronTime.Visible = true;
                if (chartNeutronFrequency != null) chartNeutronFrequency.Visible = true;
            }
            catch (Exception ex)
            {
                Debug.WriteLine($"Error saat SembunyikanKontrol: {ex.Message}");
            }
        }

        private void TambahkanLabelRumus()
        {
            Font titleFont = new Font("Segoe UI", 9F, FontStyle.Bold);
            Font formulaFont = new Font("Consolas", 8.5F, FontStyle.Regular);
            Color bgColor = Color.FromArgb(240, 240, 240);

            try
            {
                // === 1. Tab Akustik (KY-038) ===
                Label lblAco = this.Controls.Find("lblAcousticFormula", true).FirstOrDefault() as Label;
                if (lblAco != null)
                {
                    Label lblAcoTitle = new Label();
                    
                    lblAcoTitle.Font = titleFont;
                    lblAcoTitle.Location = new Point(lblAco.Location.X, lblAco.Location.Y - 20);
                    lblAcoTitle.AutoSize = true;
                    if (lblAco.Parent != null) lblAco.Parent.Controls.Add(lblAcoTitle);

                    lblAco.Font = formulaFont;
                    lblAco.BackColor = bgColor;
                    lblAco.BorderStyle = BorderStyle.FixedSingle;
                    lblAco.Text = "RUMUS DOMAIN WAKTU:\r\n" +
              "  yₐ(t) = η(t) + δ·A·sin(ωₕᵢgₕ·t)\r\n\r\n" +
              "  η(t)  = Background noise\r\n" +
              "  δ     = Damage factor (slider)\r\n" +
              "  A     = Sensitivity (slider)\r\n" +
              "  ωₕᵢgₕ = 500 Hz (bearing fault)";
                }

                // === 2. Tab Vibrasi (ADXL345) ===
                Label lblVib = this.Controls.Find("lblVibrationFormula", true).FirstOrDefault() as Label;
                if (lblVib != null)
                {
                    Label lblVibTitle = new Label();
                    
                    lblVibTitle.Font = titleFont;
                    lblVibTitle.Location = new Point(lblVib.Location.X, lblVib.Location.Y - 20);
                    lblVibTitle.AutoSize = true;
                    if (lblVib.Parent != null) lblVib.Parent.Controls.Add(lblVibTitle);

                    lblVib.Font = formulaFont;
                    lblVib.BackColor = bgColor;
                    lblVib.BorderStyle = BorderStyle.FixedSingle;
                    lblVib.Text = "RUMUS DOMAIN WAKTU:\r\n" +
              "  yᵥ(t) = V₀ + η(t) + κ·yₐ(t)·sin(ωᵣₒₜ·t)\r\n\r\n" +
              "  V₀   = Baseline (misalignment)\r\n" +
              "  η(t) = White noise\r\n" +
              "  κ    = 0.3 (coupling)\r\n" +
              "  ωᵣₒₜ = RPM/60 Hz (rotation)";
                }

                // === 3. Tab Flow Rate (YF-S201) ===
                Label lblFlow = this.Controls.Find("lblFlowRateFormula", true).FirstOrDefault() as Label;
                if (lblFlow != null)
                {
                    Label lblFlowTitle = new Label();
                    
                    lblFlowTitle.Font = titleFont;
                    lblFlowTitle.Location = new Point(lblFlow.Location.X, lblFlow.Location.Y - 20);
                    lblFlowTitle.AutoSize = true;
                    if (lblFlow.Parent != null) lblFlow.Parent.Controls.Add(lblFlowTitle);

                    lblFlow.Font = formulaFont;
                    lblFlow.BackColor = bgColor;
                    lblFlow.BorderStyle = BorderStyle.FixedSingle;
                    lblFlow.Text = "RUMUS DOMAIN WAKTU:\r\n" +
               "  Q(t) = Qₙₒₘ - ΔQ·u(t-tբₐᵤₗₜ) + ξ(t)\r\n\r\n" +
               "  Qₙₒₘ = Nominal flow (L/min)\r\n" +
               "  ΔQ   = Step-down (from vibration)\r\n" +
               "  u()  = Step function at t=5s\r\n" +
               "  ξ(t) = Turbulence noise";
                }

                // === 4. Tab Pressure (114991178) ===
                Label lblPress = this.Controls.Find("lblPressureFormula", true).FirstOrDefault() as Label;
                if (lblPress != null)
                {
                    Label lblPressTitle = new Label();
                    
                    lblPressTitle.Font = titleFont;
                    lblPressTitle.Location = new Point(lblPress.Location.X, lblPress.Location.Y - 20);
                    lblPressTitle.AutoSize = true;
                    if (lblPress.Parent != null) lblPress.Parent.Controls.Add(lblPressTitle);

                    lblPress.Font = formulaFont;
                    lblPress.BackColor = bgColor;
                    lblPress.BorderStyle = BorderStyle.FixedSingle;
                    lblPress.Text = "RUMUS DOMAIN WAKTU:\r\n" +
                "  P(t) = k·Q(t)² + Pₚᵤₗₛₑ(t)\r\n\r\n" +
                "  k    = Affinity Law constant\r\n" +
                "  Q(t) = Flow rate input\r\n" +
                "  Pₚᵤₗₛₑ = Low-freq (1 Hz) +\r\n" +
                "           High-freq (kavitasi)";
                }

                // === 5. Tab Neutron (Reuter-Stokes MIC) ===
                Label lblNeut = this.Controls.Find("lblNeutronFormula", true).FirstOrDefault() as Label;
                if (lblNeut != null)
                {
                    Label lblNeutTitle = new Label();
                    
                    lblNeutTitle.Font = titleFont;
                    lblNeutTitle.Location = new Point(lblNeut.Location.X, lblNeut.Location.Y - 20);
                    lblNeutTitle.AutoSize = true;
                    if (lblNeut.Parent != null) lblNeut.Parent.Controls.Add(lblNeutTitle);

                    lblNeut.Font = formulaFont;
                    lblNeut.BackColor = bgColor;
                    lblNeut.BorderStyle = BorderStyle.FixedSingle;
                    lblNeut.Text = "RUMUS DOMAIN WAKTU:\r\n" +
               "  Φ(t) = Φ₀ + αᴛ·(Pᵣₑբ-P(t))·sin(ωᵣₑₐc·t)\r\n\r\n" +
               "  Φ₀   = (10¹⁴·P%/100)·cos(pos)\r\n" +
               "  αᴛ   = 0.05 (void coefficient)\r\n" +
               "  Pᵣₑբ = 10 MPa (reference)\r\n" +
               "  ωᵣₑₐc = Reactor freq (0-2 Hz)";
                }
                // --- [Sisipkan di Akhir Blok 'try' dalam TambahkanLabelRumus()] ---

                // === 6. Global/Di Bawah Gambar: S-Plane Formula ===
                Label lblSGlobal = this.Controls.Find("lblSystemSFormulaGlobal", true).FirstOrDefault() as Label;
                if (lblSGlobal != null)
                {
                    lblSGlobal.Font = formulaFont;
                    lblSGlobal.BackColor = bgColor;
                    lblSGlobal.BorderStyle = BorderStyle.FixedSingle;
                    lblSGlobal.Text = "Domain S (S-Plane) - Fungsi Alih\r\n" +
                                       "G_sys(s) ≈ (K * ω_n^2) / (s^2 + 2ζω_n s + ω_n^2)\r\n\r\n" +
                                       "ζ (Damping Ratio) dikontrol oleh kerusakan sistem.\r\n" +
                                       "Pole stabil (kiri) = Sistem Sehat. Pole tidak stabil (kanan) = Sistem Rusak.";
                    lblSGlobal.BringToFront();
                }

                // === 7. Global/Di Bawah Gambar: Z-Plane Formula ===
                Label lblZGlobal = this.Controls.Find("lblSystemZFormulaGlobal", true).FirstOrDefault() as Label;
                if (lblZGlobal != null)
                {
                    lblZGlobal.Font = formulaFont;
                    lblZGlobal.BackColor = bgColor;
                    lblZGlobal.BorderStyle = BorderStyle.FixedSingle;
                    lblZGlobal.Text = "Domain Z (Z-Plane) - Pole Diskrit\r\n" +
                                       "Transformasi Pole: z = e^(sT)\r\n\r\n" +
                                       "s = Pole dari G_sys(s). T = Sampling Time (T=0.01s).\r\n" +
                                       "Analisis: Pole z harus berada di DALAM Lingkaran Satuan (Unit Circle).";
                    lblZGlobal.BringToFront();
                }
            }
            catch (Exception ex)
            {
                // ... (Kode penanganan error yang sudah ada) ...
            }
        }
        // === AKHIR FUNGSI BARU ===

        private void SetupApplication()
        {
            simulationTimer = new Timer { Interval = 10 }; simulationTimer.Tick += SimulationTimer_Tick;
            uiTimer = new Timer { Interval = 150 }; uiTimer.Tick += UiTimer_Tick;
            InitializeDataQueue(vibrationDataQueue); InitializeDataQueue(acousticDataQueue); InitializeDataQueue(flowRateDataQueue);
            InitializeDataQueue(pressureDataQueue); InitializeDataQueue(neutronFluxDataQueue);
        }

        private void InitializeDataQueue(Queue<double> queue) { for (int i = 0; i < NUM_SAMPLES_DISPLAY; i++) queue.Enqueue(0); }

        // ================= KONTROL SIMULASI =================
        private void StartSimulation() { Debug.WriteLine(">>> StartSimulation() DIPANGGIL!"); simulationTimer.Start(); uiTimer.Start(); Debug.WriteLine($">>> Timers Enabled: Sim={simulationTimer.Enabled}, UI={uiTimer.Enabled}"); }
        private void StopSimulation() { simulationTimer.Stop(); uiTimer.Stop(); Debug.WriteLine(">>> Timers Stopped."); }
        private void ResetSimulation() { StopSimulation(); sampleCounter = 0; InitializeDataQueue(vibrationDataQueue); InitializeDataQueue(acousticDataQueue); InitializeDataQueue(flowRateDataQueue); InitializeDataQueue(pressureDataQueue); InitializeDataQueue(neutronFluxDataQueue); prevLowFreqNoiseVib = 0; prevLowFreqNoisePress = 0; ClearAllCharts(); Debug.WriteLine(">>> Simulation Reset."); }

        private void ClearAllCharts()
        {
            var individualCharts = new[] {
                chartTime, chartFrequency,
                chartAcousticTime, chartAcousticFrequency,
                chartFlowRateTime, chartFlowRateFrequency,
                chartPressureTime, chartPressureFrequency,
                chartNeutronTime, chartNeutronFrequency
            };
            foreach (var chart in individualCharts) { if (chart != null && chart.Series.Count > 0) { foreach (var series in chart.Series) series.Points.Clear(); } }

            var multiSensorCharts = new[] {
                chartSistemWaktu_Akustik, chartSistemWaktu_Vibrasi, chartSistemWaktu_FlowRate, chartSistemWaktu_Pressure, chartSistemWaktu_Neutron,
                chartSistemFreq_Akustik, chartSistemFreq_Vibrasi, chartSistemFreq_FlowRate, chartSistemFreq_Pressure, chartSistemFreq_Neutron,
                chart_S_Gabungan, chart_Z_Gabungan
            };
            foreach (var chart in multiSensorCharts) { if (chart != null && chart.Series.Count > 0) { foreach (var series in chart.Series) series.Points.Clear(); } }

            // if (dataGridView1 != null) dataGridView1.Rows.Clear(); // <-- DIHAPUS
        }

        // ================= SETUP TAB INDIVIDU (REVISI FOKUSAN) =================
        private void SetupIndividualSensorTabs()
        {
            Action<Button, Button, Button> hookButtons = (start, stop, reset) => {
                if (start != null) start.Click += (s, e) => { Debug.WriteLine($">>> Tombol START individual ({start.Parent?.Parent?.Text}) DIKLIK!"); StartSimulation(); };
                if (stop != null) stop.Click += (s, e) => StopSimulation();
                if (reset != null) reset.Click += (s, e) => ResetSimulation();
            };
            hookButtons(btnStart, btnStop, btnReset);
            hookButtons(btnAcousticStart, btnAcousticStop, btnAcousticReset);
            hookButtons(btnFlowRateStart, btnFlowRateStop, btnFlowRateReset);
            hookButtons(btnPressureStart, btnPressureStop, btnPressureReset);
            hookButtons(btnNeutronStart, btnNeutronStop, btnNeutronReset);
        }

        // ================= SIMULASI DATA (BERANTAI / URUTAN BARU / NON-SINUSOIDAL) =================
        // ================= SIMULASI DATA (BERANTAI / RUMUS REALISTIS) =================
        

        private void SimulationTimer_Tick(object sender, EventArgs e)
        {
            sampleCounter++;
            timeAccumulator += TIME_STEP; // Increment waktu

            // Rantai sensor (urutan penting!)
            double currentAcoustic = SimulateAcoustic();
            double currentVibration = SimulateVibration(currentAcoustic);
            double currentFlow = SimulateFlowRate(currentVibration);
            double currentPressure = SimulatePressure(currentFlow);
            SimulateNeutron(currentPressure);
        }

        // === 1. SENSOR AKUSTIK (KY-038) ===
        // Rumus: yₐ(t) = η(t) + δ · A · sin(ωₕᵢgₕ · t)
        private double SimulateAcoustic()
        {
            // Baca slider
            double bgNoiseLevel = sliderAcousticNoise?.Value / 500.0 ?? 0.04; // η amplitude
            double sensitivity = sliderAcousticSensitivity?.Value / 100.0 ?? 0.5; // A (gain)
            double damageFactor = sliderAcousticEventIntensity?.Value / 100.0 ?? 0.0; // δ

            // Komponen 1: Background noise η(t)
            double eta = (random.NextDouble() - 0.5) * bgNoiseLevel;

            // Komponen 2: Event sinusoidal (bearing gesekan)
            double eventComponent = damageFactor * sensitivity * Math.Sin(omega_high * timeAccumulator);

            // Rumus final: yₐ(t) = η(t) + δ·A·sin(ωₕᵢgₕ·t)
            double val = eta + eventComponent;

            UpdateQueue(acousticDataQueue, val);
            UpdateDGV(dgvAcousticData, sampleCounter, val, "V");
            return val;
        }

        // === 2. SENSOR GETARAN (ADXL345) ===
        // Rumus: yᵥ(t) = V₀ + η(t) + κ · yₐ(t) · sin(ωᵣₒₜ · t)
        private double SimulateVibration(double inputAcoustic)
        {
            // Baca slider
            double noiseLevel = sliderNoise?.Value / 1000.0 ?? 0.01; // η amplitude
            double eventRate = sliderRpm?.Value ?? 1500.0; // RPM
            double misalignment = sliderMisalignment?.Value / 100.0 ?? 0.0; // V₀

            // Update frekuensi rotasi dari slider RPM
            omega_rot = 2 * Math.PI * (eventRate / 60.0); // RPM → Hz → rad/s

            // Komponen 1: Baseline vibration (misalignment)
            double V0 = misalignment * 2.0; // m/s²

            // Komponen 2: White noise η(t)
            double eta = (random.NextDouble() - 0.5) * noiseLevel * 2.0;

            // Komponen 3: Coupling dari akustik (κ = 0.3)
            double kappa = 0.3;
            double couplingComponent = kappa * inputAcoustic * Math.Sin(omega_rot * timeAccumulator);

            // Rumus final: yᵥ(t) = V₀ + η(t) + κ·yₐ(t)·sin(ωᵣₒₜ·t)
            double val = V0 + eta + couplingComponent;

            UpdateQueue(vibrationDataQueue, val);
            UpdateDGV(dgvRawData, sampleCounter, val, "m/s^2");
            return val;
        }

        // === 3. SENSOR FLOW RATE (YF-S201) ===
        // Rumus: Q(t) = Qₙₒₘ - ΔQ · u(t - tբₐᵤₗₜ) + ξ(t)
        private double SimulateFlowRate(double inputVibration)
        {
            // Baca slider
            double Qnom = sliderFlowRateBase?.Value ?? 15.0; // L/min (nominal)
            double igvfProb = sliderFlowRateIGVF?.Value ?? 0.0; // Probabilitas gas (%)
            double instability = sliderFlowRateInstability?.Value / 100.0 ?? 0.0; // ξ amplitude

            // Komponen 1: Nominal flow
            double baseFlow = Qnom;

            // Komponen 2: Step-down fault u(t - t_fault)
            // ΔQ dipengaruhi oleh getaran (semakin besar getaran, semakin besar drop)
            double deltaQ = Math.Abs(inputVibration) * 0.5; // Max ~0.5 L/min drop per m/s²
            double stepDown = (timeAccumulator > tFault) ? deltaQ : 0;

            // Komponen 3: Turbulence noise ξ(t)
            double xi = (random.NextDouble() - 0.5) * instability * 2.0;

            // Komponen 4: IGVF effect (random drop)
            double igvfEffect = 0;
            if (random.NextDouble() < (igvfProb / 100.0))
            {
                igvfEffect = -Qnom * 0.2 * random.NextDouble(); // Drop hingga 20%
            }

            // Rumus final: Q(t) = Qₙₒₘ - ΔQ·u(t-tբₐᵤₗₜ) + ξ(t) + IGVF
            double val = baseFlow - stepDown + xi + igvfEffect;
            val = Math.Max(0, val); // Flow tidak boleh negatif

            UpdateQueue(flowRateDataQueue, val);
            UpdateDGV(dgvFlowRateData, sampleCounter, val, "L/min");
            return val;
        }

        // === 4. SENSOR PRESSURE (114991178) ===
        // Rumus: P(t) = k · (Q(t))² + Pₚᵤₗₛₑ(t)
        private double SimulatePressure(double inputFlowRate)
        {
            // Baca slider
            double pressureBase = sliderPressureBase?.Value ?? 100.0; // Slider 0-100
            double igvfNoise = sliderPressureIGVF?.Value ?? 0.0; // High-freq noise
            double pulsation = sliderPressurePulsation?.Value / 100.0 ?? 0.0; // Low-freq pulsation

            // Konversi slider ke MPa
            double Pbase = pressureBase * 0.1; // Max 10 MPa

            // Komponen 1: Affinity Law k·Q²
            // k dihitung dari baseline: P_base = k · Q_nominal²
            double Qnominal = sliderFlowRateBase?.Value ?? 15.0;
            double k = Pbase / (Qnominal * Qnominal);
            double affinityPressure = k * Math.Pow(inputFlowRate, 2);

            // Komponen 2: Low-frequency pulsation (1 Hz)
            double P_pulse_low = pulsation * 0.5 * Math.Sin(2 * Math.PI * 1.0 * timeAccumulator);

            // Komponen 3: High-frequency noise (kavitasi/gas)
            double P_pulse_high = (random.NextDouble() - 0.5) * (igvfNoise / 100.0) * 0.2;

            // Rumus final: P(t) = k·Q² + Pₚᵤₗₛₑ(t)
            double val = affinityPressure + P_pulse_low + P_pulse_high;
            val = Math.Max(0, val); // Pressure tidak boleh negatif

            UpdateQueue(pressureDataQueue, val);
            UpdateDGV(dgvPressureData, sampleCounter, val, "MPa");
            return val;
        }

        // === 5. SENSOR NEUTRON FLUX (Reuter-Stokes MIC) ===
        // Rumus: Φ(t) = Φ₀ + αᴛ · (Pᵣₑբ - P(t)) · sin(ωᵣₑₐc · t)
        private void SimulateNeutron(double inputPressure)
        {
            // Baca slider
            double powerLevel = sliderNeutronPowerLevel?.Value ?? 100.0; // % daya reaktor
            double sensorPosition = sliderNeutronSensorPosition?.Value ?? 50.0; // Posisi (0-100)
            double fluctuation = sliderNeutronFluctuation?.Value / 100.0 ?? 0.0; // Fluktuasi

            // Komponen 1: Baseline flux Φ₀
            // Φ₀ = (10¹⁴ · P%) / 100
            double Phi0_raw = (1e14 * powerLevel / 100.0);

            // Faktor posisi f(pos) = cos((pos-50)/50 · π/2)
            double positionFactor = Math.Cos((sensorPosition - 50.0) / 50.0 * Math.PI / 2.0);
            double Phi0 = Phi0_raw * positionFactor;

            // Komponen 2: Feedback reaktivitas (void effect)
            // αᴛ · (Pᵣₑբ - P(t))
            double Pref = 10.0; // MPa reference (tekanan normal)
            double alphaT = 0.05; // Thermal reactivity coefficient
            double voidEffect = alphaT * (Pref - inputPressure);

            // Komponen 3: Reactor oscillation sin(ωᵣₑₐc · t)
            omega_reac = 2 * Math.PI * (fluctuation * 2.0); // Slider mengontrol frekuensi (0-2 Hz)
            double oscillation = Math.Sin(omega_reac * timeAccumulator);

            // Komponen 4: Statistical noise
            double statisticalNoise = (random.NextDouble() - 0.5) * fluctuation * Phi0 * 0.01;

            // Rumus final: Φ(t) = Φ₀ + αᴛ·(Pᵣₑբ-P)·sin(ωᵣₑₐc·t) + noise
            double flux = Phi0 + voidEffect * oscillation + statisticalNoise;

            // Konversi ke unit display (nv × 10¹²)
            double val = flux / 1e12;

            UpdateQueue(neutronFluxDataQueue, val);
            UpdateDGV(dgvNeutronData, sampleCounter, val, "nv x10^12");
        }
        

        // === FUNGSI HELPER (DIPANGGIL OLEH SIMULASI) ===
        private void UpdateQueue(Queue<double> q, double val) { if (q.Count >= NUM_SAMPLES_DISPLAY) q.Dequeue(); q.Enqueue(val); }
        private double[] GetLatestSamples(Queue<double> q, int maxSamples) { if (q == null) return new double[0]; lock (q) { return q.ToArray(); } }
        private void UpdateDGV(DataGridView dgv, int time, double val, string unit) { if (dgv == null || !dgv.IsHandleCreated) return; dgv.Invoke((MethodInvoker)delegate { try { if (dgv.Rows.Count > 100) dgv.Rows.RemoveAt(100); dgv.Rows.Insert(0, time * 10, val.ToString("F4"), unit); } catch (Exception ex) { Debug.WriteLine($"Error UpdateDGV: {ex.Message}"); } }); }

        // ================= PLOTTING =================
        private void UiTimer_Tick(object sender, EventArgs e) { UpdateIndividualSensorPlots(); UpdateMultiSensorPlots(); }

        // REVISI FOKUSAN: Fungsi ini sekarang HANYA plot Time dan Freq
        private void UpdateIndividualSensorPlots()
        {
            if (this.IsDisposed) return;
            PlotDomainsForSensor(vibrationDataQueue, chartTime, chartFrequency);
            PlotDomainsForSensor(acousticDataQueue, chartAcousticTime, chartAcousticFrequency);
            PlotDomainsForSensor(flowRateDataQueue, chartFlowRateTime, chartFlowRateFrequency);
            PlotDomainsForSensor(pressureDataQueue, chartPressureTime, chartPressureFrequency);
            PlotDomainsForSensor(neutronFluxDataQueue, chartNeutronTime, chartNeutronFrequency);
        }

        // REVISI FOKUSAN: Fungsi baru yang lebih simpel
        private void PlotDomainsForSensor(Queue<double> dataQueue, Chart timeChart, Chart freqChart)
        {
            if (dataQueue == null || dataQueue.Count == 0) return; double[] data; lock (dataQueue) { data = dataQueue.ToArray(); }
            if (data.Length == 0) return;

            // Selalu plot keduanya
            if (timeChart != null)
            {
                timeChart.Visible = true; // <-- PAKSA MUNCUL
                UpdateLineChart(timeChart, data, "Sampel", "Amplitudo");
            }
            if (freqChart != null)
            {
                freqChart.Visible = true; // <-- PAKSA MUNCUL
                UpdateFftChart(freqChart, data, "Frekuensi (Hz)", "Magnitudo");
            }
        }

        // FUNGSI INI SUDAH TIDAK DIPAKAI LAGI
        private void UpdateChartVisibility(ComboBox combo, Chart timeChart, Chart freqChart, Chart sChart, Chart zChart) { }

        // ================= MULTI SENSOR TAB (Tetap Sama) =================
        // (Semua kode di bawah ini tetap diperlukan untuk tab "Multi Sensor Analysis")

        private void InitializeMultiSensorAnalysis()
        {
            if (btnSistemStart != null) btnSistemStart.Click += BtnSistemStart_Click; if (btnSistemStop != null) btnSistemStop.Click += BtnSistemStop_Click; if (btnSistemReset != null) btnSistemReset.Click += BtnSistemReset_Click; Debug.WriteLine(">>> Tombol MultiSensor terhubung.");
            if (rbTampilWaktu != null) rbTampilWaktu.CheckedChanged += MultiSensorDomain_Changed;
            if (rbTampilFrekuensi != null) rbTampilFrekuensi.CheckedChanged += MultiSensorDomain_Changed;
            if (rbTampilS != null) rbTampilS.CheckedChanged += MultiSensorDomain_Changed;
            if (rbTampilZ != null) rbTampilZ.CheckedChanged += MultiSensorDomain_Changed;
            Debug.WriteLine(">>> RadioButton MultiSensor terhubung.");

            ShowDomain();
            Debug.WriteLine(">>> InitializeMultiSensorAnalysis Selesai (versi simpel).");
        }
        private void chart_Z_Gabungan_Click(object sender, EventArgs e) { /* Biarkan kosong */ }
        private void BtnSistemStart_Click(object sender, EventArgs e) { Debug.WriteLine(">>> BtnSistemStart_Click DIPANGGIL!"); StartSimulation(); }
        private void BtnSistemStop_Click(object sender, EventArgs e) { StopSimulation(); }
        private void BtnSistemReset_Click(object sender, EventArgs e) { ResetSimulation(); }
        private void MultiSensorDomain_Changed(object sender, EventArgs e) { ShowDomain(); }
        private void ShowDomain() { if (panelDomainWaktu == null || panel_S == null || panel_Z == null) { Debug.WriteLine("!!! Error ShowDomain: Panel KANAN null!"); return; } if (splitContainer1 == null || splitContainer1.Panel1 == null || splitContainer1.Panel2 == null) { Debug.WriteLine("!!! Error ShowDomain: SplitContainer null!"); return; } Debug.WriteLine("--- ShowDomain Dipanggil ---"); panelDomainWaktu.Visible = false; panel_S.Visible = false; panel_Z.Visible = false; Debug.WriteLine("Panel Grafik (di Panel2) disembunyikan..."); Control panelToShow = null; if (rbTampilWaktu.Checked) { panelToShow = panelDomainWaktu; if (tlpDomainWaktu != null) tlpDomainWaktu.Visible = true; if (panelDomainFrekuensi != null) panelDomainFrekuensi.Visible = false; if (tlpDomainWaktu != null) tlpDomainWaktu.BringToFront(); Debug.WriteLine("Panel Waktu akan ditampilkan."); } else if (rbTampilFrekuensi.Checked) { panelToShow = panelDomainWaktu; if (tlpDomainWaktu != null) tlpDomainWaktu.Visible = false; if (panelDomainFrekuensi != null) panelDomainFrekuensi.Visible = true; if (panelDomainFrekuensi != null) panelDomainFrekuensi.BringToFront(); if (tlpDomainFrekuensi != null) tlpDomainFrekuensi.Visible = true; if (tlpDomainFrekuensi != null) tlpDomainFrekuensi.BringToFront(); Debug.WriteLine("Panel Frekuensi akan ditampilkan."); } else if (rbTampilS.Checked) { panelToShow = panel_S; Debug.WriteLine("Panel S akan ditampilkan."); } else if (rbTampilZ.Checked) { panelToShow = panel_Z; Debug.WriteLine("Panel Z akan ditampilkan."); } if (panelToShow != null) { panelToShow.Visible = true; panelToShow.BringToFront(); Debug.WriteLine($"Panel '{panelToShow.Name}' dibawa ke depan di Panel2."); } if (splitContainer1 != null && splitContainer1.Panel1 != null) { splitContainer1.Panel1Collapsed = false; Debug.WriteLine($"Panel1Collapsed = {splitContainer1.Panel1Collapsed}, SplitterDistance = {splitContainer1.SplitterDistance}"); } Debug.WriteLine("-----------------------------"); }

        // REVISI: dataGridView1 DIHAPUS dari fungsi ini
        private void UpdateMultiSensorPlots()
        {
            if (this.IsDisposed || (tabPageSistem != null && tabPageSistem.SelectedTab != null && !tabPageSistem.SelectedTab.Text.Contains("Multi Sensor"))) return;

            double[] acoustic = GetLatestSamples(acousticDataQueue, NUM_SAMPLES_DISPLAY);
            double[] vibration = GetLatestSamples(vibrationDataQueue, NUM_SAMPLES_DISPLAY);
            double[] flow = GetLatestSamples(flowRateDataQueue, NUM_SAMPLES_DISPLAY);
            double[] pressure = GetLatestSamples(pressureDataQueue, NUM_SAMPLES_DISPLAY);
            double[] neutron = GetLatestSamples(neutronFluxDataQueue, NUM_SAMPLES_DISPLAY);
            if (acoustic.Length < NUM_SAMPLES_DISPLAY) return;

            // === BLOK KODE dataGridView1 DIHAPUS DARI SINI ===
            // if (dataGridView1 != null && dataGridView1.IsHandleCreated) { ... }

            if (rbTampilWaktu.Checked) { UpdateLineChart(chartSistemWaktu_Akustik, acoustic, "Sampel", "Amplitudo"); UpdateLineChart(chartSistemWaktu_Vibrasi, vibration, "Sampel", "Amplitudo"); UpdateLineChart(chartSistemWaktu_FlowRate, flow, "Sampel", "Amplitudo"); UpdateLineChart(chartSistemWaktu_Pressure, pressure, "Sampel", "Amplitudo"); UpdateLineChart(chartSistemWaktu_Neutron, neutron, "Sampel", "Amplitudo"); }
            else if (rbTampilFrekuensi.Checked) { UpdateFftChart(chartSistemFreq_Akustik, acoustic, "Hz", "Mag"); UpdateFftChart(chartSistemFreq_Vibrasi, vibration, "Hz", "Mag"); UpdateFftChart(chartSistemFreq_FlowRate, flow, "Hz", "Mag"); UpdateFftChart(chartSistemFreq_Pressure, pressure, "Hz", "Mag"); UpdateFftChart(chartSistemFreq_Neutron, neutron, "Hz", "Mag"); }
            else if (rbTampilS.Checked) { UpdateSPlanePlot(chart_S_Gabungan, null); }
            else if (rbTampilZ.Checked) { double[] combined = ComputeCombinedSignal(new[] { acoustic, vibration, flow, pressure, neutron }); UpdatePoleZeroChart(chart_Z_Gabungan, combined); }
        }

        private double[] ComputeCombinedSignal(double[][] signals)
        {
            if (signals == null || signals.Length != 5 || signals.Any(s => s == null))
            {
                Debug.WriteLine("Error ComputeCombinedSignal: Invalid input.");
                return new double[0];
            }
            if (signals.Length == 0 || signals[0].Length == 0) return new double[0];

            int len = signals[0].Length;
            if (signals.Any(s => s.Length != len))
            {
                Debug.WriteLine("Error ComputeCombinedSignal: Inconsistent lengths.");
                return new double[0];
            }

            List<double> outY = new List<double>();
            double faktorFluktuasi = sliderSistemFluctuation?.Value / 100.0 ?? 0.0;
            double faktorGas = sliderSistemIGVF?.Value / 30.0 ?? 0.0;
            double faktorKavitasi = sliderSistemEvent?.Value / 100.0 ?? 0.0;

            for (int i = 0; i < len; i++)
            {
                double x_akustik = signals[0][i];
                double x_getaran = signals[1][i];
                double x_flow = signals[2][i];
                double x_pressure = signals[3][i];
                double x_neutron = signals[4][i];

                // Komponen noise dari slider
                double noiseGas = (random.NextDouble() - 0.5) * 2.0;
                double noiseKavitasi = (random.NextDouble() - 0.5) * 2.0;
                double noiseFluktuasi = (random.NextDouble() - 0.5) * 2.0;

                // ✅ RUMUS SISTEMATIS GABUNGAN:
                // y[n] = x_akustik + x_getaran + x_flow + x_pressure + x_neutron
                //        + (faktorGas × NoiseGas)
                //        + (faktorKavitasi × NoiseKavitasi)
                //        + (faktorFluktuasi × NoiseFluktuasi)

                double y = x_akustik + x_getaran + x_flow + x_pressure + x_neutron
                           + (faktorGas * noiseGas)
                           + (faktorKavitasi * noiseKavitasi)
                           + (faktorFluktuasi * noiseFluktuasi);

                outY.Add(y);
            }

            // Perbaikan CS0161: Semua jalur kode harus mengembalikan nilai.
            return outY.ToArray();
        }

        // ================= FUNGSI GRAFIK UMUM (FIX ZOOM) =================
        private void UpdateLineChart(Chart chart, double[] data, string xTitle, string yTitle)
        {
            if (chart == null || data == null || data.Length == 0 || !chart.IsHandleCreated) return;
            chart.Invoke((MethodInvoker)delegate
            {
                try
                {
                    var ca = chart.ChartAreas[0];
                    var s = chart.Series[0];
                    s.Points.Clear();
                    for (int i = 0; i < data.Length; i++) s.Points.AddXY(i, data[i]);
                    ca.AxisX.Title = xTitle;
                    ca.AxisY.Title = yTitle;
                    ca.AxisX.IsLogarithmic = false;

                    // === INI FIX UNTUK "BALOK" ===
                    ca.AxisY.IsStartedFromZero = false;
                    // =================================

                    // === INI UNTUK MENGAKTIFKAN INTERACTIVE ZOOM ===
                    ca.CursorX.IsUserEnabled = true;
                    ca.CursorX.IsUserSelectionEnabled = true;
                    ca.AxisX.ScaleView.Zoomable = true;
                    // ca.AxisX.ScrollBar.IsPositionInside = true; // <-- HAPUS BARIS INI (PENYEBAB ERROR)
                    ca.CursorY.IsUserEnabled = true;
                    ca.CursorY.IsUserSelectionEnabled = true;
                    ca.AxisY.ScaleView.Zoomable = true;
                    // ca.AxisY.ScrollBar.IsPositionInside = true; // <-- HAPUS BARIS INI (PENYEBAB ERROR)
                    // =========================================

                    // JANGAN SET MIN/MAX AGAR ZOOM TIDAK KERESET
                    // ca.AxisX.Minimum = 0; // <-- Dihapus
                    // ca.AxisX.Maximum = data.Length; // <-- Dihapus

                    ca.RecalculateAxesScale();
                }
                catch (Exception ex) { Debug.WriteLine($"Error UpdateLineChart {chart.Name}: {ex.Message}"); }
            });
        }

        private void UpdateFftChart(Chart chart, double[] data, string xTitle, string yTitle)
        {
            if (chart == null || data == null || data.Length == 0 || !chart.IsHandleCreated) return;
            int n = 1; while (n < data.Length) n <<= 1;
            Complex[] samples = new Complex[n];
            for (int i = 0; i < data.Length; i++) samples[i] = new Complex(data[i], 0);
            for (int i = data.Length; i < n; i++) samples[i] = Complex.Zero;
            Fourier.Forward(samples, FourierOptions.NoScaling);
            double samplingRate = SAMPLING_RATE; int half = n / 2; double maxFrequency = samplingRate / 2.0;

            chart.Invoke((MethodInvoker)delegate
            {
                try
                {
                    var ca = chart.ChartAreas[0];
                    var s = chart.Series[0];
                    s.Points.Clear();
                    for (int i = 0; i < half; i++)
                    {
                        double freq = (i * samplingRate) / n;
                        double magnitude = samples[i].Magnitude / half;
                        s.Points.AddXY(freq, magnitude);
                    }
                    ca.AxisX.Title = xTitle;
                    ca.AxisY.Title = yTitle;
                    ca.AxisX.IsLogarithmic = false;

                    // === INI FIX UNTUK "BALOK" ===
                    ca.AxisY.IsStartedFromZero = false;
                    // =================================

                    // === INI UNTUK MENGAKTIFKAN INTERACTIVE ZOOM ===
                    ca.CursorX.IsUserEnabled = true;
                    ca.CursorX.IsUserSelectionEnabled = true;
                    ca.AxisX.ScaleView.Zoomable = true;
                    // ca.AxisX.ScrollBar.IsPositionInside = true; // <-- HAPUS BARIS INI (PENYEBAB ERROR)
                    ca.CursorY.IsUserEnabled = true;
                    ca.CursorY.IsUserSelectionEnabled = true;
                    ca.AxisY.ScaleView.Zoomable = true;
                    // ca.AxisY.ScrollBar.IsPositionInside = true; // <-- HAPUS BARIS INI (PENYEBAB ERROR)
                    // =========================================

                    // JANGAN SET MIN/MAX AGAR ZOOM TIDAK KERESET
                    // ca.AxisX.Minimum = 0; // <-- Dihapus
                    // ca.AxisX.Maximum = maxFrequency; // <-- Dihapus

                    ca.RecalculateAxesScale();
                }
                catch (Exception ex) { Debug.WriteLine($"Error UpdateFftChart {chart.Name}: {ex.Message}"); }
            });
        }

        // Fungsi S-Plane (Tetap ada untuk Tab Multi Sensor)
        private void UpdateSPlanePlot(Chart chart, double[] data) { if (chart == null || !chart.IsHandleCreated) { Debug.WriteLine("UpdateSPlanePlot: Chart null/handle invalid."); return; } double faktorGas = sliderSistemIGVF?.Value / 30.0 ?? 0.0; double faktorKavitasi = sliderSistemEvent?.Value / 100.0 ?? 0.0; double faktorFluktuasi = sliderSistemFluctuation?.Value / 100.0 ?? 0.0; double instabilityFactor = (faktorGas + faktorKavitasi + faktorFluktuasi) / 3.0; Debug.WriteLine($"S-Plane: Instability Factor = {instabilityFactor:F2}"); List<Complex> poles = new List<Complex>(); double realPart; double imagPart = 1.0 + instabilityFactor * 0.5; if (instabilityFactor <= 0.33) { realPart = -0.8 + (instabilityFactor / 0.33) * 0.6; poles.Add(new Complex(realPart, imagPart)); poles.Add(new Complex(realPart, -imagPart)); Debug.WriteLine($"--> S-Plane: Stable (Left), Real={realPart:F2}"); } else if (instabilityFactor <= 0.66) { realPart = ((instabilityFactor - 0.33) / 0.33) * 0.05; poles.Add(new Complex(realPart, imagPart)); poles.Add(new Complex(realPart, -imagPart)); Debug.WriteLine($"--> S-Plane: Marginal, Real={realPart:F2}"); } else { realPart = 0.1 + ((instabilityFactor - 0.66) / 0.34) * 0.4; poles.Add(new Complex(realPart, imagPart)); poles.Add(new Complex(realPart, -imagPart)); Debug.WriteLine($"--> S-Plane: Unstable (Right), Real={realPart:F2}"); } var zeros = new List<Complex> { new Complex(-1.5, 0) }; chart.Invoke((MethodInvoker)delegate { try { chart.Series.Clear(); var sp = chart.Series.Add("Poles"); sp.ChartType = SeriesChartType.Point; sp.MarkerStyle = MarkerStyle.Cross; sp.MarkerSize = 14; sp.BorderWidth = 3; sp.Color = Color.Red; sp.ToolTip = "Pole: Real=#VALX{F2}, Imag=#VALY{F2}"; foreach (var p in poles) sp.Points.AddXY(p.Real, p.Imaginary); var sz = chart.Series.Add("Zeros"); sz.ChartType = SeriesChartType.Point; sz.MarkerStyle = MarkerStyle.Circle; sz.MarkerSize = 12; sz.BorderWidth = 2; sz.Color = Color.Blue; sz.ToolTip = "Zero: Real=#VALX{F2}, Imag=#VALY{F2}"; foreach (var z in zeros) sz.Points.AddXY(z.Real, z.Imaginary); var ca = chart.ChartAreas[0]; ca.AxisX.Minimum = -2.0; ca.AxisX.Maximum = 1.0; ca.AxisY.Minimum = -2.0; ca.AxisY.Maximum = 2.0; ca.AxisX.Interval = 0.5; ca.AxisY.Interval = 0.5; ca.AxisX.MajorGrid.LineColor = Color.LightGray; ca.AxisY.MajorGrid.LineColor = Color.LightGray; ca.AxisX.LineColor = Color.Black; ca.AxisY.LineColor = Color.Black; ca.AxisX.Crossing = 0; ca.AxisY.Crossing = 0; ca.AxisX.ArrowStyle = AxisArrowStyle.Triangle; ca.AxisY.ArrowStyle = AxisArrowStyle.Triangle; ca.AxisX.Title = "Real Axis (σ)"; ca.AxisY.Title = "Imaginary Axis (jω)"; ca.AxisX.IsLogarithmic = false; ca.AxisY.IsLogarithmic = false; if (chart.Titles.Count == 0) chart.Titles.Add("S-Plane Pole-Zero Plot"); else chart.Titles[0].Text = "S-Plane Pole-Zero Plot"; Debug.WriteLine($"---> S-Plane Plot Updated: {poles.Count} poles, {zeros.Count} zeros."); } catch (Exception ex) { Debug.WriteLine($"!!! Error in UpdateSPlanePlot Invoke: {ex.Message}"); } }); }

        // Fungsi Z-Plane (Tetap ada untuk Tab Multi Sensor)
        private void UpdatePoleZeroChart(Chart chart, double[] data) { if (chart == null || data == null || data.Length == 0 || !chart.IsHandleCreated) return; int n = 1; while (n < data.Length) n <<= 1; Complex[] samples = new Complex[n]; for (int i = 0; i < data.Length; i++) samples[i] = new Complex(data[i], 0); for (int i = data.Length; i < n; i++) samples[i] = Complex.Zero; Fourier.Forward(samples, FourierOptions.NoScaling); double samplingRate = SAMPLING_RATE; int half = n / 2; int peakIndex = 0; double peakMag = 0; for (int i = 1; i < half; i++) { if (samples[i].Magnitude > peakMag) { peakMag = samples[i].Magnitude; peakIndex = i; } } double peakFreq = (peakIndex * samplingRate) / n; double angle = 2.0 * Math.PI * peakFreq / samplingRate; double radius = Math.Min(0.99, 0.8 + (peakMag / (peakMag + 10.0)) * 0.19); var poles = new List<Complex> { Complex.FromPolarCoordinates(radius, angle), Complex.FromPolarCoordinates(radius, -angle) }; var zeros = new List<Complex> { new Complex(0.1, 0) }; chart.Invoke((MethodInvoker)delegate { try { chart.Series.Clear(); var sp = chart.Series.Add("Poles"); sp.ChartType = SeriesChartType.Point; sp.MarkerStyle = MarkerStyle.Cross; sp.MarkerSize = 12; sp.BorderWidth = 3; sp.Color = Color.Red; foreach (var p in poles) sp.Points.AddXY(p.Real, p.Imaginary); var sz = chart.Series.Add("Zeros"); sz.ChartType = SeriesChartType.Point; sz.MarkerStyle = MarkerStyle.Circle; sz.MarkerSize = 10; sz.BorderWidth = 2; sz.Color = Color.Blue; foreach (var z in zeros) sz.Points.AddXY(z.Real, z.Imaginary); var uc = chart.Series.Add("UnitCircle"); uc.ChartType = SeriesChartType.Line; uc.Color = Color.Gray; uc.BorderDashStyle = ChartDashStyle.Dash; for (double ang = 0; ang <= 2 * Math.PI + 0.01; ang += 0.1) uc.Points.AddXY(Math.Cos(ang), Math.Sin(ang)); chart.ChartAreas[0].AxisX.Minimum = -1.5; chart.ChartAreas[0].AxisX.Maximum = 1.5; chart.ChartAreas[0].AxisY.Minimum = -1.5; chart.ChartAreas[0].AxisY.Maximum = 1.5; chart.ChartAreas[0].AxisX.Interval = 0.5; chart.ChartAreas[0].AxisY.Interval = 0.5; chart.ChartAreas[0].AxisX.Title = "Real"; chart.ChartAreas[0].AxisY.Title = "Imaginer"; chart.ChartAreas[0].RecalculateAxesScale(); } catch (Exception ex) { Debug.WriteLine($"Error UpdatePoleZeroChart {chart.Name}: {ex.Message}"); } }); }

        // Tambahkan event handler kosong yang mungkin masih terhubung di Designer
        // (Ini untuk mengatasi error CS103)
        private void lblAcousticFormula_Click(object sender, EventArgs e) { }
        private void lblVibrationFormula_Click(object sender, EventArgs e) { }
        private void lblFlowRateFormula_Click(object sender, EventArgs e) { }
        private void lblPressureFormula_Click(object sender, EventArgs e) { }
        private void lblNeutronFormula_Click(object sender, EventArgs e) { }
        private void label4_Click(object sender, EventArgs e) { }
        private void dgvRawData_CellContentClick(object sender, DataGridViewCellEventArgs e) { }

    } // <- Kurung kurawal penutup kelas Form1
} // <- Kurung kurawal penutup namespace