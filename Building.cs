using System;
using System.Collections.Generic;
using System.Linq;

namespace ElevatorControlSystem
{
    public class Building
    {
        public int Id { get; private set; }
        public int NumberOfFloors { get; private set; }
        public List<Elevator> Elevators { get; private set; }
        public bool IsPaused { get; private set; }

        public event EventHandler<BuildingEventArgs> OnElevatorStateChanged = delegate { };

        public Building(int id, int numberOfFloors, int numberOfElevators)
        {
            Id = id;
            NumberOfFloors = numberOfFloors;
            Elevators = new List<Elevator>();
            IsPaused = false;

            for (int i = 0; i < numberOfElevators; i++)
            {
                var elevator = new Elevator(i + 1);
                elevator.OnFloorChanged += Elevator_OnFloorChanged;
                elevator.OnRequestCompleted += Elevator_OnRequestCompleted;
                Elevators.Add(elevator);
            }
        }

        private void Elevator_OnFloorChanged(object? sender, ElevatorEventArgs e)
        {
            OnElevatorStateChanged?.Invoke(this, new BuildingEventArgs(Id, e));
        }

        private void Elevator_OnRequestCompleted(object? sender, ElevatorEventArgs e)
        {
            OnElevatorStateChanged?.Invoke(this, new BuildingEventArgs(Id, e));
        }

        public void CallElevatorToFloor(int floor)
        {
  
             var selectedElevator = FindBestElevator(floor);
             if (selectedElevator == null) return;
    
  
             var request = new ElevatorRequest(floor, false, null);
              selectedElevator.AddRequest(request);
    
   
              OnElevatorStateChanged?.Invoke(this, new BuildingEventArgs(Id, 
               new ElevatorEventArgs(selectedElevator.Id, selectedElevator.CurrentFloor, request)));
        }

        public void RequestElevator(int floor, int elevatorId, bool isSpecialOrder = false, string? specialCode = null)
        {
            var elevator = Elevators.FirstOrDefault(e => e.Id == elevatorId);
            if (elevator == null) return;

            var request = new ElevatorRequest(floor, isSpecialOrder, specialCode);
            elevator.AddRequest(request);

            OnElevatorStateChanged?.Invoke(this, new BuildingEventArgs(Id, 
        new ElevatorEventArgs(elevator.Id, elevator.CurrentFloor, request)));
        }

        private Elevator? FindBestElevator(int targetFloor)
        {
      
            var elevatorInFloor = Elevators.FirstOrDefault(e => 
              e.CurrentFloor == targetFloor && 
             !e.IsSpecialOrderActive);
    
             if (elevatorInFloor != null) 
                return elevatorInFloor;
    
             return Elevators
                 .Where(e => !e.IsSpecialOrderActive)
                 .OrderBy(e => Math.Abs(e.CurrentFloor - targetFloor))
                .FirstOrDefault();
        }

        public void PauseAll()
        {
            IsPaused = true;
            foreach (var elevator in Elevators)
            {
                elevator.Pause();
            }
        }

        public void ResumeAll()
        {
            IsPaused = false;
            foreach (var elevator in Elevators)
            {
                elevator.Resume();
            }
        }

        public void EmergencyStopAll()
        {
            foreach (var elevator in Elevators)
            {
                elevator.EmergencyStop();
            }
        }

        public void SetElevatorSpeed(int elevatorId, int speed)
        {
            var elevator = Elevators.FirstOrDefault(e => e.Id == elevatorId);
            if (elevator != null)
            {
                elevator.Speed = speed;
            }
        }

        public void SetAllElevatorsSpeed(int speed)
        {
            foreach (var elevator in Elevators)
            {
                elevator.Speed = speed;
            }
        }

        public void OpenElevatorDoor(int elevatorId)
        {
            var elevator = Elevators.FirstOrDefault(e => e.Id == elevatorId);
            elevator?.OpenDoor();
        }

        public void CloseElevatorDoor(int elevatorId)
        {
            var elevator = Elevators.FirstOrDefault(e => e.Id == elevatorId);
            elevator?.CloseDoor();
        }
    }

    public class BuildingEventArgs : EventArgs
    {
        public int BuildingId { get; }
        public ElevatorEventArgs ElevatorEvent { get; }

        public BuildingEventArgs(int buildingId, ElevatorEventArgs elevatorEvent)
        {
            BuildingId = buildingId;
            ElevatorEvent = elevatorEvent;
        }
    }
} 