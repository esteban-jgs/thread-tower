using System;
using System.Windows.Forms;
using ElevatorControlSystem.Models;
using ElevatorControlSystem;
using ElevatorControlSystem.Forms;

namespace ElevatorControlSystem
{
    static class Program
    {
        [STAThread]
        static void Main()
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);

            var mainForm = new ElevatorControlSystem.Forms.MainForm();  
            var controlPanel = new ControlPanelForm(mainForm);

            using (var configForm = new ConfigurationForm())
            {
                if (configForm.ShowDialog() == DialogResult.OK)
                {
                    mainForm.InitializeBuildings(
                        configForm.NumberOfBuildings,
                        configForm.FloorsPerBuilding,
                        configForm.ElevatorsPerBuilding
                    );

                    controlPanel.UpdateBuildingCount(configForm.NumberOfBuildings);
                    controlPanel.UpdateFloorCount(configForm.FloorsPerBuilding);
                    controlPanel.UpdateElevatorCount(configForm.ElevatorsPerBuilding);

                    mainForm.Show();
                    
                    controlPanel.Show();
                    controlPanel.BringToFront();
                    
                    Application.Run(new ApplicationContext(mainForm));
                }
            }
        }
    }

    public class ConfigurationForm : Form
    {
        public int NumberOfBuildings { get; private set; }
        public int FloorsPerBuilding { get; private set; }
        public int ElevatorsPerBuilding { get; private set; }

        private NumericUpDown _buildingCount = new();
        private NumericUpDown _floorCount = new();
        private NumericUpDown _elevatorCount = new();
        private Button _okButton = new();

        public ConfigurationForm()
        {
            InitializeComponent();
            _buildingCount.Minimum = 1;
            _buildingCount.Maximum = 4;
            _floorCount.Minimum = 3;
            _floorCount.Maximum = 10;
            _elevatorCount.Minimum = 1;
            _elevatorCount.Maximum = 4;
        }

        private void InitializeComponent()
        {
            this.Text = "System Configuration";
            this.Size = new System.Drawing.Size(300, 250);
            this.FormBorderStyle = FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.StartPosition = FormStartPosition.CenterScreen;

            // Building count
            var buildingLabel = new Label
            {
                Text = "Number of Buildings:",
                Location = new System.Drawing.Point(20, 20),
                AutoSize = true
            };
            _buildingCount = new NumericUpDown
            {
                Location = new System.Drawing.Point(150, 20),
                Minimum = 1,
                Maximum = 10,
                Value = 1
            };

            // Floor count
            var floorLabel = new Label
            {
                Text = "Floors per Building:",
                Location = new System.Drawing.Point(20, 60),
                AutoSize = true
            };
            _floorCount = new NumericUpDown
            {
                Location = new System.Drawing.Point(150, 60),
                Minimum = 1,
                Maximum = 20,
                Value = 5
            };

            // Elevator count
            var elevatorLabel = new Label
            {
                Text = "Elevators per Building:",
                Location = new System.Drawing.Point(20, 100),
                AutoSize = true
            };
            _elevatorCount = new NumericUpDown
            {
                Location = new System.Drawing.Point(150, 100),
                Minimum = 1,
                Maximum = 5,
                Value = 2
            };

            // OK button
            _okButton = new Button
            {
                Text = "OK",
                DialogResult = DialogResult.OK,
                Location = new System.Drawing.Point(100, 150),
                Size = new System.Drawing.Size(100, 30)
            };
            _okButton.Click += OkButton_Click;

            // Add controls to form
            this.Controls.AddRange(new Control[] {
                buildingLabel, _buildingCount,
                floorLabel, _floorCount,
                elevatorLabel, _elevatorCount,
                _okButton
            });
        }

        private void OkButton_Click(object? sender, EventArgs e)
        {
            NumberOfBuildings = (int)_buildingCount.Value;
            FloorsPerBuilding = (int)_floorCount.Value;
            ElevatorsPerBuilding = (int)_elevatorCount.Value;
        }
    }
} 