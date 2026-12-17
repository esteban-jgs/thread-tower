namespace ElevatorControlSystem.Models
{
    public class Elevator
    {
        private const int DoorOpenMilliseconds = 2000;

        // Ascensor que tiene la orden especial. Es compartido por todos los edificios:
        // solo uno puede ejecutarla a la vez.
        private static Elevator? _specialOrderOwner;

        private readonly List<ElevatorRequest> _requests = new();
        private readonly object _lock = new();
        private CancellationTokenSource _cancellation = new();

        public int Id { get; }
        public int CurrentFloor { get; private set; } = 1;
        public bool IsMoving { get; private set; }
        public bool IsPaused { get; private set; }
        public bool IsDoorOpen { get; private set; }
        public Direction CurrentDirection { get; private set; } = Direction.None;
        public int Speed { get; set; } = 1000; // Milisegundos por piso

        public bool IsSpecialOrderActive => Volatile.Read(ref _specialOrderOwner) == this;

        public event EventHandler<ElevatorEventArgs>? OnFloorChanged;
        public event EventHandler<ElevatorEventArgs>? OnDoorStateChanged;
        public event EventHandler<ElevatorEventArgs>? OnRequestCompleted;

        public Elevator(int id)
        {
            Id = id;
        }

        // Devuelve false si la solicitud se rechaza: ya hay una orden especial en curso
        // o el piso ya estaba en la lista.
        public bool AddRequest(ElevatorRequest request)
        {
            lock (_lock)
            {
                if (request.IsSpecialOrder)
                {
                    if (Interlocked.CompareExchange(ref _specialOrderOwner, this, null) != null)
                    {
                        return false;
                    }

                    _requests.Clear();
                    _requests.Add(request);
                }
                else
                {
                    if (_requests.Any(r => r.TargetFloor == request.TargetFloor))
                    {
                        return false;
                    }

                    _requests.Add(request);
                }

                // La orden especial interrumpe el recorrido actual
                if (!IsPaused && (!IsMoving || request.IsSpecialOrder))
                {
                    StartProcessing();
                }

                return true;
            }
        }

        public void Pause()
        {
            lock (_lock)
            {
                IsPaused = true;
                IsMoving = false;
                _cancellation.Cancel();
            }
        }

        public void Resume()
        {
            lock (_lock)
            {
                if (!IsPaused) return;

                IsPaused = false;
                StartProcessing();
            }
        }

        public void EmergencyStop()
        {
            Pause();
            CurrentDirection = Direction.None;
            CloseDoor();
        }

        // Detiene el ascensor y libera la orden especial si la tenía
        public void Shutdown()
        {
            lock (_lock)
            {
                Pause();
                _requests.Clear();
                ReleaseSpecialOrder();
            }
        }

        public void OpenDoor() => SetDoor(true);

        public void CloseDoor() => SetDoor(false);

        // Próxima parada según la dirección actual
        public int? NextRequest
        {
            get
            {
                lock (_lock)
                {
                    if (_requests.Count == 0) return null;

                    var special = _requests.FirstOrDefault(r => r.IsSpecialOrder);
                    if (special != null) return special.TargetFloor;

                    var next = CurrentDirection switch
                    {
                        Direction.Up => _requests.Where(r => r.TargetFloor > CurrentFloor).MinBy(r => r.TargetFloor),
                        Direction.Down => _requests.Where(r => r.TargetFloor < CurrentFloor).MaxBy(r => r.TargetFloor),
                        _ => null
                    };

                    return (next ?? _requests[0]).TargetFloor;
                }
            }
        }

        public List<ElevatorRequest> PendingRequests
        {
            get
            {
                lock (_lock)
                {
                    return new List<ElevatorRequest>(_requests);
                }
            }
        }

        // Se llama siempre con _lock tomado
        private void StartProcessing()
        {
            _cancellation.Cancel();
            _cancellation = new CancellationTokenSource();
            IsMoving = true;

            var token = _cancellation.Token;
            Task.Run(() => ProcessRequestsAsync(token));
        }

        private async Task ProcessRequestsAsync(CancellationToken token)
        {
            try
            {
                while (true)
                {
                    ElevatorRequest request;

                    lock (_lock)
                    {
                        if (token.IsCancellationRequested) return;

                        if (_requests.Count == 0)
                        {
                            IsMoving = false;
                            CurrentDirection = Direction.None;
                            return;
                        }

                        request = SelectNextRequest();
                        CurrentDirection = DirectionTo(request.TargetFloor);
                    }

                    CloseDoor();
                    await MoveToAsync(request, token);
                    await ServeAsync(request, token);
                }
            }
            catch (OperationCanceledException)
            {
                // Pausa, parada de emergencia u orden especial: lo pendiente sigue en la lista
            }
        }

        // Orden especial primero. Si no hay, sigue en la dirección actual hasta la solicitud
        // más lejana y después cambia de sentido. Si estaba detenido, atiende la más antigua.
        private ElevatorRequest SelectNextRequest()
        {
            var special = _requests.FirstOrDefault(r => r.IsSpecialOrder);
            if (special != null) return special;

            var highest = _requests.Where(r => r.TargetFloor > CurrentFloor).MaxBy(r => r.TargetFloor);
            var lowest = _requests.Where(r => r.TargetFloor < CurrentFloor).MinBy(r => r.TargetFloor);

            return CurrentDirection switch
            {
                Direction.Up => highest ?? lowest ?? _requests[0],
                Direction.Down => lowest ?? highest ?? _requests[0],
                _ => _requests[0]
            };
        }

        private async Task MoveToAsync(ElevatorRequest target, CancellationToken token)
        {
            while (CurrentFloor != target.TargetFloor)
            {
                await Task.Delay(Speed, token);

                ElevatorRequest? intermediate;

                lock (_lock)
                {
                    token.ThrowIfCancellationRequested();
                    CurrentFloor += CurrentDirection == Direction.Up ? 1 : -1;

                    // Una orden especial no hace paradas intermedias
                    intermediate = target.IsSpecialOrder
                        ? null
                        : _requests.FirstOrDefault(r => r != target && r.TargetFloor == CurrentFloor);
                }

                OnFloorChanged?.Invoke(this, new ElevatorEventArgs(Id, CurrentFloor));

                if (intermediate != null)
                {
                    await ServeAsync(intermediate, token);
                }
            }
        }

        private async Task ServeAsync(ElevatorRequest request, CancellationToken token)
        {
            OpenDoor();
            await Task.Delay(DoorOpenMilliseconds, token);
            CloseDoor();

            lock (_lock)
            {
                token.ThrowIfCancellationRequested();
                _requests.Remove(request);

                if (request.IsSpecialOrder)
                {
                    ReleaseSpecialOrder();
                }
            }

            OnRequestCompleted?.Invoke(this, new ElevatorEventArgs(Id, CurrentFloor, request));
        }

        private void ReleaseSpecialOrder() =>
            Interlocked.CompareExchange(ref _specialOrderOwner, null, this);

        private Direction DirectionTo(int floor) =>
            floor > CurrentFloor ? Direction.Up : floor < CurrentFloor ? Direction.Down : CurrentDirection;

        private void SetDoor(bool open)
        {
            if (IsDoorOpen == open) return;

            IsDoorOpen = open;
            OnDoorStateChanged?.Invoke(this, new ElevatorEventArgs(Id, CurrentFloor));
        }
    }

    public enum Direction
    {
        None,
        Up,
        Down
    }

    public class ElevatorRequest
    {
        public int TargetFloor { get; }
        public bool IsSpecialOrder { get; }

        public ElevatorRequest(int targetFloor, bool isSpecialOrder = false)
        {
            TargetFloor = targetFloor;
            IsSpecialOrder = isSpecialOrder;
        }
    }

    public class ElevatorEventArgs : EventArgs
    {
        public int ElevatorId { get; }
        public int CurrentFloor { get; }
        public ElevatorRequest? Request { get; }

        public ElevatorEventArgs(int elevatorId, int currentFloor, ElevatorRequest? request = null)
        {
            ElevatorId = elevatorId;
            CurrentFloor = currentFloor;
            Request = request;
        }
    }
}
