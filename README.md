# ThreadTower  
**Concurrent Elevator Simulation using Threads in C#**

---

## Overview

**ThreadTower** is an academic project developed for the **Operating Systems** course at the **National University of Costa Rica (Universidad Nacional – UNA)**.

The system simulates the behavior of **multiple elevators operating concurrently across several buildings**, applying fundamental operating system concepts such as:

- Concurrency
- Multithreading
- Synchronization
- Mutual Exclusion
- Concurrent request handling

Each elevator operates as an **independent execution thread**, allowing the simulation of real-world elevator systems where multiple units operate simultaneously while processing user requests dynamically.

The application includes a **simple graphical interface** designed to visualize the system's state in real time.

---

## Academic Information

**University:** National University of Costa Rica (Universidad Nacional – UNA)  
**Campus:** Brunca Region Campus  
**Location:** Pérez Zeledón, Costa Rica  

**Course:** Operating Systems  
**Instructor:** MSc. Josué Naranjo Cordero  

---

## Project Objective

The main objective of this project is to **apply operating system concepts in a practical scenario** by implementing a system capable of simulating:

- Concurrent execution of processes
- Thread synchronization
- Mutual exclusion mechanisms
- Dynamic task scheduling and request management

---

## System Features

The system allows simulation of:

- Multiple **buildings**
- Multiple **elevators per building**
- **Concurrent execution** using threads
- **Dynamic request management**
- Real-time visualization of elevator activity
- Global execution control

---

## Core Functionalities

### 1. Concurrent Execution

Each elevator is implemented as an **independent thread**, allowing:

- Parallel operation
- Simultaneous request processing
- Realistic simulation of elevator behavior

---

### 2. Request Management

Users can generate requests from elevator panels to:

- Go to a **specific floor**
- Go to the **ground floor**
- Go to the **roof**
- **Open doors**
- **Close doors**

All requests are stored in a **processing queue** handled by each elevator.

---

### 3. Request Prioritization

The system processes requests according to:

- **Order of arrival**
- **Route optimization**, allowing an elevator to serve intermediate requests during its current path when possible.

This approach simulates a more efficient elevator dispatch system.

---

### 4. Special Priority Command

The system includes a **special high-priority command** activated by a specific input combination.

Rules:

- It **overrides all other requests**
- Only **one elevator may execute it at a time**
- It is protected by a **mutual exclusion mechanism** to guarantee exclusive access

---

### 5. Global System Control

The user can control the system by:

- **Stopping all elevators**
- **Resuming execution**
- Adjusting the **simulation speed**

---

### 6. System Visualization

The graphical interface displays:

- Current elevator position
- Current floor
- Pending requests
- Next request to be served
- Request priority
- Elevator movement status

This allows users to observe **the behavior of concurrent processes in real time**.

---

## Initial Configuration

When starting the application, the user must configure:

- **Number of buildings**
- **Number of elevators per building**
- **Execution speed of the simulation**

This enables testing different simulation scenarios.

---

## Technologies Used

- **Language:** C#
- **Programming Concepts:**
  - Multithreading
  - Synchronization
  - Mutual Exclusion
  - Queue management
  - Concurrent system simulation

---

## System Architecture (Conceptual)

The system is composed of the following core components:

### Elevators
Represent independent concurrent processes responsible for handling requests.

### Buildings
Contain multiple elevators operating simultaneously.

### Requests
User-generated commands requesting transportation between floors.

### System Controller
Manages global execution, synchronization, and interaction with the graphical interface.

---

## Running the Project

1. Clone the repository

```bash
git clone https://github.com/your-username/threadtower.git
