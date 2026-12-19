# ThreadTower

[![CI](https://github.com/esteban-jgs/thread-tower/actions/workflows/ci.yml/badge.svg)](https://github.com/esteban-jgs/thread-tower/actions/workflows/ci.yml)
![.NET 10](https://img.shields.io/badge/.NET-10-512BD4?logo=dotnet&logoColor=white)
![Platform: Windows](https://img.shields.io/badge/Platform-Windows-0078D6)

Concurrent elevator simulation in C# and Windows Forms. Up to four buildings with four elevators each run at the same time, and the window shows every movement, door and pending request in real time.

Built for the Operating Systems course at Universidad Nacional de Costa Rica (UNA) to practice concurrency, synchronization and mutual exclusion. The interface is in Spanish.

<p align="center">
  <img src="docs/screenshot.png" alt="Four buildings with elevators moving at the same time and the list of pending requests" width="860" />
</p>

## Features

- **Independent elevators:** each one processes its own requests in a separate task, so they all move in parallel.
- **Route optimization:** an elevator keeps its direction, serves the requests it finds on the way and then turns around.
- **Calls from each floor:** the ▲ and ▼ buttons send the closest available elevator.
- **Special order:** cancels the other requests of that elevator and goes straight to the floor. Only one elevator in the whole system can run it at a time.
- **Global control:** pause, resume, emergency stop and three speeds for all elevators.

## How concurrency is handled

| Problem | Solution |
| --- | --- |
| Elevators moving at the same time | One `Task` per active elevator |
| Requests arriving while an elevator is moving | Request list protected with `lock` |
| Only one special order in the whole system | Shared owner updated atomically with `Interlocked.CompareExchange` |
| Pause, emergency stop and special orders interrupting a trip | `CancellationToken`; pending requests stay in the list when the system is paused |

The logic is in [`Models/Elevator.cs`](Models/Elevator.cs).

## Getting started

Requires Windows and the [.NET 10 SDK](https://dotnet.microsoft.com/download).

```powershell
git clone https://github.com/esteban-jgs/thread-tower.git
cd thread-tower
dotnet run
```

1. Choose the number of buildings (1 to 4), floors (3 to 10) and elevators per building (1 to 4).
2. Send requests from the control panel, or click ▲ or ▼ on any floor.
3. To send a special order, check "Orden Especial" and enter the code `1234`.

## Project structure

```text
thread-tower/
├── Models/
│   ├── Elevator.cs          # request processing, movement and special order
│   └── Building.cs          # group of elevators and choice of the closest one
├── Forms/
│   ├── MainForm.cs          # drawing of the buildings and pending requests
│   └── ControlPanelForm.cs  # control panel
├── Program.cs               # entry point and initial configuration
└── ENUNCIADO.md             # original assignment (Spanish)
```

## Academic context

- **Course:** Operating Systems, Universidad Nacional de Costa Rica, Brunca Regional Campus, Pérez Zeledón
- **Instructor:** MSc. Josué Naranjo Cordero
- **Authors:** Esteban Granados Sibaja and [Douhglas](https://github.com/Douhglas)
