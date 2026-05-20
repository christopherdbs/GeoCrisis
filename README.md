# GeoCrisis

This project is a geospatial alert management system prototype developed in preparation for the Software Engineering internship position at **Starion Group**. It simulates the aggregation and processing of critical data streams (e.g., floods, cyberattacks, radio interference) inspired by the architectures of the **SAFEPLACE** and **ESMS** platforms.

## Architecture & Design Patterns

The project has been designed according to strict industrial standards by applying **SOLID** principles, **GRASP** patterns, and Design Patterns to ensure the high performance and maintainability required by the space and defense sectors:

- **Strategy Pattern (Loose Coupling & OCP):** Critical severity calculation logic is encapsulated within domain-specific strategies (`FloodStrategy`, `RadioInterferenceStrategy`, etc.). Adding a new type of crisis has zero impact on the core execution engine, satisfying the Open/Closed Principle.
- **Singleton Pattern:** Implemented for the `GeoServerProvider` to centralize and optimize WFS/WMS HTTP connections and connection pooling to the map server.
- **GRASP Controller:** The `EmergencyOrchestrator` class acts as the system coordinator, managing event reception and delegating business logic execution cleanly.
- **SOLID - Dependency Inversion:** The orchestrator depends entirely on abstractions (`IGeoDataSource`, `AlertStrategy`), allowing for total modularity (switching data providers or analytical algorithms without regression).

### Class Diagram (UML)

![Class Diagram](image.png)

## Technologies & Libraries

- **C# / .NET 8**
- **NetTopologySuite**
- **PostgreSQL / PostGIS**
- **GeoServer**

## Getting Started & Execution

### Prerequisites
