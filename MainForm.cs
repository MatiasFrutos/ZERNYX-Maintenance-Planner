/*
  ============================================================
  ZERNYX MAINTENANCE PLANNER
  Archivo: MainForm.cs

  Desarrollo realizado por Matías Isaac Frutos Gonzales
  a través de ZERNYX.

  Descripción:
  Herramienta de escritorio en C# WinForms para planificar,
  registrar y controlar mantenimientos técnicos.

  Funciones:
  - Crear tareas de mantenimiento
  - Editar mantenimientos existentes
  - Eliminar registros
  - Cambiar estado
  - Filtrar por texto, estado, prioridad y tipo
  - Ver métricas rápidas
  - Detectar vencidos y próximos vencimientos
  - Guardar datos localmente en JSON
  - Exportar reporte TXT
  ============================================================
*/

using System;
using System.Collections.Generic;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Text.Json;
using System.Windows.Forms;

namespace ZERNYX_Maintenance_Planner
{
    public class MainForm : Form
    {
        private readonly string DataFolder;
        private readonly string DataFile;

        private readonly List<MaintenanceItem> _items = new List<MaintenanceItem>();
        private readonly BindingSource _binding = new BindingSource();

        private Panel rootPanel;
        private Panel headerPanel;
        private Panel sidebarPanel;
        private Panel mainPanel;
        private Panel formPanel;
        private Panel filtersPanel;
        private Panel cardsPanel;
        private Panel tablePanel;
        private Panel statusPanel;

        private Label lblLogo;
        private Label lblTitle;
        private Label lblSubtitle;
        private Label lblStatus;

        private Label lblTotal;
        private Label lblPendientes;
        private Label lblVencidos;
        private Label lblSemana;

        private TextBox txtEquipo;
        private TextBox txtUbicacion;
        private TextBox txtResponsable;
        private TextBox txtObservaciones;
        private ComboBox cmbTipo;
        private ComboBox cmbPrioridad;
        private ComboBox cmbEstado;
        private DateTimePicker dtpFecha;

        private TextBox txtBuscar;
        private ComboBox cmbFiltroEstado;
        private ComboBox cmbFiltroPrioridad;
        private ComboBox cmbFiltroTipo;

        private Button btnNuevo;
        private Button btnGuardar;
        private Button btnCompletar;
        private Button btnEliminar;
        private Button btnExportar;
        private Button btnLimpiarFiltros;

        private DataGridView grid;

        private string _editingId = "";

        private readonly Color BgApp = Color.FromArgb(242, 243, 245);
        private readonly Color BgHeader = Color.FromArgb(10, 10, 10);
        private readonly Color BgSidebar = Color.FromArgb(15, 15, 15);
        private readonly Color BgWhite = Color.White;
        private readonly Color Border = Color.FromArgb(214, 214, 214);
        private readonly Color BorderDark = Color.FromArgb(44, 44, 44);
        private readonly Color TextDark = Color.FromArgb(20, 20, 20);
        private readonly Color TextMuted = Color.FromArgb(110, 110, 110);
        private readonly Color TextWhite = Color.White;
        private readonly Color AccentGreen = Color.FromArgb(16, 163, 74);
        private readonly Color AccentRed = Color.FromArgb(220, 38, 38);
        private readonly Color AccentOrange = Color.FromArgb(217, 119, 6);
        private readonly Color AccentBlue = Color.FromArgb(37, 99, 235);

        public Color AccentGray { get; private set; }

        public MainForm()
        {
            DataFolder = Path.Combine(
                Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData),
                "ZERNYX",
                "MaintenancePlanner"
            );

            DataFile = Path.Combine(DataFolder, "maintenance_items.json");

            BuildUi();
            Load += MainForm_Load;
            Resize += MainForm_Resize;
        }

        private void MainForm_Load(object sender, EventArgs e)
        {
            LoadData();
            ApplyFilters();
            UpdateMetrics();
        }

        private void MainForm_Resize(object sender, EventArgs e)
        {
            LayoutMetricCards();
        }

        private void BuildUi()
        {
            Text = "ZERNYX Maintenance Planner";
            Width = 1360;
            Height = 820;
            MinimumSize = new Size(1180, 720);
            StartPosition = FormStartPosition.CenterScreen;
            BackColor = BgApp;
            Font = new Font("Segoe UI", 9F, FontStyle.Regular);

            rootPanel = new Panel();
            rootPanel.Dock = DockStyle.Fill;
            rootPanel.BackColor = BgApp;
            rootPanel.Padding = new Padding(14);

            BuildHeader();
            BuildSidebar();
            BuildMain();
            BuildStatusBar();

            Controls.Add(rootPanel);

            rootPanel.Controls.Add(mainPanel);
            rootPanel.Controls.Add(sidebarPanel);
            rootPanel.Controls.Add(statusPanel);
            rootPanel.Controls.Add(headerPanel);
        }

        private void BuildHeader()
        {
            headerPanel = new Panel();
            headerPanel.Dock = DockStyle.Top;
            headerPanel.Height = 118;
            headerPanel.BackColor = BgHeader;
            headerPanel.Paint += PaintDarkBorder;

            lblLogo = new Label();
            lblLogo.Text = "Z";
            lblLogo.Size = new Size(52, 52);
            lblLogo.Location = new Point(22, 32);
            lblLogo.BackColor = Color.White;
            lblLogo.ForeColor = Color.Black;
            lblLogo.TextAlign = ContentAlignment.MiddleCenter;
            lblLogo.Font = new Font("Segoe UI Black", 23F, FontStyle.Bold);

            lblTitle = new Label();
            lblTitle.Text = "ZERNYX Maintenance Planner";
            lblTitle.AutoSize = false;
            lblTitle.Size = new Size(820, 42);
            lblTitle.Location = new Point(94, 24);
            lblTitle.ForeColor = TextWhite;
            lblTitle.Font = new Font("Segoe UI Semibold", 24F, FontStyle.Bold);
            lblTitle.TextAlign = ContentAlignment.MiddleLeft;

            lblSubtitle = new Label();
            lblSubtitle.Text = "Planificador técnico para mantenimientos preventivos, correctivos, vencimientos y seguimiento operativo.";
            lblSubtitle.AutoSize = false;
            lblSubtitle.Size = new Size(980, 26);
            lblSubtitle.Location = new Point(97, 70);
            lblSubtitle.ForeColor = Color.FromArgb(205, 205, 205);
            lblSubtitle.Font = new Font("Segoe UI", 10F, FontStyle.Regular);
            lblSubtitle.TextAlign = ContentAlignment.MiddleLeft;

            Label lblBadge = new Label();
            lblBadge.Text = "LOCAL PLANNER";
            lblBadge.Size = new Size(130, 30);
            lblBadge.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            lblBadge.Location = new Point(headerPanel.Width - 160, 44);
            lblBadge.TextAlign = ContentAlignment.MiddleCenter;
            lblBadge.BackColor = Color.White;
            lblBadge.ForeColor = Color.Black;
            lblBadge.Font = new Font("Segoe UI Semibold", 8F, FontStyle.Bold);

            headerPanel.Resize += delegate
            {
                lblBadge.Location = new Point(headerPanel.Width - lblBadge.Width - 30, 44);
            };

            headerPanel.Controls.Add(lblLogo);
            headerPanel.Controls.Add(lblTitle);
            headerPanel.Controls.Add(lblSubtitle);
            headerPanel.Controls.Add(lblBadge);
        }

        private void BuildSidebar()
        {
            sidebarPanel = new Panel();
            sidebarPanel.Dock = DockStyle.Left;
            sidebarPanel.Width = 300;
            sidebarPanel.BackColor = BgSidebar;
            sidebarPanel.Padding = new Padding(16);
            sidebarPanel.Paint += PaintDarkBorder;

            Label lblFormTitle = new Label();
            lblFormTitle.Text = "NUEVO MANTENIMIENTO";
            lblFormTitle.AutoSize = true;
            lblFormTitle.Location = new Point(18, 18);
            lblFormTitle.ForeColor = Color.FromArgb(190, 190, 190);
            lblFormTitle.Font = new Font("Segoe UI Semibold", 8.5F, FontStyle.Bold);

            formPanel = new Panel();
            formPanel.Location = new Point(18, 48);
            formPanel.Size = new Size(255, 510);
            formPanel.BackColor = Color.FromArgb(20, 20, 20);
            formPanel.Paint += PaintSideInnerBorder;

            int y = 18;

            Label lblEquipo = CreateSideLabel("Equipo / Activo", 14, y);
            y += 22;
            txtEquipo = CreateSideTextBox(14, y, "Ej: Bomba 01, Cámara Norte, Tablero...");
            y += 48;

            Label lblUbicacion = CreateSideLabel("Ubicación", 14, y);
            y += 22;
            txtUbicacion = CreateSideTextBox(14, y, "Ej: Planta, oficina, galpón...");
            y += 48;

            Label lblTipo = CreateSideLabel("Tipo", 14, y);
            y += 22;
            cmbTipo = CreateSideCombo(14, y);
            cmbTipo.Items.AddRange(new object[]
            {
                "Preventivo",
                "Correctivo",
                "Inspección",
                "Limpieza",
                "Calibración",
                "Revisión eléctrica",
                "Revisión mecánica",
                "Software / Sistema",
                "Otro"
            });
            cmbTipo.SelectedIndex = 0;
            y += 48;

            Label lblPrioridad = CreateSideLabel("Prioridad", 14, y);
            y += 22;
            cmbPrioridad = CreateSideCombo(14, y);
            cmbPrioridad.Items.AddRange(new object[]
            {
                "Baja",
                "Media",
                "Alta",
                "Crítica"
            });
            cmbPrioridad.SelectedIndex = 1;
            y += 48;

            Label lblEstado = CreateSideLabel("Estado", 14, y);
            y += 22;
            cmbEstado = CreateSideCombo(14, y);
            cmbEstado.Items.AddRange(new object[]
            {
                "Pendiente",
                "En curso",
                "Completado",
                "Postergado",
                "Cancelado"
            });
            cmbEstado.SelectedIndex = 0;
            y += 48;

            Label lblFecha = CreateSideLabel("Fecha programada", 14, y);
            y += 22;
            dtpFecha = new DateTimePicker();
            dtpFecha.Location = new Point(14, y);
            dtpFecha.Width = 225;
            dtpFecha.Height = 28;
            dtpFecha.Format = DateTimePickerFormat.Short;
            dtpFecha.Font = new Font("Segoe UI", 9F, FontStyle.Regular);
            y += 48;

            Label lblResponsable = CreateSideLabel("Responsable", 14, y);
            y += 22;
            txtResponsable = CreateSideTextBox(14, y, "Ej: Técnico interno / proveedor");
            y += 48;

            Label lblObs = CreateSideLabel("Observaciones", 14, y);
            y += 22;
            txtObservaciones = new TextBox();
            txtObservaciones.Location = new Point(14, y);
            txtObservaciones.Size = new Size(225, 62);
            txtObservaciones.Multiline = true;
            txtObservaciones.ScrollBars = ScrollBars.Vertical;
            txtObservaciones.BorderStyle = BorderStyle.FixedSingle;
            txtObservaciones.BackColor = Color.White;
            txtObservaciones.ForeColor = TextDark;
            txtObservaciones.Font = new Font("Segoe UI", 9F, FontStyle.Regular);

            formPanel.Controls.Add(lblEquipo);
            formPanel.Controls.Add(txtEquipo);
            formPanel.Controls.Add(lblUbicacion);
            formPanel.Controls.Add(txtUbicacion);
            formPanel.Controls.Add(lblTipo);
            formPanel.Controls.Add(cmbTipo);
            formPanel.Controls.Add(lblPrioridad);
            formPanel.Controls.Add(cmbPrioridad);
            formPanel.Controls.Add(lblEstado);
            formPanel.Controls.Add(cmbEstado);
            formPanel.Controls.Add(lblFecha);
            formPanel.Controls.Add(dtpFecha);
            formPanel.Controls.Add(lblResponsable);
            formPanel.Controls.Add(txtResponsable);
            formPanel.Controls.Add(lblObs);
            formPanel.Controls.Add(txtObservaciones);

            btnNuevo = CreateSideButton("Nuevo", 18, 575);
            btnGuardar = CreateSideButton("Guardar mantenimiento", 18, 621);
            btnCompletar = CreateSideButton("Marcar completado", 18, 667);
            btnEliminar = CreateSideButton("Eliminar", 18, 713);

            btnNuevo.Click += delegate { ClearForm(); };
            btnGuardar.Click += delegate { SaveItem(); };
            btnCompletar.Click += delegate { MarkCompleted(); };
            btnEliminar.Click += delegate { DeleteSelected(); };

            sidebarPanel.Controls.Add(lblFormTitle);
            sidebarPanel.Controls.Add(formPanel);
            sidebarPanel.Controls.Add(btnNuevo);
            sidebarPanel.Controls.Add(btnGuardar);
            sidebarPanel.Controls.Add(btnCompletar);
            sidebarPanel.Controls.Add(btnEliminar);
        }

        private void BuildMain()
        {
            mainPanel = new Panel();
            mainPanel.Dock = DockStyle.Fill;
            mainPanel.BackColor = BgApp;
            mainPanel.Padding = new Padding(14, 0, 0, 0);

            BuildFiltersPanel();
            BuildCardsPanel();
            BuildTablePanel();

            mainPanel.Controls.Add(tablePanel);
            mainPanel.Controls.Add(cardsPanel);
            mainPanel.Controls.Add(filtersPanel);
        }

        private void BuildFiltersPanel()
        {
            filtersPanel = new Panel();
            filtersPanel.Dock = DockStyle.Top;
            filtersPanel.Height = 86;
            filtersPanel.BackColor = Color.White;
            filtersPanel.Padding = new Padding(16);
            filtersPanel.Paint += PaintLightBorder;

            Label lblBuscar = new Label();
            lblBuscar.Text = "Buscar";
            lblBuscar.AutoSize = true;
            lblBuscar.Location = new Point(18, 10);
            lblBuscar.ForeColor = TextDark;
            lblBuscar.Font = new Font("Segoe UI Semibold", 8.5F, FontStyle.Bold);

            txtBuscar = new TextBox();
            txtBuscar.Location = new Point(18, 34);
            txtBuscar.Size = new Size(300, 28);
            txtBuscar.PlaceholderText = "Equipo, ubicación, responsable u observación...";
            txtBuscar.Font = new Font("Segoe UI", 9.5F, FontStyle.Regular);
            txtBuscar.BorderStyle = BorderStyle.FixedSingle;
            txtBuscar.TextChanged += delegate { ApplyFilters(); };

            Label lblEstado = new Label();
            lblEstado.Text = "Estado";
            lblEstado.AutoSize = true;
            lblEstado.Location = new Point(340, 10);
            lblEstado.ForeColor = TextDark;
            lblEstado.Font = new Font("Segoe UI Semibold", 8.5F, FontStyle.Bold);

            cmbFiltroEstado = CreateFilterCombo(340, 34);
            cmbFiltroEstado.Items.AddRange(new object[] { "Todos", "Pendiente", "En curso", "Completado", "Postergado", "Cancelado" });
            cmbFiltroEstado.SelectedIndex = 0;
            cmbFiltroEstado.SelectedIndexChanged += delegate { ApplyFilters(); };

            Label lblPrioridad = new Label();
            lblPrioridad.Text = "Prioridad";
            lblPrioridad.AutoSize = true;
            lblPrioridad.Location = new Point(500, 10);
            lblPrioridad.ForeColor = TextDark;
            lblPrioridad.Font = new Font("Segoe UI Semibold", 8.5F, FontStyle.Bold);

            cmbFiltroPrioridad = CreateFilterCombo(500, 34);
            cmbFiltroPrioridad.Items.AddRange(new object[] { "Todas", "Baja", "Media", "Alta", "Crítica" });
            cmbFiltroPrioridad.SelectedIndex = 0;
            cmbFiltroPrioridad.SelectedIndexChanged += delegate { ApplyFilters(); };

            Label lblTipo = new Label();
            lblTipo.Text = "Tipo";
            lblTipo.AutoSize = true;
            lblTipo.Location = new Point(660, 10);
            lblTipo.ForeColor = TextDark;
            lblTipo.Font = new Font("Segoe UI Semibold", 8.5F, FontStyle.Bold);

            cmbFiltroTipo = CreateFilterCombo(660, 34);
            cmbFiltroTipo.Width = 170;
            cmbFiltroTipo.Items.AddRange(new object[]
            {
                "Todos",
                "Preventivo",
                "Correctivo",
                "Inspección",
                "Limpieza",
                "Calibración",
                "Revisión eléctrica",
                "Revisión mecánica",
                "Software / Sistema",
                "Otro"
            });
            cmbFiltroTipo.SelectedIndex = 0;
            cmbFiltroTipo.SelectedIndexChanged += delegate { ApplyFilters(); };

            btnLimpiarFiltros = CreateTopButton("Limpiar filtros", 850, 31, Color.White, Color.Black);
            btnExportar = CreateTopButton("Exportar TXT", 980, 31, Color.Black, Color.White);

            btnLimpiarFiltros.Click += delegate
            {
                txtBuscar.Text = "";
                cmbFiltroEstado.SelectedIndex = 0;
                cmbFiltroPrioridad.SelectedIndex = 0;
                cmbFiltroTipo.SelectedIndex = 0;
                ApplyFilters();
            };

            btnExportar.Click += delegate { ExportTxt(); };

            filtersPanel.Controls.Add(lblBuscar);
            filtersPanel.Controls.Add(txtBuscar);
            filtersPanel.Controls.Add(lblEstado);
            filtersPanel.Controls.Add(cmbFiltroEstado);
            filtersPanel.Controls.Add(lblPrioridad);
            filtersPanel.Controls.Add(cmbFiltroPrioridad);
            filtersPanel.Controls.Add(lblTipo);
            filtersPanel.Controls.Add(cmbFiltroTipo);
            filtersPanel.Controls.Add(btnLimpiarFiltros);
            filtersPanel.Controls.Add(btnExportar);
        }

        private void BuildCardsPanel()
        {
            cardsPanel = new Panel();
            cardsPanel.Dock = DockStyle.Top;
            cardsPanel.Height = 104;
            cardsPanel.BackColor = BgApp;
            cardsPanel.Padding = new Padding(0, 12, 0, 12);

            Panel cardTotal = CreateMetricCard("TOTAL", "0", "Mantenimientos cargados", 0);
            Panel cardPendientes = CreateMetricCard("PENDIENTES", "0", "Acciones abiertas", 1);
            Panel cardVencidos = CreateMetricCard("VENCIDOS", "0", "Requieren atención", 2);
            Panel cardSemana = CreateMetricCard("7 DÍAS", "0", "Próximos vencimientos", 3);

            lblTotal = GetMetricValueLabel(cardTotal);
            lblPendientes = GetMetricValueLabel(cardPendientes);
            lblVencidos = GetMetricValueLabel(cardVencidos);
            lblSemana = GetMetricValueLabel(cardSemana);

            cardsPanel.Controls.Add(cardTotal);
            cardsPanel.Controls.Add(cardPendientes);
            cardsPanel.Controls.Add(cardVencidos);
            cardsPanel.Controls.Add(cardSemana);

            cardsPanel.Resize += delegate { LayoutMetricCards(); };
        }

        private void BuildTablePanel()
        {
            tablePanel = new Panel();
            tablePanel.Dock = DockStyle.Fill;
            tablePanel.BackColor = Color.White;
            tablePanel.Padding = new Padding(1);
            tablePanel.Paint += PaintLightBorder;

            grid = new DataGridView();
            grid.Dock = DockStyle.Fill;
            grid.BackgroundColor = Color.White;
            grid.BorderStyle = BorderStyle.None;
            grid.ReadOnly = true;
            grid.AllowUserToAddRows = false;
            grid.AllowUserToDeleteRows = false;
            grid.AllowUserToResizeRows = false;
            grid.MultiSelect = false;
            grid.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            grid.AutoGenerateColumns = false;
            grid.RowHeadersVisible = false;
            grid.EnableHeadersVisualStyles = false;
            grid.GridColor = Color.FromArgb(234, 234, 234);
            grid.ColumnHeadersHeight = 40;
            grid.RowTemplate.Height = 36;
            grid.DataSource = _binding;

            grid.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(18, 18, 18);
            grid.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
            grid.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI Semibold", 8.8F, FontStyle.Bold);
            grid.ColumnHeadersDefaultCellStyle.SelectionBackColor = Color.FromArgb(18, 18, 18);
            grid.ColumnHeadersDefaultCellStyle.SelectionForeColor = Color.White;
            grid.ColumnHeadersDefaultCellStyle.Padding = new Padding(6, 0, 6, 0);

            grid.DefaultCellStyle.BackColor = Color.White;
            grid.DefaultCellStyle.ForeColor = TextDark;
            grid.DefaultCellStyle.SelectionBackColor = Color.FromArgb(235, 235, 235);
            grid.DefaultCellStyle.SelectionForeColor = Color.Black;
            grid.DefaultCellStyle.Font = new Font("Segoe UI", 8.9F, FontStyle.Regular);
            grid.DefaultCellStyle.Padding = new Padding(6, 0, 6, 0);

            grid.AlternatingRowsDefaultCellStyle.BackColor = Color.FromArgb(249, 249, 249);
            grid.AlternatingRowsDefaultCellStyle.ForeColor = TextDark;

            grid.Columns.Add(new DataGridViewTextBoxColumn
            {
                DataPropertyName = "StatusVisual",
                HeaderText = "Estado",
                Width = 120
            });

            grid.Columns.Add(new DataGridViewTextBoxColumn
            {
                DataPropertyName = "DueVisual",
                HeaderText = "Vencimiento",
                Width = 130
            });

            grid.Columns.Add(new DataGridViewTextBoxColumn
            {
                DataPropertyName = "Equipo",
                HeaderText = "Equipo / Activo",
                Width = 210
            });

            grid.Columns.Add(new DataGridViewTextBoxColumn
            {
                DataPropertyName = "Ubicacion",
                HeaderText = "Ubicación",
                Width = 170
            });

            grid.Columns.Add(new DataGridViewTextBoxColumn
            {
                DataPropertyName = "Tipo",
                HeaderText = "Tipo",
                Width = 145
            });

            grid.Columns.Add(new DataGridViewTextBoxColumn
            {
                DataPropertyName = "Prioridad",
                HeaderText = "Prioridad",
                Width = 110
            });

            grid.Columns.Add(new DataGridViewTextBoxColumn
            {
                DataPropertyName = "FechaProgramadaVisual",
                HeaderText = "Fecha",
                Width = 105
            });

            grid.Columns.Add(new DataGridViewTextBoxColumn
            {
                DataPropertyName = "Responsable",
                HeaderText = "Responsable",
                Width = 160
            });

            grid.Columns.Add(new DataGridViewTextBoxColumn
            {
                DataPropertyName = "Observaciones",
                HeaderText = "Observaciones",
                Width = 360
            });

            grid.CellFormatting += Grid_CellFormatting;
            grid.CellDoubleClick += Grid_CellDoubleClick;

            tablePanel.Controls.Add(grid);
        }

        private void BuildStatusBar()
        {
            statusPanel = new Panel();
            statusPanel.Dock = DockStyle.Bottom;
            statusPanel.Height = 40;
            statusPanel.BackColor = Color.White;
            statusPanel.Padding = new Padding(16, 9, 16, 8);
            statusPanel.Paint += PaintLightBorder;

            lblStatus = new Label();
            lblStatus.Text = "Listo.";
            lblStatus.AutoSize = true;
            lblStatus.Location = new Point(16, 11);
            lblStatus.ForeColor = TextMuted;
            lblStatus.Font = new Font("Segoe UI", 9F, FontStyle.Regular);

            statusPanel.Controls.Add(lblStatus);
        }

        private Label CreateSideLabel(string text, int x, int y)
        {
            Label label = new Label();
            label.Text = text;
            label.AutoSize = true;
            label.Location = new Point(x, y);
            label.ForeColor = Color.FromArgb(205, 205, 205);
            label.Font = new Font("Segoe UI Semibold", 8.3F, FontStyle.Bold);
            return label;
        }

        private TextBox CreateSideTextBox(int x, int y, string placeholder)
        {
            TextBox box = new TextBox();
            box.Location = new Point(x, y);
            box.Size = new Size(225, 28);
            box.PlaceholderText = placeholder;
            box.BorderStyle = BorderStyle.FixedSingle;
            box.BackColor = Color.White;
            box.ForeColor = TextDark;
            box.Font = new Font("Segoe UI", 9F, FontStyle.Regular);
            return box;
        }

        private ComboBox CreateSideCombo(int x, int y)
        {
            ComboBox combo = new ComboBox();
            combo.Location = new Point(x, y);
            combo.Size = new Size(225, 28);
            combo.DropDownStyle = ComboBoxStyle.DropDownList;
            combo.Font = new Font("Segoe UI", 9F, FontStyle.Regular);
            return combo;
        }

        private ComboBox CreateFilterCombo(int x, int y)
        {
            ComboBox combo = new ComboBox();
            combo.Location = new Point(x, y);
            combo.Size = new Size(140, 28);
            combo.DropDownStyle = ComboBoxStyle.DropDownList;
            combo.Font = new Font("Segoe UI", 9F, FontStyle.Regular);
            return combo;
        }

        private Button CreateSideButton(string text, int x, int y)
        {
            Button button = new Button();
            button.Text = text;
            button.Width = 255;
            button.Height = 38;
            button.Location = new Point(x, y);
            button.BackColor = Color.FromArgb(24, 24, 24);
            button.ForeColor = Color.White;
            button.FlatStyle = FlatStyle.Flat;
            button.Font = new Font("Segoe UI Semibold", 9F, FontStyle.Bold);
            button.Cursor = Cursors.Hand;
            button.TextAlign = ContentAlignment.MiddleLeft;
            button.Padding = new Padding(12, 0, 0, 0);
            button.FlatAppearance.BorderSize = 1;
            button.FlatAppearance.BorderColor = Color.FromArgb(52, 52, 52);

            button.MouseEnter += delegate
            {
                button.BackColor = Color.White;
                button.ForeColor = Color.Black;
                button.FlatAppearance.BorderColor = Color.White;
            };

            button.MouseLeave += delegate
            {
                button.BackColor = Color.FromArgb(24, 24, 24);
                button.ForeColor = Color.White;
                button.FlatAppearance.BorderColor = Color.FromArgb(52, 52, 52);
            };

            return button;
        }

        private Button CreateTopButton(string text, int x, int y, Color back, Color fore)
        {
            Button button = new Button();
            button.Text = text;
            button.Width = 118;
            button.Height = 32;
            button.Location = new Point(x, y);
            button.BackColor = back;
            button.ForeColor = fore;
            button.FlatStyle = FlatStyle.Flat;
            button.Font = new Font("Segoe UI Semibold", 8.5F, FontStyle.Bold);
            button.Cursor = Cursors.Hand;
            button.FlatAppearance.BorderSize = 1;
            button.FlatAppearance.BorderColor = Color.FromArgb(40, 40, 40);
            return button;
        }

        private Panel CreateMetricCard(string title, string value, string description, int index)
        {
            Panel card = new Panel();
            card.Height = 80;
            card.BackColor = Color.White;
            card.Tag = index;
            card.Paint += PaintLightBorder;

            Label lblCardTitle = new Label();
            lblCardTitle.Text = title;
            lblCardTitle.AutoSize = true;
            lblCardTitle.Location = new Point(16, 11);
            lblCardTitle.ForeColor = TextMuted;
            lblCardTitle.Font = new Font("Segoe UI Semibold", 8F, FontStyle.Bold);

            Label lblCardValue = new Label();
            lblCardValue.Name = "metricValue";
            lblCardValue.Text = value;
            lblCardValue.AutoSize = true;
            lblCardValue.Location = new Point(16, 31);
            lblCardValue.ForeColor = Color.Black;
            lblCardValue.Font = new Font("Segoe UI Semibold", 20F, FontStyle.Bold);

            Label lblCardDesc = new Label();
            lblCardDesc.Text = description;
            lblCardDesc.AutoSize = true;
            lblCardDesc.Location = new Point(92, 45);
            lblCardDesc.ForeColor = TextMuted;
            lblCardDesc.Font = new Font("Segoe UI", 8.5F, FontStyle.Regular);

            card.Controls.Add(lblCardTitle);
            card.Controls.Add(lblCardValue);
            card.Controls.Add(lblCardDesc);

            return card;
        }

        private Label GetMetricValueLabel(Panel card)
        {
            foreach (Control control in card.Controls)
            {
                if (control is Label && control.Name == "metricValue")
                {
                    return (Label)control;
                }
            }

            return new Label();
        }

        private void LayoutMetricCards()
        {
            if (cardsPanel == null)
            {
                return;
            }

            int gap = 12;
            int count = 4;
            int availableWidth = cardsPanel.ClientSize.Width;
            int cardWidth = Math.Max(170, (availableWidth - (gap * (count - 1))) / count);

            foreach (Control control in cardsPanel.Controls)
            {
                if (control is Panel panel && panel.Tag != null)
                {
                    int index = Convert.ToInt32(panel.Tag);
                    panel.Width = cardWidth;
                    panel.Height = 80;
                    panel.Location = new Point(index * (cardWidth + gap), 12);
                }
            }
        }

        private void SaveItem()
        {
            string equipo = txtEquipo.Text.Trim();
            string ubicacion = txtUbicacion.Text.Trim();
            string responsable = txtResponsable.Text.Trim();
            string observaciones = txtObservaciones.Text.Trim();

            if (string.IsNullOrWhiteSpace(equipo))
            {
                MessageBox.Show(
                    "Ingresá el equipo o activo a mantener.",
                    "Dato requerido",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning
                );
                txtEquipo.Focus();
                return;
            }

            if (string.IsNullOrWhiteSpace(ubicacion))
            {
                MessageBox.Show(
                    "Ingresá la ubicación del equipo.",
                    "Dato requerido",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning
                );
                txtUbicacion.Focus();
                return;
            }

            if (string.IsNullOrWhiteSpace(responsable))
            {
                responsable = "Sin asignar";
            }

            MaintenanceItem item;

            if (string.IsNullOrWhiteSpace(_editingId))
            {
                item = new MaintenanceItem();
                item.Id = Guid.NewGuid().ToString("N");
                item.CreatedAt = DateTime.Now;
                _items.Add(item);
            }
            else
            {
                item = _items.FirstOrDefault(x => x.Id == _editingId);

                if (item == null)
                {
                    MessageBox.Show(
                        "No se encontró el mantenimiento seleccionado.",
                        "Error",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Error
                    );
                    return;
                }
            }

            item.Equipo = equipo;
            item.Ubicacion = ubicacion;
            item.Tipo = cmbTipo.Text;
            item.Prioridad = cmbPrioridad.Text;
            item.Estado = cmbEstado.Text;
            item.FechaProgramada = dtpFecha.Value.Date;
            item.Responsable = responsable;
            item.Observaciones = observaciones;
            item.UpdatedAt = DateTime.Now;

            SaveData();
            ApplyFilters();
            UpdateMetrics();
            ClearForm();

            lblStatus.Text = "Mantenimiento guardado correctamente.";
        }

        private void MarkCompleted()
        {
            MaintenanceItem item = GetSelectedItem();

            if (item == null)
            {
                return;
            }

            item.Estado = "Completado";
            item.UpdatedAt = DateTime.Now;

            SaveData();
            ApplyFilters();
            UpdateMetrics();

            lblStatus.Text = "Mantenimiento marcado como completado.";
        }

        private void DeleteSelected()
        {
            MaintenanceItem item = GetSelectedItem();

            if (item == null)
            {
                return;
            }

            DialogResult result = MessageBox.Show(
                "¿Eliminar este mantenimiento?\n\n" + item.Equipo + " · " + item.Ubicacion,
                "Confirmar eliminación",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question
            );

            if (result != DialogResult.Yes)
            {
                return;
            }

            _items.Remove(item);

            SaveData();
            ApplyFilters();
            UpdateMetrics();
            ClearForm();

            lblStatus.Text = "Mantenimiento eliminado.";
        }

        private MaintenanceItem GetSelectedItem()
        {
            if (grid != null &&
                grid.CurrentRow != null &&
                grid.CurrentRow.DataBoundItem is MaintenanceItem)
            {
                return (MaintenanceItem)grid.CurrentRow.DataBoundItem;
            }

            MessageBox.Show(
                "Seleccioná un mantenimiento de la tabla.",
                "ZERNYX Maintenance Planner",
                MessageBoxButtons.OK,
                MessageBoxIcon.Information
            );

            return null;
        }

        private void Grid_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            MaintenanceItem item = GetSelectedItem();

            if (item == null)
            {
                return;
            }

            LoadItemIntoForm(item);
        }

        private void LoadItemIntoForm(MaintenanceItem item)
        {
            _editingId = item.Id;

            txtEquipo.Text = item.Equipo;
            txtUbicacion.Text = item.Ubicacion;
            cmbTipo.Text = item.Tipo;
            cmbPrioridad.Text = item.Prioridad;
            cmbEstado.Text = item.Estado;
            dtpFecha.Value = item.FechaProgramada == DateTime.MinValue ? DateTime.Now : item.FechaProgramada;
            txtResponsable.Text = item.Responsable;
            txtObservaciones.Text = item.Observaciones;

            lblStatus.Text = "Editando mantenimiento: " + item.Equipo;
        }

        private void ClearForm()
        {
            _editingId = "";

            txtEquipo.Text = "";
            txtUbicacion.Text = "";
            txtResponsable.Text = "";
            txtObservaciones.Text = "";

            cmbTipo.SelectedIndex = 0;
            cmbPrioridad.SelectedIndex = 1;
            cmbEstado.SelectedIndex = 0;
            dtpFecha.Value = DateTime.Now.Date;

            lblStatus.Text = "Formulario listo para nuevo mantenimiento.";
        }

        private void ApplyFilters()
        {
            string q = txtBuscar == null ? "" : txtBuscar.Text.Trim().ToLowerInvariant();
            string estado = cmbFiltroEstado == null ? "Todos" : cmbFiltroEstado.Text;
            string prioridad = cmbFiltroPrioridad == null ? "Todas" : cmbFiltroPrioridad.Text;
            string tipo = cmbFiltroTipo == null ? "Todos" : cmbFiltroTipo.Text;

            IEnumerable<MaintenanceItem> result = _items;

            if (!string.IsNullOrWhiteSpace(q))
            {
                result = result.Where(item =>
                    item.Equipo.ToLowerInvariant().Contains(q) ||
                    item.Ubicacion.ToLowerInvariant().Contains(q) ||
                    item.Responsable.ToLowerInvariant().Contains(q) ||
                    item.Observaciones.ToLowerInvariant().Contains(q)
                );
            }

            if (!string.Equals(estado, "Todos", StringComparison.OrdinalIgnoreCase))
            {
                result = result.Where(item => string.Equals(item.Estado, estado, StringComparison.OrdinalIgnoreCase));
            }

            if (!string.Equals(prioridad, "Todas", StringComparison.OrdinalIgnoreCase))
            {
                result = result.Where(item => string.Equals(item.Prioridad, prioridad, StringComparison.OrdinalIgnoreCase));
            }

            if (!string.Equals(tipo, "Todos", StringComparison.OrdinalIgnoreCase))
            {
                result = result.Where(item => string.Equals(item.Tipo, tipo, StringComparison.OrdinalIgnoreCase));
            }

            List<MaintenanceItem> list = result
                .OrderBy(item => item.Estado == "Completado" ? 1 : 0)
                .ThenBy(item => item.FechaProgramada)
                .ThenBy(item => item.PrioridadRank)
                .ToList();

            _binding.DataSource = list;

            if (lblStatus != null)
            {
                lblStatus.Text = "Mostrando " + list.Count + " de " + _items.Count + " mantenimientos.";
            }
        }

        private void UpdateMetrics()
        {
            DateTime today = DateTime.Today;
            DateTime week = today.AddDays(7);

            int total = _items.Count;
            int pendientes = _items.Count(x => x.Estado == "Pendiente" || x.Estado == "En curso");
            int vencidos = _items.Count(x => x.FechaProgramada.Date < today && x.Estado != "Completado" && x.Estado != "Cancelado");
            int proximos = _items.Count(x => x.FechaProgramada.Date >= today && x.FechaProgramada.Date <= week && x.Estado != "Completado" && x.Estado != "Cancelado");

            if (lblTotal != null) lblTotal.Text = total.ToString();
            if (lblPendientes != null) lblPendientes.Text = pendientes.ToString();
            if (lblVencidos != null) lblVencidos.Text = vencidos.ToString();
            if (lblSemana != null) lblSemana.Text = proximos.ToString();
        }

        private void Grid_CellFormatting(object sender, DataGridViewCellFormattingEventArgs e)
        {
            if (!(grid.Rows[e.RowIndex].DataBoundItem is MaintenanceItem item))
            {
                return;
            }

            string property = grid.Columns[e.ColumnIndex].DataPropertyName;

            if (property == "StatusVisual")
            {
                e.CellStyle.Font = new Font("Segoe UI Semibold", 8.8F, FontStyle.Bold);

                if (item.Estado == "Completado")
                {
                    e.CellStyle.ForeColor = AccentGreen;
                }
                else if (item.Estado == "En curso")
                {
                    e.CellStyle.ForeColor = AccentBlue;
                }
                else if (item.Estado == "Cancelado")
                {
                    e.CellStyle.ForeColor = AccentGray;
                }
                else
                {
                    e.CellStyle.ForeColor = TextDark;
                }
            }

            if (property == "DueVisual")
            {
                e.CellStyle.Font = new Font("Segoe UI Semibold", 8.8F, FontStyle.Bold);

                if (item.IsOverdue)
                {
                    e.CellStyle.ForeColor = AccentRed;
                }
                else if (item.IsDueSoon)
                {
                    e.CellStyle.ForeColor = AccentOrange;
                }
                else
                {
                    e.CellStyle.ForeColor = AccentGray;
                }
            }

            if (property == "Prioridad")
            {
                e.CellStyle.Font = new Font("Segoe UI Semibold", 8.8F, FontStyle.Bold);

                if (item.Prioridad == "Crítica")
                {
                    e.CellStyle.ForeColor = AccentRed;
                }
                else if (item.Prioridad == "Alta")
                {
                    e.CellStyle.ForeColor = AccentOrange;
                }
                else
                {
                    e.CellStyle.ForeColor = TextDark;
                }
            }
        }

        private void LoadData()
        {
            try
            {
                if (!Directory.Exists(DataFolder))
                {
                    Directory.CreateDirectory(DataFolder);
                }

                if (!File.Exists(DataFile))
                {
                    SeedData();
                    SaveData();
                    return;
                }

                string json = File.ReadAllText(DataFile, Encoding.UTF8);

                List<MaintenanceItem> loaded = JsonSerializer.Deserialize<List<MaintenanceItem>>(json);

                _items.Clear();

                if (loaded != null)
                {
                    _items.AddRange(loaded);
                }
            }
            catch
            {
                _items.Clear();
                SeedData();
            }
        }

        private void SaveData()
        {
            try
            {
                if (!Directory.Exists(DataFolder))
                {
                    Directory.CreateDirectory(DataFolder);
                }

                JsonSerializerOptions options = new JsonSerializerOptions();
                options.WriteIndented = true;

                string json = JsonSerializer.Serialize(_items, options);
                File.WriteAllText(DataFile, json, Encoding.UTF8);
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "No se pudieron guardar los datos.\n\nDetalle técnico:\n" + ex.Message,
                    "Error de guardado",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error
                );
            }
        }

        private void SeedData()
        {
            _items.Clear();

            _items.Add(new MaintenanceItem
            {
                Id = Guid.NewGuid().ToString("N"),
                Equipo = "Tablero eléctrico principal",
                Ubicacion = "Sala técnica",
                Tipo = "Revisión eléctrica",
                Prioridad = "Alta",
                Estado = "Pendiente",
                FechaProgramada = DateTime.Today.AddDays(2),
                Responsable = "Equipo técnico",
                Observaciones = "Control de térmicas, borneras, temperatura y limpieza general.",
                CreatedAt = DateTime.Now,
                UpdatedAt = DateTime.Now
            });

            _items.Add(new MaintenanceItem
            {
                Id = Guid.NewGuid().ToString("N"),
                Equipo = "Cámara perimetral Norte",
                Ubicacion = "Planta exterior",
                Tipo = "Limpieza",
                Prioridad = "Media",
                Estado = "En curso",
                FechaProgramada = DateTime.Today.AddDays(5),
                Responsable = "Proveedor CCTV",
                Observaciones = "Limpieza de domo, revisión de enfoque y conectividad.",
                CreatedAt = DateTime.Now,
                UpdatedAt = DateTime.Now
            });

            _items.Add(new MaintenanceItem
            {
                Id = Guid.NewGuid().ToString("N"),
                Equipo = "Servidor administrativo",
                Ubicacion = "Oficina administración",
                Tipo = "Software / Sistema",
                Prioridad = "Crítica",
                Estado = "Pendiente",
                FechaProgramada = DateTime.Today.AddDays(-1),
                Responsable = "Soporte IT",
                Observaciones = "Revisión de backups, espacio en disco y actualizaciones pendientes.",
                CreatedAt = DateTime.Now,
                UpdatedAt = DateTime.Now
            });
        }

        private void ExportTxt()
        {
            try
            {
                SaveFileDialog dialog = new SaveFileDialog();
                dialog.Title = "Exportar reporte de mantenimientos";
                dialog.Filter = "Archivo de texto (*.txt)|*.txt";
                dialog.FileName = "ZERNYX_Maintenance_Report_" + DateTime.Now.ToString("yyyyMMdd_HHmm") + ".txt";

                if (dialog.ShowDialog() != DialogResult.OK)
                {
                    return;
                }

                StringBuilder sb = new StringBuilder();

                sb.AppendLine("============================================================");
                sb.AppendLine("ZERNYX MAINTENANCE PLANNER · REPORTE");
                sb.AppendLine("============================================================");
                sb.AppendLine("Fecha de exportación: " + DateTime.Now.ToString("dd/MM/yyyy HH:mm"));
                sb.AppendLine("Total de registros: " + _items.Count);
                sb.AppendLine("============================================================");
                sb.AppendLine();

                foreach (MaintenanceItem item in _items.OrderBy(x => x.FechaProgramada))
                {
                    sb.AppendLine("ID: " + item.Id);
                    sb.AppendLine("Equipo / Activo: " + item.Equipo);
                    sb.AppendLine("Ubicación: " + item.Ubicacion);
                    sb.AppendLine("Tipo: " + item.Tipo);
                    sb.AppendLine("Prioridad: " + item.Prioridad);
                    sb.AppendLine("Estado: " + item.Estado);
                    sb.AppendLine("Fecha programada: " + item.FechaProgramada.ToString("dd/MM/yyyy"));
                    sb.AppendLine("Responsable: " + item.Responsable);
                    sb.AppendLine("Vencimiento: " + item.DueVisual);
                    sb.AppendLine("Observaciones: " + item.Observaciones);
                    sb.AppendLine("------------------------------------------------------------");
                }

                File.WriteAllText(dialog.FileName, sb.ToString(), Encoding.UTF8);

                MessageBox.Show(
                    "Reporte exportado correctamente.",
                    "Exportación completa",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information
                );

                lblStatus.Text = "Reporte exportado: " + dialog.FileName;
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "No se pudo exportar el reporte.\n\nDetalle técnico:\n" + ex.Message,
                    "Error de exportación",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error
                );
            }
        }

        private void PaintLightBorder(object sender, PaintEventArgs e)
        {
            Control control = (Control)sender;

            using (Pen pen = new Pen(Border, 1))
            {
                Rectangle rect = new Rectangle(0, 0, control.Width - 1, control.Height - 1);
                e.Graphics.DrawRectangle(pen, rect);
            }
        }

        private void PaintDarkBorder(object sender, PaintEventArgs e)
        {
            Control control = (Control)sender;

            using (Pen pen = new Pen(BorderDark, 1))
            {
                Rectangle rect = new Rectangle(0, 0, control.Width - 1, control.Height - 1);
                e.Graphics.DrawRectangle(pen, rect);
            }
        }

        private void PaintSideInnerBorder(object sender, PaintEventArgs e)
        {
            Control control = (Control)sender;

            using (Pen pen = new Pen(Color.FromArgb(48, 48, 48), 1))
            {
                Rectangle rect = new Rectangle(0, 0, control.Width - 1, control.Height - 1);
                e.Graphics.DrawRectangle(pen, rect);
            }
        }
    }

    public class MaintenanceItem
    {
        public string Id { get; set; } = "";
        public string Equipo { get; set; } = "";
        public string Ubicacion { get; set; } = "";
        public string Tipo { get; set; } = "";
        public string Prioridad { get; set; } = "";
        public string Estado { get; set; } = "";
        public DateTime FechaProgramada { get; set; } = DateTime.Today;
        public string Responsable { get; set; } = "";
        public string Observaciones { get; set; } = "";
        public DateTime CreatedAt { get; set; } = DateTime.Now;
        public DateTime UpdatedAt { get; set; } = DateTime.Now;

        public string FechaProgramadaVisual
        {
            get
            {
                return FechaProgramada.ToString("dd/MM/yyyy");
            }
        }

        public bool IsOverdue
        {
            get
            {
                return FechaProgramada.Date < DateTime.Today &&
                       Estado != "Completado" &&
                       Estado != "Cancelado";
            }
        }

        public bool IsDueSoon
        {
            get
            {
                return FechaProgramada.Date >= DateTime.Today &&
                       FechaProgramada.Date <= DateTime.Today.AddDays(7) &&
                       Estado != "Completado" &&
                       Estado != "Cancelado";
            }
        }

        public string DueVisual
        {
            get
            {
                if (Estado == "Completado")
                {
                    return "Finalizado";
                }

                if (Estado == "Cancelado")
                {
                    return "Cancelado";
                }

                if (IsOverdue)
                {
                    int days = (DateTime.Today - FechaProgramada.Date).Days;
                    return "Vencido +" + days + "d";
                }

                if (FechaProgramada.Date == DateTime.Today)
                {
                    return "Hoy";
                }

                if (IsDueSoon)
                {
                    int days = (FechaProgramada.Date - DateTime.Today).Days;
                    return "En " + days + "d";
                }

                return "Programado";
            }
        }

        public string StatusVisual
        {
            get
            {
                if (Estado == "Completado")
                {
                    return "● Completado";
                }

                if (Estado == "En curso")
                {
                    return "● En curso";
                }

                if (Estado == "Cancelado")
                {
                    return "○ Cancelado";
                }

                if (Estado == "Postergado")
                {
                    return "○ Postergado";
                }

                return "○ Pendiente";
            }
        }

        public int PrioridadRank
        {
            get
            {
                if (Prioridad == "Crítica") return 0;
                if (Prioridad == "Alta") return 1;
                if (Prioridad == "Media") return 2;
                return 3;
            }
        }
    }
}