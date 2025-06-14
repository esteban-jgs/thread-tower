using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;

namespace ElevatorControlSystem.Models
{
    /// <summary>
    /// Representa un ascensor en el sistema, manejando su lógica de movimiento y solicitudes.
    /// </summary>
    public class Elevator
    {
        /// <summary>
        /// Identificador único del ascensor.
        /// </summary>
        public int Id { get; private set; }

        /// <summary>
        /// Piso actual donde se encuentra el ascensor.
        /// </summary>
        public int CurrentFloor { get; private set; }

        /// <summary>
        /// Indica si el ascensor está en movimiento.
        /// </summary>
        public bool IsMoving { get; private set; }

        /// <summary>
        /// Indica si hay una orden especial activa en este ascensor.
        /// </summary>
        public bool IsSpecialOrderActive { get; private set; }

        /// <summary>
        /// Indica si el ascensor está en pausa.
        /// </summary>
        public bool IsPaused { get; private set; }

        /// <summary>
        /// Dirección actual del movimiento del ascensor.
        /// </summary>
        public Direction CurrentDirection { get; private set; }

        /// <summary>
        /// Velocidad del ascensor en milisegundos por piso.
        /// </summary>
        public int Speed { get; set; } = 1000;

        // ... existing code ...
    }

    /// <summary>
    /// Dirección de movimiento del ascensor.
    /// </summary>
    public enum Direction
    {
        Up,
        Down,
        None
    }

    /// <summary>
    /// Representa una solicitud de servicio del ascensor.
    /// </summary>
    public class ElevatorRequest
    {
        /// <summary>
        /// Piso destino de la solicitud.
        /// </summary>
        public int TargetFloor { get; set; }

        /// <summary>
        /// Indica si es una orden especial.
        /// </summary>
        public bool IsSpecialOrder { get; set; }

        /// <summary>
        /// Momento en que se realizó la solicitud.
        /// </summary>
        public DateTime RequestTime { get; set; }

        // ... existing code ...
    }

    /// <summary>
    /// Argumentos para eventos relacionados con el ascensor.
    /// </summary>
    public class ElevatorEventArgs : EventArgs
    {
        /// <summary>
        /// ID del ascensor que generó el evento.
        /// </summary>
        public int ElevatorId { get; }

        /// <summary>
        /// Piso actual del ascensor.
        /// </summary>
        public int Floor { get; }

        /// <summary>
        /// Solicitud asociada al evento, si existe.
        /// </summary>
        public ElevatorRequest? Request { get; }

        // ... existing code ...
    }
} 