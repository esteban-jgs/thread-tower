using System;
using System.Drawing;
using System.Windows.Forms;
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

            using var configForm = new ConfigurationForm();
            if (configForm.ShowDialog() != DialogResult.OK) return;

            var mainForm = new MainForm();
            var controlPanel = new ControlPanelForm(mainForm);

            mainForm.InitializeBuildings(
                configForm.NumberOfBuildings,
                configForm.FloorsPerBuilding,
                configForm.ElevatorsPerBuilding
            );

            mainForm.Show();
            controlPanel.Show(mainForm);

            Application.Run(mainForm);
        }
    }

    public class ConfigurationForm : Form
    {
        private readonly NumericUpDown _buildingCount = CreateInput(20, minimum: 1, maximum: 4, value: 1);
        private readonly NumericUpDown _floorCount = CreateInput(60, minimum: 3, maximum: 10, value: 5);
        private readonly NumericUpDown _elevatorCount = CreateInput(100, minimum: 1, maximum: 4, value: 2);

        public int NumberOfBuildings => (int)_buildingCount.Value;
        public int FloorsPerBuilding => (int)_floorCount.Value;
        public int ElevatorsPerBuilding => (int)_elevatorCount.Value;

        public ConfigurationForm()
        {
            Text = "Configuración del sistema";
            ClientSize = new Size(300, 200);
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            StartPosition = FormStartPosition.CenterScreen;

            var okButton = new Button
            {
                Text = "Iniciar",
                DialogResult = DialogResult.OK,
                Location = new Point(100, 150),
                Size = new Size(100, 30)
            };
            AcceptButton = okButton;

            Controls.AddRange(new Control[] {
                CreateLabel("Edificios:", 20), _buildingCount,
                CreateLabel("Pisos por edificio:", 60), _floorCount,
                CreateLabel("Ascensores por edificio:", 100), _elevatorCount,
                okButton
            });
        }

        private static Label CreateLabel(string text, int y) =>
            new() { Text = text, Location = new Point(20, y + 2), AutoSize = true };

        private static NumericUpDown CreateInput(int y, int minimum, int maximum, int value) =>
            new() { Location = new Point(180, y), Width = 100, Minimum = minimum, Maximum = maximum, Value = value };
    }
}
