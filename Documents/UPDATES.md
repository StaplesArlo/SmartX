# Updates from Part 1 & Part 2 Feedback

This file documents the specific bugs and improvements applied based on the
feedback received for Part 1 (82/100) and Part 2 (64/100).

## Part 1 Feedback — Addressed

| Feedback | Fix Applied | File |
|---|---|---|
| "Add subtraction, >=, <=, ==, != operators" | Added full operator overload set (12 total) to `PowerMeter` | `SmartX.Api/Models/PowerMeter.cs` |
| "Jagged array filled with random samples, not real telemetry" | Pump service now calls `AppendBatch()` with real incoming packets | `SmartX.Api/Services/TelemetryPumpService.cs` |
| "Recursion only walks up without checking rules" | Added depth limit (5), duplicate child detection, root-type check | `SmartX.Api/Services/HierarchyValidator.cs` |
| "File upload needs parse + size/type check" | Added 5MB limit, extension whitelist, `.txt` device parsing | `SmartX.Api/Endpoints/UploadEndpoints.cs` |

## Part 2 Feedback — Addressed

| Feedback | Fix Applied | File |
|---|---|---|
| "Critical alerts do not jump ahead as a continuous process" | Added `CriticalAlertDrainService` (background drain of priority queue) | `SmartX.Api/Services/CriticalAlertDrainService.cs` |
| "Only one HashSet in the project" | Added `ActiveErrorStates` set for zone-level overload tracking | `SmartX.Api/Services/SmartXDataStore.cs` |
| "Prediction code does not learn from recorded history" | Rebuilt endpoint to correlate `SearchLog` ⋈ `CommandLog` within 60s, min 3 occurrences | `SmartX.Api/Endpoints/PredictiveEndpoints.cs` |
| "Command undo shows raw MAC addresses" | Added `SensorID` (friendly category name) to `CommandRecord` | `SmartX.Api/Services/SmartXDataStore.cs` |
| "README says nothing about testing dictionary/set" | Added dedicated `How to Test the Data Structures` section | `README.md` |
| "Category shows as Unknown in UI" | Moved `SensorCategory` into `ITelemetryPacket` interface (removed fallback) | `SmartX.Api/Models/TelemetryPacket.cs` |

## Part 3 Additions (New)

| Requirement | Implementation | File |
|---|---|---|
| Tree structure | `TelemetryTree` — AVL self-balancing BST with in-order range queries | `SmartX.Api/Services/TelemetryTree.cs` |
| Graph structure | `MeshGraph` — undirected adjacency list, weighted edges | `SmartX.Api/Services/MeshGraph.cs` |
| BFS Traversal | `MeshGraph.Bfs()` — queue-based level traversal | same file |
| DFS Traversal | `MeshGraph.Dfs()` — recursive depth traversal | same file |
| MST (Prim's) | `MeshGraph.PrimMst()` — greedy edge selection | same file |
| Topology UI | `Topology.razor` with graph view, BFS/DFS buttons, MST table, BST range query | `SmartX.Client/Pages/Topology.razor` |
| Live telemetry visualisation | Signal Radar with gauge + bar chart | `SmartX.Client/Pages/Telemetry.razor` |
| Realtime dashboard engagement | Live alerts panel with severity + undedupe | `SmartX.Client/Services/TelemetryHub.cs` |

## Commits

See `git log` for the full commit history (25+ commits across all three parts).