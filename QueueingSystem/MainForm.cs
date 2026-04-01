using System;
using System.Drawing;
using System.Windows.Forms;

namespace QueueingSystem
{
    public class MainForm : Form
    {
        // ── Palette ────────────────────────────────────────────────────────
        static readonly Color C_BG       = Color.FromArgb(245, 247, 250);
        static readonly Color C_PANEL    = Color.White;
        static readonly Color C_DARK     = Color.FromArgb(30, 41, 59);
        static readonly Color C_BLUE     = Color.FromArgb(37, 99, 235);
        static readonly Color C_GREEN    = Color.FromArgb(22, 163, 74);
        static readonly Color C_GREEN_LT = Color.FromArgb(220, 252, 231);
        static readonly Color C_RED      = Color.FromArgb(220, 38, 38);
        static readonly Color C_RED_LT   = Color.FromArgb(254, 226, 226);
        static readonly Color C_GRAY     = Color.FromArgb(100, 116, 139);
        static readonly Color C_BORDER   = Color.FromArgb(200, 210, 220);
        static readonly Color C_HEADER   = Color.FromArgb(15, 23, 42);

        // ── Input controls ─────────────────────────────────────────────────
        private RadioButton rbMM1 = null!, rbMG1 = null!, rbGG1 = null!;
        private TextBox txtLambda = null!, txtMeanService = null!;

        // Service distribution
        private Panel    pnlServiceDist = null!;
        private ComboBox cboServiceDist = null!;
        private Panel    pnlSvcNormal = null!, pnlSvcUniform = null!, pnlSvcGamma = null!;
        private TextBox  txtSvcStdDev = null!, txtSvcLower = null!, txtSvcUpper = null!, txtSvcShape = null!;

        // Arrival distribution (G/G/1)
        private Panel    pnlArrivalDist = null!;
        private ComboBox cboArrivalDist = null!;
        private Panel    pnlArrNormal = null!, pnlArrUniform = null!, pnlArrGamma = null!;
        private TextBox  txtArrStdDev = null!, txtArrLower = null!, txtArrUpper = null!, txtArrShape = null!;

        private Button btnCalculate = null!, btnClear = null!;
        private Panel  pnlScroll = null!;

        // Results
        private Panel  pnlBanner = null!;
        private Label  lblBanner = null!;
        private Label[] lblResults = null!;

        // Simulator
        private TextBox     txtCusts = null!, txtSeed = null!;
        private RichTextBox rtbLog = null!;
        private Label[]     lblSim = null!;

        // ── Constructor ────────────────────────────────────────────────────
        public MainForm()
        {
            this.Text           = "Queueing System Analyzer";
            this.Size           = new Size(1080, 740);
            this.MinimumSize    = new Size(960, 660);
            this.BackColor      = C_BG;
            this.StartPosition  = FormStartPosition.CenterScreen;
            this.Font           = new Font("Segoe UI", 9f);
            this.DoubleBuffered = true;

            try { BuildUI(); }
            catch (Exception ex)
            {
                MessageBox.Show("UI Error: " + ex.Message + "\n\n" + ex.StackTrace,
                    "Startup Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // ══════════════════════════════════════════════════════════════════
        //  BUILD UI
        // ══════════════════════════════════════════════════════════════════
        private void BuildUI()
        {
            // Header
            var header = new Panel { Dock = DockStyle.Top, Height = 56, BackColor = C_HEADER };
            var lblTitle = new Label
            {
                Text = "  Queueing System Analyzer",
                ForeColor = Color.White,
                Font = new Font("Segoe UI", 13f, FontStyle.Bold),
                Dock = DockStyle.Fill,
                TextAlign = ContentAlignment.MiddleLeft
            };
            var lblSub = new Label
            {
                Text = "M/M/1  ·  M/G/1  ·  G/G/1  ·  Single Server   ",
                ForeColor = Color.FromArgb(148, 163, 184),
                Font = new Font("Segoe UI", 9f),
                Dock = DockStyle.Right,
                Width = 340,
                TextAlign = ContentAlignment.MiddleRight
            };
            header.Controls.Add(lblTitle);
            header.Controls.Add(lblSub);
            this.Controls.Add(header);

            // TabControl
            var tabs = new TabControl
            {
                Dock = DockStyle.Fill,
                Font = new Font("Segoe UI", 10f)
            };
            var pgQueue = new TabPage("  Queuing System  ") { BackColor = C_BG };
            var pgSim   = new TabPage("  Simulator  ")       { BackColor = C_BG };
            tabs.TabPages.Add(pgQueue);
            tabs.TabPages.Add(pgSim);

            BuildQueueTab(pgQueue);
            BuildSimTab(pgSim);

            this.Controls.Add(tabs);
            tabs.BringToFront();
        }

        // ══════════════════════════════════════════════════════════════════
        //  QUEUING SYSTEM TAB
        // ══════════════════════════════════════════════════════════════════
        private void BuildQueueTab(TabPage page)
        {
            var split = new SplitContainer
            {
                Dock        = DockStyle.Fill,
                BorderStyle = BorderStyle.None,
                BackColor   = C_BG
            };
            page.Controls.Add(split);

            // Defer splitter distance until the control is sized
            split.SplitterMoved += (s, e) => { };
            page.VisibleChanged  += (s, e) =>
            {
                if (page.Visible && split.Width > 600)
                    try { split.SplitterDistance = 430; } catch { }
            };

            BuildInputPanel(split.Panel1);
            BuildResultsPanel(split.Panel2);
        }

        // ── Input panel ───────────────────────────────────────────────────
        private void BuildInputPanel(SplitterPanel panel)
        {
            pnlScroll = new Panel
            {
                Dock       = DockStyle.Fill,
                AutoScroll = true,
                BackColor  = C_BG
            };
            panel.Controls.Add(pnlScroll);

            int W = 390, x = 14, y = 14;

            // Section title
            var t = Label(x, y, "Queue Configuration",
                new Font("Segoe UI", 12f, FontStyle.Bold), C_HEADER);
            pnlScroll.Controls.Add(t); y += 36;

            // ── Model card ───────────────────────────────────────────────
            var cModel = Card(x, y, W, 108); pnlScroll.Controls.Add(cModel);
            CardTitle(cModel, "Select Queue Model");
            rbMM1 = Radio("M/M/1", 14, 38, cModel);
            rbMG1 = Radio("M/G/1", 116, 38, cModel);
            rbGG1 = Radio("G/G/1", 218, 38, cModel);
            rbMM1.Checked = true;
            cModel.Controls.Add(Label(14, 72,
                "M = Markovian (Exponential)   ·   G = General Distribution",
                new Font("Segoe UI", 7.5f, FontStyle.Italic), C_GRAY));
            rbMM1.CheckedChanged += OnModelChanged;
            rbMG1.CheckedChanged += OnModelChanged;
            rbGG1.CheckedChanged += OnModelChanged;
            y += cModel.Height + 10;

            // ── Params card ───────────────────────────────────────────────
            var cParams = Card(x, y, W, 152); pnlScroll.Controls.Add(cParams);
            CardTitle(cParams, "Input Parameters  (Mean-wise)");

            // λ row
            Row(cParams, "Arrival Rate  (λ):", 14, 42, out txtLambda, "customers / time unit");

            // μ row  — user enters service RATE directly (μ), avoids 1/x confusion
            Row(cParams, "Service Rate  (μ):", 14, 85, out txtMeanService, "customers / time unit");

            // Live ρ preview
            var lblRhoPreview = new Label
            {
                Text      = "  ρ = λ / μ = ?   (fill both fields above)",
                ForeColor = C_GRAY,
                Font      = new Font("Segoe UI", 8.5f, FontStyle.Bold),
                Location  = new Point(14, 118),
                AutoSize  = true
            };
            cParams.Controls.Add(lblRhoPreview);

            void UpdateRho(object? s, EventArgs e)
            {
                bool okL = double.TryParse(txtLambda.Text.Trim(),     out double lv) && lv > 0;
                bool okM = double.TryParse(txtMeanService.Text.Trim(), out double mv) && mv > 0;
                if (okL && okM)
                {
                    double rho = lv / mv;
                    lblRhoPreview.Text      = $"  ρ = {lv}/{mv} = {rho:F4}  →  " +
                                              (rho < 1 ? "Stable ✓" : "UNSTABLE  (need μ > λ)");
                    lblRhoPreview.ForeColor = rho < 1 ? C_GREEN : C_RED;
                }
                else
                {
                    lblRhoPreview.Text      = "  ρ = λ / μ = ?   (fill both fields above)";
                    lblRhoPreview.ForeColor = C_GRAY;
                }
            }
            txtMeanService.TextChanged += UpdateRho;
            txtLambda.TextChanged      += UpdateRho;

            y += cParams.Height + 10;


            // ── Service distribution (hidden) ─────────────────────────────
            pnlServiceDist = Card(x, y, W, 120); pnlScroll.Controls.Add(pnlServiceDist);
            pnlServiceDist.Visible = false;
            BuildDistCard(pnlServiceDist, "Service Time Distribution",
                out cboServiceDist,
                out pnlSvcNormal,  out txtSvcStdDev,
                out pnlSvcUniform, out txtSvcLower, out txtSvcUpper,
                out pnlSvcGamma,   out txtSvcShape);
            cboServiceDist.SelectedIndexChanged += (s, e) =>
                DistSwitch(cboServiceDist, pnlSvcNormal, pnlSvcUniform, pnlSvcGamma);

            // ── Arrival distribution (hidden) ─────────────────────────────
            pnlArrivalDist = Card(x, y, W, 120); pnlScroll.Controls.Add(pnlArrivalDist);
            pnlArrivalDist.Visible = false;
            BuildDistCard(pnlArrivalDist, "Inter-Arrival Time Distribution",
                out cboArrivalDist,
                out pnlArrNormal,  out txtArrStdDev,
                out pnlArrUniform, out txtArrLower, out txtArrUpper,
                out pnlArrGamma,   out txtArrShape);
            cboArrivalDist.SelectedIndexChanged += (s, e) =>
                DistSwitch(cboArrivalDist, pnlArrNormal, pnlArrUniform, pnlArrGamma);

            // ── Buttons ── explicit Location set; Reflow() will reposition when distributions show/hide
            btnCalculate = new Button
            {
                Text      = "Calculate Performance Measures",
                Font      = new Font("Segoe UI", 10f, FontStyle.Bold),
                BackColor = C_BLUE,
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Location  = new Point(x, y),
                Size      = new Size(W, 44),
                Cursor    = Cursors.Hand
            };
            btnCalculate.FlatAppearance.BorderSize = 0;
            btnCalculate.Click += OnCalculate;
            pnlScroll.Controls.Add(btnCalculate);
            y += 44 + 8;

            btnClear = new Button
            {
                Text      = "Clear All",
                Font      = new Font("Segoe UI", 9f),
                BackColor = Color.FromArgb(241, 245, 249),
                ForeColor = C_DARK,
                FlatStyle = FlatStyle.Flat,
                Location  = new Point(x, y),
                Size      = new Size(W, 32),
                Cursor    = Cursors.Hand
            };
            btnClear.FlatAppearance.BorderSize  = 1;
            btnClear.FlatAppearance.BorderColor = C_BORDER;
            btnClear.Click += OnClear;
            pnlScroll.Controls.Add(btnClear);

            Reflow();
        }

        // ── Results panel ─────────────────────────────────────────────────
        private void BuildResultsPanel(SplitterPanel panel)
        {
            panel.BackColor = C_BG;
            var pad = new Panel { Dock = DockStyle.Fill, Padding = new Padding(14), BackColor = C_BG };
            panel.Controls.Add(pad);

            pad.Controls.Add(Label(0, 0, "Performance Measures",
                new Font("Segoe UI", 12f, FontStyle.Bold), C_HEADER));

            // Banner
            pnlBanner = new Panel
            {
                Location    = new Point(0, 34),
                Height      = 50,
                BackColor   = Color.FromArgb(241, 245, 249),
                BorderStyle = BorderStyle.FixedSingle,
                Anchor      = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right
            };
            lblBanner = new Label
            {
                Text      = "Enter parameters and click Calculate.",
                ForeColor = C_GRAY,
                Font      = new Font("Segoe UI", 9.5f),
                Dock      = DockStyle.Fill,
                TextAlign = ContentAlignment.MiddleCenter
            };
            pnlBanner.Controls.Add(lblBanner);
            pad.Controls.Add(pnlBanner);
            pad.Resize += (s, e) => pnlBanner.Width = Math.Max(1, pad.Width - 28);
            pnlBanner.Width = Math.Max(1, pad.Width - 28);

            // Results card
            var card = Card(0, 94, 100, 100);
            card.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right | AnchorStyles.Bottom;
            pad.Controls.Add(card);
            pad.Resize += (s, e) =>
            {
                card.Width  = Math.Max(1, pad.Width - 28);
                card.Height = Math.Max(1, pad.Height - 104);
            };
            card.Width  = Math.Max(1, pad.Width - 28);
            card.Height = Math.Max(1, pad.Height - 104);

            CardTitle(card, "Calculated Values");

            string[] names =
            {
                "Traffic Intensity  (ρ = λ / μ)",
                "Prob. System Empty  (P₀)",
                "Avg Customers in Queue  (Lq)",
                "Avg Customers in System  (L)",
                "Avg Waiting Time in Queue  (Wq)",
                "Avg Time in System  (W)",
                "Arrival Rate  (λ)",
                "Service Rate  (μ = 1 / E[S])",
                "Formula Used"
            };
            lblResults = new Label[names.Length];

            int ry = 38;
            for (int i = 0; i < names.Length; i++)
            {
                int  idx    = i; // capture for lambda
                var  row    = new Panel
                {
                    Location    = new Point(0, ry),
                    Height      = 34,
                    BackColor   = i % 2 == 0 ? Color.FromArgb(248, 250, 252) : Color.White,
                    Anchor      = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right
                };
                card.Resize += (s, e) => row.Width = Math.Max(1, ((Panel)s!).Width);
                row.Width    = Math.Max(1, card.Width);

                var lName = new Label
                {
                    Text      = names[i],
                    ForeColor = C_DARK,
                    Font      = new Font("Segoe UI", 8.5f),
                    Location  = new Point(12, 0),
                    Width     = 255,
                    Height    = 34,
                    TextAlign = ContentAlignment.MiddleLeft
                };

                lblResults[i] = new Label
                {
                    Text      = "—",
                    ForeColor = C_GRAY,
                    Font      = new Font("Segoe UI", 9f, FontStyle.Bold),
                    Location  = new Point(268, 0),
                    Height    = 34,
                    TextAlign = ContentAlignment.MiddleLeft,
                    Anchor    = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right
                };
                row.Resize += (s, e) =>
                {
                    int w = Math.Max(1, ((Panel)s!).Width - 274);
                    lblResults[idx].Width = w;
                };
                lblResults[i].Width = Math.Max(1, row.Width - 274);

                row.Controls.Add(lName);
                row.Controls.Add(lblResults[i]);
                card.Controls.Add(row);

                // Separator
                var sep = new Panel
                {
                    Location    = new Point(0, ry + 33),
                    Height      = 1,
                    BackColor   = C_BORDER,
                    Anchor      = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right
                };
                card.Resize += (s, e) => sep.Width = Math.Max(1, ((Panel)s!).Width);
                sep.Width    = Math.Max(1, card.Width);
                card.Controls.Add(sep);

                ry += 35;
            }
        }

        // ══════════════════════════════════════════════════════════════════
        //  SIMULATOR TAB
        // ══════════════════════════════════════════════════════════════════
        private void BuildSimTab(TabPage page)
        {
            var split = new SplitContainer
            {
                Dock        = DockStyle.Fill,
                BorderStyle = BorderStyle.None,
                BackColor   = C_BG
            };
            page.Controls.Add(split);

            page.VisibleChanged += (s, e) =>
            {
                if (page.Visible && split.Width > 600)
                    try { split.SplitterDistance = 340; } catch { }
            };

            // ── Left: settings ────────────────────────────────────────────
            var left = new Panel { Dock = DockStyle.Fill, Padding = new Padding(14), BackColor = C_BG };
            split.Panel1.Controls.Add(left);

            left.Controls.Add(Label(0, 0, "Simulation Settings",
                new Font("Segoe UI", 12f, FontStyle.Bold), C_HEADER));

            var cSet = Card(0, 36, 290, 165);
            cSet.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            left.Controls.Add(cSet);
            left.Resize += (s, e) => cSet.Width = Math.Max(1, left.Width - 28);
            cSet.Width   = Math.Max(1, left.Width - 28);

            CardTitle(cSet, "Monte Carlo Parameters");
            Row(cSet, "No. of Customers:", 14, 42, out txtCusts, "10 – 100 000");
            Row(cSet, "Random Seed:", 14, 82, out txtSeed, "0 = random");
            txtCusts.Text = "500";
            txtSeed.Text  = "0";
            cSet.Controls.Add(Label(14, 122,
                "Uses model & parameters from Queuing System tab.",
                new Font("Segoe UI", 8f, FontStyle.Italic), C_BLUE));

            var btnRun = new Button
            {
                Text      = "Run Simulation",
                Font      = new Font("Segoe UI", 10f, FontStyle.Bold),
                BackColor = Color.FromArgb(16, 185, 129),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Location  = new Point(0, cSet.Bottom + 10),
                Height    = 44,
                Cursor    = Cursors.Hand,
                Anchor    = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right
            };
            btnRun.FlatAppearance.BorderSize = 0;
            btnRun.Click += OnRunSim;
            left.Controls.Add(btnRun);
            left.Resize += (s, e) => { btnRun.Width = Math.Max(1, left.Width - 28); btnRun.Top = cSet.Bottom + 10; };
            btnRun.Width = Math.Max(1, left.Width - 28);

            var cSum = Card(0, btnRun.Bottom + 10, 290, 200);
            cSum.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            left.Controls.Add(cSum);
            left.Resize += (s, e) => { cSum.Width = Math.Max(1, left.Width - 28); cSum.Top = btnRun.Bottom + 10; };

            CardTitle(cSum, "Simulation Summary");
            string[] sn = { "Simulated ρ", "Simulated Lq", "Simulated L", "Simulated Wq", "Simulated W" };
            lblSim = new Label[sn.Length];
            int sv = 42;
            for (int i = 0; i < sn.Length; i++)
            {
                cSum.Controls.Add(Label(14, sv, sn[i] + ":",
                    new Font("Segoe UI", 9f), C_DARK));
                lblSim[i] = new Label
                {
                    Text = "—", ForeColor = C_BLUE,
                    Font = new Font("Segoe UI", 9f, FontStyle.Bold),
                    Location = new Point(140, sv), AutoSize = true
                };
                cSum.Controls.Add(lblSim[i]);
                sv += 30;
            }

            // ── Right: log ────────────────────────────────────────────────
            var right = new Panel { Dock = DockStyle.Fill, Padding = new Padding(14), BackColor = C_BG };
            split.Panel2.Controls.Add(right);

            right.Controls.Add(Label(0, 0, "Simulation Event Log",
                new Font("Segoe UI", 12f, FontStyle.Bold), C_HEADER));

            var cLog = Card(0, 36, 100, 100);
            cLog.Dock = DockStyle.Fill;
            right.Controls.Add(cLog);
            CardTitle(cLog, "First 50 customers  |  Arrival · SvcStart · SvcEnd · Wq · W");

            rtbLog = new RichTextBox
            {
                Location    = new Point(10, 38),
                ReadOnly    = true,
                BackColor   = Color.FromArgb(15, 23, 42),
                ForeColor   = Color.FromArgb(200, 220, 240),
                Font        = new Font("Consolas", 8.5f),
                BorderStyle = BorderStyle.None,
                ScrollBars  = RichTextBoxScrollBars.Vertical,
                Text        = "Run a simulation to see the event log.",
                Anchor      = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right | AnchorStyles.Bottom
            };
            cLog.Controls.Add(rtbLog);
            cLog.Resize += (s, e) =>
            {
                rtbLog.Width  = Math.Max(1, cLog.Width - 20);
                rtbLog.Height = Math.Max(1, cLog.Height - 50);
            };
        }

        // ══════════════════════════════════════════════════════════════════
        //  DISTRIBUTION CARD
        // ══════════════════════════════════════════════════════════════════
        private void BuildDistCard(Panel card, string title,
            out ComboBox cbo,
            out Panel pN, out TextBox tStd,
            out Panel pU, out TextBox tLow, out TextBox tHigh,
            out Panel pG, out TextBox tShape)
        {
            CardTitle(card, title);
            card.Controls.Add(Label(14, 40, "Distribution:", new Font("Segoe UI", 9f), C_DARK));

            cbo = new ComboBox
            {
                Location      = new Point(120, 37),
                Width         = 220,
                DropDownStyle = ComboBoxStyle.DropDownList,
                Font          = new Font("Segoe UI", 9f)
            };
            cbo.Items.AddRange(new object[]
                { "Normal Distribution", "Uniform Distribution", "Gamma Distribution" });
            cbo.SelectedIndex = 0;
            card.Controls.Add(cbo);

            int py = 75;

            pN = new Panel { Location = new Point(14, py), Width = 350, Height = 30, BackColor = Color.Transparent };
            pN.Controls.Add(Label(0, 4, "Std Deviation (σ):", new Font("Segoe UI", 9f), C_DARK));
            tStd = Textbox(140, 2, 110, pN);
            card.Controls.Add(pN);

            pU = new Panel { Location = new Point(14, py), Width = 350, Height = 30, BackColor = Color.Transparent, Visible = false };
            pU.Controls.Add(Label(0, 4, "Lower (a):", new Font("Segoe UI", 9f), C_DARK));
            tLow = Textbox(80, 2, 60, pU);
            pU.Controls.Add(Label(150, 4, "Upper (b):", new Font("Segoe UI", 9f), C_DARK));
            tHigh = Textbox(225, 2, 60, pU);
            card.Controls.Add(pU);

            pG = new Panel { Location = new Point(14, py), Width = 350, Height = 30, BackColor = Color.Transparent, Visible = false };
            pG.Controls.Add(Label(0, 4, "Shape (k):", new Font("Segoe UI", 9f), C_DARK));
            tShape = Textbox(80, 2, 80, pG);
            pG.Controls.Add(Label(170, 5, "(scale = mean / k)", new Font("Segoe UI", 7.5f, FontStyle.Italic), C_GRAY));
            card.Controls.Add(pG);

            card.Height = py + 40;
        }

        // ══════════════════════════════════════════════════════════════════
        //  REFLOW
        // ══════════════════════════════════════════════════════════════════
        private void Reflow()
        {
            if (pnlScroll == null) return;
            const int LX = 14;   // fixed left margin for all controls

            // Find the bottom of the always-visible static controls
            int y = 0;
            foreach (Control c in pnlScroll.Controls)
            {
                if (c == pnlServiceDist || c == pnlArrivalDist ||
                    c == btnCalculate    || c == btnClear) continue;
                if (c.Visible) y = Math.Max(y, c.Bottom);
            }
            y += 10;

            // Reposition dynamic distribution cards
            if (pnlServiceDist.Visible) { pnlServiceDist.Location = new Point(LX, y); y += pnlServiceDist.Height + 10; }
            if (pnlArrivalDist.Visible) { pnlArrivalDist.Location = new Point(LX, y); y += pnlArrivalDist.Height + 10; }

            // Reposition buttons (both X and Y)
            if (btnCalculate != null) { btnCalculate.Location = new Point(LX, y); y += btnCalculate.Height + 8; }
            if (btnClear     != null) { btnClear.Location     = new Point(LX, y); }
        }

        // ══════════════════════════════════════════════════════════════════
        //  EVENT HANDLERS
        // ══════════════════════════════════════════════════════════════════
        private void OnModelChanged(object? sender, EventArgs e)
        {
            if (pnlServiceDist == null) return;
            pnlServiceDist.Visible = rbMG1.Checked || rbGG1.Checked;
            pnlArrivalDist.Visible = rbGG1.Checked;
            Reflow();
            ClearResults();
        }

        private static void DistSwitch(ComboBox cbo, Panel pN, Panel pU, Panel pG)
        {
            pN.Visible = cbo.SelectedIndex == 0;
            pU.Visible = cbo.SelectedIndex == 1;
            pG.Visible = cbo.SelectedIndex == 2;
        }

        private void OnCalculate(object? sender, EventArgs e)
        {
            try
            {
                if (!double.TryParse(txtLambda.Text.Trim(), out double lambda) || lambda <= 0)
                { Warn("Arrival Rate (λ) must be a positive number."); return; }
                if (!double.TryParse(txtMeanService.Text.Trim(), out double mu) || mu <= 0)
                { Warn("Service Rate (μ) must be a positive number."); return; }

                double meanSvc = 1.0 / mu;   // mean service time = 1/μ
                PerformanceMeasures pm;

                if (rbMM1.Checked)
                {
                    pm = QueueCalculator.CalculateMM1(lambda, mu);
                }
                else if (rbMG1.Checked)
                {
                    var sp = ReadDist(cboServiceDist, pnlSvcNormal, txtSvcStdDev,
                        pnlSvcUniform, txtSvcLower, txtSvcUpper, pnlSvcGamma, txtSvcShape, meanSvc, "Service");
                    if (sp == null) return;
                    pm = QueueCalculator.CalculateMG1(lambda, mu, sp);
                }
                else
                {
                    double meanArr = 1.0 / lambda;
                    var sp = ReadDist(cboServiceDist, pnlSvcNormal, txtSvcStdDev,
                        pnlSvcUniform, txtSvcLower, txtSvcUpper, pnlSvcGamma, txtSvcShape, meanSvc, "Service");
                    if (sp == null) return;
                    var ap = ReadDist(cboArrivalDist, pnlArrNormal, txtArrStdDev,
                        pnlArrUniform, txtArrLower, txtArrUpper, pnlArrGamma, txtArrShape, meanArr, "Inter-Arrival");
                    if (ap == null) return;
                    pm = QueueCalculator.CalculateGG1(lambda, mu, ap, sp);
                }

                ShowResults(pm);
            }
            catch (Exception ex) { Warn("Calculation error: " + ex.Message); }
        }

        private void OnClear(object? sender, EventArgs e)
        {
            foreach (var tb in new[] { txtLambda, txtMeanService,
                txtSvcStdDev, txtSvcLower, txtSvcUpper, txtSvcShape,
                txtArrStdDev, txtArrLower, txtArrUpper, txtArrShape })
                if (tb != null) tb.Text = "";
            ClearResults();
        }

        private void OnRunSim(object? sender, EventArgs e)
        {
            try
            {
                if (!double.TryParse(txtLambda.Text.Trim(), out double lambda) || lambda <= 0)
                { Warn("Set Arrival Rate (λ) in the Queuing System tab first."); return; }
                if (!double.TryParse(txtMeanService.Text.Trim(), out double mu) || mu <= 0)
                { Warn("Set Service Rate (μ) in the Queuing System tab first."); return; }
                if (!int.TryParse(txtCusts.Text.Trim(), out int n) || n < 10 || n > 100000)
                { Warn("Number of customers must be between 10 and 100,000."); return; }

                int    seed = int.TryParse(txtSeed.Text.Trim(), out int s) && s > 0 ? s : Environment.TickCount;
                double meanSvc = 1.0 / mu;   // mean service time = 1/μ

                DistributionParameters svcDp;
                DistributionParameters? arrDp = null;

                if (rbMM1.Checked)
                {
                    // Exponential: use Normal with stddev = mean (just needs a dummy; sim uses Exponential path)
                    svcDp = new DistributionParameters { Type = DistributionType.Normal, Mean = meanSvc, StdDev = meanSvc };
                }
                else if (rbMG1.Checked)
                {
                    var sp = ReadDist(cboServiceDist, pnlSvcNormal, txtSvcStdDev,
                        pnlSvcUniform, txtSvcLower, txtSvcUpper, pnlSvcGamma, txtSvcShape, meanSvc, "Service");
                    if (sp == null) return;
                    svcDp = sp;
                }
                else
                {
                    double meanArr = 1.0 / lambda;
                    var sp = ReadDist(cboServiceDist, pnlSvcNormal, txtSvcStdDev,
                        pnlSvcUniform, txtSvcLower, txtSvcUpper, pnlSvcGamma, txtSvcShape, meanSvc, "Service");
                    if (sp == null) return;
                    svcDp = sp;
                    arrDp = ReadDist(cboArrivalDist, pnlArrNormal, txtArrStdDev,
                        pnlArrUniform, txtArrLower, txtArrUpper, pnlArrGamma, txtArrShape, meanArr, "Inter-Arrival");
                    if (arrDp == null) return;
                }

                RunSim(lambda, mu, svcDp, arrDp, n, seed);
            }
            catch (Exception ex) { Warn("Simulation error: " + ex.Message); }
        }

        // ══════════════════════════════════════════════════════════════════
        //  SIMULATION ENGINE
        // ══════════════════════════════════════════════════════════════════
        private void RunSim(double lambda, double mu,
            DistributionParameters svcDp, DistributionParameters? arrDp, int n, int seed)
        {
            var rng = new Random(seed);
            var sb  = new System.Text.StringBuilder();
            sb.AppendLine($"{"#",-5} {"Arrival",10} {"SvcStart",10} {"SvcEnd",10} {"Wq",10} {"W",10}");
            sb.AppendLine(new string('─', 60));

            double clock = 0, serverFree = 0;
            double totWq = 0, totW = 0, totBusy = 0, endT = 0;

            for (int i = 1; i <= n; i++)
            {
                double inter = (arrDp == null)
                    ? RandomGenerators.Exponential(rng, lambda)
                    : RandomGenerators.Sample(rng, arrDp);
                clock += Math.Max(0.0001, inter);

                double svcStart = Math.Max(clock, serverFree);
                double svcTime  = rbMM1.Checked
                    ? RandomGenerators.Exponential(rng, mu)
                    : RandomGenerators.Sample(rng, svcDp);
                svcTime = Math.Max(0.0001, svcTime);

                double svcEnd = svcStart + svcTime;
                double wq     = svcStart - clock;
                double w      = svcEnd   - clock;

                serverFree = svcEnd;
                totWq     += wq;
                totW      += w;
                totBusy   += svcTime;
                endT       = svcEnd;

                if (i <= 50)
                    sb.AppendLine($"{i,-5} {clock,10:F4} {svcStart,10:F4} {svcEnd,10:F4} {wq,10:F4} {w,10:F4}");
            }

            double simLam = n / endT;
            double simRho = totBusy / endT;
            double simWq  = totWq / n;
            double simW   = totW  / n;

            rtbLog.Text = sb.ToString();
            lblSim[0].Text = $"{simRho:F4}";
            lblSim[1].Text = $"{simLam * simWq:F4}  customers";
            lblSim[2].Text = $"{simLam * simW:F4}  customers";
            lblSim[3].Text = $"{simWq:F4}  time units";
            lblSim[4].Text = $"{simW:F4}  time units";
            foreach (var l in lblSim) l.ForeColor = C_BLUE;
        }

        // ══════════════════════════════════════════════════════════════════
        //  RESULTS DISPLAY
        // ══════════════════════════════════════════════════════════════════
        private void ShowResults(PerformanceMeasures pm)
        {
            if (!pm.IsStable)
            {
                pnlBanner.BackColor = C_RED_LT;
                lblBanner.ForeColor = C_RED;
                lblBanner.Font      = new Font("Segoe UI", 10f, FontStyle.Bold);
                lblBanner.Text      = "⚠  QUEUE IS UNSTABLE  —  " + pm.StabilityMessage;
                foreach (var l in lblResults) { l.Text = "—"; l.ForeColor = C_GRAY; }
                // Still show ρ so user can see how far over the limit they are
                lblResults[0].Text      = pm.Rho.ToString("F4")  + "  (must be < 1 for stability)";
                lblResults[0].ForeColor = C_RED;
                return;
            }

            pnlBanner.BackColor = C_GREEN_LT;
            lblBanner.ForeColor = C_GREEN;
            lblBanner.Font      = new Font("Segoe UI", 10f, FontStyle.Bold);
            lblBanner.Text      = "✓  QUEUE IS STABLE  —  " + pm.StabilityMessage;

            string[] vals =
            {
                $"{pm.Rho:F4}",
                $"{pm.P0:F4}  ({pm.P0 * 100:F2}%)",
                $"{pm.Lq:F4}  customers",
                $"{pm.L:F4}  customers",
                $"{pm.Wq:F4}  time units",
                $"{pm.W:F4}  time units",
                $"{pm.Lambda:F4}  cust / time unit",
                $"{pm.Mu:F4}  cust / time unit",
                pm.FormulaUsed
            };

            for (int i = 0; i < lblResults.Length; i++)
            {
                lblResults[i].Text      = vals[i];
                lblResults[i].ForeColor = i == 0 && pm.Rho > 0.85 ? Color.FromArgb(180, 83, 9) : C_DARK;
                lblResults[i].Font      = new Font("Segoe UI", i == 8 ? 8.5f : 9f, FontStyle.Bold);
            }
        }

        private void ClearResults()
        {
            if (pnlBanner == null || lblBanner == null || lblResults == null) return;
            pnlBanner.BackColor = Color.FromArgb(241, 245, 249);
            lblBanner.ForeColor = C_GRAY;
            lblBanner.Font      = new Font("Segoe UI", 9.5f);
            lblBanner.Text      = "Enter parameters and click Calculate.";
            foreach (var l in lblResults) { l.Text = "—"; l.ForeColor = C_GRAY; }
        }

        // ══════════════════════════════════════════════════════════════════
        //  PARSE DISTRIBUTION
        // ══════════════════════════════════════════════════════════════════
        private DistributionParameters? ReadDist(
            ComboBox cbo,
            Panel pN, TextBox tStd,
            Panel pU, TextBox tLow, TextBox tHigh,
            Panel pG, TextBox tShape,
            double mean, string lbl)
        {
            var dp = new DistributionParameters { Mean = mean };

            if (cbo.SelectedIndex == 0)
            {
                dp.Type = DistributionType.Normal;
                if (!double.TryParse(tStd.Text.Trim(), out double sd) || sd <= 0)
                { Warn($"{lbl}: Std Deviation must be a positive number."); return null; }
                dp.StdDev = sd;
            }
            else if (cbo.SelectedIndex == 1)
            {
                dp.Type = DistributionType.Uniform;
                if (!double.TryParse(tLow.Text.Trim(), out double lo) || lo < 0)
                { Warn($"{lbl}: Lower Bound must be ≥ 0."); return null; }
                if (!double.TryParse(tHigh.Text.Trim(), out double hi) || hi <= lo)
                { Warn($"{lbl}: Upper Bound must be greater than Lower Bound."); return null; }
                dp.LowerBound = lo; dp.UpperBound = hi;
                dp.Mean = (lo + hi) / 2.0;
            }
            else
            {
                dp.Type = DistributionType.Gamma;
                if (!double.TryParse(tShape.Text.Trim(), out double k) || k <= 0)
                { Warn($"{lbl}: Shape (k) must be a positive number."); return null; }
                dp.Shape = k;
            }
            return dp;
        }

        // ══════════════════════════════════════════════════════════════════
        //  FACTORY HELPERS
        // ══════════════════════════════════════════════════════════════════
        private static Panel Card(int x, int y, int w, int h) => new Panel
        {
            Location    = new Point(x, y),
            Size        = new Size(w, h),
            BackColor   = C_PANEL,
            BorderStyle = BorderStyle.FixedSingle
        };

        private static void CardTitle(Control parent, string text) =>
            parent.Controls.Add(new Label
            {
                Text      = text,
                Font      = new Font("Segoe UI", 9f, FontStyle.Bold),
                ForeColor = C_DARK,
                Location  = new Point(12, 10),
                AutoSize  = true
            });

        private static Label Label(int x, int y, string text, Font font, Color color) =>
            new Label
            {
                Text      = text,
                Font      = font,
                ForeColor = color,
                Location  = new Point(x, y),
                AutoSize  = true
            };

        private static RadioButton Radio(string text, int x, int y, Control parent)
        {
            var rb = new RadioButton
            {
                Text     = text,
                Font     = new Font("Segoe UI", 10f, FontStyle.Bold),
                ForeColor = C_DARK,
                Location = new Point(x, y),
                AutoSize = true,
                Cursor   = Cursors.Hand
            };
            parent.Controls.Add(rb);
            return rb;
        }

        private static TextBox Textbox(int x, int y, int w, Control parent)
        {
            var tb = new TextBox
            {
                Location    = new Point(x, y),
                Width       = w,
                Font        = new Font("Segoe UI", 9f),
                BorderStyle = BorderStyle.FixedSingle
            };
            parent.Controls.Add(tb);
            return tb;
        }

        private static void Row(Control parent, string lbl, int x, int y,
            out TextBox tb, string hint = "")
        {
            parent.Controls.Add(new Label
            {
                Text      = lbl,
                ForeColor = C_DARK,
                Font      = new Font("Segoe UI", 9f),
                Location  = new Point(x, y + 2),
                AutoSize  = true
            });
            tb = new TextBox
            {
                Location    = new Point(x + 195, y - 1),
                Width       = 110,
                Font        = new Font("Segoe UI", 9f),
                BorderStyle = BorderStyle.FixedSingle
            };
            if (!string.IsNullOrEmpty(hint))
                parent.Controls.Add(new Label
                {
                    Text      = hint,
                    ForeColor = C_GRAY,
                    Font      = new Font("Segoe UI", 7.5f, FontStyle.Italic),
                    Location  = new Point(x + 315, y + 3),
                    AutoSize  = true
                });
            parent.Controls.Add(tb);
        }

        private static void Warn(string msg) =>
            MessageBox.Show(msg, "Input Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
    }
}
