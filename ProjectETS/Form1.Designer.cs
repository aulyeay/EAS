namespace ProjectETS
{
    partial class Form1
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        #region Deklarasi Field yang Hilang (TAMBAHKAN INI)


        // === VIBRATION TAB ===
        private System.Windows.Forms.ComboBox comboDomain;
        private System.Windows.Forms.DataVisualization.Charting.Chart chartS;
        private System.Windows.Forms.DataVisualization.Charting.Chart chartZ;
        private System.Windows.Forms.Label label1; // Label untuk ComboBox domain

        // === ACOUSTIC TAB ===
        private System.Windows.Forms.ComboBox comboAcousticDomain;
        private System.Windows.Forms.DataVisualization.Charting.Chart chartAcousticS;
        private System.Windows.Forms.DataVisualization.Charting.Chart chartAcousticZ;
        private System.Windows.Forms.Label label9; // Label untuk ComboBox
        private System.Windows.Forms.Label lblAcousticSTitle;
        private System.Windows.Forms.Label lblAcousticZTitle;

        // === FLOW RATE TAB ===
        private System.Windows.Forms.ComboBox comboFlowRateDomain;
        private System.Windows.Forms.DataVisualization.Charting.Chart chartFlowRateS;
        private System.Windows.Forms.DataVisualization.Charting.Chart chartFlowRateZ;
        private System.Windows.Forms.Label lblFlowRateDomainTitle;
        private System.Windows.Forms.Label lblFlowRateSTitle;
        private System.Windows.Forms.Label lblFlowRateZTitle;

        // === PRESSURE TAB ===
        private System.Windows.Forms.ComboBox comboPressureDomain;
        private System.Windows.Forms.DataVisualization.Charting.Chart chartPressureS;
        private System.Windows.Forms.DataVisualization.Charting.Chart chartPressureZ;
        private System.Windows.Forms.Label lblPressureDomainTitle;
        private System.Windows.Forms.Label lblPressureSTitle;
        private System.Windows.Forms.Label lblPressureZTitle;

        // === NEUTRON TAB ===
        private System.Windows.Forms.ComboBox comboNeutronDomain;
        private System.Windows.Forms.DataVisualization.Charting.Chart chartNeutronS;
        private System.Windows.Forms.DataVisualization.Charting.Chart chartNeutronZ;
        private System.Windows.Forms.Label lblNeutronDomainTitle;
        private System.Windows.Forms.Label lblNeutronSTitle;
        private System.Windows.Forms.Label lblNeutronZTitle;

        #endregion

        

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            System.Windows.Forms.DataVisualization.Charting.ChartArea chartArea23 = new System.Windows.Forms.DataVisualization.Charting.ChartArea();
            System.Windows.Forms.DataVisualization.Charting.Legend legend23 = new System.Windows.Forms.DataVisualization.Charting.Legend();
            System.Windows.Forms.DataVisualization.Charting.Series series23 = new System.Windows.Forms.DataVisualization.Charting.Series();
            System.Windows.Forms.DataVisualization.Charting.ChartArea chartArea24 = new System.Windows.Forms.DataVisualization.Charting.ChartArea();
            System.Windows.Forms.DataVisualization.Charting.Legend legend24 = new System.Windows.Forms.DataVisualization.Charting.Legend();
            System.Windows.Forms.DataVisualization.Charting.Series series24 = new System.Windows.Forms.DataVisualization.Charting.Series();
            System.Windows.Forms.DataVisualization.Charting.ChartArea chartArea25 = new System.Windows.Forms.DataVisualization.Charting.ChartArea();
            System.Windows.Forms.DataVisualization.Charting.Legend legend25 = new System.Windows.Forms.DataVisualization.Charting.Legend();
            System.Windows.Forms.DataVisualization.Charting.Series series25 = new System.Windows.Forms.DataVisualization.Charting.Series();
            System.Windows.Forms.DataVisualization.Charting.Title title11 = new System.Windows.Forms.DataVisualization.Charting.Title();
            System.Windows.Forms.DataVisualization.Charting.ChartArea chartArea26 = new System.Windows.Forms.DataVisualization.Charting.ChartArea();
            System.Windows.Forms.DataVisualization.Charting.Legend legend26 = new System.Windows.Forms.DataVisualization.Charting.Legend();
            System.Windows.Forms.DataVisualization.Charting.Series series26 = new System.Windows.Forms.DataVisualization.Charting.Series();
            System.Windows.Forms.DataVisualization.Charting.Title title12 = new System.Windows.Forms.DataVisualization.Charting.Title();
            System.Windows.Forms.DataVisualization.Charting.ChartArea chartArea27 = new System.Windows.Forms.DataVisualization.Charting.ChartArea();
            System.Windows.Forms.DataVisualization.Charting.Legend legend27 = new System.Windows.Forms.DataVisualization.Charting.Legend();
            System.Windows.Forms.DataVisualization.Charting.Series series27 = new System.Windows.Forms.DataVisualization.Charting.Series();
            System.Windows.Forms.DataVisualization.Charting.Title title13 = new System.Windows.Forms.DataVisualization.Charting.Title();
            System.Windows.Forms.DataVisualization.Charting.ChartArea chartArea28 = new System.Windows.Forms.DataVisualization.Charting.ChartArea();
            System.Windows.Forms.DataVisualization.Charting.Legend legend28 = new System.Windows.Forms.DataVisualization.Charting.Legend();
            System.Windows.Forms.DataVisualization.Charting.Series series28 = new System.Windows.Forms.DataVisualization.Charting.Series();
            System.Windows.Forms.DataVisualization.Charting.Title title14 = new System.Windows.Forms.DataVisualization.Charting.Title();
            System.Windows.Forms.DataVisualization.Charting.ChartArea chartArea29 = new System.Windows.Forms.DataVisualization.Charting.ChartArea();
            System.Windows.Forms.DataVisualization.Charting.Legend legend29 = new System.Windows.Forms.DataVisualization.Charting.Legend();
            System.Windows.Forms.DataVisualization.Charting.Series series29 = new System.Windows.Forms.DataVisualization.Charting.Series();
            System.Windows.Forms.DataVisualization.Charting.Title title15 = new System.Windows.Forms.DataVisualization.Charting.Title();
            System.Windows.Forms.DataVisualization.Charting.ChartArea chartArea30 = new System.Windows.Forms.DataVisualization.Charting.ChartArea();
            System.Windows.Forms.DataVisualization.Charting.Legend legend30 = new System.Windows.Forms.DataVisualization.Charting.Legend();
            System.Windows.Forms.DataVisualization.Charting.Series series30 = new System.Windows.Forms.DataVisualization.Charting.Series();
            System.Windows.Forms.DataVisualization.Charting.Title title16 = new System.Windows.Forms.DataVisualization.Charting.Title();
            System.Windows.Forms.DataVisualization.Charting.ChartArea chartArea31 = new System.Windows.Forms.DataVisualization.Charting.ChartArea();
            System.Windows.Forms.DataVisualization.Charting.Legend legend31 = new System.Windows.Forms.DataVisualization.Charting.Legend();
            System.Windows.Forms.DataVisualization.Charting.Series series31 = new System.Windows.Forms.DataVisualization.Charting.Series();
            System.Windows.Forms.DataVisualization.Charting.Title title17 = new System.Windows.Forms.DataVisualization.Charting.Title();
            System.Windows.Forms.DataVisualization.Charting.ChartArea chartArea32 = new System.Windows.Forms.DataVisualization.Charting.ChartArea();
            System.Windows.Forms.DataVisualization.Charting.Legend legend32 = new System.Windows.Forms.DataVisualization.Charting.Legend();
            System.Windows.Forms.DataVisualization.Charting.Series series32 = new System.Windows.Forms.DataVisualization.Charting.Series();
            System.Windows.Forms.DataVisualization.Charting.Title title18 = new System.Windows.Forms.DataVisualization.Charting.Title();
            System.Windows.Forms.DataVisualization.Charting.ChartArea chartArea33 = new System.Windows.Forms.DataVisualization.Charting.ChartArea();
            System.Windows.Forms.DataVisualization.Charting.Legend legend33 = new System.Windows.Forms.DataVisualization.Charting.Legend();
            System.Windows.Forms.DataVisualization.Charting.Series series33 = new System.Windows.Forms.DataVisualization.Charting.Series();
            System.Windows.Forms.DataVisualization.Charting.Title title19 = new System.Windows.Forms.DataVisualization.Charting.Title();
            System.Windows.Forms.DataVisualization.Charting.ChartArea chartArea34 = new System.Windows.Forms.DataVisualization.Charting.ChartArea();
            System.Windows.Forms.DataVisualization.Charting.Legend legend34 = new System.Windows.Forms.DataVisualization.Charting.Legend();
            System.Windows.Forms.DataVisualization.Charting.Series series34 = new System.Windows.Forms.DataVisualization.Charting.Series();
            System.Windows.Forms.DataVisualization.Charting.Title title20 = new System.Windows.Forms.DataVisualization.Charting.Title();
            System.Windows.Forms.DataVisualization.Charting.ChartArea chartArea35 = new System.Windows.Forms.DataVisualization.Charting.ChartArea();
            System.Windows.Forms.DataVisualization.Charting.Legend legend35 = new System.Windows.Forms.DataVisualization.Charting.Legend();
            System.Windows.Forms.DataVisualization.Charting.Series series35 = new System.Windows.Forms.DataVisualization.Charting.Series();
            System.Windows.Forms.DataVisualization.Charting.ChartArea chartArea36 = new System.Windows.Forms.DataVisualization.Charting.ChartArea();
            System.Windows.Forms.DataVisualization.Charting.Legend legend36 = new System.Windows.Forms.DataVisualization.Charting.Legend();
            System.Windows.Forms.DataVisualization.Charting.Series series36 = new System.Windows.Forms.DataVisualization.Charting.Series();
            System.Windows.Forms.DataVisualization.Charting.ChartArea chartArea37 = new System.Windows.Forms.DataVisualization.Charting.ChartArea();
            System.Windows.Forms.DataVisualization.Charting.Legend legend37 = new System.Windows.Forms.DataVisualization.Charting.Legend();
            System.Windows.Forms.DataVisualization.Charting.Series series37 = new System.Windows.Forms.DataVisualization.Charting.Series();
            System.Windows.Forms.DataVisualization.Charting.ChartArea chartArea38 = new System.Windows.Forms.DataVisualization.Charting.ChartArea();
            System.Windows.Forms.DataVisualization.Charting.Legend legend38 = new System.Windows.Forms.DataVisualization.Charting.Legend();
            System.Windows.Forms.DataVisualization.Charting.Series series38 = new System.Windows.Forms.DataVisualization.Charting.Series();
            System.Windows.Forms.DataVisualization.Charting.ChartArea chartArea39 = new System.Windows.Forms.DataVisualization.Charting.ChartArea();
            System.Windows.Forms.DataVisualization.Charting.Legend legend39 = new System.Windows.Forms.DataVisualization.Charting.Legend();
            System.Windows.Forms.DataVisualization.Charting.Series series39 = new System.Windows.Forms.DataVisualization.Charting.Series();
            System.Windows.Forms.DataVisualization.Charting.ChartArea chartArea40 = new System.Windows.Forms.DataVisualization.Charting.ChartArea();
            System.Windows.Forms.DataVisualization.Charting.Legend legend40 = new System.Windows.Forms.DataVisualization.Charting.Legend();
            System.Windows.Forms.DataVisualization.Charting.Series series40 = new System.Windows.Forms.DataVisualization.Charting.Series();
            System.Windows.Forms.DataVisualization.Charting.ChartArea chartArea41 = new System.Windows.Forms.DataVisualization.Charting.ChartArea();
            System.Windows.Forms.DataVisualization.Charting.Legend legend41 = new System.Windows.Forms.DataVisualization.Charting.Legend();
            System.Windows.Forms.DataVisualization.Charting.Series series41 = new System.Windows.Forms.DataVisualization.Charting.Series();
            System.Windows.Forms.DataVisualization.Charting.ChartArea chartArea42 = new System.Windows.Forms.DataVisualization.Charting.ChartArea();
            System.Windows.Forms.DataVisualization.Charting.Legend legend42 = new System.Windows.Forms.DataVisualization.Charting.Legend();
            System.Windows.Forms.DataVisualization.Charting.Series series42 = new System.Windows.Forms.DataVisualization.Charting.Series();
            System.Windows.Forms.DataVisualization.Charting.ChartArea chartArea43 = new System.Windows.Forms.DataVisualization.Charting.ChartArea();
            System.Windows.Forms.DataVisualization.Charting.Legend legend43 = new System.Windows.Forms.DataVisualization.Charting.Legend();
            System.Windows.Forms.DataVisualization.Charting.Series series43 = new System.Windows.Forms.DataVisualization.Charting.Series();
            System.Windows.Forms.DataVisualization.Charting.ChartArea chartArea44 = new System.Windows.Forms.DataVisualization.Charting.ChartArea();
            System.Windows.Forms.DataVisualization.Charting.Legend legend44 = new System.Windows.Forms.DataVisualization.Charting.Legend();
            System.Windows.Forms.DataVisualization.Charting.Series series44 = new System.Windows.Forms.DataVisualization.Charting.Series();
            this.tabPage2 = new System.Windows.Forms.TabPage();
            this.splitContainer1 = new System.Windows.Forms.SplitContainer();
            this.groupBoxSistem = new System.Windows.Forms.GroupBox();
            this.lblSystemZFormulaGlobal = new System.Windows.Forms.Label();
            this.lblSystemSFormulaGlobal = new System.Windows.Forms.Label();
            this.label12 = new System.Windows.Forms.Label();
            this.label11 = new System.Windows.Forms.Label();
            this.label10 = new System.Windows.Forms.Label();
            this.label8 = new System.Windows.Forms.Label();
            this.label7 = new System.Windows.Forms.Label();
            this.label6 = new System.Windows.Forms.Label();
            this.label5 = new System.Windows.Forms.Label();
            this.pictureBox1 = new System.Windows.Forms.PictureBox();
            this.label4 = new System.Windows.Forms.Label();
            this.rbTampilZ = new System.Windows.Forms.RadioButton();
            this.rbTampilS = new System.Windows.Forms.RadioButton();
            this.rbTampilFrekuensi = new System.Windows.Forms.RadioButton();
            this.rbTampilWaktu = new System.Windows.Forms.RadioButton();
            this.groupBoxMasterSlider = new System.Windows.Forms.GroupBox();
            this.lblSistemFluctuation = new System.Windows.Forms.Label();
            this.lblSistemEvent = new System.Windows.Forms.Label();
            this.lblSistemIGVF = new System.Windows.Forms.Label();
            this.sliderSistemFluctuation = new System.Windows.Forms.TrackBar();
            this.sliderSistemEvent = new System.Windows.Forms.TrackBar();
            this.sliderSistemIGVF = new System.Windows.Forms.TrackBar();
            this.btnSistemReset = new System.Windows.Forms.Button();
            this.btnSistemStop = new System.Windows.Forms.Button();
            this.btnSistemStart = new System.Windows.Forms.Button();
            this.panel_Z = new System.Windows.Forms.Panel();
            this.chart_Z_Gabungan = new System.Windows.Forms.DataVisualization.Charting.Chart();
            this.panel_S = new System.Windows.Forms.Panel();
            this.chart_S_Gabungan = new System.Windows.Forms.DataVisualization.Charting.Chart();
            this.panelDomainWaktu = new System.Windows.Forms.Panel();
            this.panelDomainFrekuensi = new System.Windows.Forms.Panel();
            this.tlpDomainFrekuensi = new System.Windows.Forms.TableLayoutPanel();
            this.chartSistemFreq_Neutron = new System.Windows.Forms.DataVisualization.Charting.Chart();
            this.chartSistemFreq_Pressure = new System.Windows.Forms.DataVisualization.Charting.Chart();
            this.chartSistemFreq_FlowRate = new System.Windows.Forms.DataVisualization.Charting.Chart();
            this.chartSistemFreq_Vibrasi = new System.Windows.Forms.DataVisualization.Charting.Chart();
            this.chartSistemFreq_Akustik = new System.Windows.Forms.DataVisualization.Charting.Chart();
            this.tlpDomainWaktu = new System.Windows.Forms.TableLayoutPanel();
            this.chartSistemWaktu_Neutron = new System.Windows.Forms.DataVisualization.Charting.Chart();
            this.chartSistemWaktu_Pressure = new System.Windows.Forms.DataVisualization.Charting.Chart();
            this.chartSistemWaktu_FlowRate = new System.Windows.Forms.DataVisualization.Charting.Chart();
            this.chartSistemWaktu_Vibrasi = new System.Windows.Forms.DataVisualization.Charting.Chart();
            this.chartSistemWaktu_Akustik = new System.Windows.Forms.DataVisualization.Charting.Chart();
            this.tabPage5 = new System.Windows.Forms.TabPage();
            this.chartNeutronTime = new System.Windows.Forms.DataVisualization.Charting.Chart();
            this.lblNeutronFreqTitle = new System.Windows.Forms.Label();
            this.chartNeutronFrequency = new System.Windows.Forms.DataVisualization.Charting.Chart();
            this.lblNeutronTimeTitle = new System.Windows.Forms.Label();
            this.groupBoxNeutronFlux = new System.Windows.Forms.GroupBox();
            this.lblNeutronFormula = new System.Windows.Forms.Label();
            this.groupBoxNeutronVariasi = new System.Windows.Forms.GroupBox();
            this.lblNeutronFluctuation = new System.Windows.Forms.Label();
            this.lblNeutronSensorPosition = new System.Windows.Forms.Label();
            this.lblNeutronPowerLevel = new System.Windows.Forms.Label();
            this.sliderNeutronFluctuation = new System.Windows.Forms.TrackBar();
            this.sliderNeutronSensorPosition = new System.Windows.Forms.TrackBar();
            this.sliderNeutronPowerLevel = new System.Windows.Forms.TrackBar();
            this.dgvNeutronData = new System.Windows.Forms.DataGridView();
            this.dataGridViewTextBoxColumn13 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.dataGridViewTextBoxColumn14 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.dataGridViewTextBoxColumn15 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.btnNeutronReset = new System.Windows.Forms.Button();
            this.btnNeutronStop = new System.Windows.Forms.Button();
            this.btnNeutronStart = new System.Windows.Forms.Button();
            this.tabPage4 = new System.Windows.Forms.TabPage();
            this.chartPressureTime = new System.Windows.Forms.DataVisualization.Charting.Chart();
            this.lblPressureFreqTitle = new System.Windows.Forms.Label();
            this.chartPressureFrequency = new System.Windows.Forms.DataVisualization.Charting.Chart();
            this.lblPressureTimeTitle = new System.Windows.Forms.Label();
            this.groupBoxPressure = new System.Windows.Forms.GroupBox();
            this.lblPressureFormula = new System.Windows.Forms.Label();
            this.groupBoxPressureVariasi = new System.Windows.Forms.GroupBox();
            this.lblPressurePulsation = new System.Windows.Forms.Label();
            this.lblPressureIGVF = new System.Windows.Forms.Label();
            this.lblPressureBase = new System.Windows.Forms.Label();
            this.sliderPressurePulsation = new System.Windows.Forms.TrackBar();
            this.sliderPressureIGVF = new System.Windows.Forms.TrackBar();
            this.sliderPressureBase = new System.Windows.Forms.TrackBar();
            this.dgvPressureData = new System.Windows.Forms.DataGridView();
            this.dataGridViewTextBoxColumn7 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.dataGridViewTextBoxColumn8 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.dataGridViewTextBoxColumn9 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.btnPressureReset = new System.Windows.Forms.Button();
            this.btnPressureStop = new System.Windows.Forms.Button();
            this.btnPressureStart = new System.Windows.Forms.Button();
            this.tabPageFlowRate = new System.Windows.Forms.TabPage();
            this.groupBoxFlowRate = new System.Windows.Forms.GroupBox();
            this.lblFlowRateFormula = new System.Windows.Forms.Label();
            this.groupBoxFlowRateVariasi = new System.Windows.Forms.GroupBox();
            this.lblFlowRateInstability = new System.Windows.Forms.Label();
            this.lblFlowRateIGVF = new System.Windows.Forms.Label();
            this.lblFlowRateBase = new System.Windows.Forms.Label();
            this.sliderFlowRateInstability = new System.Windows.Forms.TrackBar();
            this.sliderFlowRateIGVF = new System.Windows.Forms.TrackBar();
            this.sliderFlowRateBase = new System.Windows.Forms.TrackBar();
            this.dgvFlowRateData = new System.Windows.Forms.DataGridView();
            this.dataGridViewTextBoxColumn4 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.dataGridViewTextBoxColumn5 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.dataGridViewTextBoxColumn6 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.btnFlowRateReset = new System.Windows.Forms.Button();
            this.btnFlowRateStop = new System.Windows.Forms.Button();
            this.btnFlowRateStart = new System.Windows.Forms.Button();
            this.chartFlowRateTime = new System.Windows.Forms.DataVisualization.Charting.Chart();
            this.lblFlowRateFreqTitle = new System.Windows.Forms.Label();
            this.chartFlowRateFrequency = new System.Windows.Forms.DataVisualization.Charting.Chart();
            this.lblFlowRateTimeTitle = new System.Windows.Forms.Label();
            this.tabPage1 = new System.Windows.Forms.TabPage();
            this.label3 = new System.Windows.Forms.Label();
            this.chartFrequency = new System.Windows.Forms.DataVisualization.Charting.Chart();
            this.label2 = new System.Windows.Forms.Label();
            this.chartTime = new System.Windows.Forms.DataVisualization.Charting.Chart();
            this.groupBox1 = new System.Windows.Forms.GroupBox();
            this.lblVibrationFormula = new System.Windows.Forms.Label();
            this.groupBox2 = new System.Windows.Forms.GroupBox();
            this.lblMisalignment = new System.Windows.Forms.Label();
            this.lblRpm = new System.Windows.Forms.Label();
            this.lblNoise = new System.Windows.Forms.Label();
            this.sliderMisalignment = new System.Windows.Forms.TrackBar();
            this.sliderRpm = new System.Windows.Forms.TrackBar();
            this.sliderNoise = new System.Windows.Forms.TrackBar();
            this.dgvRawData = new System.Windows.Forms.DataGridView();
            this.colTime = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colRawData = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colUnit = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.btnReset = new System.Windows.Forms.Button();
            this.btnStop = new System.Windows.Forms.Button();
            this.btnStart = new System.Windows.Forms.Button();
            this.tabPageAcoustic = new System.Windows.Forms.TabPage();
            this.groupBoxAcoustic = new System.Windows.Forms.GroupBox();
            this.lblAcousticFormula = new System.Windows.Forms.Label();
            this.groupBoxAcousticVariasi = new System.Windows.Forms.GroupBox();
            this.lblAcousticEventIntensity = new System.Windows.Forms.Label();
            this.lblAcousticSensitivity = new System.Windows.Forms.Label();
            this.lblAcousticNoise = new System.Windows.Forms.Label();
            this.sliderAcousticEventIntensity = new System.Windows.Forms.TrackBar();
            this.sliderAcousticSensitivity = new System.Windows.Forms.TrackBar();
            this.sliderAcousticNoise = new System.Windows.Forms.TrackBar();
            this.dgvAcousticData = new System.Windows.Forms.DataGridView();
            this.dataGridViewTextBoxColumn1 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.dataGridViewTextBoxColumn2 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.dataGridViewTextBoxColumn3 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.btnAcousticReset = new System.Windows.Forms.Button();
            this.btnAcousticStop = new System.Windows.Forms.Button();
            this.btnAcousticStart = new System.Windows.Forms.Button();
            this.chartAcousticTime = new System.Windows.Forms.DataVisualization.Charting.Chart();
            this.lblAcousticFrequencyTitle = new System.Windows.Forms.Label();
            this.lblAcousticTimeTitle = new System.Windows.Forms.Label();
            this.chartAcousticFrequency = new System.Windows.Forms.DataVisualization.Charting.Chart();
            this.tabPageSistem = new System.Windows.Forms.TabControl();
            this.tabPage2.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.splitContainer1)).BeginInit();
            this.splitContainer1.Panel1.SuspendLayout();
            this.splitContainer1.Panel2.SuspendLayout();
            this.splitContainer1.SuspendLayout();
            this.groupBoxSistem.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).BeginInit();
            this.groupBoxMasterSlider.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.sliderSistemFluctuation)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.sliderSistemEvent)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.sliderSistemIGVF)).BeginInit();
            this.panel_Z.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.chart_Z_Gabungan)).BeginInit();
            this.panel_S.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.chart_S_Gabungan)).BeginInit();
            this.panelDomainWaktu.SuspendLayout();
            this.panelDomainFrekuensi.SuspendLayout();
            this.tlpDomainFrekuensi.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.chartSistemFreq_Neutron)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.chartSistemFreq_Pressure)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.chartSistemFreq_FlowRate)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.chartSistemFreq_Vibrasi)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.chartSistemFreq_Akustik)).BeginInit();
            this.tlpDomainWaktu.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.chartSistemWaktu_Neutron)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.chartSistemWaktu_Pressure)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.chartSistemWaktu_FlowRate)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.chartSistemWaktu_Vibrasi)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.chartSistemWaktu_Akustik)).BeginInit();
            this.tabPage5.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.chartNeutronTime)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.chartNeutronFrequency)).BeginInit();
            this.groupBoxNeutronFlux.SuspendLayout();
            this.groupBoxNeutronVariasi.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.sliderNeutronFluctuation)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.sliderNeutronSensorPosition)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.sliderNeutronPowerLevel)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvNeutronData)).BeginInit();
            this.tabPage4.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.chartPressureTime)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.chartPressureFrequency)).BeginInit();
            this.groupBoxPressure.SuspendLayout();
            this.groupBoxPressureVariasi.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.sliderPressurePulsation)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.sliderPressureIGVF)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.sliderPressureBase)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvPressureData)).BeginInit();
            this.tabPageFlowRate.SuspendLayout();
            this.groupBoxFlowRate.SuspendLayout();
            this.groupBoxFlowRateVariasi.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.sliderFlowRateInstability)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.sliderFlowRateIGVF)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.sliderFlowRateBase)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvFlowRateData)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.chartFlowRateTime)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.chartFlowRateFrequency)).BeginInit();
            this.tabPage1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.chartFrequency)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.chartTime)).BeginInit();
            this.groupBox1.SuspendLayout();
            this.groupBox2.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.sliderMisalignment)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.sliderRpm)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.sliderNoise)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvRawData)).BeginInit();
            this.tabPageAcoustic.SuspendLayout();
            this.groupBoxAcoustic.SuspendLayout();
            this.groupBoxAcousticVariasi.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.sliderAcousticEventIntensity)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.sliderAcousticSensitivity)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.sliderAcousticNoise)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvAcousticData)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.chartAcousticTime)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.chartAcousticFrequency)).BeginInit();
            this.tabPageSistem.SuspendLayout();
            this.SuspendLayout();
            // 
            // tabPage2
            // 
            this.tabPage2.Controls.Add(this.splitContainer1);
            this.tabPage2.Location = new System.Drawing.Point(4, 25);
            this.tabPage2.Name = "tabPage2";
            this.tabPage2.Size = new System.Drawing.Size(1916, 923);
            this.tabPage2.TabIndex = 5;
            this.tabPage2.Text = "Multi Sensor Analysis";
            this.tabPage2.UseVisualStyleBackColor = true;
            // 
            // splitContainer1
            // 
            this.splitContainer1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.splitContainer1.FixedPanel = System.Windows.Forms.FixedPanel.Panel1;
            this.splitContainer1.Location = new System.Drawing.Point(0, 0);
            this.splitContainer1.Name = "splitContainer1";
            // 
            // splitContainer1.Panel1
            // 
            this.splitContainer1.Panel1.Controls.Add(this.groupBoxSistem);
            this.splitContainer1.Panel1MinSize = 350;
            // 
            // splitContainer1.Panel2
            // 
            this.splitContainer1.Panel2.Controls.Add(this.panel_Z);
            this.splitContainer1.Panel2.Controls.Add(this.panel_S);
            this.splitContainer1.Panel2.Controls.Add(this.panelDomainWaktu);
            this.splitContainer1.Size = new System.Drawing.Size(1916, 923);
            this.splitContainer1.SplitterDistance = 350;
            this.splitContainer1.TabIndex = 3;
            // 
            // groupBoxSistem
            // 
            this.groupBoxSistem.Controls.Add(this.lblSystemZFormulaGlobal);
            this.groupBoxSistem.Controls.Add(this.lblSystemSFormulaGlobal);
            this.groupBoxSistem.Controls.Add(this.label12);
            this.groupBoxSistem.Controls.Add(this.label11);
            this.groupBoxSistem.Controls.Add(this.label10);
            this.groupBoxSistem.Controls.Add(this.label8);
            this.groupBoxSistem.Controls.Add(this.label7);
            this.groupBoxSistem.Controls.Add(this.label6);
            this.groupBoxSistem.Controls.Add(this.label5);
            this.groupBoxSistem.Controls.Add(this.pictureBox1);
            this.groupBoxSistem.Controls.Add(this.label4);
            this.groupBoxSistem.Controls.Add(this.rbTampilZ);
            this.groupBoxSistem.Controls.Add(this.rbTampilS);
            this.groupBoxSistem.Controls.Add(this.rbTampilFrekuensi);
            this.groupBoxSistem.Controls.Add(this.rbTampilWaktu);
            this.groupBoxSistem.Controls.Add(this.groupBoxMasterSlider);
            this.groupBoxSistem.Controls.Add(this.btnSistemReset);
            this.groupBoxSistem.Controls.Add(this.btnSistemStop);
            this.groupBoxSistem.Controls.Add(this.btnSistemStart);
            this.groupBoxSistem.Dock = System.Windows.Forms.DockStyle.Fill;
            this.groupBoxSistem.Location = new System.Drawing.Point(0, 0);
            this.groupBoxSistem.Name = "groupBoxSistem";
            this.groupBoxSistem.Size = new System.Drawing.Size(350, 923);
            this.groupBoxSistem.TabIndex = 1;
            this.groupBoxSistem.TabStop = false;
            this.groupBoxSistem.Text = "Kontrol Simulasi Sistem";
            // 
            // lblSystemZFormulaGlobal
            // 
            this.lblSystemZFormulaGlobal.BackColor = System.Drawing.Color.LightCyan;
            this.lblSystemZFormulaGlobal.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.lblSystemZFormulaGlobal.Location = new System.Drawing.Point(3, 792);
            this.lblSystemZFormulaGlobal.Name = "lblSystemZFormulaGlobal";
            this.lblSystemZFormulaGlobal.Size = new System.Drawing.Size(424, 85);
            this.lblSystemZFormulaGlobal.TabIndex = 20;
            this.lblSystemZFormulaGlobal.Text = "label13";
            // 
            // lblSystemSFormulaGlobal
            // 
            this.lblSystemSFormulaGlobal.BackColor = System.Drawing.Color.LavenderBlush;
            this.lblSystemSFormulaGlobal.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.lblSystemSFormulaGlobal.Location = new System.Drawing.Point(3, 672);
            this.lblSystemSFormulaGlobal.Name = "lblSystemSFormulaGlobal";
            this.lblSystemSFormulaGlobal.Size = new System.Drawing.Size(424, 103);
            this.lblSystemSFormulaGlobal.TabIndex = 19;
            this.lblSystemSFormulaGlobal.Text = "label13";
            // 
            // label12
            // 
            this.label12.AutoSize = true;
            this.label12.Location = new System.Drawing.Point(22, 711);
            this.label12.Name = "label12";
            this.label12.Size = new System.Drawing.Size(0, 16);
            this.label12.TabIndex = 18;
            // 
            // label11
            // 
            this.label11.AutoSize = true;
            this.label11.Location = new System.Drawing.Point(9, 631);
            this.label11.Name = "label11";
            this.label11.Size = new System.Drawing.Size(183, 16);
            this.label11.TabIndex = 17;
            this.label11.Text = "Neutron Flux Sensor (Orange)";
            // 
            // label10
            // 
            this.label10.AutoSize = true;
            this.label10.Location = new System.Drawing.Point(9, 611);
            this.label10.Name = "label10";
            this.label10.Size = new System.Drawing.Size(155, 16);
            this.label10.TabIndex = 16;
            this.label10.Text = "Pressure Sensor (Green)";
            // 
            // label8
            // 
            this.label8.AutoSize = true;
            this.label8.Location = new System.Drawing.Point(8, 589);
            this.label8.Name = "label8";
            this.label8.Size = new System.Drawing.Size(158, 16);
            this.label8.TabIndex = 15;
            this.label8.Text = "Flow Rate Sensor (Black)";
            // 
            // label7
            // 
            this.label7.AutoSize = true;
            this.label7.Location = new System.Drawing.Point(8, 567);
            this.label7.Name = "label7";
            this.label7.Size = new System.Drawing.Size(157, 16);
            this.label7.TabIndex = 14;
            this.label7.Text = "Vibration Sensor (Yellow)";
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.Location = new System.Drawing.Point(8, 547);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(152, 16);
            this.label6.TabIndex = 13;
            this.label6.Text = "Acoustic Sensor (Brown)";
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Location = new System.Drawing.Point(14, 551);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(0, 16);
            this.label5.TabIndex = 12;
            // 
            // pictureBox1
            // 
            this.pictureBox1.Image = global::ProjectETS.Properties.Resources.Recording_2025_11_14_024002;
            this.pictureBox1.Location = new System.Drawing.Point(8, 326);
            this.pictureBox1.Name = "pictureBox1";
            this.pictureBox1.Size = new System.Drawing.Size(336, 206);
            this.pictureBox1.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.pictureBox1.TabIndex = 11;
            this.pictureBox1.TabStop = false;
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Location = new System.Drawing.Point(8, 302);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(65, 16);
            this.label4.TabIndex = 10;
            this.label4.Text = "3D Model";
            this.label4.Click += new System.EventHandler(this.label4_Click);
            // 
            // rbTampilZ
            // 
            this.rbTampilZ.AutoSize = true;
            this.rbTampilZ.Location = new System.Drawing.Point(17, 97);
            this.rbTampilZ.Name = "rbTampilZ";
            this.rbTampilZ.Size = new System.Drawing.Size(160, 20);
            this.rbTampilZ.TabIndex = 9;
            this.rbTampilZ.Text = "Domain Z (Gabungan)";
            this.rbTampilZ.UseVisualStyleBackColor = true;
            // 
            // rbTampilS
            // 
            this.rbTampilS.AutoSize = true;
            this.rbTampilS.Location = new System.Drawing.Point(17, 71);
            this.rbTampilS.Name = "rbTampilS";
            this.rbTampilS.Size = new System.Drawing.Size(161, 20);
            this.rbTampilS.TabIndex = 8;
            this.rbTampilS.Text = "Domain S (Gabungan)";
            this.rbTampilS.UseVisualStyleBackColor = true;
            // 
            // rbTampilFrekuensi
            // 
            this.rbTampilFrekuensi.AutoSize = true;
            this.rbTampilFrekuensi.Location = new System.Drawing.Point(17, 45);
            this.rbTampilFrekuensi.Name = "rbTampilFrekuensi";
            this.rbTampilFrekuensi.Size = new System.Drawing.Size(199, 20);
            this.rbTampilFrekuensi.TabIndex = 7;
            this.rbTampilFrekuensi.Text = "Domain Frekuensi (5 sensor)";
            this.rbTampilFrekuensi.UseVisualStyleBackColor = true;
            // 
            // rbTampilWaktu
            // 
            this.rbTampilWaktu.AutoSize = true;
            this.rbTampilWaktu.Checked = true;
            this.rbTampilWaktu.Location = new System.Drawing.Point(17, 22);
            this.rbTampilWaktu.Name = "rbTampilWaktu";
            this.rbTampilWaktu.Size = new System.Drawing.Size(178, 20);
            this.rbTampilWaktu.TabIndex = 6;
            this.rbTampilWaktu.TabStop = true;
            this.rbTampilWaktu.Text = "Domain Waktu (5 sensor)";
            this.rbTampilWaktu.UseVisualStyleBackColor = true;
            // 
            // groupBoxMasterSlider
            // 
            this.groupBoxMasterSlider.Controls.Add(this.lblSistemFluctuation);
            this.groupBoxMasterSlider.Controls.Add(this.lblSistemEvent);
            this.groupBoxMasterSlider.Controls.Add(this.lblSistemIGVF);
            this.groupBoxMasterSlider.Controls.Add(this.sliderSistemFluctuation);
            this.groupBoxMasterSlider.Controls.Add(this.sliderSistemEvent);
            this.groupBoxMasterSlider.Controls.Add(this.sliderSistemIGVF);
            this.groupBoxMasterSlider.Location = new System.Drawing.Point(15, 173);
            this.groupBoxMasterSlider.Name = "groupBoxMasterSlider";
            this.groupBoxMasterSlider.Size = new System.Drawing.Size(442, 120);
            this.groupBoxMasterSlider.TabIndex = 5;
            this.groupBoxMasterSlider.TabStop = false;
            this.groupBoxMasterSlider.Text = "Parameter Skenario Kerusakan";
            // 
            // lblSistemFluctuation
            // 
            this.lblSistemFluctuation.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.lblSistemFluctuation.AutoSize = true;
            this.lblSistemFluctuation.Location = new System.Drawing.Point(287, 27);
            this.lblSistemFluctuation.Name = "lblSistemFluctuation";
            this.lblSistemFluctuation.Size = new System.Drawing.Size(148, 16);
            this.lblSistemFluctuation.TabIndex = 5;
            this.lblSistemFluctuation.Text = "Fluktuasi Pendingin: 0%";
            // 
            // lblSistemEvent
            // 
            this.lblSistemEvent.Anchor = System.Windows.Forms.AnchorStyles.Top;
            this.lblSistemEvent.AutoSize = true;
            this.lblSistemEvent.Location = new System.Drawing.Point(157, 27);
            this.lblSistemEvent.Name = "lblSistemEvent";
            this.lblSistemEvent.Size = new System.Drawing.Size(138, 16);
            this.lblSistemEvent.TabIndex = 4;
            this.lblSistemEvent.Text = "Intensitas Kavitasi: 0%";
            // 
            // lblSistemIGVF
            // 
            this.lblSistemIGVF.AutoSize = true;
            this.lblSistemIGVF.Location = new System.Drawing.Point(6, 27);
            this.lblSistemIGVF.Name = "lblSistemIGVF";
            this.lblSistemIGVF.Size = new System.Drawing.Size(138, 16);
            this.lblSistemIGVF.TabIndex = 3;
            this.lblSistemIGVF.Text = "Fraksi Gas (IGVF): 0%";
            // 
            // sliderSistemFluctuation
            // 
            this.sliderSistemFluctuation.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.sliderSistemFluctuation.Location = new System.Drawing.Point(290, 55);
            this.sliderSistemFluctuation.Maximum = 100;
            this.sliderSistemFluctuation.Name = "sliderSistemFluctuation";
            this.sliderSistemFluctuation.Size = new System.Drawing.Size(122, 56);
            this.sliderSistemFluctuation.TabIndex = 2;
            this.sliderSistemFluctuation.TickFrequency = 10;
            // 
            // sliderSistemEvent
            // 
            this.sliderSistemEvent.Anchor = System.Windows.Forms.AnchorStyles.Top;
            this.sliderSistemEvent.Location = new System.Drawing.Point(161, 55);
            this.sliderSistemEvent.Maximum = 100;
            this.sliderSistemEvent.Name = "sliderSistemEvent";
            this.sliderSistemEvent.Size = new System.Drawing.Size(125, 56);
            this.sliderSistemEvent.TabIndex = 1;
            this.sliderSistemEvent.TickFrequency = 5;
            // 
            // sliderSistemIGVF
            // 
            this.sliderSistemIGVF.Location = new System.Drawing.Point(6, 55);
            this.sliderSistemIGVF.Maximum = 30;
            this.sliderSistemIGVF.Name = "sliderSistemIGVF";
            this.sliderSistemIGVF.Size = new System.Drawing.Size(155, 56);
            this.sliderSistemIGVF.TabIndex = 0;
            this.sliderSistemIGVF.TickFrequency = 10;
            // 
            // btnSistemReset
            // 
            this.btnSistemReset.BackColor = System.Drawing.Color.PeachPuff;
            this.btnSistemReset.Location = new System.Drawing.Point(179, 133);
            this.btnSistemReset.Name = "btnSistemReset";
            this.btnSistemReset.Size = new System.Drawing.Size(75, 23);
            this.btnSistemReset.TabIndex = 3;
            this.btnSistemReset.Text = "Reset";
            this.btnSistemReset.UseVisualStyleBackColor = false;
            // 
            // btnSistemStop
            // 
            this.btnSistemStop.BackColor = System.Drawing.Color.LightPink;
            this.btnSistemStop.Location = new System.Drawing.Point(97, 133);
            this.btnSistemStop.Name = "btnSistemStop";
            this.btnSistemStop.Size = new System.Drawing.Size(75, 23);
            this.btnSistemStop.TabIndex = 2;
            this.btnSistemStop.Text = "Stop";
            this.btnSistemStop.UseVisualStyleBackColor = false;
            // 
            // btnSistemStart
            // 
            this.btnSistemStart.BackColor = System.Drawing.Color.Honeydew;
            this.btnSistemStart.Location = new System.Drawing.Point(15, 134);
            this.btnSistemStart.Name = "btnSistemStart";
            this.btnSistemStart.Size = new System.Drawing.Size(75, 23);
            this.btnSistemStart.TabIndex = 1;
            this.btnSistemStart.Text = "Start";
            this.btnSistemStart.UseVisualStyleBackColor = false;
            // 
            // panel_Z
            // 
            this.panel_Z.Controls.Add(this.chart_Z_Gabungan);
            this.panel_Z.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panel_Z.Location = new System.Drawing.Point(0, 0);
            this.panel_Z.Name = "panel_Z";
            this.panel_Z.Size = new System.Drawing.Size(1562, 923);
            this.panel_Z.TabIndex = 1;
            // 
            // chart_Z_Gabungan
            // 
            chartArea23.Name = "ChartArea1";
            this.chart_Z_Gabungan.ChartAreas.Add(chartArea23);
            this.chart_Z_Gabungan.Dock = System.Windows.Forms.DockStyle.Fill;
            legend23.Name = "Legend1";
            this.chart_Z_Gabungan.Legends.Add(legend23);
            this.chart_Z_Gabungan.Location = new System.Drawing.Point(0, 0);
            this.chart_Z_Gabungan.Name = "chart_Z_Gabungan";
            series23.ChartArea = "ChartArea1";
            series23.Legend = "Legend1";
            series23.Name = "Series1";
            this.chart_Z_Gabungan.Series.Add(series23);
            this.chart_Z_Gabungan.Size = new System.Drawing.Size(1562, 923);
            this.chart_Z_Gabungan.TabIndex = 0;
            this.chart_Z_Gabungan.Text = "chart1";
            this.chart_Z_Gabungan.Click += new System.EventHandler(this.chart_Z_Gabungan_Click);
            // 
            // panel_S
            // 
            this.panel_S.Controls.Add(this.chart_S_Gabungan);
            this.panel_S.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panel_S.Location = new System.Drawing.Point(0, 0);
            this.panel_S.Name = "panel_S";
            this.panel_S.Size = new System.Drawing.Size(1562, 923);
            this.panel_S.TabIndex = 1;
            // 
            // chart_S_Gabungan
            // 
            chartArea24.Name = "ChartArea1";
            this.chart_S_Gabungan.ChartAreas.Add(chartArea24);
            this.chart_S_Gabungan.Dock = System.Windows.Forms.DockStyle.Fill;
            legend24.Name = "Legend1";
            this.chart_S_Gabungan.Legends.Add(legend24);
            this.chart_S_Gabungan.Location = new System.Drawing.Point(0, 0);
            this.chart_S_Gabungan.Name = "chart_S_Gabungan";
            series24.ChartArea = "ChartArea1";
            series24.Legend = "Legend1";
            series24.Name = "Series1";
            this.chart_S_Gabungan.Series.Add(series24);
            this.chart_S_Gabungan.Size = new System.Drawing.Size(1562, 923);
            this.chart_S_Gabungan.TabIndex = 0;
            this.chart_S_Gabungan.Text = "chart1";
            // 
            // panelDomainWaktu
            // 
            this.panelDomainWaktu.Controls.Add(this.panelDomainFrekuensi);
            this.panelDomainWaktu.Controls.Add(this.tlpDomainWaktu);
            this.panelDomainWaktu.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panelDomainWaktu.Location = new System.Drawing.Point(0, 0);
            this.panelDomainWaktu.Name = "panelDomainWaktu";
            this.panelDomainWaktu.Size = new System.Drawing.Size(1562, 923);
            this.panelDomainWaktu.TabIndex = 2;
            // 
            // panelDomainFrekuensi
            // 
            this.panelDomainFrekuensi.Controls.Add(this.tlpDomainFrekuensi);
            this.panelDomainFrekuensi.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panelDomainFrekuensi.Location = new System.Drawing.Point(0, 0);
            this.panelDomainFrekuensi.Name = "panelDomainFrekuensi";
            this.panelDomainFrekuensi.Size = new System.Drawing.Size(1562, 923);
            this.panelDomainFrekuensi.TabIndex = 1;
            this.panelDomainFrekuensi.Visible = false;
            // 
            // tlpDomainFrekuensi
            // 
            this.tlpDomainFrekuensi.ColumnCount = 2;
            this.tlpDomainFrekuensi.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.tlpDomainFrekuensi.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.tlpDomainFrekuensi.Controls.Add(this.chartSistemFreq_Neutron, 0, 2);
            this.tlpDomainFrekuensi.Controls.Add(this.chartSistemFreq_Pressure, 1, 1);
            this.tlpDomainFrekuensi.Controls.Add(this.chartSistemFreq_FlowRate, 0, 1);
            this.tlpDomainFrekuensi.Controls.Add(this.chartSistemFreq_Vibrasi, 1, 0);
            this.tlpDomainFrekuensi.Controls.Add(this.chartSistemFreq_Akustik, 0, 0);
            this.tlpDomainFrekuensi.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tlpDomainFrekuensi.Location = new System.Drawing.Point(0, 0);
            this.tlpDomainFrekuensi.Name = "tlpDomainFrekuensi";
            this.tlpDomainFrekuensi.RowCount = 3;
            this.tlpDomainFrekuensi.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 33.33333F));
            this.tlpDomainFrekuensi.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 33.33333F));
            this.tlpDomainFrekuensi.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 33.33333F));
            this.tlpDomainFrekuensi.Size = new System.Drawing.Size(1562, 923);
            this.tlpDomainFrekuensi.TabIndex = 0;
            this.tlpDomainFrekuensi.Visible = false;
            // 
            // chartSistemFreq_Neutron
            // 
            this.chartSistemFreq_Neutron.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            chartArea25.Name = "ChartArea1";
            this.chartSistemFreq_Neutron.ChartAreas.Add(chartArea25);
            legend25.Name = "Legend1";
            this.chartSistemFreq_Neutron.Legends.Add(legend25);
            this.chartSistemFreq_Neutron.Location = new System.Drawing.Point(3, 672);
            this.chartSistemFreq_Neutron.Name = "chartSistemFreq_Neutron";
            series25.ChartArea = "ChartArea1";
            series25.Legend = "Legend1";
            series25.Name = "Series1";
            this.chartSistemFreq_Neutron.Series.Add(series25);
            this.chartSistemFreq_Neutron.Size = new System.Drawing.Size(775, 248);
            this.chartSistemFreq_Neutron.TabIndex = 4;
            this.chartSistemFreq_Neutron.Text = "chart5";
            title11.Name = "Frequency - Neutron Flux";
            this.chartSistemFreq_Neutron.Titles.Add(title11);
            // 
            // chartSistemFreq_Pressure
            // 
            this.chartSistemFreq_Pressure.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            chartArea26.Name = "ChartArea1";
            this.chartSistemFreq_Pressure.ChartAreas.Add(chartArea26);
            legend26.Name = "Legend1";
            this.chartSistemFreq_Pressure.Legends.Add(legend26);
            this.chartSistemFreq_Pressure.Location = new System.Drawing.Point(784, 363);
            this.chartSistemFreq_Pressure.Name = "chartSistemFreq_Pressure";
            series26.ChartArea = "ChartArea1";
            series26.Legend = "Legend1";
            series26.Name = "Series1";
            this.chartSistemFreq_Pressure.Series.Add(series26);
            this.chartSistemFreq_Pressure.Size = new System.Drawing.Size(775, 248);
            this.chartSistemFreq_Pressure.TabIndex = 3;
            this.chartSistemFreq_Pressure.Text = "chart4";
            title12.Name = "Frequency - Pressure";
            this.chartSistemFreq_Pressure.Titles.Add(title12);
            // 
            // chartSistemFreq_FlowRate
            // 
            this.chartSistemFreq_FlowRate.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            chartArea27.Name = "ChartArea1";
            this.chartSistemFreq_FlowRate.ChartAreas.Add(chartArea27);
            legend27.Name = "Legend1";
            this.chartSistemFreq_FlowRate.Legends.Add(legend27);
            this.chartSistemFreq_FlowRate.Location = new System.Drawing.Point(3, 363);
            this.chartSistemFreq_FlowRate.Name = "chartSistemFreq_FlowRate";
            series27.ChartArea = "ChartArea1";
            series27.Legend = "Legend1";
            series27.Name = "Series1";
            this.chartSistemFreq_FlowRate.Series.Add(series27);
            this.chartSistemFreq_FlowRate.Size = new System.Drawing.Size(775, 248);
            this.chartSistemFreq_FlowRate.TabIndex = 2;
            this.chartSistemFreq_FlowRate.Text = "chart3";
            title13.Name = "Frequency - Flow Rate";
            this.chartSistemFreq_FlowRate.Titles.Add(title13);
            // 
            // chartSistemFreq_Vibrasi
            // 
            this.chartSistemFreq_Vibrasi.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            chartArea28.Name = "ChartArea1";
            this.chartSistemFreq_Vibrasi.ChartAreas.Add(chartArea28);
            legend28.Name = "Legend1";
            this.chartSistemFreq_Vibrasi.Legends.Add(legend28);
            this.chartSistemFreq_Vibrasi.Location = new System.Drawing.Point(784, 56);
            this.chartSistemFreq_Vibrasi.Name = "chartSistemFreq_Vibrasi";
            series28.ChartArea = "ChartArea1";
            series28.Legend = "Legend1";
            series28.Name = "Series1";
            this.chartSistemFreq_Vibrasi.Series.Add(series28);
            this.chartSistemFreq_Vibrasi.Size = new System.Drawing.Size(775, 248);
            this.chartSistemFreq_Vibrasi.TabIndex = 1;
            this.chartSistemFreq_Vibrasi.Text = "chart2";
            title14.Name = "Frequency - Vibrasi";
            this.chartSistemFreq_Vibrasi.Titles.Add(title14);
            // 
            // chartSistemFreq_Akustik
            // 
            this.chartSistemFreq_Akustik.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            chartArea29.Name = "ChartArea1";
            this.chartSistemFreq_Akustik.ChartAreas.Add(chartArea29);
            legend29.Name = "Legend1";
            this.chartSistemFreq_Akustik.Legends.Add(legend29);
            this.chartSistemFreq_Akustik.Location = new System.Drawing.Point(3, 56);
            this.chartSistemFreq_Akustik.Name = "chartSistemFreq_Akustik";
            series29.ChartArea = "ChartArea1";
            series29.Legend = "Legend1";
            series29.Name = "Series1";
            this.chartSistemFreq_Akustik.Series.Add(series29);
            this.chartSistemFreq_Akustik.Size = new System.Drawing.Size(775, 248);
            this.chartSistemFreq_Akustik.TabIndex = 0;
            this.chartSistemFreq_Akustik.Text = "chart1";
            title15.Name = "Frequency - Akustik";
            this.chartSistemFreq_Akustik.Titles.Add(title15);
            // 
            // tlpDomainWaktu
            // 
            this.tlpDomainWaktu.ColumnCount = 2;
            this.tlpDomainWaktu.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.tlpDomainWaktu.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.tlpDomainWaktu.Controls.Add(this.chartSistemWaktu_Neutron, 0, 2);
            this.tlpDomainWaktu.Controls.Add(this.chartSistemWaktu_Pressure, 1, 1);
            this.tlpDomainWaktu.Controls.Add(this.chartSistemWaktu_FlowRate, 0, 1);
            this.tlpDomainWaktu.Controls.Add(this.chartSistemWaktu_Vibrasi, 1, 0);
            this.tlpDomainWaktu.Controls.Add(this.chartSistemWaktu_Akustik, 0, 0);
            this.tlpDomainWaktu.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tlpDomainWaktu.Location = new System.Drawing.Point(0, 0);
            this.tlpDomainWaktu.Name = "tlpDomainWaktu";
            this.tlpDomainWaktu.RowCount = 3;
            this.tlpDomainWaktu.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 33.33333F));
            this.tlpDomainWaktu.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 33.33333F));
            this.tlpDomainWaktu.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 33.33333F));
            this.tlpDomainWaktu.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 20F));
            this.tlpDomainWaktu.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 20F));
            this.tlpDomainWaktu.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 20F));
            this.tlpDomainWaktu.Size = new System.Drawing.Size(1562, 923);
            this.tlpDomainWaktu.TabIndex = 0;
            // 
            // chartSistemWaktu_Neutron
            // 
            this.chartSistemWaktu_Neutron.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right)));
            chartArea30.Name = "ChartArea1";
            this.chartSistemWaktu_Neutron.ChartAreas.Add(chartArea30);
            legend30.Name = "Legend1";
            this.chartSistemWaktu_Neutron.Legends.Add(legend30);
            this.chartSistemWaktu_Neutron.Location = new System.Drawing.Point(107, 657);
            this.chartSistemWaktu_Neutron.Name = "chartSistemWaktu_Neutron";
            series30.ChartArea = "ChartArea1";
            series30.Legend = "Legend1";
            series30.Name = "Series1";
            this.chartSistemWaktu_Neutron.Series.Add(series30);
            this.chartSistemWaktu_Neutron.Size = new System.Drawing.Size(671, 263);
            this.chartSistemWaktu_Neutron.TabIndex = 4;
            this.chartSistemWaktu_Neutron.Text = "chart5";
            title16.Name = "Waktu - Neutron Flux";
            this.chartSistemWaktu_Neutron.Titles.Add(title16);
            // 
            // chartSistemWaktu_Pressure
            // 
            this.chartSistemWaktu_Pressure.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right)));
            chartArea31.Name = "ChartArea1";
            this.chartSistemWaktu_Pressure.ChartAreas.Add(chartArea31);
            legend31.Name = "Legend1";
            this.chartSistemWaktu_Pressure.Legends.Add(legend31);
            this.chartSistemWaktu_Pressure.Location = new System.Drawing.Point(888, 348);
            this.chartSistemWaktu_Pressure.Name = "chartSistemWaktu_Pressure";
            series31.ChartArea = "ChartArea1";
            series31.Legend = "Legend1";
            series31.Name = "Series1";
            this.chartSistemWaktu_Pressure.Series.Add(series31);
            this.chartSistemWaktu_Pressure.Size = new System.Drawing.Size(671, 263);
            this.chartSistemWaktu_Pressure.TabIndex = 3;
            this.chartSistemWaktu_Pressure.Text = "chart4";
            title17.Name = "Waktu - Pressure";
            this.chartSistemWaktu_Pressure.Titles.Add(title17);
            // 
            // chartSistemWaktu_FlowRate
            // 
            this.chartSistemWaktu_FlowRate.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right)));
            chartArea32.Name = "ChartArea1";
            this.chartSistemWaktu_FlowRate.ChartAreas.Add(chartArea32);
            legend32.Name = "Legend1";
            this.chartSistemWaktu_FlowRate.Legends.Add(legend32);
            this.chartSistemWaktu_FlowRate.Location = new System.Drawing.Point(107, 348);
            this.chartSistemWaktu_FlowRate.Name = "chartSistemWaktu_FlowRate";
            series32.ChartArea = "ChartArea1";
            series32.Legend = "Legend1";
            series32.Name = "Series1";
            this.chartSistemWaktu_FlowRate.Series.Add(series32);
            this.chartSistemWaktu_FlowRate.Size = new System.Drawing.Size(671, 263);
            this.chartSistemWaktu_FlowRate.TabIndex = 2;
            this.chartSistemWaktu_FlowRate.Text = "chart3";
            title18.Name = "Waktu - Flow Rate";
            this.chartSistemWaktu_FlowRate.Titles.Add(title18);
            // 
            // chartSistemWaktu_Vibrasi
            // 
            this.chartSistemWaktu_Vibrasi.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right)));
            chartArea33.Name = "ChartArea1";
            this.chartSistemWaktu_Vibrasi.ChartAreas.Add(chartArea33);
            legend33.Name = "Legend1";
            this.chartSistemWaktu_Vibrasi.Legends.Add(legend33);
            this.chartSistemWaktu_Vibrasi.Location = new System.Drawing.Point(888, 41);
            this.chartSistemWaktu_Vibrasi.Name = "chartSistemWaktu_Vibrasi";
            series33.ChartArea = "ChartArea1";
            series33.Legend = "Legend1";
            series33.Name = "Series1";
            this.chartSistemWaktu_Vibrasi.Series.Add(series33);
            this.chartSistemWaktu_Vibrasi.Size = new System.Drawing.Size(671, 263);
            this.chartSistemWaktu_Vibrasi.TabIndex = 1;
            this.chartSistemWaktu_Vibrasi.Text = "chart2";
            title19.Name = "Waktu - Vibrasi";
            this.chartSistemWaktu_Vibrasi.Titles.Add(title19);
            // 
            // chartSistemWaktu_Akustik
            // 
            this.chartSistemWaktu_Akustik.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right)));
            chartArea34.Name = "ChartArea1";
            this.chartSistemWaktu_Akustik.ChartAreas.Add(chartArea34);
            legend34.Name = "Legend1";
            this.chartSistemWaktu_Akustik.Legends.Add(legend34);
            this.chartSistemWaktu_Akustik.Location = new System.Drawing.Point(107, 41);
            this.chartSistemWaktu_Akustik.Name = "chartSistemWaktu_Akustik";
            series34.ChartArea = "ChartArea1";
            series34.Legend = "Legend1";
            series34.Name = "Series1";
            this.chartSistemWaktu_Akustik.Series.Add(series34);
            this.chartSistemWaktu_Akustik.Size = new System.Drawing.Size(671, 263);
            this.chartSistemWaktu_Akustik.TabIndex = 0;
            this.chartSistemWaktu_Akustik.Text = "chart1";
            title20.Name = "Waktu - Akustik";
            this.chartSistemWaktu_Akustik.Titles.Add(title20);
            // 
            // tabPage5
            // 
            this.tabPage5.Controls.Add(this.chartNeutronTime);
            this.tabPage5.Controls.Add(this.lblNeutronFreqTitle);
            this.tabPage5.Controls.Add(this.chartNeutronFrequency);
            this.tabPage5.Controls.Add(this.lblNeutronTimeTitle);
            this.tabPage5.Controls.Add(this.groupBoxNeutronFlux);
            this.tabPage5.Location = new System.Drawing.Point(4, 25);
            this.tabPage5.Name = "tabPage5";
            this.tabPage5.Size = new System.Drawing.Size(1916, 923);
            this.tabPage5.TabIndex = 4;
            this.tabPage5.Text = "Neutron Flux";
            this.tabPage5.UseVisualStyleBackColor = true;
            // 
            // chartNeutronTime
            // 
            chartArea35.Name = "ChartArea1";
            this.chartNeutronTime.ChartAreas.Add(chartArea35);
            legend35.Name = "Legend1";
            this.chartNeutronTime.Legends.Add(legend35);
            this.chartNeutronTime.Location = new System.Drawing.Point(473, 25);
            this.chartNeutronTime.Name = "chartNeutronTime";
            series35.ChartArea = "ChartArea1";
            series35.ChartType = System.Windows.Forms.DataVisualization.Charting.SeriesChartType.FastLine;
            series35.Legend = "Legend1";
            series35.Name = "Series1";
            this.chartNeutronTime.Series.Add(series35);
            this.chartNeutronTime.Size = new System.Drawing.Size(698, 431);
            this.chartNeutronTime.TabIndex = 33;
            this.chartNeutronTime.Text = "chart5";
            this.chartNeutronTime.Visible = false;
            // 
            // lblNeutronFreqTitle
            // 
            this.lblNeutronFreqTitle.AutoSize = true;
            this.lblNeutronFreqTitle.Location = new System.Drawing.Point(1436, 15);
            this.lblNeutronFreqTitle.Name = "lblNeutronFreqTitle";
            this.lblNeutronFreqTitle.Size = new System.Drawing.Size(180, 16);
            this.lblNeutronFreqTitle.TabIndex = 38;
            this.lblNeutronFreqTitle.Text = "Domain Frekuensi (Fluktuasi)";
            // 
            // chartNeutronFrequency
            // 
            this.chartNeutronFrequency.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            chartArea36.Name = "ChartArea1";
            this.chartNeutronFrequency.ChartAreas.Add(chartArea36);
            legend36.Name = "Legend1";
            this.chartNeutronFrequency.Legends.Add(legend36);
            this.chartNeutronFrequency.Location = new System.Drawing.Point(1173, 34);
            this.chartNeutronFrequency.Name = "chartNeutronFrequency";
            series36.ChartArea = "ChartArea1";
            series36.ChartType = System.Windows.Forms.DataVisualization.Charting.SeriesChartType.Line;
            series36.Legend = "Legend1";
            series36.Name = "Series1";
            this.chartNeutronFrequency.Series.Add(series36);
            this.chartNeutronFrequency.Size = new System.Drawing.Size(743, 431);
            this.chartNeutronFrequency.TabIndex = 35;
            this.chartNeutronFrequency.Text = "chart7";
            this.chartNeutronFrequency.Visible = false;
            // 
            // lblNeutronTimeTitle
            // 
            this.lblNeutronTimeTitle.AutoSize = true;
            this.lblNeutronTimeTitle.Location = new System.Drawing.Point(729, 6);
            this.lblNeutronTimeTitle.Name = "lblNeutronTimeTitle";
            this.lblNeutronTimeTitle.Size = new System.Drawing.Size(138, 16);
            this.lblNeutronTimeTitle.TabIndex = 34;
            this.lblNeutronTimeTitle.Text = "Domain Waktu (Fluks)";
            // 
            // groupBoxNeutronFlux
            // 
            this.groupBoxNeutronFlux.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left)));
            this.groupBoxNeutronFlux.Controls.Add(this.lblNeutronFormula);
            this.groupBoxNeutronFlux.Controls.Add(this.groupBoxNeutronVariasi);
            this.groupBoxNeutronFlux.Controls.Add(this.dgvNeutronData);
            this.groupBoxNeutronFlux.Controls.Add(this.btnNeutronReset);
            this.groupBoxNeutronFlux.Controls.Add(this.btnNeutronStop);
            this.groupBoxNeutronFlux.Controls.Add(this.btnNeutronStart);
            this.groupBoxNeutronFlux.Location = new System.Drawing.Point(3, 3);
            this.groupBoxNeutronFlux.Name = "groupBoxNeutronFlux";
            this.groupBoxNeutronFlux.Size = new System.Drawing.Size(449, 904);
            this.groupBoxNeutronFlux.TabIndex = 4;
            this.groupBoxNeutronFlux.TabStop = false;
            this.groupBoxNeutronFlux.Text = "Reuter-Stokes MIC";
            this.groupBoxNeutronFlux.UseWaitCursor = true;
            // 
            // lblNeutronFormula
            // 
            this.lblNeutronFormula.BackColor = System.Drawing.Color.LightYellow;
            this.lblNeutronFormula.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.lblNeutronFormula.Location = new System.Drawing.Point(15, 56);
            this.lblNeutronFormula.Name = "lblNeutronFormula";
            this.lblNeutronFormula.Size = new System.Drawing.Size(389, 115);
            this.lblNeutronFormula.TabIndex = 6;
            this.lblNeutronFormula.Text = "label1";
            this.lblNeutronFormula.UseWaitCursor = true;
            // 
            // groupBoxNeutronVariasi
            // 
            this.groupBoxNeutronVariasi.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.groupBoxNeutronVariasi.Controls.Add(this.lblNeutronFluctuation);
            this.groupBoxNeutronVariasi.Controls.Add(this.lblNeutronSensorPosition);
            this.groupBoxNeutronVariasi.Controls.Add(this.lblNeutronPowerLevel);
            this.groupBoxNeutronVariasi.Controls.Add(this.sliderNeutronFluctuation);
            this.groupBoxNeutronVariasi.Controls.Add(this.sliderNeutronSensorPosition);
            this.groupBoxNeutronVariasi.Controls.Add(this.sliderNeutronPowerLevel);
            this.groupBoxNeutronVariasi.Location = new System.Drawing.Point(17, 184);
            this.groupBoxNeutronVariasi.Name = "groupBoxNeutronVariasi";
            this.groupBoxNeutronVariasi.Size = new System.Drawing.Size(426, 120);
            this.groupBoxNeutronVariasi.TabIndex = 5;
            this.groupBoxNeutronVariasi.TabStop = false;
            this.groupBoxNeutronVariasi.Text = "Variasi Reaktor";
            this.groupBoxNeutronVariasi.UseWaitCursor = true;
            // 
            // lblNeutronFluctuation
            // 
            this.lblNeutronFluctuation.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.lblNeutronFluctuation.AutoSize = true;
            this.lblNeutronFluctuation.Location = new System.Drawing.Point(298, 27);
            this.lblNeutronFluctuation.Name = "lblNeutronFluctuation";
            this.lblNeutronFluctuation.Size = new System.Drawing.Size(60, 16);
            this.lblNeutronFluctuation.TabIndex = 5;
            this.lblNeutronFluctuation.Text = "Fluktuasi";
            this.lblNeutronFluctuation.UseWaitCursor = true;
            // 
            // lblNeutronSensorPosition
            // 
            this.lblNeutronSensorPosition.Anchor = System.Windows.Forms.AnchorStyles.Top;
            this.lblNeutronSensorPosition.AutoSize = true;
            this.lblNeutronSensorPosition.Location = new System.Drawing.Point(164, 27);
            this.lblNeutronSensorPosition.Name = "lblNeutronSensorPosition";
            this.lblNeutronSensorPosition.Size = new System.Drawing.Size(90, 16);
            this.lblNeutronSensorPosition.TabIndex = 4;
            this.lblNeutronSensorPosition.Text = "Posisi Sensor";
            this.lblNeutronSensorPosition.UseWaitCursor = true;
            // 
            // lblNeutronPowerLevel
            // 
            this.lblNeutronPowerLevel.AutoSize = true;
            this.lblNeutronPowerLevel.Location = new System.Drawing.Point(6, 27);
            this.lblNeutronPowerLevel.Name = "lblNeutronPowerLevel";
            this.lblNeutronPowerLevel.Size = new System.Drawing.Size(91, 16);
            this.lblNeutronPowerLevel.TabIndex = 3;
            this.lblNeutronPowerLevel.Text = "Daya Reaktor";
            this.lblNeutronPowerLevel.UseWaitCursor = true;
            // 
            // sliderNeutronFluctuation
            // 
            this.sliderNeutronFluctuation.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.sliderNeutronFluctuation.Location = new System.Drawing.Point(298, 55);
            this.sliderNeutronFluctuation.Maximum = 100;
            this.sliderNeutronFluctuation.Name = "sliderNeutronFluctuation";
            this.sliderNeutronFluctuation.Size = new System.Drawing.Size(122, 56);
            this.sliderNeutronFluctuation.TabIndex = 2;
            this.sliderNeutronFluctuation.TickFrequency = 10;
            this.sliderNeutronFluctuation.UseWaitCursor = true;
            // 
            // sliderNeutronSensorPosition
            // 
            this.sliderNeutronSensorPosition.Anchor = System.Windows.Forms.AnchorStyles.Top;
            this.sliderNeutronSensorPosition.Location = new System.Drawing.Point(167, 55);
            this.sliderNeutronSensorPosition.Maximum = 100;
            this.sliderNeutronSensorPosition.Name = "sliderNeutronSensorPosition";
            this.sliderNeutronSensorPosition.Size = new System.Drawing.Size(125, 56);
            this.sliderNeutronSensorPosition.TabIndex = 1;
            this.sliderNeutronSensorPosition.TickFrequency = 10;
            this.sliderNeutronSensorPosition.UseWaitCursor = true;
            // 
            // sliderNeutronPowerLevel
            // 
            this.sliderNeutronPowerLevel.Location = new System.Drawing.Point(6, 55);
            this.sliderNeutronPowerLevel.Maximum = 100;
            this.sliderNeutronPowerLevel.Name = "sliderNeutronPowerLevel";
            this.sliderNeutronPowerLevel.Size = new System.Drawing.Size(155, 56);
            this.sliderNeutronPowerLevel.TabIndex = 0;
            this.sliderNeutronPowerLevel.TickFrequency = 10;
            this.sliderNeutronPowerLevel.UseWaitCursor = true;
            this.sliderNeutronPowerLevel.Value = 100;
            // 
            // dgvNeutronData
            // 
            this.dgvNeutronData.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.dgvNeutronData.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvNeutronData.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.dataGridViewTextBoxColumn13,
            this.dataGridViewTextBoxColumn14,
            this.dataGridViewTextBoxColumn15});
            this.dgvNeutronData.Location = new System.Drawing.Point(11, 319);
            this.dgvNeutronData.Name = "dgvNeutronData";
            this.dgvNeutronData.RowHeadersWidth = 51;
            this.dgvNeutronData.RowTemplate.Height = 24;
            this.dgvNeutronData.Size = new System.Drawing.Size(426, 520);
            this.dgvNeutronData.TabIndex = 4;
            this.dgvNeutronData.UseWaitCursor = true;
            // 
            // dataGridViewTextBoxColumn13
            // 
            this.dataGridViewTextBoxColumn13.HeaderText = "Time (ms)";
            this.dataGridViewTextBoxColumn13.MinimumWidth = 6;
            this.dataGridViewTextBoxColumn13.Name = "dataGridViewTextBoxColumn13";
            this.dataGridViewTextBoxColumn13.Width = 125;
            // 
            // dataGridViewTextBoxColumn14
            // 
            this.dataGridViewTextBoxColumn14.HeaderText = "Fluks Neutron (nv)";
            this.dataGridViewTextBoxColumn14.MinimumWidth = 6;
            this.dataGridViewTextBoxColumn14.Name = "dataGridViewTextBoxColumn14";
            this.dataGridViewTextBoxColumn14.Width = 125;
            // 
            // dataGridViewTextBoxColumn15
            // 
            this.dataGridViewTextBoxColumn15.HeaderText = "Unit";
            this.dataGridViewTextBoxColumn15.MinimumWidth = 6;
            this.dataGridViewTextBoxColumn15.Name = "dataGridViewTextBoxColumn15";
            this.dataGridViewTextBoxColumn15.Width = 75;
            // 
            // btnNeutronReset
            // 
            this.btnNeutronReset.BackColor = System.Drawing.Color.PeachPuff;
            this.btnNeutronReset.Location = new System.Drawing.Point(179, 22);
            this.btnNeutronReset.Name = "btnNeutronReset";
            this.btnNeutronReset.Size = new System.Drawing.Size(75, 23);
            this.btnNeutronReset.TabIndex = 3;
            this.btnNeutronReset.Text = "Reset";
            this.btnNeutronReset.UseVisualStyleBackColor = false;
            this.btnNeutronReset.UseWaitCursor = true;
            // 
            // btnNeutronStop
            // 
            this.btnNeutronStop.BackColor = System.Drawing.Color.LightPink;
            this.btnNeutronStop.Location = new System.Drawing.Point(97, 22);
            this.btnNeutronStop.Name = "btnNeutronStop";
            this.btnNeutronStop.Size = new System.Drawing.Size(75, 23);
            this.btnNeutronStop.TabIndex = 2;
            this.btnNeutronStop.Text = "Stop";
            this.btnNeutronStop.UseVisualStyleBackColor = false;
            this.btnNeutronStop.UseWaitCursor = true;
            // 
            // btnNeutronStart
            // 
            this.btnNeutronStart.BackColor = System.Drawing.Color.Honeydew;
            this.btnNeutronStart.Location = new System.Drawing.Point(15, 23);
            this.btnNeutronStart.Name = "btnNeutronStart";
            this.btnNeutronStart.Size = new System.Drawing.Size(75, 23);
            this.btnNeutronStart.TabIndex = 1;
            this.btnNeutronStart.Text = "Start";
            this.btnNeutronStart.UseVisualStyleBackColor = false;
            this.btnNeutronStart.UseWaitCursor = true;
            // 
            // tabPage4
            // 
            this.tabPage4.Controls.Add(this.chartPressureTime);
            this.tabPage4.Controls.Add(this.lblPressureFreqTitle);
            this.tabPage4.Controls.Add(this.chartPressureFrequency);
            this.tabPage4.Controls.Add(this.lblPressureTimeTitle);
            this.tabPage4.Controls.Add(this.groupBoxPressure);
            this.tabPage4.Location = new System.Drawing.Point(4, 25);
            this.tabPage4.Name = "tabPage4";
            this.tabPage4.Size = new System.Drawing.Size(1916, 923);
            this.tabPage4.TabIndex = 3;
            this.tabPage4.Text = "Pressure";
            this.tabPage4.UseVisualStyleBackColor = true;
            // 
            // chartPressureTime
            // 
            chartArea37.Name = "ChartArea1";
            this.chartPressureTime.ChartAreas.Add(chartArea37);
            legend37.Name = "Legend1";
            this.chartPressureTime.Legends.Add(legend37);
            this.chartPressureTime.Location = new System.Drawing.Point(485, 21);
            this.chartPressureTime.Name = "chartPressureTime";
            series37.ChartArea = "ChartArea1";
            series37.ChartType = System.Windows.Forms.DataVisualization.Charting.SeriesChartType.FastLine;
            series37.Legend = "Legend1";
            series37.Name = "Series1";
            this.chartPressureTime.Series.Add(series37);
            this.chartPressureTime.Size = new System.Drawing.Size(698, 431);
            this.chartPressureTime.TabIndex = 25;
            this.chartPressureTime.Text = "chart5";
            this.chartPressureTime.Visible = false;
            // 
            // lblPressureFreqTitle
            // 
            this.lblPressureFreqTitle.AutoSize = true;
            this.lblPressureFreqTitle.Location = new System.Drawing.Point(1448, 11);
            this.lblPressureFreqTitle.Name = "lblPressureFreqTitle";
            this.lblPressureFreqTitle.Size = new System.Drawing.Size(171, 16);
            this.lblPressureFreqTitle.TabIndex = 30;
            this.lblPressureFreqTitle.Text = "Domain Frekuensi (Pulsasi)";
            // 
            // chartPressureFrequency
            // 
            this.chartPressureFrequency.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            chartArea38.Name = "ChartArea1";
            this.chartPressureFrequency.ChartAreas.Add(chartArea38);
            legend38.Name = "Legend1";
            this.chartPressureFrequency.Legends.Add(legend38);
            this.chartPressureFrequency.Location = new System.Drawing.Point(1189, 33);
            this.chartPressureFrequency.Name = "chartPressureFrequency";
            series38.ChartArea = "ChartArea1";
            series38.ChartType = System.Windows.Forms.DataVisualization.Charting.SeriesChartType.Line;
            series38.Legend = "Legend1";
            series38.Name = "Series1";
            this.chartPressureFrequency.Series.Add(series38);
            this.chartPressureFrequency.Size = new System.Drawing.Size(743, 431);
            this.chartPressureFrequency.TabIndex = 27;
            this.chartPressureFrequency.Text = "chart7";
            this.chartPressureFrequency.Visible = false;
            // 
            // lblPressureTimeTitle
            // 
            this.lblPressureTimeTitle.AutoSize = true;
            this.lblPressureTimeTitle.Location = new System.Drawing.Point(741, 2);
            this.lblPressureTimeTitle.Name = "lblPressureTimeTitle";
            this.lblPressureTimeTitle.Size = new System.Drawing.Size(160, 16);
            this.lblPressureTimeTitle.TabIndex = 26;
            this.lblPressureTimeTitle.Text = "Domain Waktu (Tekanan)";
            // 
            // groupBoxPressure
            // 
            this.groupBoxPressure.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left)));
            this.groupBoxPressure.Controls.Add(this.lblPressureFormula);
            this.groupBoxPressure.Controls.Add(this.groupBoxPressureVariasi);
            this.groupBoxPressure.Controls.Add(this.dgvPressureData);
            this.groupBoxPressure.Controls.Add(this.btnPressureReset);
            this.groupBoxPressure.Controls.Add(this.btnPressureStop);
            this.groupBoxPressure.Controls.Add(this.btnPressureStart);
            this.groupBoxPressure.Location = new System.Drawing.Point(8, 11);
            this.groupBoxPressure.Name = "groupBoxPressure";
            this.groupBoxPressure.Size = new System.Drawing.Size(449, 904);
            this.groupBoxPressure.TabIndex = 3;
            this.groupBoxPressure.TabStop = false;
            this.groupBoxPressure.Text = "Pressure Sensor (114991178)";
            // 
            // lblPressureFormula
            // 
            this.lblPressureFormula.BackColor = System.Drawing.Color.LightYellow;
            this.lblPressureFormula.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.lblPressureFormula.Location = new System.Drawing.Point(17, 57);
            this.lblPressureFormula.Name = "lblPressureFormula";
            this.lblPressureFormula.Size = new System.Drawing.Size(398, 127);
            this.lblPressureFormula.TabIndex = 6;
            this.lblPressureFormula.Text = "label1";
            // 
            // groupBoxPressureVariasi
            // 
            this.groupBoxPressureVariasi.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.groupBoxPressureVariasi.Controls.Add(this.lblPressurePulsation);
            this.groupBoxPressureVariasi.Controls.Add(this.lblPressureIGVF);
            this.groupBoxPressureVariasi.Controls.Add(this.lblPressureBase);
            this.groupBoxPressureVariasi.Controls.Add(this.sliderPressurePulsation);
            this.groupBoxPressureVariasi.Controls.Add(this.sliderPressureIGVF);
            this.groupBoxPressureVariasi.Controls.Add(this.sliderPressureBase);
            this.groupBoxPressureVariasi.Location = new System.Drawing.Point(15, 196);
            this.groupBoxPressureVariasi.Name = "groupBoxPressureVariasi";
            this.groupBoxPressureVariasi.Size = new System.Drawing.Size(426, 120);
            this.groupBoxPressureVariasi.TabIndex = 5;
            this.groupBoxPressureVariasi.TabStop = false;
            this.groupBoxPressureVariasi.Text = "Variasi Tekanan";
            // 
            // lblPressurePulsation
            // 
            this.lblPressurePulsation.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.lblPressurePulsation.AutoSize = true;
            this.lblPressurePulsation.Location = new System.Drawing.Point(298, 27);
            this.lblPressurePulsation.Name = "lblPressurePulsation";
            this.lblPressurePulsation.Size = new System.Drawing.Size(51, 16);
            this.lblPressurePulsation.TabIndex = 5;
            this.lblPressurePulsation.Text = "Pulsasi";
            // 
            // lblPressureIGVF
            // 
            this.lblPressureIGVF.Anchor = System.Windows.Forms.AnchorStyles.Top;
            this.lblPressureIGVF.AutoSize = true;
            this.lblPressureIGVF.Location = new System.Drawing.Point(164, 27);
            this.lblPressureIGVF.Name = "lblPressureIGVF";
            this.lblPressureIGVF.Size = new System.Drawing.Size(75, 16);
            this.lblPressureIGVF.TabIndex = 4;
            this.lblPressureIGVF.Text = "Fraksi Gas ";
            // 
            // lblPressureBase
            // 
            this.lblPressureBase.AutoSize = true;
            this.lblPressureBase.Location = new System.Drawing.Point(6, 27);
            this.lblPressureBase.Name = "lblPressureBase";
            this.lblPressureBase.Size = new System.Drawing.Size(108, 16);
            this.lblPressureBase.TabIndex = 3;
            this.lblPressureBase.Text = "Tekanan Normal";
            // 
            // sliderPressurePulsation
            // 
            this.sliderPressurePulsation.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.sliderPressurePulsation.Location = new System.Drawing.Point(298, 55);
            this.sliderPressurePulsation.Maximum = 100;
            this.sliderPressurePulsation.Name = "sliderPressurePulsation";
            this.sliderPressurePulsation.Size = new System.Drawing.Size(122, 56);
            this.sliderPressurePulsation.TabIndex = 2;
            this.sliderPressurePulsation.TickFrequency = 10;
            // 
            // sliderPressureIGVF
            // 
            this.sliderPressureIGVF.Anchor = System.Windows.Forms.AnchorStyles.Top;
            this.sliderPressureIGVF.Location = new System.Drawing.Point(167, 55);
            this.sliderPressureIGVF.Maximum = 30;
            this.sliderPressureIGVF.Name = "sliderPressureIGVF";
            this.sliderPressureIGVF.Size = new System.Drawing.Size(125, 56);
            this.sliderPressureIGVF.TabIndex = 1;
            this.sliderPressureIGVF.TickFrequency = 3;
            // 
            // sliderPressureBase
            // 
            this.sliderPressureBase.Location = new System.Drawing.Point(6, 55);
            this.sliderPressureBase.Maximum = 120;
            this.sliderPressureBase.Name = "sliderPressureBase";
            this.sliderPressureBase.Size = new System.Drawing.Size(155, 56);
            this.sliderPressureBase.TabIndex = 0;
            this.sliderPressureBase.TickFrequency = 10;
            this.sliderPressureBase.Value = 100;
            // 
            // dgvPressureData
            // 
            this.dgvPressureData.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.dgvPressureData.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvPressureData.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.dataGridViewTextBoxColumn7,
            this.dataGridViewTextBoxColumn8,
            this.dataGridViewTextBoxColumn9});
            this.dgvPressureData.Location = new System.Drawing.Point(15, 322);
            this.dgvPressureData.Name = "dgvPressureData";
            this.dgvPressureData.RowHeadersWidth = 51;
            this.dgvPressureData.RowTemplate.Height = 24;
            this.dgvPressureData.Size = new System.Drawing.Size(426, 531);
            this.dgvPressureData.TabIndex = 4;
            // 
            // dataGridViewTextBoxColumn7
            // 
            this.dataGridViewTextBoxColumn7.HeaderText = "Time (ms)";
            this.dataGridViewTextBoxColumn7.MinimumWidth = 6;
            this.dataGridViewTextBoxColumn7.Name = "dataGridViewTextBoxColumn7";
            this.dataGridViewTextBoxColumn7.Width = 125;
            // 
            // dataGridViewTextBoxColumn8
            // 
            this.dataGridViewTextBoxColumn8.HeaderText = "Tekanan (MPa)";
            this.dataGridViewTextBoxColumn8.MinimumWidth = 6;
            this.dataGridViewTextBoxColumn8.Name = "dataGridViewTextBoxColumn8";
            this.dataGridViewTextBoxColumn8.Width = 125;
            // 
            // dataGridViewTextBoxColumn9
            // 
            this.dataGridViewTextBoxColumn9.HeaderText = "Unit";
            this.dataGridViewTextBoxColumn9.MinimumWidth = 6;
            this.dataGridViewTextBoxColumn9.Name = "dataGridViewTextBoxColumn9";
            this.dataGridViewTextBoxColumn9.Width = 75;
            // 
            // btnPressureReset
            // 
            this.btnPressureReset.BackColor = System.Drawing.Color.PeachPuff;
            this.btnPressureReset.Location = new System.Drawing.Point(179, 21);
            this.btnPressureReset.Name = "btnPressureReset";
            this.btnPressureReset.Size = new System.Drawing.Size(75, 23);
            this.btnPressureReset.TabIndex = 3;
            this.btnPressureReset.Text = "Reset";
            this.btnPressureReset.UseVisualStyleBackColor = false;
            // 
            // btnPressureStop
            // 
            this.btnPressureStop.BackColor = System.Drawing.Color.LightPink;
            this.btnPressureStop.Location = new System.Drawing.Point(97, 21);
            this.btnPressureStop.Name = "btnPressureStop";
            this.btnPressureStop.Size = new System.Drawing.Size(75, 23);
            this.btnPressureStop.TabIndex = 2;
            this.btnPressureStop.Text = "Stop";
            this.btnPressureStop.UseVisualStyleBackColor = false;
            // 
            // btnPressureStart
            // 
            this.btnPressureStart.BackColor = System.Drawing.Color.Honeydew;
            this.btnPressureStart.Location = new System.Drawing.Point(15, 22);
            this.btnPressureStart.Name = "btnPressureStart";
            this.btnPressureStart.Size = new System.Drawing.Size(75, 23);
            this.btnPressureStart.TabIndex = 1;
            this.btnPressureStart.Text = "Start";
            this.btnPressureStart.UseVisualStyleBackColor = false;
            // 
            // tabPageFlowRate
            // 
            this.tabPageFlowRate.Controls.Add(this.groupBoxFlowRate);
            this.tabPageFlowRate.Controls.Add(this.chartFlowRateTime);
            this.tabPageFlowRate.Controls.Add(this.lblFlowRateFreqTitle);
            this.tabPageFlowRate.Controls.Add(this.chartFlowRateFrequency);
            this.tabPageFlowRate.Controls.Add(this.lblFlowRateTimeTitle);
            this.tabPageFlowRate.Location = new System.Drawing.Point(4, 25);
            this.tabPageFlowRate.Name = "tabPageFlowRate";
            this.tabPageFlowRate.Size = new System.Drawing.Size(1916, 923);
            this.tabPageFlowRate.TabIndex = 2;
            this.tabPageFlowRate.Text = "Flow Rate";
            this.tabPageFlowRate.UseVisualStyleBackColor = true;
            // 
            // groupBoxFlowRate
            // 
            this.groupBoxFlowRate.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left)));
            this.groupBoxFlowRate.Controls.Add(this.lblFlowRateFormula);
            this.groupBoxFlowRate.Controls.Add(this.groupBoxFlowRateVariasi);
            this.groupBoxFlowRate.Controls.Add(this.dgvFlowRateData);
            this.groupBoxFlowRate.Controls.Add(this.btnFlowRateReset);
            this.groupBoxFlowRate.Controls.Add(this.btnFlowRateStop);
            this.groupBoxFlowRate.Controls.Add(this.btnFlowRateStart);
            this.groupBoxFlowRate.Location = new System.Drawing.Point(8, 3);
            this.groupBoxFlowRate.Name = "groupBoxFlowRate";
            this.groupBoxFlowRate.Size = new System.Drawing.Size(449, 904);
            this.groupBoxFlowRate.TabIndex = 2;
            this.groupBoxFlowRate.TabStop = false;
            this.groupBoxFlowRate.Text = "Flow Sensor (2000362)";
            // 
            // lblFlowRateFormula
            // 
            this.lblFlowRateFormula.BackColor = System.Drawing.Color.LightYellow;
            this.lblFlowRateFormula.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.lblFlowRateFormula.Location = new System.Drawing.Point(17, 58);
            this.lblFlowRateFormula.Name = "lblFlowRateFormula";
            this.lblFlowRateFormula.Size = new System.Drawing.Size(393, 153);
            this.lblFlowRateFormula.TabIndex = 6;
            this.lblFlowRateFormula.Text = "label1";
            // 
            // groupBoxFlowRateVariasi
            // 
            this.groupBoxFlowRateVariasi.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.groupBoxFlowRateVariasi.Controls.Add(this.lblFlowRateInstability);
            this.groupBoxFlowRateVariasi.Controls.Add(this.lblFlowRateIGVF);
            this.groupBoxFlowRateVariasi.Controls.Add(this.lblFlowRateBase);
            this.groupBoxFlowRateVariasi.Controls.Add(this.sliderFlowRateInstability);
            this.groupBoxFlowRateVariasi.Controls.Add(this.sliderFlowRateIGVF);
            this.groupBoxFlowRateVariasi.Controls.Add(this.sliderFlowRateBase);
            this.groupBoxFlowRateVariasi.Location = new System.Drawing.Point(13, 220);
            this.groupBoxFlowRateVariasi.Name = "groupBoxFlowRateVariasi";
            this.groupBoxFlowRateVariasi.Size = new System.Drawing.Size(426, 120);
            this.groupBoxFlowRateVariasi.TabIndex = 5;
            this.groupBoxFlowRateVariasi.TabStop = false;
            this.groupBoxFlowRateVariasi.Text = "Variasi Aliran";
            // 
            // lblFlowRateInstability
            // 
            this.lblFlowRateInstability.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.lblFlowRateInstability.AutoSize = true;
            this.lblFlowRateInstability.Location = new System.Drawing.Point(298, 27);
            this.lblFlowRateInstability.Name = "lblFlowRateInstability";
            this.lblFlowRateInstability.Size = new System.Drawing.Size(70, 16);
            this.lblFlowRateInstability.TabIndex = 5;
            this.lblFlowRateInstability.Text = "Instabilitas";
            // 
            // lblFlowRateIGVF
            // 
            this.lblFlowRateIGVF.Anchor = System.Windows.Forms.AnchorStyles.Top;
            this.lblFlowRateIGVF.AutoSize = true;
            this.lblFlowRateIGVF.Location = new System.Drawing.Point(164, 27);
            this.lblFlowRateIGVF.Name = "lblFlowRateIGVF";
            this.lblFlowRateIGVF.Size = new System.Drawing.Size(72, 16);
            this.lblFlowRateIGVF.TabIndex = 4;
            this.lblFlowRateIGVF.Text = "Fraksi Gas";
            // 
            // lblFlowRateBase
            // 
            this.lblFlowRateBase.AutoSize = true;
            this.lblFlowRateBase.Location = new System.Drawing.Point(6, 27);
            this.lblFlowRateBase.Name = "lblFlowRateBase";
            this.lblFlowRateBase.Size = new System.Drawing.Size(69, 16);
            this.lblFlowRateBase.TabIndex = 3;
            this.lblFlowRateBase.Text = "Laju Aliran";
            // 
            // sliderFlowRateInstability
            // 
            this.sliderFlowRateInstability.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.sliderFlowRateInstability.Location = new System.Drawing.Point(298, 55);
            this.sliderFlowRateInstability.Maximum = 100;
            this.sliderFlowRateInstability.Name = "sliderFlowRateInstability";
            this.sliderFlowRateInstability.Size = new System.Drawing.Size(122, 56);
            this.sliderFlowRateInstability.TabIndex = 2;
            this.sliderFlowRateInstability.TickFrequency = 10;
            // 
            // sliderFlowRateIGVF
            // 
            this.sliderFlowRateIGVF.Anchor = System.Windows.Forms.AnchorStyles.Top;
            this.sliderFlowRateIGVF.Location = new System.Drawing.Point(167, 55);
            this.sliderFlowRateIGVF.Maximum = 30;
            this.sliderFlowRateIGVF.Name = "sliderFlowRateIGVF";
            this.sliderFlowRateIGVF.Size = new System.Drawing.Size(125, 56);
            this.sliderFlowRateIGVF.TabIndex = 1;
            this.sliderFlowRateIGVF.TickFrequency = 3;
            // 
            // sliderFlowRateBase
            // 
            this.sliderFlowRateBase.Location = new System.Drawing.Point(6, 55);
            this.sliderFlowRateBase.Maximum = 30;
            this.sliderFlowRateBase.Minimum = 1;
            this.sliderFlowRateBase.Name = "sliderFlowRateBase";
            this.sliderFlowRateBase.Size = new System.Drawing.Size(155, 56);
            this.sliderFlowRateBase.TabIndex = 0;
            this.sliderFlowRateBase.TickFrequency = 2;
            this.sliderFlowRateBase.Value = 15;
            // 
            // dgvFlowRateData
            // 
            this.dgvFlowRateData.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.dgvFlowRateData.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvFlowRateData.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.dataGridViewTextBoxColumn4,
            this.dataGridViewTextBoxColumn5,
            this.dataGridViewTextBoxColumn6});
            this.dgvFlowRateData.Location = new System.Drawing.Point(13, 346);
            this.dgvFlowRateData.Name = "dgvFlowRateData";
            this.dgvFlowRateData.RowHeadersWidth = 51;
            this.dgvFlowRateData.RowTemplate.Height = 24;
            this.dgvFlowRateData.Size = new System.Drawing.Size(426, 507);
            this.dgvFlowRateData.TabIndex = 4;
            // 
            // dataGridViewTextBoxColumn4
            // 
            this.dataGridViewTextBoxColumn4.HeaderText = "Time (ms)";
            this.dataGridViewTextBoxColumn4.MinimumWidth = 6;
            this.dataGridViewTextBoxColumn4.Name = "dataGridViewTextBoxColumn4";
            this.dataGridViewTextBoxColumn4.Width = 125;
            // 
            // dataGridViewTextBoxColumn5
            // 
            this.dataGridViewTextBoxColumn5.HeaderText = "Laju Aliran (L/min)";
            this.dataGridViewTextBoxColumn5.MinimumWidth = 6;
            this.dataGridViewTextBoxColumn5.Name = "dataGridViewTextBoxColumn5";
            this.dataGridViewTextBoxColumn5.Width = 125;
            // 
            // dataGridViewTextBoxColumn6
            // 
            this.dataGridViewTextBoxColumn6.HeaderText = "Unit";
            this.dataGridViewTextBoxColumn6.MinimumWidth = 6;
            this.dataGridViewTextBoxColumn6.Name = "dataGridViewTextBoxColumn6";
            this.dataGridViewTextBoxColumn6.Width = 75;
            // 
            // btnFlowRateReset
            // 
            this.btnFlowRateReset.BackColor = System.Drawing.Color.PeachPuff;
            this.btnFlowRateReset.Location = new System.Drawing.Point(179, 25);
            this.btnFlowRateReset.Name = "btnFlowRateReset";
            this.btnFlowRateReset.Size = new System.Drawing.Size(75, 23);
            this.btnFlowRateReset.TabIndex = 3;
            this.btnFlowRateReset.Text = "Reset";
            this.btnFlowRateReset.UseVisualStyleBackColor = false;
            // 
            // btnFlowRateStop
            // 
            this.btnFlowRateStop.BackColor = System.Drawing.Color.LightPink;
            this.btnFlowRateStop.Location = new System.Drawing.Point(97, 25);
            this.btnFlowRateStop.Name = "btnFlowRateStop";
            this.btnFlowRateStop.Size = new System.Drawing.Size(75, 23);
            this.btnFlowRateStop.TabIndex = 2;
            this.btnFlowRateStop.Text = "Stop";
            this.btnFlowRateStop.UseVisualStyleBackColor = false;
            // 
            // btnFlowRateStart
            // 
            this.btnFlowRateStart.BackColor = System.Drawing.Color.Honeydew;
            this.btnFlowRateStart.Location = new System.Drawing.Point(15, 26);
            this.btnFlowRateStart.Name = "btnFlowRateStart";
            this.btnFlowRateStart.Size = new System.Drawing.Size(75, 23);
            this.btnFlowRateStart.TabIndex = 1;
            this.btnFlowRateStart.Text = "Start";
            this.btnFlowRateStart.UseVisualStyleBackColor = false;
            // 
            // chartFlowRateTime
            // 
            chartArea39.Name = "ChartArea1";
            this.chartFlowRateTime.ChartAreas.Add(chartArea39);
            legend39.Name = "Legend1";
            this.chartFlowRateTime.Legends.Add(legend39);
            this.chartFlowRateTime.Location = new System.Drawing.Point(467, 28);
            this.chartFlowRateTime.Name = "chartFlowRateTime";
            series39.ChartArea = "ChartArea1";
            series39.ChartType = System.Windows.Forms.DataVisualization.Charting.SeriesChartType.FastLine;
            series39.Legend = "Legend1";
            series39.Name = "Series1";
            this.chartFlowRateTime.Series.Add(series39);
            this.chartFlowRateTime.Size = new System.Drawing.Size(698, 431);
            this.chartFlowRateTime.TabIndex = 17;
            this.chartFlowRateTime.Text = "chartFlowRateTime";
            this.chartFlowRateTime.Visible = false;
            // 
            // lblFlowRateFreqTitle
            // 
            this.lblFlowRateFreqTitle.AutoSize = true;
            this.lblFlowRateFreqTitle.Location = new System.Drawing.Point(1432, 3);
            this.lblFlowRateFreqTitle.Name = "lblFlowRateFreqTitle";
            this.lblFlowRateFreqTitle.Size = new System.Drawing.Size(180, 16);
            this.lblFlowRateFreqTitle.TabIndex = 22;
            this.lblFlowRateFreqTitle.Text = "Domain Frekuensi (Fluktuasi)";
            // 
            // chartFlowRateFrequency
            // 
            this.chartFlowRateFrequency.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            chartArea40.Name = "ChartArea1";
            this.chartFlowRateFrequency.ChartAreas.Add(chartArea40);
            legend40.Name = "Legend1";
            this.chartFlowRateFrequency.Legends.Add(legend40);
            this.chartFlowRateFrequency.Location = new System.Drawing.Point(1167, 28);
            this.chartFlowRateFrequency.Name = "chartFlowRateFrequency";
            series40.ChartArea = "ChartArea1";
            series40.ChartType = System.Windows.Forms.DataVisualization.Charting.SeriesChartType.Line;
            series40.Legend = "Legend1";
            series40.Name = "Series1";
            this.chartFlowRateFrequency.Series.Add(series40);
            this.chartFlowRateFrequency.Size = new System.Drawing.Size(743, 431);
            this.chartFlowRateFrequency.TabIndex = 19;
            this.chartFlowRateFrequency.Text = "chartFlowRateFrequency";
            this.chartFlowRateFrequency.Visible = false;
            // 
            // lblFlowRateTimeTitle
            // 
            this.lblFlowRateTimeTitle.AutoSize = true;
            this.lblFlowRateTimeTitle.Location = new System.Drawing.Point(723, 9);
            this.lblFlowRateTimeTitle.Name = "lblFlowRateTimeTitle";
            this.lblFlowRateTimeTitle.Size = new System.Drawing.Size(140, 16);
            this.lblFlowRateTimeTitle.TabIndex = 18;
            this.lblFlowRateTimeTitle.Text = "Domain Waktu (Aliran)";
            // 
            // tabPage1
            // 
            this.tabPage1.Controls.Add(this.label3);
            this.tabPage1.Controls.Add(this.chartFrequency);
            this.tabPage1.Controls.Add(this.label2);
            this.tabPage1.Controls.Add(this.chartTime);
            this.tabPage1.Controls.Add(this.groupBox1);
            this.tabPage1.Location = new System.Drawing.Point(4, 25);
            this.tabPage1.Name = "tabPage1";
            this.tabPage1.Padding = new System.Windows.Forms.Padding(3);
            this.tabPage1.Size = new System.Drawing.Size(1916, 923);
            this.tabPage1.TabIndex = 0;
            this.tabPage1.Text = "Vibration";
            this.tabPage1.UseVisualStyleBackColor = true;
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Location = new System.Drawing.Point(1479, 11);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(116, 16);
            this.label3.TabIndex = 6;
            this.label3.Text = "Domain Frekuensi";
            // 
            // chartFrequency
            // 
            this.chartFrequency.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            chartArea41.Name = "ChartArea1";
            this.chartFrequency.ChartAreas.Add(chartArea41);
            legend41.Name = "Legend1";
            this.chartFrequency.Legends.Add(legend41);
            this.chartFrequency.Location = new System.Drawing.Point(1167, 33);
            this.chartFrequency.Name = "chartFrequency";
            series41.ChartArea = "ChartArea1";
            series41.Legend = "Legend1";
            series41.Name = "Series1";
            this.chartFrequency.Series.Add(series41);
            this.chartFrequency.Size = new System.Drawing.Size(743, 431);
            this.chartFrequency.TabIndex = 3;
            this.chartFrequency.Text = "chartFrequency";
            this.chartFrequency.Visible = false;
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(740, 14);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(95, 16);
            this.label2.TabIndex = 2;
            this.label2.Text = "Domain Waktu";
            // 
            // chartTime
            // 
            chartArea42.Name = "ChartArea1";
            this.chartTime.ChartAreas.Add(chartArea42);
            legend42.Name = "Legend1";
            this.chartTime.Legends.Add(legend42);
            this.chartTime.Location = new System.Drawing.Point(463, 33);
            this.chartTime.Name = "chartTime";
            series42.ChartArea = "ChartArea1";
            series42.Legend = "Legend1";
            series42.Name = "Series1";
            this.chartTime.Series.Add(series42);
            this.chartTime.Size = new System.Drawing.Size(698, 431);
            this.chartTime.TabIndex = 1;
            this.chartTime.Text = "chartTime";
            this.chartTime.Visible = false;
            // 
            // groupBox1
            // 
            this.groupBox1.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left)));
            this.groupBox1.Controls.Add(this.lblVibrationFormula);
            this.groupBox1.Controls.Add(this.groupBox2);
            this.groupBox1.Controls.Add(this.dgvRawData);
            this.groupBox1.Controls.Add(this.btnReset);
            this.groupBox1.Controls.Add(this.btnStop);
            this.groupBox1.Controls.Add(this.btnStart);
            this.groupBox1.Location = new System.Drawing.Point(8, 11);
            this.groupBox1.Name = "groupBox1";
            this.groupBox1.Size = new System.Drawing.Size(449, 904);
            this.groupBox1.TabIndex = 0;
            this.groupBox1.TabStop = false;
            this.groupBox1.Text = "ADXL345";
            // 
            // lblVibrationFormula
            // 
            this.lblVibrationFormula.BackColor = System.Drawing.Color.LightYellow;
            this.lblVibrationFormula.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.lblVibrationFormula.Location = new System.Drawing.Point(17, 55);
            this.lblVibrationFormula.Name = "lblVibrationFormula";
            this.lblVibrationFormula.Size = new System.Drawing.Size(388, 131);
            this.lblVibrationFormula.TabIndex = 6;
            this.lblVibrationFormula.Text = "label1";
            // 
            // groupBox2
            // 
            this.groupBox2.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.groupBox2.Controls.Add(this.lblMisalignment);
            this.groupBox2.Controls.Add(this.lblRpm);
            this.groupBox2.Controls.Add(this.lblNoise);
            this.groupBox2.Controls.Add(this.sliderMisalignment);
            this.groupBox2.Controls.Add(this.sliderRpm);
            this.groupBox2.Controls.Add(this.sliderNoise);
            this.groupBox2.Location = new System.Drawing.Point(14, 194);
            this.groupBox2.Name = "groupBox2";
            this.groupBox2.Size = new System.Drawing.Size(426, 120);
            this.groupBox2.TabIndex = 5;
            this.groupBox2.TabStop = false;
            this.groupBox2.Text = "Variasi";
            // 
            // lblMisalignment
            // 
            this.lblMisalignment.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.lblMisalignment.AutoSize = true;
            this.lblMisalignment.Location = new System.Drawing.Point(298, 27);
            this.lblMisalignment.Name = "lblMisalignment";
            this.lblMisalignment.Size = new System.Drawing.Size(86, 16);
            this.lblMisalignment.TabIndex = 5;
            this.lblMisalignment.Text = "Misalignment";
            // 
            // lblRpm
            // 
            this.lblRpm.Anchor = System.Windows.Forms.AnchorStyles.Top;
            this.lblRpm.AutoSize = true;
            this.lblRpm.Location = new System.Drawing.Point(164, 27);
            this.lblRpm.Name = "lblRpm";
            this.lblRpm.Size = new System.Drawing.Size(73, 16);
            this.lblRpm.TabIndex = 4;
            this.lblRpm.Text = "Event Rate";
            // 
            // lblNoise
            // 
            this.lblNoise.AutoSize = true;
            this.lblNoise.Location = new System.Drawing.Point(6, 27);
            this.lblNoise.Name = "lblNoise";
            this.lblNoise.Size = new System.Drawing.Size(79, 16);
            this.lblNoise.TabIndex = 3;
            this.lblNoise.Text = "Noise Level";
            // 
            // sliderMisalignment
            // 
            this.sliderMisalignment.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.sliderMisalignment.Location = new System.Drawing.Point(298, 55);
            this.sliderMisalignment.Maximum = 100;
            this.sliderMisalignment.Name = "sliderMisalignment";
            this.sliderMisalignment.Size = new System.Drawing.Size(122, 56);
            this.sliderMisalignment.TabIndex = 2;
            this.sliderMisalignment.TickFrequency = 10;
            // 
            // sliderRpm
            // 
            this.sliderRpm.Anchor = System.Windows.Forms.AnchorStyles.Top;
            this.sliderRpm.Location = new System.Drawing.Point(167, 55);
            this.sliderRpm.Maximum = 50;
            this.sliderRpm.Name = "sliderRpm";
            this.sliderRpm.Size = new System.Drawing.Size(125, 56);
            this.sliderRpm.TabIndex = 1;
            this.sliderRpm.TickFrequency = 5;
            this.sliderRpm.Value = 10;
            // 
            // sliderNoise
            // 
            this.sliderNoise.Location = new System.Drawing.Point(6, 55);
            this.sliderNoise.Maximum = 100;
            this.sliderNoise.Name = "sliderNoise";
            this.sliderNoise.Size = new System.Drawing.Size(155, 56);
            this.sliderNoise.TabIndex = 0;
            this.sliderNoise.TickFrequency = 10;
            this.sliderNoise.Value = 10;
            // 
            // dgvRawData
            // 
            this.dgvRawData.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.dgvRawData.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvRawData.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.colTime,
            this.colRawData,
            this.colUnit});
            this.dgvRawData.Location = new System.Drawing.Point(11, 320);
            this.dgvRawData.Name = "dgvRawData";
            this.dgvRawData.RowHeadersWidth = 51;
            this.dgvRawData.RowTemplate.Height = 24;
            this.dgvRawData.Size = new System.Drawing.Size(426, 511);
            this.dgvRawData.TabIndex = 4;
            // 
            // colTime
            // 
            this.colTime.HeaderText = "Time (ms)";
            this.colTime.MinimumWidth = 6;
            this.colTime.Name = "colTime";
            this.colTime.Width = 125;
            // 
            // colRawData
            // 
            this.colRawData.HeaderText = "Raw Data";
            this.colRawData.MinimumWidth = 6;
            this.colRawData.Name = "colRawData";
            this.colRawData.Width = 125;
            // 
            // colUnit
            // 
            this.colUnit.HeaderText = "Unit";
            this.colUnit.MinimumWidth = 6;
            this.colUnit.Name = "colUnit";
            this.colUnit.Width = 125;
            // 
            // btnReset
            // 
            this.btnReset.BackColor = System.Drawing.Color.PeachPuff;
            this.btnReset.Location = new System.Drawing.Point(178, 22);
            this.btnReset.Name = "btnReset";
            this.btnReset.Size = new System.Drawing.Size(75, 23);
            this.btnReset.TabIndex = 3;
            this.btnReset.Text = "Reset";
            this.btnReset.UseVisualStyleBackColor = false;
            // 
            // btnStop
            // 
            this.btnStop.BackColor = System.Drawing.Color.LightPink;
            this.btnStop.Location = new System.Drawing.Point(96, 22);
            this.btnStop.Name = "btnStop";
            this.btnStop.Size = new System.Drawing.Size(75, 23);
            this.btnStop.TabIndex = 2;
            this.btnStop.Text = "Stop";
            this.btnStop.UseVisualStyleBackColor = false;
            // 
            // btnStart
            // 
            this.btnStart.BackColor = System.Drawing.Color.Honeydew;
            this.btnStart.Location = new System.Drawing.Point(14, 23);
            this.btnStart.Name = "btnStart";
            this.btnStart.Size = new System.Drawing.Size(75, 23);
            this.btnStart.TabIndex = 1;
            this.btnStart.Text = "Start";
            this.btnStart.UseVisualStyleBackColor = false;
            // 
            // tabPageAcoustic
            // 
            this.tabPageAcoustic.Controls.Add(this.groupBoxAcoustic);
            this.tabPageAcoustic.Controls.Add(this.chartAcousticTime);
            this.tabPageAcoustic.Controls.Add(this.lblAcousticFrequencyTitle);
            this.tabPageAcoustic.Controls.Add(this.lblAcousticTimeTitle);
            this.tabPageAcoustic.Controls.Add(this.chartAcousticFrequency);
            this.tabPageAcoustic.Location = new System.Drawing.Point(4, 25);
            this.tabPageAcoustic.Name = "tabPageAcoustic";
            this.tabPageAcoustic.Padding = new System.Windows.Forms.Padding(3);
            this.tabPageAcoustic.Size = new System.Drawing.Size(1916, 923);
            this.tabPageAcoustic.TabIndex = 1;
            this.tabPageAcoustic.Text = "Acoustic";
            this.tabPageAcoustic.UseVisualStyleBackColor = true;
            // 
            // groupBoxAcoustic
            // 
            this.groupBoxAcoustic.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left)));
            this.groupBoxAcoustic.Controls.Add(this.lblAcousticFormula);
            this.groupBoxAcoustic.Controls.Add(this.groupBoxAcousticVariasi);
            this.groupBoxAcoustic.Controls.Add(this.dgvAcousticData);
            this.groupBoxAcoustic.Controls.Add(this.btnAcousticReset);
            this.groupBoxAcoustic.Controls.Add(this.btnAcousticStop);
            this.groupBoxAcoustic.Controls.Add(this.btnAcousticStart);
            this.groupBoxAcoustic.Location = new System.Drawing.Point(8, 6);
            this.groupBoxAcoustic.Name = "groupBoxAcoustic";
            this.groupBoxAcoustic.Size = new System.Drawing.Size(449, 904);
            this.groupBoxAcoustic.TabIndex = 1;
            this.groupBoxAcoustic.TabStop = false;
            this.groupBoxAcoustic.Text = "KY-038";
            // 
            // lblAcousticFormula
            // 
            this.lblAcousticFormula.BackColor = System.Drawing.Color.LightYellow;
            this.lblAcousticFormula.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.lblAcousticFormula.Location = new System.Drawing.Point(13, 54);
            this.lblAcousticFormula.Name = "lblAcousticFormula";
            this.lblAcousticFormula.Size = new System.Drawing.Size(381, 132);
            this.lblAcousticFormula.TabIndex = 6;
            this.lblAcousticFormula.Text = "label1";
            // 
            // groupBoxAcousticVariasi
            // 
            this.groupBoxAcousticVariasi.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.groupBoxAcousticVariasi.Controls.Add(this.lblAcousticEventIntensity);
            this.groupBoxAcousticVariasi.Controls.Add(this.lblAcousticSensitivity);
            this.groupBoxAcousticVariasi.Controls.Add(this.lblAcousticNoise);
            this.groupBoxAcousticVariasi.Controls.Add(this.sliderAcousticEventIntensity);
            this.groupBoxAcousticVariasi.Controls.Add(this.sliderAcousticSensitivity);
            this.groupBoxAcousticVariasi.Controls.Add(this.sliderAcousticNoise);
            this.groupBoxAcousticVariasi.Location = new System.Drawing.Point(11, 192);
            this.groupBoxAcousticVariasi.Name = "groupBoxAcousticVariasi";
            this.groupBoxAcousticVariasi.Size = new System.Drawing.Size(426, 120);
            this.groupBoxAcousticVariasi.TabIndex = 5;
            this.groupBoxAcousticVariasi.TabStop = false;
            this.groupBoxAcousticVariasi.Text = "Variasi Akustik";
            // 
            // lblAcousticEventIntensity
            // 
            this.lblAcousticEventIntensity.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.lblAcousticEventIntensity.AutoSize = true;
            this.lblAcousticEventIntensity.Location = new System.Drawing.Point(298, 27);
            this.lblAcousticEventIntensity.Name = "lblAcousticEventIntensity";
            this.lblAcousticEventIntensity.Size = new System.Drawing.Size(92, 16);
            this.lblAcousticEventIntensity.TabIndex = 5;
            this.lblAcousticEventIntensity.Text = "Event Intensity";
            // 
            // lblAcousticSensitivity
            // 
            this.lblAcousticSensitivity.Anchor = System.Windows.Forms.AnchorStyles.Top;
            this.lblAcousticSensitivity.AutoSize = true;
            this.lblAcousticSensitivity.Location = new System.Drawing.Point(164, 27);
            this.lblAcousticSensitivity.Name = "lblAcousticSensitivity";
            this.lblAcousticSensitivity.Size = new System.Drawing.Size(75, 16);
            this.lblAcousticSensitivity.TabIndex = 4;
            this.lblAcousticSensitivity.Text = "Sensitivitas";
            // 
            // lblAcousticNoise
            // 
            this.lblAcousticNoise.AutoSize = true;
            this.lblAcousticNoise.Location = new System.Drawing.Point(6, 27);
            this.lblAcousticNoise.Name = "lblAcousticNoise";
            this.lblAcousticNoise.Size = new System.Drawing.Size(70, 16);
            this.lblAcousticNoise.TabIndex = 3;
            this.lblAcousticNoise.Text = "Bkg Noise";
            // 
            // sliderAcousticEventIntensity
            // 
            this.sliderAcousticEventIntensity.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.sliderAcousticEventIntensity.Location = new System.Drawing.Point(298, 55);
            this.sliderAcousticEventIntensity.Maximum = 100;
            this.sliderAcousticEventIntensity.Name = "sliderAcousticEventIntensity";
            this.sliderAcousticEventIntensity.Size = new System.Drawing.Size(122, 56);
            this.sliderAcousticEventIntensity.TabIndex = 2;
            this.sliderAcousticEventIntensity.TickFrequency = 10;
            // 
            // sliderAcousticSensitivity
            // 
            this.sliderAcousticSensitivity.Anchor = System.Windows.Forms.AnchorStyles.Top;
            this.sliderAcousticSensitivity.Location = new System.Drawing.Point(167, 55);
            this.sliderAcousticSensitivity.Maximum = 100;
            this.sliderAcousticSensitivity.Name = "sliderAcousticSensitivity";
            this.sliderAcousticSensitivity.Size = new System.Drawing.Size(125, 56);
            this.sliderAcousticSensitivity.TabIndex = 1;
            this.sliderAcousticSensitivity.TickFrequency = 10;
            this.sliderAcousticSensitivity.Value = 50;
            // 
            // sliderAcousticNoise
            // 
            this.sliderAcousticNoise.Location = new System.Drawing.Point(6, 55);
            this.sliderAcousticNoise.Maximum = 100;
            this.sliderAcousticNoise.Name = "sliderAcousticNoise";
            this.sliderAcousticNoise.Size = new System.Drawing.Size(155, 56);
            this.sliderAcousticNoise.TabIndex = 0;
            this.sliderAcousticNoise.TickFrequency = 10;
            this.sliderAcousticNoise.Value = 20;
            // 
            // dgvAcousticData
            // 
            this.dgvAcousticData.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.dgvAcousticData.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvAcousticData.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.dataGridViewTextBoxColumn1,
            this.dataGridViewTextBoxColumn2,
            this.dataGridViewTextBoxColumn3});
            this.dgvAcousticData.Location = new System.Drawing.Point(11, 318);
            this.dgvAcousticData.Name = "dgvAcousticData";
            this.dgvAcousticData.RowHeadersWidth = 51;
            this.dgvAcousticData.RowTemplate.Height = 24;
            this.dgvAcousticData.Size = new System.Drawing.Size(426, 509);
            this.dgvAcousticData.TabIndex = 4;
            // 
            // dataGridViewTextBoxColumn1
            // 
            this.dataGridViewTextBoxColumn1.HeaderText = "Time (ms)";
            this.dataGridViewTextBoxColumn1.MinimumWidth = 6;
            this.dataGridViewTextBoxColumn1.Name = "dataGridViewTextBoxColumn1";
            this.dataGridViewTextBoxColumn1.Width = 125;
            // 
            // dataGridViewTextBoxColumn2
            // 
            this.dataGridViewTextBoxColumn2.HeaderText = "Analog Output (V)";
            this.dataGridViewTextBoxColumn2.MinimumWidth = 6;
            this.dataGridViewTextBoxColumn2.Name = "dataGridViewTextBoxColumn2";
            this.dataGridViewTextBoxColumn2.Width = 125;
            // 
            // dataGridViewTextBoxColumn3
            // 
            this.dataGridViewTextBoxColumn3.HeaderText = "Unit";
            this.dataGridViewTextBoxColumn3.MinimumWidth = 6;
            this.dataGridViewTextBoxColumn3.Name = "dataGridViewTextBoxColumn3";
            this.dataGridViewTextBoxColumn3.Width = 50;
            // 
            // btnAcousticReset
            // 
            this.btnAcousticReset.BackColor = System.Drawing.Color.PeachPuff;
            this.btnAcousticReset.Location = new System.Drawing.Point(175, 22);
            this.btnAcousticReset.Name = "btnAcousticReset";
            this.btnAcousticReset.Size = new System.Drawing.Size(75, 23);
            this.btnAcousticReset.TabIndex = 3;
            this.btnAcousticReset.Text = "Reset";
            this.btnAcousticReset.UseVisualStyleBackColor = false;
            // 
            // btnAcousticStop
            // 
            this.btnAcousticStop.BackColor = System.Drawing.Color.LightPink;
            this.btnAcousticStop.Location = new System.Drawing.Point(92, 22);
            this.btnAcousticStop.Name = "btnAcousticStop";
            this.btnAcousticStop.Size = new System.Drawing.Size(75, 23);
            this.btnAcousticStop.TabIndex = 2;
            this.btnAcousticStop.Text = "Stop";
            this.btnAcousticStop.UseVisualStyleBackColor = false;
            // 
            // btnAcousticStart
            // 
            this.btnAcousticStart.BackColor = System.Drawing.Color.Honeydew;
            this.btnAcousticStart.Location = new System.Drawing.Point(11, 22);
            this.btnAcousticStart.Name = "btnAcousticStart";
            this.btnAcousticStart.Size = new System.Drawing.Size(75, 23);
            this.btnAcousticStart.TabIndex = 1;
            this.btnAcousticStart.Text = "Start";
            this.btnAcousticStart.UseVisualStyleBackColor = false;
            // 
            // chartAcousticTime
            // 
            chartArea43.Name = "ChartArea1";
            this.chartAcousticTime.ChartAreas.Add(chartArea43);
            legend43.Name = "Legend1";
            this.chartAcousticTime.Legends.Add(legend43);
            this.chartAcousticTime.Location = new System.Drawing.Point(467, 28);
            this.chartAcousticTime.Name = "chartAcousticTime";
            series43.ChartArea = "ChartArea1";
            series43.Legend = "Legend1";
            series43.Name = "Series1";
            this.chartAcousticTime.Series.Add(series43);
            this.chartAcousticTime.Size = new System.Drawing.Size(698, 431);
            this.chartAcousticTime.TabIndex = 9;
            this.chartAcousticTime.Text = "chartAcousticTime";
            this.chartAcousticTime.Visible = false;
            // 
            // lblAcousticFrequencyTitle
            // 
            this.lblAcousticFrequencyTitle.AutoSize = true;
            this.lblAcousticFrequencyTitle.Location = new System.Drawing.Point(1510, 9);
            this.lblAcousticFrequencyTitle.Name = "lblAcousticFrequencyTitle";
            this.lblAcousticFrequencyTitle.Size = new System.Drawing.Size(116, 16);
            this.lblAcousticFrequencyTitle.TabIndex = 14;
            this.lblAcousticFrequencyTitle.Text = "Domain Frekuensi";
            // 
            // lblAcousticTimeTitle
            // 
            this.lblAcousticTimeTitle.AutoSize = true;
            this.lblAcousticTimeTitle.Location = new System.Drawing.Point(740, 9);
            this.lblAcousticTimeTitle.Name = "lblAcousticTimeTitle";
            this.lblAcousticTimeTitle.Size = new System.Drawing.Size(95, 16);
            this.lblAcousticTimeTitle.TabIndex = 10;
            this.lblAcousticTimeTitle.Text = "Domain Waktu";
            // 
            // chartAcousticFrequency
            // 
            this.chartAcousticFrequency.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            chartArea44.Name = "ChartArea1";
            this.chartAcousticFrequency.ChartAreas.Add(chartArea44);
            legend44.Name = "Legend1";
            this.chartAcousticFrequency.Legends.Add(legend44);
            this.chartAcousticFrequency.Location = new System.Drawing.Point(1167, 28);
            this.chartAcousticFrequency.Name = "chartAcousticFrequency";
            series44.ChartArea = "ChartArea1";
            series44.Legend = "Legend1";
            series44.Name = "Series1";
            this.chartAcousticFrequency.Series.Add(series44);
            this.chartAcousticFrequency.Size = new System.Drawing.Size(743, 431);
            this.chartAcousticFrequency.TabIndex = 11;
            this.chartAcousticFrequency.Text = "chartAcousticFrequency";
            this.chartAcousticFrequency.Visible = false;
            // 
            // tabPageSistem
            // 
            this.tabPageSistem.Controls.Add(this.tabPageAcoustic);
            this.tabPageSistem.Controls.Add(this.tabPage1);
            this.tabPageSistem.Controls.Add(this.tabPageFlowRate);
            this.tabPageSistem.Controls.Add(this.tabPage4);
            this.tabPageSistem.Controls.Add(this.tabPage5);
            this.tabPageSistem.Controls.Add(this.tabPage2);
            this.tabPageSistem.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tabPageSistem.Location = new System.Drawing.Point(0, 0);
            this.tabPageSistem.Name = "tabPageSistem";
            this.tabPageSistem.SelectedIndex = 0;
            this.tabPageSistem.Size = new System.Drawing.Size(1924, 952);
            this.tabPageSistem.TabIndex = 0;
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1924, 952);
            this.Controls.Add(this.tabPageSistem);
            this.Name = "Form1";
            this.Text = "Nuclear Sensor Simulation";
            this.tabPage2.ResumeLayout(false);
            this.splitContainer1.Panel1.ResumeLayout(false);
            this.splitContainer1.Panel2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.splitContainer1)).EndInit();
            this.splitContainer1.ResumeLayout(false);
            this.groupBoxSistem.ResumeLayout(false);
            this.groupBoxSistem.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).EndInit();
            this.groupBoxMasterSlider.ResumeLayout(false);
            this.groupBoxMasterSlider.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.sliderSistemFluctuation)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.sliderSistemEvent)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.sliderSistemIGVF)).EndInit();
            this.panel_Z.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.chart_Z_Gabungan)).EndInit();
            this.panel_S.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.chart_S_Gabungan)).EndInit();
            this.panelDomainWaktu.ResumeLayout(false);
            this.panelDomainFrekuensi.ResumeLayout(false);
            this.tlpDomainFrekuensi.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.chartSistemFreq_Neutron)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.chartSistemFreq_Pressure)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.chartSistemFreq_FlowRate)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.chartSistemFreq_Vibrasi)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.chartSistemFreq_Akustik)).EndInit();
            this.tlpDomainWaktu.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.chartSistemWaktu_Neutron)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.chartSistemWaktu_Pressure)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.chartSistemWaktu_FlowRate)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.chartSistemWaktu_Vibrasi)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.chartSistemWaktu_Akustik)).EndInit();
            this.tabPage5.ResumeLayout(false);
            this.tabPage5.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.chartNeutronTime)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.chartNeutronFrequency)).EndInit();
            this.groupBoxNeutronFlux.ResumeLayout(false);
            this.groupBoxNeutronVariasi.ResumeLayout(false);
            this.groupBoxNeutronVariasi.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.sliderNeutronFluctuation)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.sliderNeutronSensorPosition)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.sliderNeutronPowerLevel)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvNeutronData)).EndInit();
            this.tabPage4.ResumeLayout(false);
            this.tabPage4.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.chartPressureTime)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.chartPressureFrequency)).EndInit();
            this.groupBoxPressure.ResumeLayout(false);
            this.groupBoxPressureVariasi.ResumeLayout(false);
            this.groupBoxPressureVariasi.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.sliderPressurePulsation)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.sliderPressureIGVF)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.sliderPressureBase)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvPressureData)).EndInit();
            this.tabPageFlowRate.ResumeLayout(false);
            this.tabPageFlowRate.PerformLayout();
            this.groupBoxFlowRate.ResumeLayout(false);
            this.groupBoxFlowRateVariasi.ResumeLayout(false);
            this.groupBoxFlowRateVariasi.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.sliderFlowRateInstability)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.sliderFlowRateIGVF)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.sliderFlowRateBase)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvFlowRateData)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.chartFlowRateTime)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.chartFlowRateFrequency)).EndInit();
            this.tabPage1.ResumeLayout(false);
            this.tabPage1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.chartFrequency)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.chartTime)).EndInit();
            this.groupBox1.ResumeLayout(false);
            this.groupBox2.ResumeLayout(false);
            this.groupBox2.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.sliderMisalignment)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.sliderRpm)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.sliderNoise)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvRawData)).EndInit();
            this.tabPageAcoustic.ResumeLayout(false);
            this.tabPageAcoustic.PerformLayout();
            this.groupBoxAcoustic.ResumeLayout(false);
            this.groupBoxAcousticVariasi.ResumeLayout(false);
            this.groupBoxAcousticVariasi.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.sliderAcousticEventIntensity)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.sliderAcousticSensitivity)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.sliderAcousticNoise)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvAcousticData)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.chartAcousticTime)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.chartAcousticFrequency)).EndInit();
            this.tabPageSistem.ResumeLayout(false);
            this.ResumeLayout(false);

        }




        #endregion

        private System.Windows.Forms.TabPage tabPage2;
        private System.Windows.Forms.SplitContainer splitContainer1;
        private System.Windows.Forms.GroupBox groupBoxSistem;
        private System.Windows.Forms.Label label11;
        private System.Windows.Forms.Label label10;
        private System.Windows.Forms.Label label8;
        private System.Windows.Forms.Label label7;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.PictureBox pictureBox1;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.RadioButton rbTampilZ;
        private System.Windows.Forms.RadioButton rbTampilS;
        private System.Windows.Forms.RadioButton rbTampilFrekuensi;
        private System.Windows.Forms.RadioButton rbTampilWaktu;
        private System.Windows.Forms.GroupBox groupBoxMasterSlider;
        private System.Windows.Forms.Label lblSistemFluctuation;
        private System.Windows.Forms.Label lblSistemEvent;
        private System.Windows.Forms.Label lblSistemIGVF;
        private System.Windows.Forms.TrackBar sliderSistemFluctuation;
        private System.Windows.Forms.TrackBar sliderSistemEvent;
        private System.Windows.Forms.TrackBar sliderSistemIGVF;
        private System.Windows.Forms.Button btnSistemReset;
        private System.Windows.Forms.Button btnSistemStop;
        private System.Windows.Forms.Button btnSistemStart;
        private System.Windows.Forms.Panel panel_Z;
        private System.Windows.Forms.DataVisualization.Charting.Chart chart_Z_Gabungan;
        private System.Windows.Forms.Panel panel_S;
        private System.Windows.Forms.DataVisualization.Charting.Chart chart_S_Gabungan;
        private System.Windows.Forms.Panel panelDomainWaktu;
        private System.Windows.Forms.Panel panelDomainFrekuensi;
        private System.Windows.Forms.TableLayoutPanel tlpDomainFrekuensi;
        private System.Windows.Forms.DataVisualization.Charting.Chart chartSistemFreq_Neutron;
        private System.Windows.Forms.DataVisualization.Charting.Chart chartSistemFreq_Pressure;
        private System.Windows.Forms.DataVisualization.Charting.Chart chartSistemFreq_FlowRate;
        private System.Windows.Forms.DataVisualization.Charting.Chart chartSistemFreq_Vibrasi;
        private System.Windows.Forms.DataVisualization.Charting.Chart chartSistemFreq_Akustik;
        private System.Windows.Forms.TableLayoutPanel tlpDomainWaktu;
        private System.Windows.Forms.DataVisualization.Charting.Chart chartSistemWaktu_Neutron;
        private System.Windows.Forms.DataVisualization.Charting.Chart chartSistemWaktu_Pressure;
        private System.Windows.Forms.DataVisualization.Charting.Chart chartSistemWaktu_FlowRate;
        private System.Windows.Forms.DataVisualization.Charting.Chart chartSistemWaktu_Vibrasi;
        private System.Windows.Forms.DataVisualization.Charting.Chart chartSistemWaktu_Akustik;
        private System.Windows.Forms.TabPage tabPage5;
        private System.Windows.Forms.DataVisualization.Charting.Chart chartNeutronTime;
        private System.Windows.Forms.Label lblNeutronFreqTitle;
        private System.Windows.Forms.DataVisualization.Charting.Chart chartNeutronFrequency;
        private System.Windows.Forms.Label lblNeutronTimeTitle;
        private System.Windows.Forms.GroupBox groupBoxNeutronFlux;
        private System.Windows.Forms.Label lblNeutronFormula;
        private System.Windows.Forms.GroupBox groupBoxNeutronVariasi;
        private System.Windows.Forms.Label lblNeutronFluctuation;
        private System.Windows.Forms.Label lblNeutronSensorPosition;
        private System.Windows.Forms.Label lblNeutronPowerLevel;
        private System.Windows.Forms.TrackBar sliderNeutronFluctuation;
        private System.Windows.Forms.TrackBar sliderNeutronSensorPosition;
        private System.Windows.Forms.TrackBar sliderNeutronPowerLevel;
        private System.Windows.Forms.DataGridView dgvNeutronData;
        private System.Windows.Forms.DataGridViewTextBoxColumn dataGridViewTextBoxColumn13;
        private System.Windows.Forms.DataGridViewTextBoxColumn dataGridViewTextBoxColumn14;
        private System.Windows.Forms.DataGridViewTextBoxColumn dataGridViewTextBoxColumn15;
        private System.Windows.Forms.Button btnNeutronReset;
        private System.Windows.Forms.Button btnNeutronStop;
        private System.Windows.Forms.Button btnNeutronStart;
        private System.Windows.Forms.TabPage tabPage4;
        private System.Windows.Forms.DataVisualization.Charting.Chart chartPressureTime;
        private System.Windows.Forms.Label lblPressureFreqTitle;
        private System.Windows.Forms.DataVisualization.Charting.Chart chartPressureFrequency;
        private System.Windows.Forms.Label lblPressureTimeTitle;
        private System.Windows.Forms.GroupBox groupBoxPressure;
        private System.Windows.Forms.Label lblPressureFormula;
        private System.Windows.Forms.GroupBox groupBoxPressureVariasi;
        private System.Windows.Forms.Label lblPressurePulsation;
        private System.Windows.Forms.Label lblPressureIGVF;
        private System.Windows.Forms.Label lblPressureBase;
        private System.Windows.Forms.TrackBar sliderPressurePulsation;
        private System.Windows.Forms.TrackBar sliderPressureIGVF;
        private System.Windows.Forms.TrackBar sliderPressureBase;
        private System.Windows.Forms.DataGridView dgvPressureData;
        private System.Windows.Forms.DataGridViewTextBoxColumn dataGridViewTextBoxColumn7;
        private System.Windows.Forms.DataGridViewTextBoxColumn dataGridViewTextBoxColumn8;
        private System.Windows.Forms.DataGridViewTextBoxColumn dataGridViewTextBoxColumn9;
        private System.Windows.Forms.Button btnPressureReset;
        private System.Windows.Forms.Button btnPressureStop;
        private System.Windows.Forms.Button btnPressureStart;
        private System.Windows.Forms.TabPage tabPageFlowRate;
        private System.Windows.Forms.GroupBox groupBoxFlowRate;
        private System.Windows.Forms.Label lblFlowRateFormula;
        private System.Windows.Forms.GroupBox groupBoxFlowRateVariasi;
        private System.Windows.Forms.Label lblFlowRateInstability;
        private System.Windows.Forms.Label lblFlowRateIGVF;
        private System.Windows.Forms.Label lblFlowRateBase;
        private System.Windows.Forms.TrackBar sliderFlowRateInstability;
        private System.Windows.Forms.TrackBar sliderFlowRateIGVF;
        private System.Windows.Forms.TrackBar sliderFlowRateBase;
        private System.Windows.Forms.DataGridView dgvFlowRateData;
        private System.Windows.Forms.DataGridViewTextBoxColumn dataGridViewTextBoxColumn4;
        private System.Windows.Forms.DataGridViewTextBoxColumn dataGridViewTextBoxColumn5;
        private System.Windows.Forms.DataGridViewTextBoxColumn dataGridViewTextBoxColumn6;
        private System.Windows.Forms.Button btnFlowRateReset;
        private System.Windows.Forms.Button btnFlowRateStop;
        private System.Windows.Forms.Button btnFlowRateStart;
        private System.Windows.Forms.DataVisualization.Charting.Chart chartFlowRateTime;
        private System.Windows.Forms.Label lblFlowRateFreqTitle;
        private System.Windows.Forms.DataVisualization.Charting.Chart chartFlowRateFrequency;
        private System.Windows.Forms.Label lblFlowRateTimeTitle;
        private System.Windows.Forms.TabPage tabPage1;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.DataVisualization.Charting.Chart chartFrequency;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.DataVisualization.Charting.Chart chartTime;
        private System.Windows.Forms.GroupBox groupBox1;
        private System.Windows.Forms.Label lblVibrationFormula;
        private System.Windows.Forms.GroupBox groupBox2;
        private System.Windows.Forms.Label lblMisalignment;
        private System.Windows.Forms.Label lblRpm;
        private System.Windows.Forms.Label lblNoise;
        private System.Windows.Forms.TrackBar sliderMisalignment;
        private System.Windows.Forms.TrackBar sliderRpm;
        private System.Windows.Forms.TrackBar sliderNoise;
        private System.Windows.Forms.DataGridView dgvRawData;
        private System.Windows.Forms.DataGridViewTextBoxColumn colTime;
        private System.Windows.Forms.DataGridViewTextBoxColumn colRawData;
        private System.Windows.Forms.DataGridViewTextBoxColumn colUnit;
        private System.Windows.Forms.Button btnReset;
        private System.Windows.Forms.Button btnStop;
        private System.Windows.Forms.Button btnStart;
        private System.Windows.Forms.TabPage tabPageAcoustic;
        private System.Windows.Forms.GroupBox groupBoxAcoustic;
        private System.Windows.Forms.Label lblAcousticFormula;
        private System.Windows.Forms.GroupBox groupBoxAcousticVariasi;
        private System.Windows.Forms.Label lblAcousticEventIntensity;
        private System.Windows.Forms.Label lblAcousticSensitivity;
        private System.Windows.Forms.Label lblAcousticNoise;
        private System.Windows.Forms.TrackBar sliderAcousticEventIntensity;
        private System.Windows.Forms.TrackBar sliderAcousticSensitivity;
        private System.Windows.Forms.TrackBar sliderAcousticNoise;
        private System.Windows.Forms.DataGridView dgvAcousticData;
        private System.Windows.Forms.DataGridViewTextBoxColumn dataGridViewTextBoxColumn1;
        private System.Windows.Forms.DataGridViewTextBoxColumn dataGridViewTextBoxColumn2;
        private System.Windows.Forms.DataGridViewTextBoxColumn dataGridViewTextBoxColumn3;
        private System.Windows.Forms.Button btnAcousticReset;
        private System.Windows.Forms.Button btnAcousticStop;
        private System.Windows.Forms.Button btnAcousticStart;
        private System.Windows.Forms.DataVisualization.Charting.Chart chartAcousticTime;
        private System.Windows.Forms.Label lblAcousticFrequencyTitle;
        private System.Windows.Forms.Label lblAcousticTimeTitle;
        private System.Windows.Forms.DataVisualization.Charting.Chart chartAcousticFrequency;
        private System.Windows.Forms.TabControl tabPageSistem;
        private System.Windows.Forms.Label label12;
        private System.Windows.Forms.Label lblSystemZFormulaGlobal;
        private System.Windows.Forms.Label lblSystemSFormulaGlobal;
    }
}