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
        private const int FLOOR_HEIGHT = 48;
        private const int ELEVATOR_WIDTH = 90;
        private const int BUILDING_WIDTH = 320;
        private const int BUILDING_MARGIN = 64;
        private const int REQUEST_PANEL_WIDTH = 280;
        private const int MAIN_MARGIN = 48;
        private const int PANEL_MARGIN = 32;
        private const int RIGHT_MARGIN = 40;
        private Font _fontTitulo = new Font(FontFamily.GenericSansSerif, 14, FontStyle.Bold);
        private Font _fontSubtitulo = new Font(FontFamily.GenericSansSerif, 10, FontStyle.Bold);
        private Font _fontNormal = new Font(FontFamily.GenericSansSerif, 8);
        private Font _fontPeque = new Font(FontFamily.GenericSansSerif, 7);
        private Brush _brushFondoEdificio = new SolidBrush(Color.FromArgb(252, 252, 255));
        private Brush _brushAscensor = new SolidBrush(Color.FromArgb(180, 220, 255));
        private Brush _brushAscensorEspecial = new SolidBrush(Color.FromArgb(255, 180, 120));
        private Brush _brushAscensorMoviendo = new SolidBrush(Color.FromArgb(180, 255, 180));
        private Brush _brushPuertaAbierta = new SolidBrush(Color.FromArgb(255, 255, 180));
        private Brush _brushTexto = Brushes.Black;
        private Brush _brushTextoEspecial = Brushes.DarkRed;
        private Pen _penEdificio = new Pen(Color.DarkBlue, 2);
        private Pen _penAscensor = new Pen(Color.Black, 1);
        private readonly Color _colorFondoEdificio = Color.FromArgb(252, 252, 255);
        private readonly Color _colorBordeEdificio = Color.FromArgb(180, 200, 240);
        private readonly Color _colorSombra = Color.FromArgb(30, 60, 60, 60);
        private readonly Color _colorPanelLateral = Color.FromArgb(250, 250, 255);
        private readonly Color _colorBordePanelLateral = Color.FromArgb(180, 180, 220);
        private readonly int _radioBorde = 16;
        private readonly int _sombraOffset = 8;
        private Panel _controlPanel = null!;
        private NumericUpDown _buildingSelector = null!;
        private NumericUpDown _floorSelector = null!;
        private NumericUpDown _elevatorSelector = null!;
        private NumericUpDown _speedSelector = null!;
        private CheckBox _specialOrderCheckbox = null!;
        private TextBox _specialOrderCode = null!;
        private Button _requestButton = null!;
        private Button _pauseButton = null!;
        private Button _resumeButton = null!;
        private Button _emergencyStopButton = null!;
        private Button _openDoorButton = null!;
        private Button _closeDoorButton = null!;
        private Button _groundFloorButton = null!;
        private Button _topFloorButton = null!;
        private Button _restartButton = null!;
        private int _clickedBuildingId = -1;
        private int _clickedFloorId = -1;

        public MainForm()
        {
            InitializeComponent();
            _buildings = new List<Building>();
            this.DoubleBuffered = true;
            this.BackColor = Color.White;
            this.Resize += MainForm_Resize;
        }

        private void InitializeComponent()
        {
            this.SuspendLayout();
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1920, 1080);
            this.Padding = new Padding(MAIN_MARGIN);
            this.Name = "MainForm";
            this.Text = "Sistema de Control de Ascensores";
            this.Paint += new System.Windows.Forms.PaintEventHandler(this.MainForm_Paint);
            // Botón para volver al menú
            _restartButton = new Button
            {
                Text = "Volver al menú",
                Size = new System.Drawing.Size(180, 40),
                BackColor = System.Drawing.Color.LightGray,
                Font = new Font(FontFamily.GenericSansSerif, 10, FontStyle.Bold),
                Anchor = AnchorStyles.Left | AnchorStyles.Bottom
            };
            _restartButton.Click += RestartButton_Click;
            this.Controls.Add(_restartButton);
            _restartButton.BringToFront();
            this.ResumeLayout(false);
        }

        private void MainForm_Resize(object? sender, EventArgs e)
        {
            _restartButton.Location = new System.Drawing.Point(MAIN_MARGIN, this.ClientSize.Height - _restartButton.Height - 20);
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
            g.DrawString("Sistema de Control de Ascensores", _fontTitulo, _brushTexto, MAIN_MARGIN, MAIN_MARGIN);
            
            int leyendaY = MAIN_MARGIN + 40;
            int leyendaX = MAIN_MARGIN;
            int leyendaSpacing = 200;
            
            g.FillRectangle(_brushAscensor, leyendaX, leyendaY, 20, 15);
            g.DrawString("Ascensor normal", _fontNormal, _brushTexto, leyendaX + 25, leyendaY);
            
            g.FillRectangle(_brushAscensorMoviendo, leyendaX, leyendaY + 25, 20, 15);
            g.DrawString("Ascensor en movimiento", _fontNormal, _brushTexto, leyendaX + 25, leyendaY + 25);
            
            g.FillRectangle(_brushAscensorEspecial, leyendaX + leyendaSpacing, leyendaY, 20, 15);
            g.DrawString("Orden especial", _fontNormal, _brushTextoEspecial, leyendaX + leyendaSpacing + 25, leyendaY);
            
            g.FillRectangle(_brushPuertaAbierta, leyendaX + leyendaSpacing, leyendaY + 25, 20, 15);
            g.DrawString("Puerta abierta", _fontNormal, _brushTexto, leyendaX + leyendaSpacing + 25, leyendaY + 25);
        }

        private void DrawBuildings(Graphics g)
        {
            int yOffset = MAIN_MARGIN + 140;
            for (int i = 0; i < _buildings.Count; i++)
            {
                var building = _buildings[i];
                int x = i * (BUILDING_WIDTH + BUILDING_MARGIN) + BUILDING_MARGIN;
                int y = yOffset;
                int buildingHeight = building.NumberOfFloors * FLOOR_HEIGHT + 32;

                DrawRoundedRect(g, new Rectangle(x + _sombraOffset, y + _sombraOffset, BUILDING_WIDTH, buildingHeight), _radioBorde, new SolidBrush(_colorSombra));

                DrawRoundedRect(g, new Rectangle(x, y, BUILDING_WIDTH, buildingHeight), _radioBorde, new SolidBrush(_colorFondoEdificio));

                using (var pen = new Pen(_colorBordeEdificio, 2))
                    DrawRoundedRect(g, new Rectangle(x, y, BUILDING_WIDTH, buildingHeight), _radioBorde, null, pen);
                g.DrawString($"Edificio {building.Id}", _fontSubtitulo, _brushTexto, x + 24, y - 36);

                for (int floor = 0; floor < building.NumberOfFloors; floor++)
                {
                    int pisoY = y + (building.NumberOfFloors - floor - 1) * FLOOR_HEIGHT + 16;
                    g.DrawLine(new Pen(Color.FromArgb(220, 220, 240), 1), x + 24, pisoY, x + BUILDING_WIDTH - 24, pisoY);
                    g.DrawString($"Piso {floor + 1}", _fontNormal, _brushTexto, x + 32, pisoY + 8);
                    DrawFloorPanel(g, x + BUILDING_WIDTH - 44, pisoY + 8);
                }

                int totalElevatorSpace = (BUILDING_WIDTH - 64);
                int elevatorSpacing = 0;
                if (building.Elevators.Count > 1)
                    elevatorSpacing = (totalElevatorSpace - (ELEVATOR_WIDTH * building.Elevators.Count)) / (building.Elevators.Count - 1);
                else
                    elevatorSpacing = 0;
                for (int j = 0; j < building.Elevators.Count; j++)
                {
                    var elevator = building.Elevators[j];
                    int elevatorX = x + 32 + j * (ELEVATOR_WIDTH + elevatorSpacing);
                    int elevatorY = y + (building.NumberOfFloors - elevator.CurrentFloor) * FLOOR_HEIGHT + 24;
                    Brush brushAscensor = elevator.IsSpecialOrderActive ? _brushAscensorEspecial :
                        elevator.IsMoving ? _brushAscensorMoviendo : _brushAscensor;
                    DrawRoundedRect(g, new Rectangle(elevatorX, elevatorY, ELEVATOR_WIDTH, FLOOR_HEIGHT - 16), 10, brushAscensor);
                    using (var pen = new Pen(Color.FromArgb(120, 120, 120), 1))
                        DrawRoundedRect(g, new Rectangle(elevatorX, elevatorY, ELEVATOR_WIDTH, FLOOR_HEIGHT - 16), 10, null, pen);
                    if (elevator.IsDoorOpen)
                    {
                        g.FillRectangle(_brushPuertaAbierta, elevatorX, elevatorY, ELEVATOR_WIDTH, 16);
                        g.DrawString("PUERTA ABIERTA", _fontPeque, _brushTexto, elevatorX + 6, elevatorY + 2);
                    }
                    g.DrawString($"Ascensor {elevator.Id}", _fontNormal, _brushTexto, elevatorX + 8, elevatorY + 8);
                    string status = elevator.IsSpecialOrderActive ? "ORDEN ESPECIAL" :
                        elevator.IsMoving ? "EN MOVIMIENTO" : "EN ESPERA";
                    g.DrawString(status, _fontPeque, _brushTexto, elevatorX + 8, elevatorY + FLOOR_HEIGHT - 28);
                    g.DrawString($"Piso: {elevator.CurrentFloor}", _fontPeque, _brushTexto, elevatorX + 8, elevatorY + FLOOR_HEIGHT - 16);
                    if (elevator.NextRequest != null)
                    {
                        g.DrawString($"Próximo: Piso {elevator.NextRequest}", _fontPeque, _brushTexto, elevatorX + 8, elevatorY + FLOOR_HEIGHT - 6);
                    }
                }
            }
            foreach (var building in _buildings)
    {
        int buildingIndex = building.Id - 1;
        int buildingX = buildingIndex * (BUILDING_WIDTH + BUILDING_MARGIN) + BUILDING_MARGIN;
        int buildingY = yOffset;

        foreach (var elevator in building.Elevators)
        {
            var pendingRequests = elevator.PendingRequests;
            
            foreach (var request in pendingRequests)
            {
                int floorY = buildingY + (building.NumberOfFloors - request.TargetFloor) * FLOOR_HEIGHT + 16;
                int indicatorX = buildingX + BUILDING_WIDTH - 60;
                int indicatorY = floorY + 15;

                g.FillEllipse(Brushes.Orange, indicatorX, indicatorY, 10, 10);
            }
        }
    }
        }

        private void DrawFloorPanel(Graphics g, int x, int y)
        {
            g.FillRectangle(Brushes.LightGray, x, y, 15, 15);
            g.DrawRectangle(Pens.Black, x, y, 15, 15);
            g.DrawString("▲", _fontPeque, Brushes.Black, x + 2, y);
            g.FillRectangle(Brushes.LightGray, x, y + 20, 15, 15);
            g.DrawRectangle(Pens.Black, x, y + 20, 15, 15);
            g.DrawString("▼", _fontPeque, Brushes.Black, x + 2, y + 20);    
        }

        public void CallElevatorToFloor(int buildingId, int floor)
        {
            if (buildingId < 1 || buildingId > _buildings.Count)
            return;

            var building = _buildings[buildingId - 1];
            building.CallElevatorToFloor(floor);
    
   
            this.Invalidate();
        }

        protected override void OnMouseClick(MouseEventArgs e)
{
    base.OnMouseClick(e);
    
    int yOffset = MAIN_MARGIN + 140;
    
    for (int i = 0; i < _buildings.Count; i++)
    {
        var building = _buildings[i];
        int buildingX = i * (BUILDING_WIDTH + BUILDING_MARGIN) + BUILDING_MARGIN;
        int buildingY = yOffset;
        
        for (int floor = 0; floor < building.NumberOfFloors; floor++)
        {
            int floorY = buildingY + (building.NumberOfFloors - floor - 1) * FLOOR_HEIGHT + 16;
            int buttonX = buildingX + BUILDING_WIDTH - 44;
            int buttonY = floorY + 8;
            
            Rectangle upButtonRect = new Rectangle(buttonX, buttonY, 15, 15);
            if (upButtonRect.Contains(e.Location))
            {
                CallElevatorToFloor(i + 1, floor + 1);
                return;
            }
            
            Rectangle downButtonRect = new Rectangle(buttonX, buttonY + 20, 15, 15);
            if (downButtonRect.Contains(e.Location))
            {
                CallElevatorToFloor(i + 1, floor + 1);
                return;
            }
        }
    }
}

        private void DrawRequestPanel(Graphics g)
        {
            int panelX = this.ClientSize.Width - REQUEST_PANEL_WIDTH - RIGHT_MARGIN;
            int y = MAIN_MARGIN + 100;
            int panelW = REQUEST_PANEL_WIDTH;
            int panelH = this.ClientSize.Height - y - MAIN_MARGIN - 80;
            int padding = 20;
            // Sombra
            DrawRoundedRect(g, new Rectangle(panelX + _sombraOffset, y + _sombraOffset, panelW, panelH), _radioBorde, new SolidBrush(_colorSombra));
            // Fondo
            DrawRoundedRect(g, new Rectangle(panelX, y, panelW, panelH), _radioBorde, new SolidBrush(_colorPanelLateral));
            // Borde
            using (var pen = new Pen(_colorBordePanelLateral, 2))
                DrawRoundedRect(g, new Rectangle(panelX, y, panelW, panelH), _radioBorde, null, pen);
            // Título del panel
            g.DrawString("Panel de Control", _fontSubtitulo, _brushTexto, panelX + padding, y + padding);
            int requestY = y + padding + 32;
            g.DrawString("Solicitudes Pendientes:", _fontNormal, _brushTexto, panelX + padding, requestY);
            requestY += 24;
            foreach (var building in _buildings)
            {
                g.DrawString($"Edificio {building.Id}", _fontPeque, _brushTexto, panelX + padding, requestY);
                requestY += 16;
                foreach (var elevator in building.Elevators)
                {
                    g.DrawString($"Ascensor {elevator.Id}:", _fontPeque, _brushTexto, panelX + padding + 16, requestY);
                    requestY += 14;
                    var pending = elevator.PendingRequests;
                    if (pending.Count == 0)
                    {
                        g.DrawString("(Sin solicitudes)", _fontPeque, _brushTexto, panelX + padding + 32, requestY);
                        requestY += 14;
                    }
                    else
                    {
                        foreach (var req in pending)
                        {
                            string tipo = req.IsSpecialOrder ? "[Especial]" : "";
                            g.DrawString($"Piso {req.TargetFloor} {tipo}", _fontPeque, _brushTexto, panelX + padding + 32, requestY);
                            requestY += 14;
                        }
                    }
                }
                requestY += 8;
            }
        }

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
                building.EmergencyStopAll();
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
        
        public void SetAllElevatorsSpeed(int speed)
        {
             foreach (var building in _buildings)
             {
                   building.SetAllElevatorsSpeed(speed);
              }
        }

        private void RestartButton_Click(object? sender, EventArgs e)
        {
            using (var configForm = new ConfigurationForm())
            {
                if (configForm.ShowDialog() == DialogResult.OK)
                {
                    InitializeBuildings(
                        configForm.NumberOfBuildings,
                        configForm.FloorsPerBuilding,
                        configForm.ElevatorsPerBuilding
                    );
                    this.Invalidate();
                }
            }
        }
    }
} 