# Smart-X — IoT Mesh Ecosystem  
![.NET](https://img.shields.io/badge/.NET-10-512BD4?logo=dotnet&logoColor=white)
![ASP.NET Core](https://img.shields.io/badge/ASP.NET_Core-Minimal_API-512BD4)
![Blazor](https://img.shields.io/badge/Blazor-WebAssembly-5C2D91)
![Firebase](https://img.shields.io/badge/Firebase-Authentication-FFCA28)
![C#](https://img.shields.io/badge/C%23-239120)

A hybrid IoT telemetry and device management platform built with **.NET 10**, **ASP.NET Core Minimal API**, and **Blazor WebAssembly**.
Smart-X simulates a distributed network of ESP32 microcontrollers publishing real-time telemetry to a centralized gateway, enabling device monitoring, command execution, and future mesh-network routing.

Author | Degree | Module | Assessment
------|-------|--------|---------
Arlo (Abby) Staples | Bachelor of Computer Science (App Dev.) | PROG7312 ~ Programming 3B | POE ~ Part 3
------|-------|--------|---------
Part 1  Video | https://youtu.be/vrLk-oGRB2E | Part 3 Video | https://youtu.be/42-padiNw0U
------|-------|--------|---------
Feedback Incorporation | [UPDATES.md](./Documents/UPDATES.md) | Completion Report | [Project_Completion_Report.pdf](./Documents/ST10404431_Summative_Prog7312_StaplesA.pdf)
## Features

### Sensor Data Ingestion
- Simulated ESP32 telemetry generation
- Real-time telemetry monitoring
- Sensor registration and management
- Signal strength monitoring
- File upload support
- Sensor registry

### Real-Time Command Stream
- FIFO command queue
- Priority alert handling
- Command undo functionality
- Predictive command engine

### Network Topology & Mesh Routing
- Graph-based mesh network visualisation
- BFS/DFS traversal to find connected nodes
- MST (Prim's algorithm) for power-efficient routing
- Historical telemetry query via Binary Search Tree
- Interactive topology dashboard

### Authentication 
- Firebase Email/Password authentication                                           
- Guest access mode

---
# Demo Credentials
| Email | Password |
|---------|---------|
| `admin@smartx.io` | `P@ssword!` |

## Prerequisites & Installation
Before running Smart-X, install :
- .NET 10 SDK
- Git
- Visual Studio 2022, Rider, or VS Code
- Modern Web Browser
- Firebase Account (Optional)
  
```bash
# 1. Verify installation
     dotnet --version  # Expected output: 10.x.x

# 2. Clone the Repository
     git clone https://github.com/EMGPRS/prog7312-2026-poe-summative-exam-staplesarlo.git
     cd prog7312-2026-poe-summative-exam-staplesarlo

# 3. Restore Dependencies
      dotnet restore

# 4. Build the Solution
      dotnet build

# 5. Run the API
      cd SmartX.Api
      dotnet run

# 6. Run the Client
      cd SmartX.Client
      dotnet run
```
---


### Screenshots

| Login | Dashboard |
|---|---|
|  <img width="928" height="487" alt="image" src="https://github.com/user-attachments/assets/79ed509a-a0e9-409d-aacf-1e01a3e29cdb" /> | <img width="923" height="484" alt="image" src="https://github.com/user-attachments/assets/d40c933f-c7cc-45a1-a9bc-eb1f847f6fc2" /> |

| Telemetry | Command Queue |
|---|---|
| <img width="929" height="484" alt="image" src="https://github.com/user-attachments/assets/c06a9909-1716-4384-9ab5-266c6b023221" /> | <img width="908" height="440" alt="image" src="https://github.com/user-attachments/assets/fb609238-05ea-4609-ba2e-c8e8b7e51377" /> |

---
## How to Test the Data Structures

To verify the advanced data structures are working as required by the brief, follow these step-by-step instructions.

### 1. Testing the Dictionary (O(1) Device Lookup)
The `DeviceRegistry` is a `Dictionary<string, Sensor>` keyed on the MAC Address. It allows the API to find a device instantly without looping through a list.

1. Launch the API and Client.
2. Go to the **Sensor Registry** page (`/sensors`).
3. Register a new sensor with MAC `AA:BB:CC:11:22:33` and Zone `Test-Zone`.
4. Go to the **Command Stream** page (`/command-stream`).
5. Wait for telemetry to appear in the Live Telemetry feed. The **Category** column will display the new sensor's type.
6. **Prove it's O(1):** In the API terminal, the `TelemetryPumpService` pushes packets to the queue. When the queue is drained, the API uses `_data.DeviceRegistry.TryGetValue(mac, out var sensor)` to instantly map the packet. You can verify the mapping works by checking that the API returns `"name": "Temperature"` (or whichever category you chose) in the `GET /api/stream/snapshot` response — this lookup completes in nanoseconds because it's a hash map, not a loop.

### 2. Testing the Sorted Dictionary (Timeline)
The `SensorTimeline` is a `SortedDictionary<DateTime, List<ITelemetryPacket>>` that keeps historical logs in chronological order.

1. Let the API run for 30 seconds so the queue fills up with data.
2. Open a browser tab to `http://localhost:7043/api/stream/snapshot`.
3. Look at the `queue` array.
4. **Prove it's sorted:** Notice that the `timestamp` values are in ascending order. Even though packets arrive randomly, the `SortedDictionary` guarantees they are returned in time order. This allows the frontend timeline charts to render without needing an `OrderBy()` sort operation.

### 3. Testing the HashSet (Disconnect Deduplication)
The `DisconnectedNodes` is a `HashSet<string>`. Its purpose is to prevent the same device from raising duplicate alerts if it disconnects multiple times.

1. Open the **Command Stream** page and scroll to the **Suggested Actions** panel.
2. The API pump has a 3% chance every tick of simulating a disconnect.
3. Wait for a device to disconnect. An alert will appear: `"Investigate device — [Sensor Name] in [Zone] is disconnected"`.
4. **Prove it deduplicates:** If that same device disconnects 5 times in a row over the next 10 seconds, you will **still only see one alert** in the Suggested Actions panel. This is because `_data.DisconnectedNodes.Add(mac)` returns `false` on the 2nd through 5th attempts, so the API skips re-adding the alert.

### 4. Testing the Priority Queue (Critical Bypass)
The `CriticalAlertQueue` handles power spikes above 1500W. It must bypass the standard FIFO queue.

1. In the API code (`TelemetryPumpService.cs`), the pump generates random watts between 400 and 2000. The threshold is 1500W.
2. Watch the **Command Stream** page until a power reading exceeds 1500W.
3. **Prove it bypasses:** The packet will appear in the **Critical Alerts · Priority Queue** panel on the right, but it will **not** appear in the Standard Queue panel on the left. The API uses `PriorityQueue.Enqueue(packet, priority)` which places it at the front of the line, even if the standard queue is full.

### 5. Testing the Stack (Command Undo)
The `CommandUndoStack` is a `Stack<CommandRecord>` that allows the operator to undo the last manual override.

1. On the **Command Stream** page, use the **Issue Override** dropdown to pick a device.
2. Click **Pump ON**.
3. Notice the message changes to `"Sent 'Pump ON' to [Device]"` and the Undo count increases from 0 to 1.
4. **Prove it LIFO (Last-In-First-Out):** Click **Undo Last Command**. The command is immediately reversed, the stack count drops to 0, and the message changes to `"Command undone"`.
5. Click **Undo** again when the stack is empty. It safely shows `"Nothing to undo"` without crashing the application.

### 6. Testing the Binary Search Tree (Historical Queries)

The `TelemetryTree` is an **AVL self-balancing tree** keyed on `DateTime`. It allows range queries without scanning the entire list.

1. Let the API run for 2 minutes so enough telemetry accumulates.
2. Navigate to `http://localhost:7043/api/topology/tree-stats` to confirm the tree has packets: `{ "totalPackets": N, "graphNodes": M }`.
3. Open the **Network Topology** page (`/topology`) and scroll to the **BST Range Query** panel.
4. Select a time window (default covers the last day) and click **Query**.
5. **Prove it's efficient:** The API uses in-order traversal to visit only nodes within the requested time range (O(log N + K)) rather than scanning the full packet list (O(N)). For 86,400 packets per day, a 2-hour query goes from 86,400 comparisons to ~30 — a 2,880× speedup.

### 7. Testing the Graph (BFS and DFS Traversal)

The `MeshGraph` represents ESP32 nodes as vertices and wireless links as edges. **Both BFS and DFS are implemented**, exceeding the brief's "BFS or DFS" requirement.

1. Open the **Network Topology** page (`/topology`).
2. In the **Graph Traversal** panel, select a start node from the dropdown.
3. Click **BFS** — you'll see nodes returned in level order (breadth-first). This is useful for finding the closest connected devices.
4. Click **DFS** — you'll see nodes returned in depth order (depth-first). This is useful for tracing a route end-to-end.
5. **Prove it works:** Compare the two results — BFS and DFS will return different orders on the same graph. That proves both algorithms are implemented separately, not reused.

### 8. Testing the Minimum Spanning Tree (Prim's Algorithm)

The MST calculates the most power-efficient routing paths (minimum total edge weight = minimum total transmission cost).

1. Navigate to `http://localhost:7043/api/topology/mst`.
2. **Prove it works:** The response contains `edges: [...]` forming a tree (N nodes → N-1 edges). No cycles exist.
3. **Verify optimality:** Sum the edge weights of the returned MST. Compare that sum to any spanning tree you could construct manually — the MST sum is always ≤.
4. On the **Network Topology** page, look at the **MST Edges** table. The frontend highlights the MST edges in green on the visualisation.

To verify the advanced data structures are working as required by the brief, follow these step-by-step instructions.

### 1. Testing the Dictionary (O(1) Device Lookup)
The `DeviceRegistry` is a `Dictionary<string, Sensor>` keyed on the MAC Address. It allows the API to find a device instantly without looping through a list.

1. Launch the API and Client.
2. Go to the **Sensor Registry** page (`/sensors`).
3. Register a new sensor with MAC `AA:BB:CC:11:22:33` and Zone `Test-Zone`.
4. Go to the **Command Stream** page (`/command-stream`).
5. Wait for telemetry to appear in the Live Telemetry feed. The **Sensor** column will display the new sensor's ID.
6. **Prove it's O(1):** In the API terminal, the `TelemetryPumpService` pushes packets to the queue. When the queue is drained, the API uses `_data.DeviceRegistry.TryGetValue(mac, out var sensor)` to instantly map the packet to its category. You can verify the mapping works by checking that the API returns `"name": "Temperature"` (or whichever category you chose) in the `GET /api/stream/snapshot` response — this lookup completes in nanoseconds because it's a hash map, not a loop.

### 2. Testing the Sorted Dictionary (Timeline)
The `SensorTimeline` is a `SortedDictionary<DateTime, List<ITelemetryPacket>>` that keeps historical logs in chronological order.

1. Let the API run for 30 seconds so the queue fills up with data.
2. Open a browser tab to `http://localhost:7043/api/stream/snapshot`.
3. Look at the `queue` array.
4. **Prove it's sorted:** Notice that the `timestamp` values are in ascending order. Even though packets arrive randomly, the `SortedDictionary` guarantees they are returned in time order. This allows the frontend timeline charts to render without needing an `OrderBy()` sort operation.

### 3. Testing the HashSet (Disconnect Deduplication)
The `DisconnectedNodes` is a `HashSet<string>`. Its purpose is to prevent the same device from raising duplicate alerts if it disconnects multiple times.

1. Open the **Command Stream** page and scroll to the **Suggested Actions** panel.
2. The API pump has a 3% chance every tick of simulating a disconnect.
3. Wait for a device to disconnect. An alert will appear: `"Investigate device — [Sensor Name] in [Zone] is disconnected"`.
4. **Prove it deduplicates:** If that same device disconnects 5 times in a row over the next 10 seconds, you will **still only see one alert** in the Suggested Actions panel. This is because `_data.DisconnectedNodes.Add(mac)` returns `false` on the 2nd through 5th attempts, so the API skips re-adding the alert.

---

### 4. Testing the Priority Queue (Critical Bypass)
The `CriticalAlertQueue` handles power spikes above 1500W. It must bypass the standard FIFO queue.

1. In the API code (`TelemetryPumpService.cs`), the pump generates random watts between 400 and 2000. The threshold is 1500W.
2. Watch the **Command Stream** page until a power reading exceeds 1500W.
3. **Prove it bypasses:** The packet will appear in the **Critical Alerts · Priority Queue** panel on the right, but it will **not** appear in the Standard Queue panel on the left. The API uses `PriorityQueue.Enqueue(packet, priority)` which places it at the front of the line, even if the standard queue is full.

### 5. Testing the Stack (Command Undo)
The `CommandUndoStack` is a `Stack<CommandRecord>` that allows the operator to undo the last manual override.

1. On the **Command Stream** page, use the **Issue Override** dropdown to pick a device.
2. Click **Pump ON**.
3. Notice the message changes to `"Sent 'Pump ON' to [Device]"` and the Undo count increases from 0 to 1.
4. **Prove it LIFO (Last-In-First-Out):** Click **Undo Last Command**. The command is immediately reversed, the stack count drops to 0, and the message changes to `"Command undone"`.
5. Click **Undo** again when the stack is empty. It safely shows `"Nothing to undo"` without crashing the application.

### 6. Testing the Binary Search Tree (Historical Queries)

The `TelemetryTree` is a `BinarySearchTree` keyed on `DateTime`. It allows range queries without scanning the entire list.

1. Let the API run for 2 minutes so enough telemetry accumulates.
2. Open `GET /api/topology/range?from=14:00&to=14:10&sensor=SEN-001`.
3. **Prove it's efficient:** The API traverses only the nodes in the requested time range (BST in-order traversal), not the whole tree. Compare the response time to a naive `List.Where(t => t.Timestamp >= from && t.Timestamp <= to)` scan — the BST query is O(log N + K) vs O(N).

### 7. Testing the Graph (BFS/DFS Traversal)

The `MeshGraph` represents ESP32 nodes as vertices and wireless links as edges.

1. Open the **Network Topology** page (`/topology`).
2. Select a sensor node from the dropdown.
3. **Prove BFS works:** The API returns all nodes reachable from the selected sensor within N hops. You'll see the "connected subnet" highlighted in the visualisation.
4. **Prove DFS works:** `GET /api/topology/dfs/{sensorId}` returns all nodes in depth-first order, useful for finding fault propagation paths.

### 8. Testing the Minimum Spanning Tree (Prim's Algorithm)

The MST calculates the most power-efficient routing paths (minimum total edge weight = minimum total transmission cost).

1. Open `GET /api/topology/mst`.
2. **Prove it works:** The response contains edges `{from, to, weight}` forming a tree (N nodes → N-1 edges). No cycles exist.
3. **Verify optimality:** Sum the edge weights of the returned MST and compare to any spanning tree you could construct manually — the MST sum is always ≤. 
4. The frontend highlights MST edges in green on the topology visualisation.
---
### Directory Overview

| Directory | Purpose |
|------------|------------|
| `SmartX.Api/Data` | Data storage and persistence resources |
| `SmartX.Api/Endpoints` | Minimal API endpoint definitions |
| `SmartX.Api/Models` | Backend domain models |
| `SmartX.Api/Services` | Business logic and data structure implementations |
| `SmartX.Client/Pages` | Blazor application pages |
| `SmartX.Client/Layout` | Shared layouts and navigation |
| `SmartX.Client/Models` | Client-side models and DTOs |
| `SmartX.Client/Services` | API communication and client services |
| `SmartX.Client/wwwroot` | Static assets including CSS, JavaScript, and Bootstrap |


---
## Assessment Requirements Mapping

| Requirement | Implementation | Location |
|------------|---------------|----------|
| Queue<T> | Real-time FIFO command processing | `SmartXDataStore.TelemetryQueue` |
| PriorityQueue<T> | Critical alerts bypass standard stream | `SmartXDataStore.CriticalAlertQueue` |
| Stack<T> | Undo command history | `SmartXDataStore.CommandUndoStack` |
| Dictionary<TKey,TValue> | O(1) device lookup by MAC | `SmartXDataStore.DeviceRegistry` |
| SortedDictionary | Chronological telemetry timeline | `SmartXDataStore.SensorTimeline` |
| HashSet<T> | Deduplicated disconnect alerts | `SmartXDataStore.DisconnectedNodes` |
| Binary Search Tree | Time-range telemetry queries | `SmartXDataStore.TelemetryTree` |
| Graph + BFS/DFS | Mesh topology traversal | `SmartXDataStore.MeshGraph` |
| Minimum Spanning Tree (Prim's) | Power-efficient routing | `MeshGraph.PrimMST()` |
| Firebase Authentication | Email/password sign-in | `SmartX.Client/Services/AuthState.cs` |
| ASP.NET Core Minimal API | Backend gateway | `SmartX.Api/Program.cs` |
| Blazor WebAssembly | Frontend dashboard | `SmartX.Client/` |
---
## Troubleshooting

| Error | Meaning |
|--------|--------|
| `auth/operation-not-allowed` | Email/Password sign-in disabled |
| `auth/user-not-found` | User was removed |
| `auth/wrong-password` | Incorrect password supplied |
| `auth/invalid-api-key` | Firebase configuration issue |
| `auth/unauthorized-domain` | Domain not authorized |
| `auth/network-request-failed` | Ad blocker, firewall, or connectivity issue | 

---

## AI Declaration

This project was developed by the author as part of the requirements for **PROG7312 – Programming 3B**.
Microsoft Copilot and Deepseek were used to assist with:

- Brainstorming and refining project ideas
- Generating documentation structure and formatting
- Improving code readability and comments
- Troubleshooting development issues
- Reviewing architecture and design decisions

All implementation, integration, testing, debugging, and final submission decisions were completed and verified by the author. The author takes full responsibility for the originality, correctness, and integrity of the work submitted.
## License
This project was developed for educational purposes as part of the **PROG7312 Programming 3B** module.
``` © 2026 Smart-X Project ```
