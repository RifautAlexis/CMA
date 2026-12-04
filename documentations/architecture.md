# CMA Architecture

## 1. Purpose and Scope

This document describes the validated high-level architecture of CMA. It defines the application structure, component responsibilities, dependencies, principal data flows and lifecycle constraints.

It does not define detailed scheduling algorithms, database schemas, module-definition formats, API contracts, configuration schemas or implementation-specific class structures.

## 2. Architectural Style and Deployment

CMA uses a modular monolithic architecture composed of six .NET projects and executes as a single .NET process on the Linux master module.

The process is managed as a `systemd` service. The application is deployed as one runtime unit, while its internal responsibilities are separated into projects with explicit boundaries.

```mermaid
flowchart TB
    Host[CMA.Host]
    Communication[CMA.Communication]
    Core[CMA.Core]
    Collection[CMA.Collection]
    Contracts[CMA.Contracts]
    Infrastructure[CMA.Infrastructure]
    Backplane[Backplane]
    Storage[Persistent storage]
    External[HTTPS or explicitly enabled HTTP clients]
    SNMP[SNMP v3 clients]

    External --> Communication
    SNMP --> Communication
    Communication --> Core
    Communication --> Host
    Host --> Core
    Host --> Collection
    Collection --> Core
    Collection --> Backplane
    Core --> Infrastructure
    Host --> Infrastructure
    Communication --> Contracts
    Collection --> Contracts
    Core --> Contracts
    Infrastructure --> Storage
```

## 3. Projects and Responsibilities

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

`CMA.Host` owns the configuration management service. Components must consume the validated in-memory configuration and must not read or modify the configuration file directly.

### 3.2. `CMA.Collection`

`CMA.Collection` is the sole component allowed to communicate directly with the backplane. It is responsible for:

- Module discovery.
- Periodic module data collection.
- Physical backplane communication.
- Reading and writing module configuration parameters.
- Scheduling all backplane communication operations.
- Maintaining the reconciled physical topology in memory.
- Resolving discovery inconsistencies and duplicate module identities.
- Validating collected data.
- Generating collection timestamps.
- Transmitting discovery and collection results to `CMA.Core`.

Discovery, collection and module configuration operations share a common scheduler. Physical communication operations are serialized.

The scheduler executes one recurring cycle at a time. Each cycle first interrogates all slots in the configured backplane family, reconciles the physical topology and submits one complete discovery result to `CMA.Core`. It then processes supported modules identified by that discovery phase without waiting for `CMA.Core` to process the result. The target interval between cycle starts is configured by the mandatory `cycleIntervalSeconds` application property.

The cycle interval includes physical execution time for both runs but excludes processing time inside `CMA.Core`. The next cycle waits for the remaining interval, if any, and starts immediately when the cycle has already consumed the interval. Cycles do not overlap and missed cycles do not accumulate. The first cycle starts immediately after collection initialization.

The limit on configuration operations processed in a cycle, operation timeouts and retry policies remain open technical decisions.

### 3.3. `CMA.Core`

`CMA.Core` is responsible for:

- The supported module catalog.
- Discovered module instances.
- Module identity and lifecycle management.
- In-memory current module state.
- Alarm instantiation, configuration and evaluation.
- Business validation of module configuration operations.
- Validation and logical processing of module configuration imports.
- Reconciling logical module instances with the physical topology received from `CMA.Collection`.
- Providing current application state to external consumers.

`CMA.Core` must remain independent of the physical backplane communication implementation. Module configuration operations must pass business validation in `CMA.Core` before physical execution by `CMA.Collection`.

`CMA.Core` is not responsible for resolving inconsistencies originating from physical discovery.

### 3.4. `CMA.Communication`

`CMA.Communication` is responsible for:

- The HTTP/HTTPS API.
- The SNMP agent.
- Hosting the Angular application through ASP.NET Core.

External interfaces use common application services and must not duplicate business logic. Reading operational data through HTTPS, HTTP when explicitly enabled, or SNMP must not directly trigger a physical collection operation.

### 3.5. `CMA.Contracts`

`CMA.Contracts` contains shared contracts required for communication between projects.

Domain-specific abstractions remain in their owning project when sharing them is unnecessary. `CMA.Contracts` must not become an indiscriminate container for all domain types.

### 3.6. `CMA.Infrastructure`

`CMA.Infrastructure` contains persistence and other technical implementations of abstractions required by the application.

Other projects must not directly depend on a specific persistence technology. SQLite is the preferred current candidate, but the persistence technology remains an open technical decision.

## 4. Dependency and Boundary Rules

The following boundaries are mandatory:

- Only `CMA.Collection` communicates directly with the backplane.
- `CMA.Core` contains business rules and does not depend on physical communication implementation details.
- `CMA.Communication` exposes capabilities through application services and does not implement duplicate business rules.
- `CMA.Host` controls lifecycle and application configuration.
- `CMA.Infrastructure` hides persistence and other technical mechanisms behind abstractions.
- Shared contracts are added to `CMA.Contracts` only when cross-project sharing is justified.
- External clients never control the collection frequency by issuing consultation requests.

## 5. Supported Module Catalog

CMA maintains a catalog of supported module definitions owned logically by `CMA.Core`.

A definition is uniquely selected by:

- Type.
- Subtype.
- Firmware version.

Different firmware versions of the same type and subtype may expose different data, configurable parameters and alarms.

A definition contains:

- Supported operational and configurable data.
- Data types, units and relevant metadata.
- Read and write capabilities.
- Analog alarm definitions.
- Discrete alarm definitions.
- Default alarm configuration.

Alarm definitions are built into the catalog and are not retrieved from physical modules. Each alarm definition has a stable identifier, a reference to monitored data and default configuration including enabled state, thresholds and severity.

The representation and storage format of definitions remain open technical decisions. Protocol-specific details remain the responsibility of `CMA.Collection` or the applicable external-interface implementation.

## 6. Module Identity and Lifecycle

`CMA.Collection` owns the reconciled physical topology. `CMA.Core` owns logical module instances and current operational state. A topology entry includes:

- Physical slot.
- Status: `Empty`, `Available`, `Unreadable` or `Unsupported`.
- Type.
- Subtype.
- Firmware version.
- Serial number.

Empty slots are represented by null identity properties. The topology contains one entry for every slot and is not persisted.

The persistent identity is:

```text
Type + Subtype + FirmwareVersion + SerialNumber
```

The slot is not part of persistent identity. It represents the module's current physical location and is used for subsequent collection and configuration operations.

CMA supports module addition, removal, replacement and relocation during runtime. Relocation updates the slot association without changing the persistent identity.

Different firmware versions of the same physical module are distinct persistent identities.

Persisted alarm configuration is retained indefinitely, including while a module is absent. Explicit deletion of obsolete persisted module records and associated alarm configurations must be supported.

For an unsupported module, CMA logs its detection and physical slot. No generic definition, raw data collection or alarm instantiation is required for unsupported modules at this stage.

## 7. Alarm Initialization and Evaluation

Discovery, alarm instantiation and alarm evaluation are separate operations.

For a newly discovered supported module:

1. `CMA.Collection` discovers and identifies the module.
2. The corresponding catalog definition is resolved.
3. `CMA.Core` reconciles the complete topology and creates or updates the module instance.
4. `CMA.Core` instantiates the catalog's analog and discrete alarms.
5. A previously persisted alarm configuration is restored when available; otherwise catalog defaults are applied.
6. Alarm states initially become `Unknown`.
7. `CMA.Collection` collects operational data and transmits the result.
8. `CMA.Core` applies the result atomically and evaluates alarms.

Alarm management and evaluation are performed exclusively by the master module.

## 8. Current State and Persistence

`CMA.Core` maintains current operational data and configurable data values in memory.

The following information is persisted:

- Discovered supported module identities.
- Module-specific alarm configurations.

Persisted identities and alarm configurations are retained even when a module is no longer present. Current operational values, configurable data values and current alarm states are not persisted as state to restore after restart.

The physical module is the source of truth for configurable data values. Discovery or rediscovery must not automatically overwrite physical configuration. CMA is the source of truth for alarm configuration.

## 9. Module Configuration Import and Export

Module configuration import and export are validated CMA capabilities. Detailed behavior remains to be specified separately.

An exported configuration includes:

- Configurable data values available in the current in-memory module state.
- Analog alarm configuration.
- Discrete alarm configuration.

An imported configuration may target another compatible physical module with a different serial number. Compatibility rules, file formats, validation, execution sequencing and partial-failure handling remain open.

Import is an explicit operation and is not performed automatically during discovery.

## 10. Backplane Family Changes

CMA supports a predefined set of backplane families. Each family defines a fixed physical topology, including its identifier, number of slots and slot-addressing scheme.

The active family is configured in the application configuration. It may be changed manually in the configuration file or through the API.

An API-initiated family change must not require a complete application restart. CMA performs a controlled reinitialization:

1. Complete the current scheduling cycle.
2. Suspend the common backplane scheduler.
3. Cancel pending module configuration operations.
4. Provide the new family definition to `CMA.Collection`.
5. Clear and reinitialize the `CMA.Collection` topology.
6. Submit a topology-reset message to `CMA.Core`.
7. Resume the scheduler, starting immediately with discovery.

When `CMA.Core` processes the reset message, it removes current module instances and runtime states without deleting persisted identities or alarm configurations. FIFO ordering places old results before the reset and new-family results after it. `CMA.Collection` does not wait for reset processing before resuming.

The API and SNMP agent remain available during this operation.

## 11. Application Configuration Management

The application configuration file is the sole persistent source of truth for application settings.

At startup, `CMA.Host`:

1. Loads the configuration file.
2. Validates its contents.
3. Creates a typed, validated in-memory representation.
4. Initializes the application components.

Invalid configuration prevents application startup and produces appropriate logs.

During runtime, the validated in-memory configuration is authoritative. Components do not directly read or modify the file.

The configuration management service is responsible for:

- Loading and validating configuration.
- Distributing validated configuration.
- Applying controlled configuration changes.
- Persisting changes atomically.
- Rolling back a change when necessary.

Only explicitly authorized properties may be modified through the API. Depending on the property, a change may be applied immediately, require controlled component reinitialization, or require an application restart.

For runtime changes, the new configuration is persisted only after successful application. If application fails, CMA retains or restores the previous active configuration, attempts to restore the previous operational state, logs the failure and returns an appropriate API error.

Manual file modifications require an application restart. CMA does not automatically reload the file, detect external modifications, use checksum-based conflict detection or duplicate application configuration in SQLite. Concurrent manual and API modifications are the integrator's responsibility.

## 12. External Communication Modes

HTTPS is the default and normal communication mode. HTTP and HTTPS are mutually exclusive.

A boolean application configuration property, tentatively named `forceHttp`, may explicitly enable HTTP for development, integration or troubleshooting. When enabled:

- HTTPS is not automatically enabled as a second mode.
- HTTPS initialization failure must never cause automatic fallback to HTTP.
- Authentication and authorization remain applicable.
- CMA logs an explicit security warning.

The exact configuration property name and the deployment controls restricting HTTP use remain open technical details.

## 13. Runtime and Performance Constraints

The architecture must support:

- Approximately 50 module types, potentially with multiple firmware versions.
- Approximately 10 to 100 data values per module.
- A preferred collection interval of three seconds.
- A normally acceptable maximum interval of five seconds, with exceptions for slower modules.
- Sequential physical communication.
- Dynamic module addition, removal, replacement and relocation.
- Physical slot-based addressing.
- Detection results that cannot reliably distinguish deliberate removal from an unresponsive or faulty module.

These constraints do not define the scheduler algorithm, timeout values or retry policies.

## 14. Lifecycle Principles

`CMA.Host` initializes components in a controlled order, keeps the application configuration validated and active, and coordinates graceful shutdown.

The application remains independently operable when no supported module is detected. Module discovery and collection are runtime activities and are not prerequisites for starting the process.

Detailed readiness, degraded-operation, watchdog and restart-loop behavior remains to be specified.

## 15. Open Technical Decisions

The following subjects remain intentionally open:

- Scheduler algorithm, operation priorities, timeouts and retries.
- Module-definition representation and storage format.
- Persistence technology and schema.
- Import/export file format and compatibility rules.
- Exact HTTP enablement and deployment restrictions.
- Detailed API and SNMP contracts.
- Component reinitialization and rollback mechanisms.
- Startup readiness and degraded-operation behavior.

These subjects must be specified without violating the component boundaries and validated behavior defined here.

## 16. References

- [CMA overview](overview.md)
- [Documentation structure and management rules](README.md)
