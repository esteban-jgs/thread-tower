using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;

namespace ElevatorControlSystem
{
    public class Elevator
    {
        public int Id { get; private set; }
        public int CurrentFloor { get; private set; }
        public bool IsMoving { get; private set; }
        public bool IsSpecialOrderActive { get; private set; }
        public bool IsPaused { get; private set; }
        public bool IsDoorOpen { get; private set; }
        public Direction CurrentDirection { get; private set; }
        public int Speed { get; set; } = 1000; // Default speed in milliseconds

        private readonly Queue<ElevatorRequest> _requestQueue;
        private readonly object _lockObject = new object();
        private CancellationTokenSource _cancellationTokenSource;
        private static readonly object _specialOrderLock = new object();

        public event EventHandler<ElevatorEventArgs> OnFloorChanged = delegate { };
        public event EventHandler<ElevatorEventArgs> OnDoorStateChanged = delegate { };
        public event EventHandler<ElevatorEventArgs> OnRequestCompleted = delegate { };

        public Elevator(int id)
        {
            Id = id;
            CurrentFloor = 1;
            IsMoving = false;
            IsSpecialOrderActive = false;
            IsPaused = false;
            IsDoorOpen = false;
            CurrentDirection = Direction.None;
            _requestQueue = new Queue<ElevatorRequest>();
            _cancellationTokenSource = new CancellationTokenSource();
        }

        public void AddRequest(ElevatorRequest request)
        {
            lock (_lockObject)
            {
                if (request.IsSpecialOrder)
                {
                    lock (_specialOrderLock)
                    {
                        if (IsSpecialOrderActive)
                        {
                            return; // Reject special order if another is active
                        }
                        _requestQueue.Clear(); // Clear all other requests
                        _requestQueue.Enqueue(request);
                    }
                }
                else
                {
                    _requestQueue.Enqueue(request);
                }

                if (!IsMoving && !IsPaused)
                {
                    ProcessRequests();
                }
            }
        }

        public void ProcessRequests()
        {
            if (_cancellationTokenSource != null)
            {
                _cancellationTokenSource.Cancel();
            }

            _cancellationTokenSource = new CancellationTokenSource();
            Task.Run(() => ProcessRequestsAsync(_cancellationTokenSource.Token));
        }

        private async Task ProcessRequestsAsync(CancellationToken cancellationToken)
        {
            while (!cancellationToken.IsCancellationRequested && _requestQueue.Count > 0 && !IsPaused)
            {
                var request = _requestQueue.Peek();
                
                if (request.IsSpecialOrder)
                {
                    IsSpecialOrderActive = true;
                }

                await MoveToFloor(request.TargetFloor, cancellationToken);
                
                if (cancellationToken.IsCancellationRequested) break;

                await OpenDoor();
                await Task.Delay(2000, cancellationToken); // Wait for door to stay open
                await CloseDoor();

                OnRequestCompleted?.Invoke(this, new ElevatorEventArgs(Id, CurrentFloor, request));
                _requestQueue.Dequeue();

                if (request.IsSpecialOrder)
                {
                    IsSpecialOrderActive = false;
                }
            }

            IsMoving = false;
            CurrentDirection = Direction.None;
        }

        private async Task MoveToFloor(int targetFloor, CancellationToken cancellationToken)
        {
             IsMoving = true;
             CurrentDirection = targetFloor > CurrentFloor ? Direction.Up : Direction.Down;

             while (CurrentFloor != targetFloor && !cancellationToken.IsCancellationRequested)
            {
                   int currentSpeed = Speed;
        
                  await Task.Delay(currentSpeed, cancellationToken);
        
                  if (cancellationToken.IsCancellationRequested) break;

                  CurrentFloor += CurrentDirection == Direction.Up ? 1 : -1;
                  OnFloorChanged?.Invoke(this, new ElevatorEventArgs(Id, CurrentFloor, null));
            }
        }

        public async Task OpenDoor()
        {
            if (!IsDoorOpen)
            {
                IsDoorOpen = true;
                OnDoorStateChanged?.Invoke(this, new ElevatorEventArgs(Id, CurrentFloor, null));
            }
        }

        public async Task CloseDoor()
        {
            if (IsDoorOpen)
            {
                IsDoorOpen = false;
                OnDoorStateChanged?.Invoke(this, new ElevatorEventArgs(Id, CurrentFloor, null));
            }
        }

        public void Pause()
        {
            IsPaused = true;
            if (_cancellationTokenSource != null)
            {
                _cancellationTokenSource.Cancel();
            }
        }

        public void Resume()
        {
            IsPaused = false;
            ProcessRequests();
        }

        public void EmergencyStop()
        {
            Pause();
            IsMoving = false;
            CurrentDirection = Direction.None;
            CloseDoor().Wait();
        }

        // Devuelve la próxima solicitud de piso (si existe)
        public int? NextRequest
        {
            get
            {
                lock (_lockObject)
                {
                    if (_requestQueue.Count > 0)
                    {
                        return _requestQueue.Peek().TargetFloor;
                    }
                    return null;
                }
            }
        }

        // Propiedad para obtener las solicitudes pendientes
        public List<ElevatorRequest> PendingRequests
        {
            get
            {
                lock (_lockObject)
                {
                    return new List<ElevatorRequest>(_requestQueue);
                }
            }
        }
    }

    public enum Direction
    {
        Up,
        Down,
        None
    }

    public class ElevatorRequest
    {
        public int TargetFloor { get; set; }
        public bool IsSpecialOrder { get; set; }
        public string? SpecialCode { get; set; }
        public DateTime RequestTime { get; set; }

        public ElevatorRequest(int targetFloor, bool isSpecialOrder = false, string? specialCode = null)
        {
            TargetFloor = targetFloor;
            IsSpecialOrder = isSpecialOrder;
            SpecialCode = specialCode;
            RequestTime = DateTime.Now;
        }
    }

    public class ElevatorEventArgs : EventArgs
    {
        public int ElevatorId { get; }
        public int Floor { get; }
        public ElevatorRequest Request { get; }

        public ElevatorEventArgs(int elevatorId, int floor, ElevatorRequest request)
        {
            ElevatorId = elevatorId;
            Floor = floor;
            Request = request;
        }
    }
} 