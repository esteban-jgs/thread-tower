using System;
using System.Drawing;
using System.Windows.Forms;
using ElevatorControlSystem.Models;
using ElevatorControlSystem.Forms;

namespace ElevatorControlSystem.Forms
{
    public class ControlPanelForm : Form
    {
        private readonly MainForm _mainForm;
        private ComboBox _buildingSelector = new();
        private ComboBox _floorSelector = new();
        private ComboBox _elevatorSelector = new();
        private ComboBox _speedSelector = new();
        private CheckBox _specialOrderCheckbox = new();
        private TextBox _specialOrderCode = new();
        private Button _requestButton = new();
        private Button _pauseButton = new();
        private Button _resumeButton = new();
        private Button _emergencyStopButton = new();
        private Button _openDoorButton = new();
        private Button _closeDoorButton = new();
        private Button _groundFloorButton = new();
        private Button _topFloorButton = new();
        
        
        private readonly ImageList _buttonIcons = new ImageList();
        private bool _iconsEnabled = true;

        public ControlPanelForm(ElevatorControlSystem.Forms.MainForm mainForm)
        {
            _mainForm = mainForm;
            InitializeIcons();
            InitializeComponent();
            _speedSelector.SelectedIndexChanged += SpeedSelector_SelectedIndexChanged;
        }

        private void InitializeIcons()
        {
            try
            {
                _buttonIcons.ImageSize = new Size(24, 24);
                _buttonIcons.ColorDepth = ColorDepth.Depth32Bit;

                Bitmap elevatorIcon = new Bitmap(24, 24);
                using (Graphics g = Graphics.FromImage(elevatorIcon))
                {
                    g.Clear(Color.Transparent);
                    g.FillRectangle(Brushes.SteelBlue, 4, 4, 16, 16);
                    g.DrawRectangle(Pens.Black, 4, 4, 16, 16);
                    g.DrawLine(Pens.White, 12, 6, 12, 18);
                    g.DrawLine(Pens.White, 7, 12, 17, 12);
                }
                _buttonIcons.Images.Add("elevator", elevatorIcon);

                // Icono de pausa
                Bitmap pauseIcon = new Bitmap(24, 24);
                using (Graphics g = Graphics.FromImage(pauseIcon))
                {
                    g.Clear(Color.Transparent);
                    g.FillRectangle(Brushes.Orange, 7, 6, 4, 12);
                    g.FillRectangle(Brushes.Orange, 13, 6, 4, 12);
                }
                _buttonIcons.Images.Add("pause", pauseIcon);

                // Icono de reproducción (resume)
                Bitmap playIcon = new Bitmap(24, 24);
                using (Graphics g = Graphics.FromImage(playIcon))
                {
                    Point[] trianglePoints = { new Point(7, 6), new Point(7, 18), new Point(18, 12) };
                    g.Clear(Color.Transparent);
                    g.FillPolygon(Brushes.Green, trianglePoints);
                }
                _buttonIcons.Images.Add("play", playIcon);

                // Icono de emergencia
                Bitmap emergencyIcon = new Bitmap(24, 24);
                using (Graphics g = Graphics.FromImage(emergencyIcon))
                {
                    g.Clear(Color.Transparent);
                    g.FillEllipse(Brushes.Red, 4, 4, 16, 16);
                    g.DrawLine(new Pen(Color.White, 2), 8, 12, 16, 12);
                }
                _buttonIcons.Images.Add("emergency", emergencyIcon);

                // Icono de puerta abierta
                Bitmap openDoorIcon = new Bitmap(24, 24);
                using (Graphics g = Graphics.FromImage(openDoorIcon))
                {
                    g.Clear(Color.Transparent);
                    g.DrawRectangle(Pens.Black, 4, 4, 16, 16);
                    g.DrawLine(Pens.Black, 12, 4, 12, 20);
                    g.FillRectangle(Brushes.LightYellow, 5, 5, 7, 14); 
                    g.FillRectangle(Brushes.LightYellow, 13, 5, 7, 14); 
                }
                _buttonIcons.Images.Add("openDoor", openDoorIcon);

                // Icono de puerta cerrada
                Bitmap closeDoorIcon = new Bitmap(24, 24);
                using (Graphics g = Graphics.FromImage(closeDoorIcon))
                {
                    g.Clear(Color.Transparent);
                    g.DrawRectangle(Pens.Black, 4, 4, 16, 16);
                    g.DrawLine(Pens.Black, 12, 4, 12, 20);
                    g.FillRectangle(Brushes.Gray, 5, 5, 7, 14); 
                    g.FillRectangle(Brushes.Gray, 13, 5, 7, 14); 
                }
                _buttonIcons.Images.Add("closeDoor", closeDoorIcon);

                // Icono para planta baja
                Bitmap groundIcon = new Bitmap(24, 24);
                using (Graphics g = Graphics.FromImage(groundIcon))
                {
                    g.Clear(Color.Transparent);
                    g.DrawRectangle(Pens.Black, 4, 4, 16, 16);
                    g.DrawLine(Pens.Black, 7, 12, 17, 12);
                    g.DrawLine(Pens.Black, 12, 7, 12, 17);
                    g.DrawLine(Pens.Black, 7, 17, 17, 17);
                    g.DrawString("1", new Font("Arial", 8, FontStyle.Bold), Brushes.Black, 9, 5);
                }
                _buttonIcons.Images.Add("groundFloor", groundIcon);

                // Icono para planta superior
                Bitmap topIcon = new Bitmap(24, 24);
                using (Graphics g = Graphics.FromImage(topIcon))
                {
                    g.Clear(Color.Transparent);
                    g.DrawRectangle(Pens.Black, 4, 4, 16, 16);
                    g.DrawLine(Pens.Black, 7, 12, 17, 12);
                    g.DrawLine(Pens.Black, 12, 7, 12, 17);
                    g.DrawLine(Pens.Black, 7, 7, 17, 7);
                    g.DrawString("N", new Font("Arial", 8, FontStyle.Bold), Brushes.Black, 9, 13);
                }
                _buttonIcons.Images.Add("topFloor", topIcon);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error al crear iconos: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                DisableIcons();
            }
        }

        private void DisableIcons()
        {
            _buttonIcons.Images.Clear();
            _iconsEnabled = false;
        }

        private void ConfigureButtonWithIcon(Button button, string iconKey, string text)
        {
            button.Text = text;
            
            try
            {
                if (_iconsEnabled && _buttonIcons.Images.ContainsKey(iconKey))
                {
                    button.Image = _buttonIcons.Images[iconKey];
                    button.ImageAlign = ContentAlignment.MiddleLeft;
                    button.TextAlign = ContentAlignment.MiddleRight;
                    button.TextImageRelation = TextImageRelation.ImageBeforeText;
                }
                else
                {
                    button.TextAlign = ContentAlignment.MiddleCenter;
                }
            }
            catch
            {
                button.TextAlign = ContentAlignment.MiddleCenter;
            }
        }

        private void InitializeComponent()
        {
            this.Text = "Panel de Control de Ascensores";
            this.Size = new System.Drawing.Size(400, 600);
            this.FormBorderStyle = FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.StartPosition = FormStartPosition.CenterScreen;
            this.Icon = SystemIcons.Application;

            // Building selector
            var buildingLabel = new Label
            {
                Text = "Seleccionar Edificio:",
                Location = new System.Drawing.Point(20, 20),
                AutoSize = true
            };
            _buildingSelector = new ComboBox
            {
                Location = new System.Drawing.Point(150, 20),
                Width = 200,
                DropDownStyle = ComboBoxStyle.DropDownList
            };

            // Floor selector
            var floorLabel = new Label
            {
                Text = "Seleccionar Piso:",
                Location = new System.Drawing.Point(20, 60),
                AutoSize = true
            };
            _floorSelector = new ComboBox
            {
                Location = new System.Drawing.Point(150, 60),
                Width = 200,
                DropDownStyle = ComboBoxStyle.DropDownList
            };

            // Elevator selector
            var elevatorLabel = new Label
            {
                Text = "Seleccionar Ascensor:",
                Location = new System.Drawing.Point(20, 100),
                AutoSize = true
            };
            _elevatorSelector = new ComboBox
            {
                Location = new System.Drawing.Point(150, 100),
                Width = 200,
                DropDownStyle = ComboBoxStyle.DropDownList
            };

            // Speed selector
            var speedLabel = new Label
            {
                Text = "Velocidad:",
                Location = new System.Drawing.Point(20, 140),
                AutoSize = true
            };
            _speedSelector = new ComboBox
            {
                Location = new System.Drawing.Point(150, 140),
                Width = 200,
                DropDownStyle = ComboBoxStyle.DropDownList
            };
            _speedSelector.Items.AddRange(new object[] { "Lento", "Normal", "Rápido" });
            _speedSelector.SelectedIndex = 1;
            _speedSelector.SelectedIndexChanged += SpeedSelector_SelectedIndexChanged;

            // Special order section
            var specialOrderLabel = new Label
            {
                Text = "Orden Especial:",
                Location = new System.Drawing.Point(20, 180),
                AutoSize = true
            };
            _specialOrderCheckbox = new CheckBox
            {
                Text = "Activar",
                Location = new System.Drawing.Point(150, 180),
                AutoSize = true
            };
            _specialOrderCode = new TextBox
            {
                Location = new System.Drawing.Point(220, 180),
                Width = 130,
                Enabled = false,
                PasswordChar = '*'
            };
            _specialOrderCheckbox.CheckedChanged += (s, e) => _specialOrderCode.Enabled = _specialOrderCheckbox.Checked;

            // Control buttons
            _requestButton = new Button
            {
                Location = new System.Drawing.Point(20, 220),
                Width = 150,
                Height = 40
            };
            ConfigureButtonWithIcon(_requestButton, "elevator", "Solicitar Ascensor");
            _requestButton.Click += RequestButton_Click;

            _pauseButton = new Button
            {
                Location = new System.Drawing.Point(190, 220),
                Width = 150,
                Height = 40
            };
            ConfigureButtonWithIcon(_pauseButton, "pause", "Pausar Sistema");
            _pauseButton.Click += PauseButton_Click;

            _resumeButton = new Button
            {
                Location = new System.Drawing.Point(20, 270),
                Width = 150,
                Height = 40
            };
            ConfigureButtonWithIcon(_resumeButton, "play", "Reanudar Sistema");
            _resumeButton.Click += ResumeButton_Click;

            _emergencyStopButton = new Button
            {
                Location = new System.Drawing.Point(190, 270),
                Width = 150,
                Height = 40,
                BackColor = System.Drawing.Color.Red,
                ForeColor = System.Drawing.Color.White
            };
            ConfigureButtonWithIcon(_emergencyStopButton, "emergency", "Parada de Emergencia");
            _emergencyStopButton.Click += EmergencyStopButton_Click;

            _openDoorButton = new Button
            {
                Location = new System.Drawing.Point(20, 320),
                Width = 150,
                Height = 40
            };
            ConfigureButtonWithIcon(_openDoorButton, "openDoor", "Abrir Puerta");
            _openDoorButton.Click += OpenDoorButton_Click;

            _closeDoorButton = new Button
            {
                Location = new System.Drawing.Point(190, 320),
                Width = 150,
                Height = 40
            };
            ConfigureButtonWithIcon(_closeDoorButton, "closeDoor", "Cerrar Puerta");
            _closeDoorButton.Click += CloseDoorButton_Click;

            _groundFloorButton = new Button
            {
                Location = new System.Drawing.Point(20, 370),
                Width = 150,
                Height = 40
            };
            ConfigureButtonWithIcon(_groundFloorButton, "groundFloor", "Planta Baja");
            _groundFloorButton.Click += GroundFloorButton_Click;

            _topFloorButton = new Button
            {
                Location = new System.Drawing.Point(190, 370),
                Width = 150,
                Height = 40
            };
            ConfigureButtonWithIcon(_topFloorButton, "topFloor", "Último Piso");
            _topFloorButton.Click += TopFloorButton_Click;

            var instructionLabel = new Label
            {
                Text = "Instrucciones: Seleccione edificio, piso y ascensor. Para órdenes especiales, active la casilla y use el código.",
                Location = new System.Drawing.Point(20, 430),
                Width = 350,
                Height = 60,
                BorderStyle = BorderStyle.FixedSingle,
                BackColor = Color.LightYellow,
                TextAlign = ContentAlignment.MiddleCenter
            };

            this.Controls.AddRange(new Control[] {
                buildingLabel, _buildingSelector,
                floorLabel, _floorSelector,
                elevatorLabel, _elevatorSelector,
                speedLabel, _speedSelector,
                specialOrderLabel, _specialOrderCheckbox, _specialOrderCode,
                _requestButton, _pauseButton, _resumeButton, _emergencyStopButton,
                _openDoorButton, _closeDoorButton,
                _groundFloorButton, _topFloorButton,
                instructionLabel
            });
        }

        public void UpdateBuildingCount(int count)
        {
            _buildingSelector.Items.Clear();
            for (int i = 1; i <= count; i++)
            {
                _buildingSelector.Items.Add($"Edificio {i}");
            }
            if (_buildingSelector.Items.Count > 0)
                _buildingSelector.SelectedIndex = 0;
        }

        public void UpdateFloorCount(int count)
        {
            _floorSelector.Items.Clear();
            for (int i = 1; i <= count; i++)
            {
                _floorSelector.Items.Add($"Piso {i}");
            }
            if (_floorSelector.Items.Count > 0)
                _floorSelector.SelectedIndex = 0;
        }

        public void UpdateElevatorCount(int count)
        {
            _elevatorSelector.Items.Clear();
            for (int i = 1; i <= count; i++)
            {
                _elevatorSelector.Items.Add($"Ascensor {i}");
            }
            if (_elevatorSelector.Items.Count > 0)
                _elevatorSelector.SelectedIndex = 0;
        }

        private void RequestButton_Click(object? sender, EventArgs e)
        {
            if (_buildingSelector.SelectedIndex == -1 || _floorSelector.SelectedIndex == -1 || _elevatorSelector.SelectedIndex == -1)
            {
                MessageBox.Show("Por favor seleccione un edificio, piso y ascensor.", "Selección Requerida", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            int building = _buildingSelector.SelectedIndex + 1;
            int floor = _floorSelector.SelectedIndex + 1;
            int elevator = _elevatorSelector.SelectedIndex + 1;
            bool isSpecialOrder = _specialOrderCheckbox.Checked;
            string? specialCode = isSpecialOrder ? _specialOrderCode.Text : null;

            UpdateElevatorSpeed(building, elevator);
    
            _mainForm.RequestElevator(building, floor, elevator, isSpecialOrder, specialCode);
        }

        private void UpdateElevatorSpeed(int buildingId, int elevatorId)
        {
            int speedValue;
            string speedText = "";

             switch (_speedSelector.SelectedIndex)
            {
               case 0: // Lento
                  speedValue = 2000; 
                  speedText = "lenta";
                   break;
               case 1: // Normal
                   speedValue = 1000; 
                   speedText = "normal";
                  break;
               case 2: // Rápido
                 speedValue = 500;  
                 speedText = "rápida";
                 break;
               default:
                 speedValue = 1000; 
                 speedText = "normal";
                  break;
            }
    
            _mainForm.SetAllElevatorsSpeed(speedValue);

            var tooltip = new ToolTip();
            tooltip.Show($"Velocidad cambiada a {speedText} para todos los ascensores", 
                      _speedSelector, 
                      _speedSelector.Width, 
                       0, 
                       1500);             
        }

        private void SpeedSelector_SelectedIndexChanged(object? sender, EventArgs e)
        {
           if (_buildingSelector.SelectedIndex != -1 && _elevatorSelector.SelectedIndex != -1)
          {
             int building = _buildingSelector.SelectedIndex + 1;
             int elevator = _elevatorSelector.SelectedIndex + 1;
              UpdateElevatorSpeed(building, elevator);
          }
        }

        private void PauseButton_Click(object? sender, EventArgs e)
        {
            _mainForm.PauseSystem();
        }

        private void ResumeButton_Click(object? sender, EventArgs e)
        {
            _mainForm.ResumeSystem();
        }

        private void EmergencyStopButton_Click(object? sender, EventArgs e)
        {
            if (MessageBox.Show("¿Está seguro de que desea realizar una parada de emergencia?", "Parada de Emergencia", 
                MessageBoxButtons.YesNo, MessageBoxIcon.Warning) == DialogResult.Yes)
            {
                _mainForm.EmergencyStop();
            }
        }

        private void OpenDoorButton_Click(object? sender, EventArgs e)
        {
            if (_buildingSelector.SelectedIndex == -1 || _elevatorSelector.SelectedIndex == -1)
            {
                MessageBox.Show("Por favor seleccione un edificio y un ascensor.", "Selección Requerida", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            int building = _buildingSelector.SelectedIndex + 1;
            int elevator = _elevatorSelector.SelectedIndex + 1;
            _mainForm.OpenDoor(building, elevator);
        }

        private void CloseDoorButton_Click(object? sender, EventArgs e)
        {
            if (_buildingSelector.SelectedIndex == -1 || _elevatorSelector.SelectedIndex == -1)
            {
                MessageBox.Show("Por favor seleccione un edificio y un ascensor.", "Selección Requerida", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            int building = _buildingSelector.SelectedIndex + 1;
            int elevator = _elevatorSelector.SelectedIndex + 1;
            _mainForm.CloseDoor(building, elevator);
        }

        private void GroundFloorButton_Click(object? sender, EventArgs e)
        {
            if (_buildingSelector.SelectedIndex == -1 || _elevatorSelector.SelectedIndex == -1)
            {
                MessageBox.Show("Por favor seleccione un edificio y un ascensor.", "Selección Requerida", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            int building = _buildingSelector.SelectedIndex + 1;
            int elevator = _elevatorSelector.SelectedIndex + 1;
            _mainForm.RequestElevator(building, 1, elevator, false, null);
        }

        private void TopFloorButton_Click(object? sender, EventArgs e)
        {
            if (_buildingSelector.SelectedIndex == -1 || _elevatorSelector.SelectedIndex == -1)
            {
                MessageBox.Show("Por favor seleccione un edificio y un ascensor.", "Selección Requerida", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            int building = _buildingSelector.SelectedIndex + 1;
            int elevator = _elevatorSelector.SelectedIndex + 1;
            _mainForm.RequestElevator(building, _floorSelector.Items.Count, elevator, false, null);
        }
    }
}
