using System;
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

        public ControlPanelForm(MainForm mainForm)
        {
            _mainForm = mainForm;
            InitializeComponent();
        }

        private void InitializeComponent()
        {
            this.Text = "Elevator Control Panel";
            this.Size = new System.Drawing.Size(400, 600);
            this.FormBorderStyle = FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.StartPosition = FormStartPosition.CenterScreen;

            // Building selector
            var buildingLabel = new Label
            {
                Text = "Select Building:",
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
                Text = "Select Floor:",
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
                Text = "Select Elevator:",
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
                Text = "Speed:",
                Location = new System.Drawing.Point(20, 140),
                AutoSize = true
            };
            _speedSelector = new ComboBox
            {
                Location = new System.Drawing.Point(150, 140),
                Width = 200,
                DropDownStyle = ComboBoxStyle.DropDownList
            };
            _speedSelector.Items.AddRange(new object[] { "Slow", "Normal", "Fast" });
            _speedSelector.SelectedIndex = 1;

            // Special order section
            var specialOrderLabel = new Label
            {
                Text = "Special Order:",
                Location = new System.Drawing.Point(20, 180),
                AutoSize = true
            };
            _specialOrderCheckbox = new CheckBox
            {
                Text = "Enable",
                Location = new System.Drawing.Point(150, 180),
                AutoSize = true
            };
            _specialOrderCode = new TextBox
            {
                Location = new System.Drawing.Point(220, 180),
                Width = 130,
                Enabled = false
            };
            _specialOrderCheckbox.CheckedChanged += (s, e) => _specialOrderCode.Enabled = _specialOrderCheckbox.Checked;

            // Control buttons
            _requestButton = new Button
            {
                Text = "Request Elevator",
                Location = new System.Drawing.Point(20, 220),
                Width = 150,
                Height = 30
            };
            _requestButton.Click += RequestButton_Click;

            _pauseButton = new Button
            {
                Text = "Pause System",
                Location = new System.Drawing.Point(190, 220),
                Width = 150,
                Height = 30
            };
            _pauseButton.Click += PauseButton_Click;

            _resumeButton = new Button
            {
                Text = "Resume System",
                Location = new System.Drawing.Point(20, 260),
                Width = 150,
                Height = 30
            };
            _resumeButton.Click += ResumeButton_Click;

            _emergencyStopButton = new Button
            {
                Text = "Emergency Stop",
                Location = new System.Drawing.Point(190, 260),
                Width = 150,
                Height = 30,
                BackColor = System.Drawing.Color.Red,
                ForeColor = System.Drawing.Color.White
            };
            _emergencyStopButton.Click += EmergencyStopButton_Click;

            _openDoorButton = new Button
            {
                Text = "Open Door",
                Location = new System.Drawing.Point(20, 300),
                Width = 150,
                Height = 30
            };
            _openDoorButton.Click += OpenDoorButton_Click;

            _closeDoorButton = new Button
            {
                Text = "Close Door",
                Location = new System.Drawing.Point(190, 300),
                Width = 150,
                Height = 30
            };
            _closeDoorButton.Click += CloseDoorButton_Click;

            _groundFloorButton = new Button
            {
                Text = "Ground Floor",
                Location = new System.Drawing.Point(20, 340),
                Width = 150,
                Height = 30
            };
            _groundFloorButton.Click += GroundFloorButton_Click;

            _topFloorButton = new Button
            {
                Text = "Top Floor",
                Location = new System.Drawing.Point(190, 340),
                Width = 150,
                Height = 30
            };
            _topFloorButton.Click += TopFloorButton_Click;

            // Add controls to form
            this.Controls.AddRange(new Control[] {
                buildingLabel, _buildingSelector,
                floorLabel, _floorSelector,
                elevatorLabel, _elevatorSelector,
                speedLabel, _speedSelector,
                specialOrderLabel, _specialOrderCheckbox, _specialOrderCode,
                _requestButton, _pauseButton, _resumeButton, _emergencyStopButton,
                _openDoorButton, _closeDoorButton,
                _groundFloorButton, _topFloorButton
            });
        }

        public void UpdateBuildingCount(int count)
        {
            _buildingSelector.Items.Clear();
            for (int i = 1; i <= count; i++)
            {
                _buildingSelector.Items.Add($"Building {i}");
            }
            if (_buildingSelector.Items.Count > 0)
                _buildingSelector.SelectedIndex = 0;
        }

        public void UpdateFloorCount(int count)
        {
            _floorSelector.Items.Clear();
            for (int i = 1; i <= count; i++)
            {
                _floorSelector.Items.Add($"Floor {i}");
            }
            if (_floorSelector.Items.Count > 0)
                _floorSelector.SelectedIndex = 0;
        }

        public void UpdateElevatorCount(int count)
        {
            _elevatorSelector.Items.Clear();
            for (int i = 1; i <= count; i++)
            {
                _elevatorSelector.Items.Add($"Elevator {i}");
            }
            if (_elevatorSelector.Items.Count > 0)
                _elevatorSelector.SelectedIndex = 0;
        }

        private void RequestButton_Click(object? sender, EventArgs e)
        {
            if (_buildingSelector.SelectedIndex == -1 || _floorSelector.SelectedIndex == -1 || _elevatorSelector.SelectedIndex == -1)
            {
                MessageBox.Show("Please select a building, floor, and elevator.", "Selection Required", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            int building = _buildingSelector.SelectedIndex + 1;
            int floor = _floorSelector.SelectedIndex + 1;
            int elevator = _elevatorSelector.SelectedIndex + 1;
            bool isSpecialOrder = _specialOrderCheckbox.Checked;
            string? specialCode = isSpecialOrder ? _specialOrderCode.Text : null;

            _mainForm.RequestElevator(building, floor, elevator, isSpecialOrder, specialCode);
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
            if (MessageBox.Show("Are you sure you want to perform an emergency stop?", "Emergency Stop", 
                MessageBoxButtons.YesNo, MessageBoxIcon.Warning) == DialogResult.Yes)
            {
                _mainForm.EmergencyStop();
            }
        }

        private void OpenDoorButton_Click(object? sender, EventArgs e)
        {
            if (_buildingSelector.SelectedIndex == -1 || _elevatorSelector.SelectedIndex == -1)
            {
                MessageBox.Show("Please select a building and elevator.", "Selection Required", MessageBoxButtons.OK, MessageBoxIcon.Warning);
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
                MessageBox.Show("Please select a building and elevator.", "Selection Required", MessageBoxButtons.OK, MessageBoxIcon.Warning);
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
                MessageBox.Show("Please select a building and elevator.", "Selection Required", MessageBoxButtons.OK, MessageBoxIcon.Warning);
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
                MessageBox.Show("Please select a building and elevator.", "Selection Required", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            int building = _buildingSelector.SelectedIndex + 1;
            int elevator = _elevatorSelector.SelectedIndex + 1;
            _mainForm.RequestElevator(building, _floorSelector.Items.Count, elevator, false, null);
        }
    }
} 