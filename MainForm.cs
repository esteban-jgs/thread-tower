using System;
using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;
using System.Linq;

namespace ElevatorControlSystem
{
    public partial class MainForm : Form
    {
        private List<Building> _buildings;
        private const int FLOOR_HEIGHT = 40;
        private const int ELEVATOR_WIDTH = 60;
        private const int BUILDING_WIDTH = 200;
        private const int BUILDING_MARGIN = 20;
        private const int REQUEST_PANEL_WIDTH = 260;
        private const int MAIN_MARGIN = 30;
        private Font _fontTitulo = new Font(FontFamily.GenericSansSerif, 14, FontStyle.Bold);
        private Font _fontSubtitulo = new Font(FontFamily.GenericSansSerif, 10, FontStyle.Bold);
        private Font _fontNormal = new Font(FontFamily.GenericSansSerif, 9);
        private Font _fontPeque = new Font(FontFamily.GenericSansSerif, 7);
        private Brush _brushFondoEdificio = new SolidBrush(Color.FromArgb(240, 240, 255));
        private Brush _brushAscensor = new SolidBrush(Color.LightSkyBlue);
        private Brush _brushAscensorEspecial = new SolidBrush(Color.OrangeRed);
        private Brush _brushAscensorMoviendo = new SolidBrush(Color.LightGreen);
        private Brush _brushPuertaAbierta = new SolidBrush(Color.Yellow);
        private Brush _brushTexto = Brushes.Black;
        private Brush _brushTextoEspecial = Brushes.DarkRed;
        private Pen _penEdificio = new Pen(Color.DarkBlue, 2);
        private Pen _penAscensor = new Pen(Color.Black, 1);
        private readonly Color _colorFondoEdificio = Color.FromArgb(245, 247, 255);
        private readonly Color _colorBordeEdificio = Color.FromArgb(80, 120, 200);
        private readonly Color _colorSombra = Color.FromArgb(60, 60, 60, 60);
        private readonly Color _colorPanelLateral = Color.FromArgb(250, 250, 255);
        private readonly Color _colorBordePanelLateral = Color.FromArgb(120, 120, 180);
        private readonly int _radioBorde = 16;
        private readonly int _sombraOffset = 6;
        private Panel _controlPanel;
        private NumericUpDown _buildingSelector;
        private NumericUpDown _floorSelector;
        private NumericUpDown _elevatorSelector;
        private NumericUpDown _speedSelector;
        private CheckBox _specialOrderCheckbox;
        private TextBox _specialOrderCode;
        private Button _requestButton;
        private Button _pauseButton;
        private Button _resumeButton;
        private Button _emergencyStopButton;
        private Button _openDoorButton;
        private Button _closeDoorButton;
        private Button _groundFloorButton;
        private Button _topFloorButton;

        public MainForm()
        {
            InitializeComponent();
            _buildings = new List<Building>();
            this.DoubleBuffered = true;
            this.BackColor = Color.White;
        }

        private void InitializeComponent()
        {
            this.SuspendLayout();
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1700, 900);
            this.Padding = new Padding(MAIN_MARGIN);
            this.Name = "MainForm";
            this.Text = "Sistema de Control de Ascensores";
            this.Paint += new System.Windows.Forms.PaintEventHandler(this.MainForm_Paint);

            // Panel de control
            _controlPanel = new Panel
            {
                Location = new Point(this.ClientSize.Width - 320 - MAIN_MARGIN, MAIN_MARGIN),
                Size = new Size(300, this.ClientSize.Height - 2 * MAIN_MARGIN),
                BackColor = Color.FromArgb(245, 247, 255),
                BorderStyle = BorderStyle.FixedSingle,
                Anchor = AnchorStyles.Top | AnchorStyles.Right | AnchorStyles.Bottom
            };
            int y = 24;
            int labelWidth = 120;
            int controlWidth = 120;
            int leftMargin = 20;
            int verticalSpacing = 18;

            // Edificio
            var edificioLabel = new Label { Text = "Edificio:", Location = new Point(leftMargin, y), Width = labelWidth };
            _buildingSelector = new NumericUpDown { Location = new Point(leftMargin + labelWidth, y), Minimum = 1, Maximum = 4, Value = 1, Width = controlWidth, ReadOnly = true, TabStop = false, Increment = 1 }; 
            _buildingSelector.ValueChanged += Selector_ValueChanged;
            y += 40 + verticalSpacing;
            // Piso
            var pisoLabel = new Label { Text = "Piso:", Location = new Point(leftMargin, y), Width = labelWidth };
            _floorSelector = new NumericUpDown { Location = new Point(leftMargin + labelWidth, y), Minimum = 3, Maximum = 10, Value = 3, Width = controlWidth, ReadOnly = true, TabStop = false, Increment = 1 };
            _floorSelector.ValueChanged += Selector_ValueChanged;
            y += 40 + verticalSpacing;
            // Ascensor
            var ascensorLabel = new Label { Text = "Ascensor:", Location = new Point(leftMargin, y), Width = labelWidth };
            _elevatorSelector = new NumericUpDown { Location = new Point(leftMargin + labelWidth, y), Minimum = 1, Maximum = 4, Value = 1, Width = controlWidth, ReadOnly = true, TabStop = false, Increment = 1 };
            _elevatorSelector.ValueChanged += Selector_ValueChanged;
            y += 40 + verticalSpacing;
            // Velocidad
            var velocidadLabel = new Label { Text = "Velocidad (ms):", Location = new Point(leftMargin, y), Width = labelWidth };
            _speedSelector = new NumericUpDown { Location = new Point(leftMargin + labelWidth, y), Minimum = 100, Maximum = 5000, Value = 1000, Increment = 100, Width = controlWidth, ReadOnly = true, TabStop = false };
            y += 40 + verticalSpacing;
            // Orden especial
            _specialOrderCheckbox = new CheckBox { Text = "Orden especial", Location = new Point(leftMargin, y), Width = 120 };
            _specialOrderCode = new TextBox { Location = new Point(leftMargin + labelWidth, y), Width = controlWidth, PasswordChar = '*', PlaceholderText = "Código" };
            _specialOrderCode.MaxLength = 4;
            _specialOrderCode.KeyPress += (s, e) => { if (!char.IsDigit(e.KeyChar) && !char.IsControl(e.KeyChar)) e.Handled = true; };
            y += 40 + verticalSpacing;
            // Botones rápidos y puertas
            _groundFloorButton = new Button { Text = "Ir a Planta Baja", Location = new Point(leftMargin, y), Size = new Size(120, 30) };
            _topFloorButton = new Button { Text = "Ir a Azotea", Location = new Point(leftMargin + 140, y), Size = new Size(120, 30) };
            y += 40 + verticalSpacing;
            _openDoorButton = new Button { Text = "Abrir Puerta", Location = new Point(leftMargin, y), Size = new Size(120, 30) };
            _closeDoorButton = new Button { Text = "Cerrar Puerta", Location = new Point(leftMargin + 140, y), Size = new Size(120, 30) };
            y += 50 + verticalSpacing;
            // Botones de control global
            _requestButton = new Button { Text = "Solicitar Ascensor", Location = new Point(leftMargin, y), Size = new Size(240, 40), BackColor = Color.LightSkyBlue, Font = new Font(FontFamily.GenericSansSerif, 10, FontStyle.Bold) };
            y += 50 + verticalSpacing;
            _pauseButton = new Button { Text = "Pausar Todo", Location = new Point(leftMargin, y), Size = new Size(110, 35), BackColor = Color.LightYellow };
            _resumeButton = new Button { Text = "Reanudar", Location = new Point(leftMargin + 130, y), Size = new Size(110, 35), BackColor = Color.LightGreen };
            y += 50 + verticalSpacing;
            _emergencyStopButton = new Button { Text = "PARO DE EMERGENCIA", Location = new Point(leftMargin, y), Size = new Size(240, 40), BackColor = Color.Red, ForeColor = Color.White, Font = new Font(FontFamily.GenericSansSerif, 10, FontStyle.Bold) };

            // Eventos
            _requestButton.Click += RequestButton_Click;
            _pauseButton.Click += PauseButton_Click;
            _resumeButton.Click += ResumeButton_Click;
            _emergencyStopButton.Click += EmergencyStopButton_Click;
            _groundFloorButton.Click += GroundFloorButton_Click;
            _topFloorButton.Click += TopFloorButton_Click;
            _openDoorButton.Click += OpenDoorButton_Click;
            _closeDoorButton.Click += CloseDoorButton_Click;

            _controlPanel.Controls.AddRange(new Control[] {
                edificioLabel, _buildingSelector,
                pisoLabel, _floorSelector,
                ascensorLabel, _elevatorSelector,
                velocidadLabel, _speedSelector,
                _specialOrderCheckbox, _specialOrderCode,
                _groundFloorButton, _topFloorButton,
                _openDoorButton, _closeDoorButton,
                _requestButton, _pauseButton, _resumeButton, _emergencyStopButton
            });
            this.Controls.Add(_controlPanel);
            this.ResumeLayout(false);
        }

        private void MainForm_Paint(object? sender, PaintEventArgs e)
        {
            e.Graphics.Clear(Color.White);
            DrawTitulo(e.Graphics);
            DrawBuildings(e.Graphics);
            DrawRequestPanel(e.Graphics);
        }

        private void DrawTitulo(Graphics g)
        {
            g.DrawString("Visualización de Edificios y Ascensores", _fontTitulo, _brushTexto, 20, 10);
            g.DrawString("Leyenda:", _fontSubtitulo, _brushTexto, 20, 40);
            g.FillRectangle(_brushAscensor, 110, 40, 20, 15);
            g.DrawString("Ascensor normal", _fontNormal, _brushTexto, 135, 40);
            g.FillRectangle(_brushAscensorMoviendo, 250, 40, 20, 15);
            g.DrawString("Ascensor moviéndose", _fontNormal, _brushTexto, 275, 40);
            g.FillRectangle(_brushAscensorEspecial, 410, 40, 20, 15);
            g.DrawString("Orden especial", _fontNormal, _brushTextoEspecial, 435, 40);
            g.FillRectangle(_brushPuertaAbierta, 550, 40, 20, 15);
            g.DrawString("Puerta abierta", _fontNormal, _brushTexto, 575, 40);
        }

        private void DrawBuildings(Graphics g)
        {
            int yOffset = 100;
            for (int i = 0; i < _buildings.Count; i++)
            {
                var building = _buildings[i];
                int x = i * (BUILDING_WIDTH + BUILDING_MARGIN) + BUILDING_MARGIN;
                int y = yOffset;
                int buildingHeight = building.NumberOfFloors * FLOOR_HEIGHT;

                // Sombra edificio
                DrawRoundedRect(g, new Rectangle(x + _sombraOffset, y + _sombraOffset, BUILDING_WIDTH, buildingHeight), _radioBorde, new SolidBrush(_colorSombra));
                // Fondo edificio
                DrawRoundedRect(g, new Rectangle(x, y, BUILDING_WIDTH, buildingHeight), _radioBorde, new SolidBrush(_colorFondoEdificio));
                // Borde edificio
                using (var pen = new Pen(_colorBordeEdificio, 2))
                    DrawRoundedRect(g, new Rectangle(x, y, BUILDING_WIDTH, buildingHeight), _radioBorde, null, pen);
                // Título edificio
                g.DrawString($"Edificio {building.Id}", _fontSubtitulo, _brushTexto, x + 10, y - 30);

                // Pisos y paneles
                for (int floor = 0; floor < building.NumberOfFloors; floor++)
                {
                    int pisoY = y + (building.NumberOfFloors - floor - 1) * FLOOR_HEIGHT;
                    g.DrawLine(new Pen(Color.FromArgb(200, 200, 220)), x + 10, pisoY, x + BUILDING_WIDTH - 10, pisoY);
                    g.DrawString($"Piso {floor + 1}", _fontNormal, _brushTexto, x + 18, pisoY + 8);
                    // Panel de botones en el piso
                    DrawFloorPanel(g, x + BUILDING_WIDTH - 40, pisoY + 8);
                }

                // Ascensores
                for (int j = 0; j < building.Elevators.Count; j++)
                {
                    var elevator = building.Elevators[j];
                    int elevatorX = x + 18 + j * (ELEVATOR_WIDTH + 8);
                    int elevatorY = y + (building.NumberOfFloors - elevator.CurrentFloor) * FLOOR_HEIGHT + 8;
                    Brush brushAscensor = elevator.IsSpecialOrderActive ? _brushAscensorEspecial :
                        elevator.IsMoving ? _brushAscensorMoviendo : _brushAscensor;
                    DrawRoundedRect(g, new Rectangle(elevatorX, elevatorY, ELEVATOR_WIDTH, FLOOR_HEIGHT - 16), 8, brushAscensor);
                    using (var pen = new Pen(Color.FromArgb(120, 120, 120), 1))
                        DrawRoundedRect(g, new Rectangle(elevatorX, elevatorY, ELEVATOR_WIDTH, FLOOR_HEIGHT - 16), 8, null, pen);
                    // Puerta abierta
                    if (elevator.IsDoorOpen)
                        g.FillRectangle(_brushPuertaAbierta, elevatorX, elevatorY, ELEVATOR_WIDTH, 10);
                    // Número y estado
                    g.DrawString($"A{elevator.Id}", _fontNormal, _brushTexto, elevatorX + 8, elevatorY + 6);
                    string status = elevator.IsSpecialOrderActive ? "Especial" :
                        elevator.IsMoving ? "Moviendo" : "En espera";
                    g.DrawString(status, _fontPeque, _brushTexto, elevatorX + 8, elevatorY + FLOOR_HEIGHT - 32);
                }
            }
        }

        private void DrawFloorPanel(Graphics g, int x, int y)
        {
            // Botón subir
            g.FillRectangle(Brushes.LightGray, x, y, 15, 15);
            g.DrawRectangle(Pens.Black, x, y, 15, 15);
            g.DrawString("▲", _fontPeque, Brushes.Black, x + 2, y);
            // Botón bajar
            g.FillRectangle(Brushes.LightGray, x, y + 20, 15, 15);
            g.DrawRectangle(Pens.Black, x, y + 20, 15, 15);
            g.DrawString("▼", _fontPeque, Brushes.Black, x + 2, y + 20);
        }

        private void DrawRequestPanel(Graphics g)
        {
            int panelX = _buildings.Count * (BUILDING_WIDTH + BUILDING_MARGIN) + BUILDING_MARGIN + 20;
            int y = 100;
            int panelW = REQUEST_PANEL_WIDTH;
            int panelH = this.ClientSize.Height - y - 40;
            // Sombra
            DrawRoundedRect(g, new Rectangle(panelX + _sombraOffset, y + _sombraOffset, panelW, panelH), _radioBorde, new SolidBrush(_colorSombra));
            // Fondo
            DrawRoundedRect(g, new Rectangle(panelX, y, panelW, panelH), _radioBorde, new SolidBrush(_colorPanelLateral));
            // Borde
            using (var pen = new Pen(_colorBordePanelLateral, 2))
                DrawRoundedRect(g, new Rectangle(panelX, y, panelW, panelH), _radioBorde, null, pen);
            g.DrawString("Solicitudes y Estado", _fontSubtitulo, _brushTexto, panelX + 18, y + 18);
            int yText = y + 54;
            foreach (var building in _buildings)
            {
                g.DrawString($"Edificio {building.Id}", _fontNormal, _brushTexto, panelX + 18, yText);
                yText += 22;
                foreach (var elevator in building.Elevators)
                {
                    string estado = elevator.IsSpecialOrderActive ? "(Especial)" : elevator.IsMoving ? "(Moviendo)" : "(En espera)";
                    string puerta = elevator.IsDoorOpen ? "Puerta: Abierta" : "Puerta: Cerrada";
                    g.DrawString($"Ascensor {elevator.Id} {estado}", _fontNormal, _brushTexto, panelX + 36, yText);
                    yText += 18;
                    g.DrawString($"Piso actual: {elevator.CurrentFloor}  |  {puerta}", _fontPeque, _brushTexto, panelX + 54, yText);
                    yText += 16;
                }
                yText += 12;
            }
        }

        // Dibuja un rectángulo redondeado con o sin relleno y/o borde
        private void DrawRoundedRect(Graphics g, Rectangle rect, int radius, Brush? fill = null, Pen? border = null)
        {
            using (var path = new System.Drawing.Drawing2D.GraphicsPath())
            {
                path.AddArc(rect.X, rect.Y, radius, radius, 180, 90);
                path.AddArc(rect.Right - radius, rect.Y, radius, radius, 270, 90);
                path.AddArc(rect.Right - radius, rect.Bottom - radius, radius, radius, 0, 90);
                path.AddArc(rect.X, rect.Bottom - radius, radius, radius, 90, 90);
                path.CloseFigure();
                if (fill != null) g.FillPath(fill, path);
                if (border != null) g.DrawPath(border, path);
            }
        }

        public void InitializeBuildings(int numberOfBuildings, int floorsPerBuilding, int elevatorsPerBuilding)
        {
            _buildings.Clear();
            for (int i = 0; i < numberOfBuildings; i++)
            {
                var building = new Building(i + 1, floorsPerBuilding, elevatorsPerBuilding);
                building.OnElevatorStateChanged += Building_OnElevatorStateChanged;
                _buildings.Add(building);
            }
            this.Invalidate();
        }

        private void Building_OnElevatorStateChanged(object? sender, BuildingEventArgs e)
        {
            this.Invalidate();
        }

        public void RequestElevator(int buildingId, int floor, int elevatorId, bool isSpecialOrder = false, string? specialCode = null)
        {
            if (buildingId < 1 || buildingId > _buildings.Count)
                return;

            var building = _buildings[buildingId - 1];
            building.RequestElevator(floor, elevatorId, isSpecialOrder, specialCode);
        }

        public void PauseSystem()
        {
            foreach (var building in _buildings)
            {
                building.PauseAll();
            }
        }

        public void ResumeSystem()
        {
            foreach (var building in _buildings)
            {
                building.ResumeAll();
            }
        }

        public void EmergencyStop()
        {
            foreach (var building in _buildings)
            {
                building.EmergencyStop();
            }
        }

        public void OpenDoor(int buildingId, int elevatorId)
        {
            if (buildingId < 1 || buildingId > _buildings.Count)
                return;

            var building = _buildings[buildingId - 1];
            building.OpenElevatorDoor(elevatorId);
        }

        public void CloseDoor(int buildingId, int elevatorId)
        {
            if (buildingId < 1 || buildingId > _buildings.Count)
                return;

            var building = _buildings[buildingId - 1];
            building.CloseElevatorDoor(elevatorId);
        }

        private void RequestButton_Click(object? sender, EventArgs e)
        {
            bool isSpecialOrder = _specialOrderCheckbox.Checked && _specialOrderCode.Text == "1234";
            RequestElevator((int)_buildingSelector.Value, (int)_floorSelector.Value, (int)_elevatorSelector.Value, isSpecialOrder);
            SetElevatorSpeed((int)_buildingSelector.Value, (int)_elevatorSelector.Value, (int)_speedSelector.Value);
        }

        private void PauseButton_Click(object? sender, EventArgs e) => PauseSystem();

        private void ResumeButton_Click(object? sender, EventArgs e) => ResumeSystem();

        private void EmergencyStopButton_Click(object? sender, EventArgs e) => EmergencyStop();

        private void GroundFloorButton_Click(object? sender, EventArgs e)
        {
            _floorSelector.Value = 1;
            RequestButton_Click(sender, e);
        }

        private void TopFloorButton_Click(object? sender, EventArgs e)
        {
            _floorSelector.Value = _floorSelector.Maximum;
            RequestButton_Click(sender, e);
        }

        private void OpenDoorButton_Click(object? sender, EventArgs e)
        {
            OpenDoor((int)_buildingSelector.Value, (int)_elevatorSelector.Value);
        }

        private void CloseDoorButton_Click(object? sender, EventArgs e)
        {
            CloseDoor((int)_buildingSelector.Value, (int)_elevatorSelector.Value);
        }

        private void Selector_ValueChanged(object? sender, EventArgs e)
        {
            var n = sender as NumericUpDown;
            if (n == null) return;
            if (n == _buildingSelector && (n.Value < 1 || n.Value > 4))
            {
                MessageBox.Show("El número de edificio debe estar entre 1 y 4.", "Valor fuera de rango", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                n.Value = Math.Min(Math.Max(n.Value, 1), 4);
            }
            if (n == _floorSelector && (n.Value < 3 || n.Value > 10))
            {
                MessageBox.Show("El número de piso debe estar entre 3 y 10.", "Valor fuera de rango", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                n.Value = Math.Min(Math.Max(n.Value, 3), 10);
            }
            if (n == _elevatorSelector && (n.Value < 1 || n.Value > 4))
            {
                MessageBox.Show("El número de ascensor debe estar entre 1 y 4.", "Valor fuera de rango", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                n.Value = Math.Min(Math.Max(n.Value, 1), 4);
            }
        }

        public void SetElevatorSpeed(int buildingId, int elevatorId, int speed)
        {
            var building = _buildings.Find(b => b.Id == buildingId);
            building?.SetElevatorSpeed(elevatorId, speed);
        }
    }
} 