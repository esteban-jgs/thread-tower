using System.Drawing.Drawing2D;
using ElevatorControlSystem.Models;

namespace ElevatorControlSystem.Forms
{
    public class MainForm : Form
    {
        // Combinación que activa la orden especial
        private const string SpecialOrderCode = "1234";

        private const int FLOOR_HEIGHT = 48;
        private const int MAX_ELEVATOR_WIDTH = 90;
        private const int ELEVATOR_GAP = 4;
        private const int MIN_BUILDING_WIDTH = 260;
        private const int MAX_BUILDING_WIDTH = 480;
        private const int BUILDING_MARGIN = 32;
        private const int FLOOR_LABEL_WIDTH = 80;   // espacio del texto "Piso N"
        private const int FLOOR_BUTTONS_WIDTH = 64; // espacio de los botones ▲ ▼ y del punto naranja
        private const int REQUEST_PANEL_WIDTH = 280;
        private const int MAIN_MARGIN = 48;
        private const int RIGHT_MARGIN = 40;
        private const int BUILDINGS_TOP = MAIN_MARGIN + 140;
        private const int CORNER_RADIUS = 16;
        private const int SHADOW_OFFSET = 8;

        private readonly Font _fontTitulo = new(FontFamily.GenericSansSerif, 14, FontStyle.Bold);
        private readonly Font _fontSubtitulo = new(FontFamily.GenericSansSerif, 10, FontStyle.Bold);
        private readonly Font _fontNormal = new(FontFamily.GenericSansSerif, 8);
        private readonly Font _fontPeque = new(FontFamily.GenericSansSerif, 7);

        private readonly Brush _brushTexto = Brushes.Black;
        private readonly Brush _brushTextoEspecial = Brushes.DarkRed;
        private readonly Brush _brushAscensor = new SolidBrush(Color.FromArgb(180, 220, 255));
        private readonly Brush _brushAscensorEspecial = new SolidBrush(Color.FromArgb(255, 180, 120));
        private readonly Brush _brushAscensorMoviendo = new SolidBrush(Color.FromArgb(180, 255, 180));
        private readonly Brush _brushPuertaAbierta = new SolidBrush(Color.FromArgb(255, 255, 180));
        private readonly Brush _brushFondoEdificio = new SolidBrush(Color.FromArgb(252, 252, 255));
        private readonly Brush _brushPanelLateral = new SolidBrush(Color.FromArgb(250, 250, 255));
        private readonly Brush _brushSombra = new SolidBrush(Color.FromArgb(30, 60, 60, 60));

        private readonly Pen _penEdificio = new(Color.FromArgb(180, 200, 240), 2);
        private readonly Pen _penPiso = new(Color.FromArgb(220, 220, 240), 1);
        private readonly Pen _penAscensor = new(Color.FromArgb(120, 120, 120), 1);
        private readonly Pen _penPanelLateral = new(Color.FromArgb(180, 180, 220), 2);

        private readonly List<Building> _buildings = new();
        private Button _restartButton = null!;

        // Avisa al panel de control cuántos edificios, pisos y ascensores hay
        public event Action<int, int, int>? BuildingsConfigured;

        public MainForm()
        {
            InitializeComponent();
            DoubleBuffered = true;
            BackColor = Color.White;
            Resize += (_, _) =>
            {
                PlaceRestartButton();
                Invalidate();
            };
        }

        private void InitializeComponent()
        {
            SuspendLayout();
            ClientSize = new Size(1280, 720);
            WindowState = FormWindowState.Maximized;
            Padding = new Padding(MAIN_MARGIN);
            Name = "MainForm";
            Text = "Sistema de Control de Ascensores";
            Paint += MainForm_Paint;

            _restartButton = new Button
            {
                Text = "Volver al menú",
                Size = new Size(180, 40),
                BackColor = Color.LightGray,
                Font = new Font(FontFamily.GenericSansSerif, 10, FontStyle.Bold),
                Anchor = AnchorStyles.Left | AnchorStyles.Bottom
            };
            _restartButton.Click += RestartButton_Click;
            Controls.Add(_restartButton);
            PlaceRestartButton();
            ResumeLayout(false);
        }

        private void PlaceRestartButton()
        {
            _restartButton.Location = new Point(MAIN_MARGIN, ClientSize.Height - _restartButton.Height - 20);
        }

        // ---------- Operaciones que usa el panel de control ----------

        public void InitializeBuildings(int numberOfBuildings, int floorsPerBuilding, int elevatorsPerBuilding)
        {
            _buildings.ForEach(b => b.ShutdownAll());
            _buildings.Clear();

            for (int i = 1; i <= numberOfBuildings; i++)
            {
                var building = new Building(i, floorsPerBuilding, elevatorsPerBuilding);
                building.OnElevatorStateChanged += (_, _) => Invalidate();
                _buildings.Add(building);
            }

            BuildingsConfigured?.Invoke(numberOfBuildings, floorsPerBuilding, elevatorsPerBuilding);
            Invalidate();
        }

        public void RequestElevator(int buildingId, int floor, int elevatorId, bool isSpecialOrder = false, string? specialCode = null)
        {
            if (isSpecialOrder && specialCode != SpecialOrderCode)
            {
                MessageBox.Show("El código de la orden especial no es correcto.", "Orden especial",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            bool accepted = FindBuilding(buildingId)?.RequestElevator(floor, elevatorId, isSpecialOrder) ?? false;

            if (isSpecialOrder && !accepted)
            {
                MessageBox.Show("Ya hay un ascensor ejecutando una orden especial.", "Orden especial",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }

        public void PauseSystem()
        {
            _buildings.ForEach(b => b.PauseAll());
            Invalidate();
        }

        public void ResumeSystem()
        {
            _buildings.ForEach(b => b.ResumeAll());
            Invalidate();
        }

        public void EmergencyStop()
        {
            _buildings.ForEach(b => b.EmergencyStopAll());
            Invalidate();
        }

        public void SetAllElevatorsSpeed(int speed) => _buildings.ForEach(b => b.SetAllElevatorsSpeed(speed));

        public void OpenDoor(int buildingId, int elevatorId) => FindBuilding(buildingId)?.OpenElevatorDoor(elevatorId);

        public void CloseDoor(int buildingId, int elevatorId) => FindBuilding(buildingId)?.CloseElevatorDoor(elevatorId);

        private Building? FindBuilding(int buildingId) => _buildings.Find(b => b.Id == buildingId);

        // ---------- Interacción ----------

        // Los botones ▲ y ▼ de cada piso llaman al ascensor más cercano
        protected override void OnMouseClick(MouseEventArgs e)
        {
            base.OnMouseClick(e);

            foreach (var building in _buildings)
            {
                for (int floor = 1; floor <= building.NumberOfFloors; floor++)
                {
                    var (up, down) = FloorButtons(building, floor);

                    if (up.Contains(e.Location) || down.Contains(e.Location))
                    {
                        building.CallElevatorToFloor(floor);
                        return;
                    }
                }
            }
        }

        private void RestartButton_Click(object? sender, EventArgs e)
        {
            using var configForm = new ConfigurationForm();

            if (configForm.ShowDialog() == DialogResult.OK)
            {
                InitializeBuildings(
                    configForm.NumberOfBuildings,
                    configForm.FloorsPerBuilding,
                    configForm.ElevatorsPerBuilding
                );
            }
        }

        // ---------- Dibujo ----------

        // Los edificios se reparten el espacio que deja libre el panel de solicitudes
        private int BuildingWidth
        {
            get
            {
                int available = ClientSize.Width - REQUEST_PANEL_WIDTH - RIGHT_MARGIN - BUILDING_MARGIN;
                int width = available / Math.Max(1, _buildings.Count) - BUILDING_MARGIN;
                return Math.Clamp(width, MIN_BUILDING_WIDTH, MAX_BUILDING_WIDTH);
            }
        }

        private int BuildingX(Building building) =>
            (building.Id - 1) * (BuildingWidth + BUILDING_MARGIN) + BUILDING_MARGIN;

        private static int FloorY(Building building, int floor) =>
            BUILDINGS_TOP + (building.NumberOfFloors - floor) * FLOOR_HEIGHT + 16;

        private (Rectangle Up, Rectangle Down) FloorButtons(Building building, int floor)
        {
            int x = BuildingX(building) + BuildingWidth - 44;
            int y = FloorY(building, floor) + 8;
            return (new Rectangle(x, y, 15, 15), new Rectangle(x, y + 20, 15, 15));
        }

        private void MainForm_Paint(object? sender, PaintEventArgs e)
        {
            e.Graphics.Clear(Color.White);
            DrawHeader(e.Graphics);

            foreach (var building in _buildings)
            {
                DrawBuilding(e.Graphics, building);
            }

            DrawRequestPanel(e.Graphics);
        }

        private void DrawHeader(Graphics g)
        {
            g.DrawString("Sistema de Control de Ascensores", _fontTitulo, _brushTexto, MAIN_MARGIN, MAIN_MARGIN);

            int y = MAIN_MARGIN + 40;
            DrawLegend(g, _brushAscensor, "Ascensor normal", _brushTexto, MAIN_MARGIN, y);
            DrawLegend(g, _brushAscensorMoviendo, "Ascensor en movimiento", _brushTexto, MAIN_MARGIN, y + 25);
            DrawLegend(g, _brushAscensorEspecial, "Orden especial", _brushTextoEspecial, MAIN_MARGIN + 200, y);
            DrawLegend(g, _brushPuertaAbierta, "Puerta abierta", _brushTexto, MAIN_MARGIN + 200, y + 25);
        }

        private void DrawLegend(Graphics g, Brush color, string text, Brush textColor, int x, int y)
        {
            g.FillRectangle(color, x, y, 20, 15);
            g.DrawString(text, _fontNormal, textColor, x + 25, y);
        }

        private void DrawBuilding(Graphics g, Building building)
        {
            int x = BuildingX(building);
            int width = BuildingWidth;
            var area = new Rectangle(x, BUILDINGS_TOP, width, building.NumberOfFloors * FLOOR_HEIGHT + 32);

            DrawCard(g, area, _brushFondoEdificio, _penEdificio);
            g.DrawString($"Edificio {building.Id}", _fontSubtitulo, _brushTexto, x + 24, BUILDINGS_TOP - 36);

            for (int floor = 1; floor <= building.NumberOfFloors; floor++)
            {
                int y = FloorY(building, floor);
                g.DrawLine(_penPiso, x + 24, y, x + width - 24, y);
                g.DrawString($"Piso {floor}", _fontNormal, _brushTexto, x + 32, y + 8);

                var (up, down) = FloorButtons(building, floor);
                DrawFloorButton(g, up, "▲");
                DrawFloorButton(g, down, "▼");
            }

            // Los ascensores van entre el texto del piso y los botones, sin taparse entre sí
            int count = building.Elevators.Count;
            int lane = width - FLOOR_LABEL_WIDTH - FLOOR_BUTTONS_WIDTH;
            int elevatorWidth = Math.Min(MAX_ELEVATOR_WIDTH, (lane - ELEVATOR_GAP * (count - 1)) / count);

            for (int i = 0; i < count; i++)
            {
                DrawElevator(g, building, building.Elevators[i], x + FLOOR_LABEL_WIDTH + i * (elevatorWidth + ELEVATOR_GAP), elevatorWidth);
            }

            // Punto naranja en cada piso con solicitudes pendientes
            foreach (var request in building.Elevators.SelectMany(e => e.PendingRequests))
            {
                g.FillEllipse(Brushes.Orange, x + width - 60, FloorY(building, request.TargetFloor) + 15, 10, 10);
            }
        }

        private void DrawFloorButton(Graphics g, Rectangle area, string symbol)
        {
            g.FillRectangle(Brushes.LightGray, area);
            g.DrawRectangle(Pens.Black, area);
            g.DrawString(symbol, _fontPeque, Brushes.Black, area.X + 2, area.Y);
        }

        private void DrawElevator(Graphics g, Building building, Elevator elevator, int x, int width)
        {
            int y = FloorY(building, elevator.CurrentFloor) + 8;
            var area = new Rectangle(x, y, width, FLOOR_HEIGHT - 16);

            var (color, status) =
                elevator.IsSpecialOrderActive ? (_brushAscensorEspecial, "ORDEN ESPECIAL") :
                elevator.IsMoving ? (_brushAscensorMoviendo, "EN MOVIMIENTO") :
                (_brushAscensor, "EN ESPERA");

            DrawRoundedRect(g, area, 10, color, _penAscensor);

            if (elevator.IsDoorOpen)
            {
                g.FillRectangle(_brushPuertaAbierta, x + 1, y + 1, width - 2, 16);
            }

            // Con varios ascensores no caben los textos completos: queda el número, el color
            // (explicado arriba) y el próximo piso
            if (width < MAX_ELEVATOR_WIDTH)
            {
                g.DrawString($"A{elevator.Id}", _fontNormal, _brushTexto, x + 4, y + 2);
                if (elevator.NextRequest is int target)
                {
                    g.DrawString($"→ {target}", _fontNormal, _brushTexto, x + 4, y + 17);
                }
                return;
            }

            g.DrawString(elevator.IsDoorOpen ? "PUERTA ABIERTA" : $"Ascensor {elevator.Id}", _fontPeque, _brushTexto, x + 4, y + 3);
            g.DrawString(status, _fontPeque, _brushTexto, x + 4, y + 18);

            if (elevator.NextRequest is int next)
            {
                g.DrawString($"Próximo: Piso {next}", _fontPeque, _brushTexto, x + 4, y + FLOOR_HEIGHT - 16);
            }
        }

        private void DrawRequestPanel(Graphics g)
        {
            int x = ClientSize.Width - REQUEST_PANEL_WIDTH - RIGHT_MARGIN;
            int y = MAIN_MARGIN + 100;
            int height = ClientSize.Height - y - MAIN_MARGIN - 80;
            if (height <= CORNER_RADIUS) return;

            DrawCard(g, new Rectangle(x, y, REQUEST_PANEL_WIDTH, height), _brushPanelLateral, _penPanelLateral);

            x += 20;
            y += 20;
            g.DrawString("Solicitudes pendientes", _fontSubtitulo, _brushTexto, x, y);
            y += 32;

            foreach (var building in _buildings)
            {
                g.DrawString($"Edificio {building.Id}", _fontPeque, _brushTexto, x, y);
                y += 16;

                foreach (var elevator in building.Elevators)
                {
                    var pending = elevator.PendingRequests
                        .Select(r => r.IsSpecialOrder ? $"Piso {r.TargetFloor} [Especial]" : $"Piso {r.TargetFloor}")
                        .DefaultIfEmpty("(Sin solicitudes)");

                    g.DrawString($"Ascensor {elevator.Id}:", _fontPeque, _brushTexto, x + 16, y);
                    y += 14;

                    foreach (var line in pending)
                    {
                        g.DrawString(line, _fontPeque, _brushTexto, x + 32, y);
                        y += 14;
                    }
                }

                y += 8;
            }
        }

        private void DrawCard(Graphics g, Rectangle area, Brush background, Pen border)
        {
            var shadow = area;
            shadow.Offset(SHADOW_OFFSET, SHADOW_OFFSET);
            DrawRoundedRect(g, shadow, CORNER_RADIUS, _brushSombra);
            DrawRoundedRect(g, area, CORNER_RADIUS, background, border);
        }

        private static void DrawRoundedRect(Graphics g, Rectangle rect, int radius, Brush fill, Pen? border = null)
        {
            using var path = new GraphicsPath();
            path.AddArc(rect.X, rect.Y, radius, radius, 180, 90);
            path.AddArc(rect.Right - radius, rect.Y, radius, radius, 270, 90);
            path.AddArc(rect.Right - radius, rect.Bottom - radius, radius, radius, 0, 90);
            path.AddArc(rect.X, rect.Bottom - radius, radius, radius, 90, 90);
            path.CloseFigure();

            g.FillPath(fill, path);
            if (border != null) g.DrawPath(border, path);
        }
    }
}
