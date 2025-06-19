using System;
using System.Collections.Generic;
using System.Linq;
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

        // Modificamos la estructura para manejar mejor las solicitudes
        private readonly List<ElevatorRequest> _requestList;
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
            _requestList = new List<ElevatorRequest>();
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
                        _requestList.Clear(); // Clear all other requests
                        _requestList.Add(request);
                    }
                }
                else
                {
                    // Verificar si la solicitud ya existe para el mismo piso
                    if (!_requestList.Any(r => r.TargetFloor == request.TargetFloor))
                    {
                        _requestList.Add(request);
                    }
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
            while (!cancellationToken.IsCancellationRequested && _requestList.Count > 0 && !IsPaused)
            {
                // Encontrar la siguiente solicitud a atender según optimización de recorrido
                ElevatorRequest nextRequest;
                int? intermediateStop;

                lock (_lockObject)
                {
                    // Si hay una orden especial, esa tiene prioridad absoluta
                    var specialOrder = _requestList.FirstOrDefault(r => r.IsSpecialOrder);
                    if (specialOrder != null)
                    {
                        IsSpecialOrderActive = true;
                        nextRequest = specialOrder;
                    }
                    else
                    {
                        // Si no estamos en movimiento, tomamos la solicitud más antigua
                        if (CurrentDirection == Direction.None)
                        {
                            nextRequest = _requestList[0]; // La más antigua
                            CurrentDirection = nextRequest.TargetFloor > CurrentFloor ? Direction.Up : Direction.Down;
                        }
                        else
                        {
                            // Continuamos en la dirección actual, buscando la solicitud más lejana en esa dirección
                            if (CurrentDirection == Direction.Up)
                            {
                                nextRequest = _requestList
                                    .Where(r => r.TargetFloor > CurrentFloor)
                                    .OrderByDescending(r => r.TargetFloor)
                                    .FirstOrDefault();
                                
                                // Si no hay solicitudes hacia arriba, cambiar dirección
                                if (nextRequest == null)
                                {
                                    CurrentDirection = Direction.Down;
                                    nextRequest = _requestList
                                        .Where(r => r.TargetFloor < CurrentFloor)
                                        .OrderBy(r => r.TargetFloor)
                                        .FirstOrDefault();
                                }
                            }
                            else // Direction.Down
                            {
                                nextRequest = _requestList
                                    .Where(r => r.TargetFloor < CurrentFloor)
                                    .OrderBy(r => r.TargetFloor)
                                    .FirstOrDefault();
                                
                                // Si no hay solicitudes hacia abajo, cambiar dirección
                                if (nextRequest == null)
                                {
                                    CurrentDirection = Direction.Up;
                                    nextRequest = _requestList
                                        .Where(r => r.TargetFloor > CurrentFloor)
                                        .OrderByDescending(r => r.TargetFloor)
                                        .FirstOrDefault();
                                }
                            }
                            
                            // Si aún así no hay solicitudes, tomar cualquiera
                            if (nextRequest == null)
                            {
                                nextRequest = _requestList[0];
                                CurrentDirection = nextRequest.TargetFloor > CurrentFloor ? Direction.Up : Direction.Down;
                            }
                        }
                    }
                }

                // Mover hacia la solicitud objetivo, deteniéndose en solicitudes intermedias
                await MoveTowardRequestWithIntermediateStops(nextRequest.TargetFloor, cancellationToken);
                
                if (cancellationToken.IsCancellationRequested) break;

                // Llegamos al piso objetivo, atender la solicitud
                await OpenDoor();
                await Task.Delay(2000, cancellationToken); // Esperar para que entren/salgan pasajeros
                await CloseDoor();

                // Marcar solicitud como completada y quitarla de la lista
                lock (_lockObject)
                {
                    _requestList.Remove(nextRequest);
                    OnRequestCompleted?.Invoke(this, new ElevatorEventArgs(Id, CurrentFloor, nextRequest));
                    
                    if (nextRequest.IsSpecialOrder)
                    {
                        IsSpecialOrderActive = false;
                    }
                    
                    // Si no quedan solicitudes, detener el ascensor
                    if (_requestList.Count == 0)
                    {
                        CurrentDirection = Direction.None;
                    }
                }
            }

            IsMoving = false;
        }

        // Nuevo método para moverse hacia un destino con paradas intermedias
        private async Task MoveTowardRequestWithIntermediateStops(int targetFloor, CancellationToken cancellationToken)
        {
            IsMoving = true;
            Direction moveDirection = targetFloor > CurrentFloor ? Direction.Up : Direction.Down;
            CurrentDirection = moveDirection;
            
            while (CurrentFloor != targetFloor && !cancellationToken.IsCancellationRequested)
            {
                // Avanzar un piso en la dirección correcta
                int nextFloor = CurrentFloor + (moveDirection == Direction.Up ? 1 : -1);
                
                // Esperar según la velocidad configurada
                int currentSpeed = Speed;
                await Task.Delay(currentSpeed, cancellationToken);
                
                if (cancellationToken.IsCancellationRequested) break;
                
                // Movernos al siguiente piso
                CurrentFloor = nextFloor;
                OnFloorChanged?.Invoke(this, new ElevatorEventArgs(Id, CurrentFloor, null));
                
                // Verificar si hay alguna solicitud para este piso
                bool stopHere = false;
                ElevatorRequest? requestHere = null;
                
                lock (_lockObject)
                {
                    requestHere = _requestList.FirstOrDefault(r => r.TargetFloor == CurrentFloor && r != _requestList.FirstOrDefault(req => req.TargetFloor == targetFloor));
                    stopHere = requestHere != null;
                }
                
                // Si hay una solicitud para este piso, detenernos
                if (stopHere && requestHere != null)
                {
                    await OpenDoor();
                    await Task.Delay(2000, cancellationToken); // Tiempo para entrar/salir
                    await CloseDoor();
                    
                    // Marcar la solicitud intermedia como completada
                    lock (_lockObject)
                    {
                        _requestList.Remove(requestHere);
                        OnRequestCompleted?.Invoke(this, new ElevatorEventArgs(Id, CurrentFloor, requestHere));
                    }
                }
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

        // Propiedad para obtener la próxima solicitud
        public int? NextRequest
        {
            get
            {
                lock (_lockObject)
                {
                    if (_requestList.Count > 0)
                    {
                        // Intentamos predecir cuál será la próxima parada según la dirección actual
                        if (CurrentDirection == Direction.Up)
                        {
                            var next = _requestList
                                .Where(r => r.TargetFloor > CurrentFloor)
                                .OrderBy(r => r.TargetFloor)
                                .FirstOrDefault();
                            
                            if (next != null)
                                return next.TargetFloor;
                        }
                        else if (CurrentDirection == Direction.Down)
                        {
                            var next = _requestList
                                .Where(r => r.TargetFloor < CurrentFloor)
                                .OrderByDescending(r => r.TargetFloor)
                                .FirstOrDefault();
                            
                            if (next != null)
                                return next.TargetFloor;
                        }
                        
                        return _requestList[0].TargetFloor;
                    }
                    return null;
                }
            }
        }

        public List<ElevatorRequest> PendingRequests
        {
            get
            {
                lock (_lockObject)
                {
                    return new List<ElevatorRequest>(_requestList);
                }
            }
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
        public string? SpecialOrderCode { get; }

        public ElevatorRequest(int targetFloor, bool isSpecialOrder = false, string? specialOrderCode = null)
        {
            TargetFloor = targetFloor;
            IsSpecialOrder = isSpecialOrder;
            SpecialOrderCode = specialOrderCode;
        }
    }

    public class ElevatorEventArgs : EventArgs
    {
        public int ElevatorId { get; }
        public int CurrentFloor { get; }
        public ElevatorRequest? Request { get; }

        public ElevatorEventArgs(int elevatorId, int currentFloor, ElevatorRequest? request)
        {
            ElevatorId = elevatorId;
            CurrentFloor = currentFloor;
            Request = request;
        }
    }


}



