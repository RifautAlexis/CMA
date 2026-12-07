# CMA Architecture

## 1. Purpose and Scope

This document describes the validated high-level architecture of CMA.

It defines:

- The application structure.
- Project responsibilities and boundaries.
- Main dependencies and data flows.
- Runtime and deployment model.
- Configuration and lifecycle principles.

Detailed functional behavior, physical protocol contracts, persistence schemas and implementation algorithms belong in their respective specifications.

## 2. Architectural Style and Deployment

CMA uses a modular monolithic architecture composed of six .NET projects:

- `CMA.Host`
- `CMA.Collection`
- `CMA.Core`
- `CMA.Communication`
- `CMA.Contracts`
- `CMA.Infrastructure`

All projects execute within one .NET process on the Linux master module.

The process is managed as a `systemd` service. The application is deployed as one runtime unit, while project boundaries separate responsibilities and dependencies.

```mermaid
flowchart TB
    Clients[External clients]
    Communication[CMA.Communication]
    Host[CMA.Host]
    Collection[CMA.Collection]
    Core[CMA.Core]
    Contracts[CMA.Contracts]
    Infrastructure[CMA.Infrastructure]
    Backplane[Backplane]
    Storage[Persistent storage]

    Clients --> Communication
    Communication --> Core
    Communication --> Host
    Host --> Collection
    Host --> Core
    Collection --> Core
    Collection --> Backplane
    Core --> Infrastructure
    Host --> Infrastructure
    Communication --> Contracts
    Collection --> Contracts
    Core --> Contracts
    Infrastructure --> Storage
```

## 3. Project Responsibilities

### 3.1. `CMA.Host`

`CMA.Host` is responsible for:

- Application lifecycle management.
- Loading and validating application configuration.
- Managing the active validated configuration.
- Dependency injection and service registration.
- Component initialization and orchestration.
- Application startup and graceful shutdown.
- Controlled application configuration changes.
- Providing the active backplane family definition to `CMA.Collection`.
- Coordinating component reinitialization when configuration changes.

Components must consume the validated in-memory configuration. They must not read or modify the configuration file directly.

### 3.2. `CMA.Collection`

`CMA.Collection` is the only project allowed to communicate directly with the backplane.

It is responsible for:

- The common scheduling cycle.
- Module Discovery.
- Physical module data collection.
- Physical module configuration operations.
- Backplane communication.
- Serialized physical communication operations.
- Maintaining the reconciled physical topology in memory.
- Resolving Discovery inconsistencies and duplicate identities.
- Validating collected data.
- Generating collection timestamps.
- Maintaining collection failure and retry state.
- Sending Discovery and collection results to `CMA.Core`.

Discovery, collection and configuration operations share the common scheduler.

### 3.3. `CMA.Core`

`CMA.Core` is responsible for:

- The supported module catalog.
- Logical module instances and their lifecycle.
- Reconciliation of logical module state with the topology received from `CMA.Collection`.
- Current operational and configurable values.
- Alarm definitions, configurations and evaluation.
- Business validation of module configuration requests.
- Applying collection results atomically.
- Providing current application state to external consumers.

`CMA.Core` must remain independent of physical backplane implementation details. It must not communicate directly with physical modules or resolve inconsistencies originating from physical Discovery.

### 3.4. `CMA.Communication`

`CMA.Communication` is responsible for:

- The HTTP/HTTPS API.
- The SNMP v3 agent.
- Hosting the Angular application through ASP.NET Core.
- Translating protocol-specific requests and responses.
- Forwarding external operations to common application services.

External interfaces must not duplicate business logic or bypass `CMA.Core`.

Reading current operational data through an external interface must not trigger physical collection.

### 3.5. `CMA.Contracts`

`CMA.Contracts` contains contracts shared between projects when sharing is required.

Domain-specific abstractions and models should remain in their owning project when cross-project sharing is unnecessary. `CMA.Contracts` must not become a general container for all types.

### 3.6. `CMA.Infrastructure`

`CMA.Infrastructure` contains technical implementations of abstractions required by other projects, including persistence.

Other projects must not directly depend on a specific persistence technology.

SQLite is the preferred current candidate, but the persistence technology remains an open technical decision.

## 4. Architectural Boundaries

The following boundaries are mandatory:

- Only `CMA.Collection` communicates directly with the backplane.
- `CMA.Core` owns business rules and logical state.
- `CMA.Communication` exposes operations through common application services.
- `CMA.Host` owns lifecycle and application configuration management.
- `CMA.Infrastructure` hides persistence and other infrastructure mechanisms.
- External clients do not control collection frequency through consultation requests.
- The GUI does not access the backplane or business storage directly.

## 5. Runtime Processing Model

`CMA.Collection` manages one non-overlapping recurring cycle:

1. Discovery.
2. Collection and configuration.

Discovery interrogates the configured physical slots and produces one complete reconciled topology result.

After submitting the Discovery result, `CMA.Collection` immediately starts collection and configuration without waiting for `CMA.Core` to process the result.

Collection results are emitted individually as modules are processed.

Communication from `CMA.Collection` to `CMA.Core` is asynchronous and FIFO ordered. `CMA.Core` processes messages sequentially and fully processes each message before processing the next one.

This ordering preserves:

- Discovery before corresponding collection results.
- Collection-result emission order.
- Ordering between cycles.
- Ordering around topology-reset messages.

The exact communication mechanism, queue behavior and backpressure policy remain technical decisions.

## 6. Module and State Ownership

`CMA.Collection` owns the current physical topology, including slot status and detected identity information.

`CMA.Core` owns:

- Logical module instances.
- Current operational and configurable values.
- Alarm configurations and states.
- Persisted module identity and alarm configuration access.

The physical topology is not persisted.

The physical module is the source of truth for configurable data values. CMA is the source of truth for alarm configuration.

Operational values and current alarm states are maintained in memory and are not persisted solely for restoration after restart.

## 7. Backplane Family Configuration

Each backplane family defines:

- Family identifier.
- Number of physical slots.
- Slot addressing.

The active family is defined in application configuration and is provided by `CMA.Host` to `CMA.Collection`.

The number of physical slots must not be hardcoded in the Discovery mechanism.

Changing the active family through the authorized API must not require restarting the complete application.

The controlled reinitialization is:

1. Complete the current Collection cycle.
2. Suspend the `CMA.Collection` scheduler.
3. Cancel pending module configuration operations.
4. Provide the new family definition.
5. Clear and reinitialize the physical topology.
6. Submit a topology-reset message to `CMA.Core`.
7. Resume the scheduler with a new Discovery.

When `CMA.Core` processes the reset, it removes current module instances and runtime states without deleting persisted identities or alarm configurations.

FIFO ordering places results from the previous family before the reset and results from the new family after it.

`CMA.Collection` does not wait for `CMA.Core` to process the reset before resuming.

## 8. Application Configuration

The application configuration file is the sole persistent source of truth for application settings.

At startup, `CMA.Host`:

1. Loads the configuration file.
2. Validates it.
3. Creates the typed validated configuration.
4. Initializes application components.

Invalid configuration prevents application startup.

During runtime, the validated in-memory configuration is authoritative.

Only explicitly authorized properties may be modified through the API. Depending on the property, a change may be:

- Applied immediately.
- Applied through controlled component reinitialization.
- Applied only after application restart.

Manual configuration-file changes require an application restart. Automatic file reload and external-modification detection are not part of the validated behavior.

## 9. External Communication Modes

HTTPS is the normal communication mode.

HTTP may be explicitly enabled through an application configuration property for development, integration or troubleshooting. HTTP and HTTPS are mutually exclusive.

When HTTP is explicitly enabled:

- HTTPS is not enabled simultaneously.
- HTTPS initialization failure must not automatically fall back to HTTP.
- Authentication and authorization remain applicable.
- CMA logs an explicit security warning.

The exact configuration property name and deployment controls remain technical details.

## 10. Deployment and Lifecycle

CMA runs as one service on the Linux master module and is managed by `systemd`.

The architecture supports:

- Automatic startup with Linux.
- Graceful shutdown.
- Automatic recovery after application crash.
- Operation without detected supported modules.
- Dynamic module insertion, removal, replacement and relocation.
- Operation without Internet access.

Detailed readiness, watchdog, degraded-operation and restart-loop behavior remains to be specified.

## 11. Architectural Constraints

The architecture must support:

- Approximately 16 physical module slots.
- Approximately 50 module types, potentially with multiple firmware versions.
- Approximately 10 to 100 data entries per module.
- A preferred collection interval of three seconds.
- A normally acceptable maximum collection interval of five seconds, with exceptions for slower modules.
- Sequential backplane communication.
- Dynamic topology changes.
- Controlled resource usage on an embedded Linux system.

## 12. Open Architectural and Technical Decisions

The following decisions remain open:

- Persistence technology and storage schema.
- Internal FIFO communication mechanism.
- Queue capacity and backpressure behavior.
- Detailed scheduler implementation.
- Physical protocol and request limits.
- Timeout and retry implementation.
- Module-definition representation and loading.
- Configuration-change rollback mechanisms.
- Readiness and degraded-operation behavior.

These decisions must remain consistent with the boundaries and functional behavior defined in this document.

## 13. References

- [CMA overview](overview.md)
- [Documentation structure and management rules](README.md)
