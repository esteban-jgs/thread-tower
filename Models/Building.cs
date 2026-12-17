namespace ElevatorControlSystem.Models
{
    public class Building
    {
        public int Id { get; }
        public int NumberOfFloors { get; }
        public List<Elevator> Elevators { get; } = new();

        // Se dispara con cada cambio de piso, puerta o solicitud
        public event EventHandler? OnElevatorStateChanged;

        public Building(int id, int numberOfFloors, int numberOfElevators)
        {
            Id = id;
            NumberOfFloors = numberOfFloors;

            for (int i = 1; i <= numberOfElevators; i++)
            {
                var elevator = new Elevator(i);
                elevator.OnFloorChanged += Elevator_StateChanged;
                elevator.OnDoorStateChanged += Elevator_StateChanged;
                elevator.OnRequestCompleted += Elevator_StateChanged;
                Elevators.Add(elevator);
            }
        }

        // Llamada desde un piso: atiende el ascensor más cercano
        public void CallElevatorToFloor(int floor)
        {
            var elevator = FindBestElevator(floor);
            if (elevator == null) return;

            elevator.AddRequest(new ElevatorRequest(floor));
            NotifyStateChanged();
        }

        // Solicitud desde el panel de un ascensor. Devuelve false si se rechaza.
        public bool RequestElevator(int floor, int elevatorId, bool isSpecialOrder = false)
        {
            var elevator = FindElevator(elevatorId);
            if (elevator == null) return false;

            bool accepted = elevator.AddRequest(new ElevatorRequest(floor, isSpecialOrder));
            NotifyStateChanged();
            return accepted;
        }

        public void PauseAll() => Elevators.ForEach(e => e.Pause());

        public void ResumeAll() => Elevators.ForEach(e => e.Resume());

        public void EmergencyStopAll() => Elevators.ForEach(e => e.EmergencyStop());

        public void ShutdownAll() => Elevators.ForEach(e => e.Shutdown());

        public void SetAllElevatorsSpeed(int speed) => Elevators.ForEach(e => e.Speed = speed);

        public void OpenElevatorDoor(int elevatorId)
        {
            var elevator = FindElevator(elevatorId);

            // La puerta solo se abre con el ascensor detenido
            if (elevator is { IsMoving: false }) elevator.OpenDoor();
        }

        public void CloseElevatorDoor(int elevatorId) => FindElevator(elevatorId)?.CloseDoor();

        private Elevator? FindElevator(int elevatorId) => Elevators.FirstOrDefault(e => e.Id == elevatorId);

        private Elevator? FindBestElevator(int floor) =>
            Elevators
                .Where(e => !e.IsSpecialOrderActive)
                .MinBy(e => Math.Abs(e.CurrentFloor - floor));

        private void Elevator_StateChanged(object? sender, ElevatorEventArgs e) => NotifyStateChanged();

        private void NotifyStateChanged() => OnElevatorStateChanged?.Invoke(this, EventArgs.Empty);
    }
}
