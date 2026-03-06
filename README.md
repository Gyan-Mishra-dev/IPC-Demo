# IPC Demo using .NET Core (Named Pipes)

## Overview

This project demonstrates **Inter-Process Communication (IPC)** in **.NET Core** using **Named Pipes**.

The goal of this demo is to show how two independent applications (processes) can communicate with each other while running in separate memory spaces.

The project contains two console applications:

* **ReceiverApp** → waits for a message
* **SenderApp** → sends a message

---

## Architecture

SenderApp and ReceiverApp communicate through a **Named Pipe channel**.

```
SenderApp (Client)
       |
       |  Named Pipe
       v
ReceiverApp (Server)
```

---

## Project Structure

```
IPC-Demo
│
├── ReceiverApp
│   └── Program.cs
│
└── SenderApp
    └── Program.cs
```

---

## IPC Mechanism Used

**Named Pipes**

Named Pipes allow communication between different processes on the same machine.

Advantages:

* Fast communication
* Secure
* Easy to implement in .NET

---

## How It Works

1. **ReceiverApp starts first**
2. Receiver creates a **Named Pipe Server**
3. Receiver waits for a connection
4. **SenderApp starts**
5. Sender connects to the Named Pipe
6. Sender sends a message
7. Receiver reads the message and prints it on the console

---

## Running the Project

### Step 1

Navigate to the project folder

```
cd IPC-Demo
```

### Step 2

Run ReceiverApp

```
cd ReceiverApp
dotnet run
```

Output:

```
ReceiverApp: Waiting for message...
```

### Step 3

Open a new terminal and run SenderApp

```
cd SenderApp
dotnet run
```

Output:

```
SenderApp: Connecting to Receiver...
Message sent successfully.
```

### Step 4

ReceiverApp Output

```
Message received: Hello from SenderApp
```

---

## Technologies Used

* C#
* .NET Core
* Named Pipes (IPC Mechanism)

---

## Learning Outcome

This project helps understand:

* How separate processes communicate
* Basics of IPC
* Named Pipes implementation in .NET
* Client-Server communication

---

## Author

**Gyandutt Mishra**

GitHub:
https://github.com/Gyan-Mishra-dev



<img width="1872" height="995" alt="image" src="https://github.com/user-attachments/assets/89b8cf73-04d5-450d-abe4-e26a92e15897" />
