# CMA Overview

## 1. Purpose

CMA is an embedded equipment monitoring and management system. It runs on a Linux-based master module and supervises electronic modules installed in an equipment backplane.

CMA centralizes module discovery, data collection, current-state management, alarm evaluation, configuration operations and external access to equipment information.

This document provides the high-level context and scope of CMA. Detailed functional behavior, technical mechanisms, interface contracts and architectural decisions belong in the corresponding documentation areas.

## 2. System Context

CMA is positioned between the modules installed in the backplane and external users or supervision systems.

The master module hosts CMA and communicates with the other modules through the backplane. External clients may include:

- Operators using a web graphical user interface.
- Applications using the HTTPS API.
- Network Management Systems using SNMP version 3.

The graphical user interface consumes the HTTPS API. It is not an independent business communication channel and must not access the backplane or business storage directly.

```mermaid
flowchart LR
    Clients[External clients]
    GUI[Web graphical user interface]
    API[HTTPS API]
    SNMP[SNMP v3 interface]
    CMA[CMA]
    BP[Electronic backplane]
    Modules[Installed modules]

    Clients --> GUI
    Clients --> API
    Clients --> SNMP
    GUI --> API
    API --> CMA
    SNMP --> CMA
    CMA --> BP
    BP --> Modules
```

## 3. Objectives

CMA is intended to:

- Discover modules installed in the backplane.
- Identify modules and determine whether compatible definitions are available.
- Collect operational data periodically.
- Maintain a representation of the current system state.
- Evaluate module alarms at the master-module level.
- Provide access to module parameters and configuration operations.
- Expose data, alarms and permitted operations to external systems.
- Provide administration of CMA and selected Linux system parameters.
- Maintain audit records, technical logs and a history of significant events.
- Operate reliably and autonomously, including in environments without Internet access.

## 4. Equipment and Module Model

The backplane provides physical slots for electronic modules. The current planning assumptions are:

| Property | Current value or constraint |
|---|---|
| Maximum number of modules | 16, subject to confirmation of whether the master module is included |
| Approximate number of module types | 50 |
| Approximate data count per module | 10 to 100 |
| Module addressing | Determined by physical slot |
| Backplane communication | Sequential |
| Topology | May change while CMA is running |

A module may be added, removed, moved or replaced during execution. CMA must therefore treat the topology as dynamic and periodically inspect the slots.

Each module is characterized by:

- `Type`
- `Subtype`
- `Microcontroller Version`
- `Serial Number`
- `Slot Address`

The combination of `Type`, `Subtype` and `Microcontroller Version` is used to select a compatible module definition. The `Serial Number` identifies the physical module instance. The `Slot Address` identifies its current location, not its identity.

Consequently, two physically different modules may have the same type information while having different serial numbers. This distinction is required to detect module replacement.

The backplane protocol currently cannot distinguish a deliberately removed module from a physically present module that is defective or no longer responding. CMA must report detection or non-detection based on the available communication result and must not claim that a module was physically removed when only an absence of response is known.

## 5. Main Capabilities

The planned CMA capability areas are:

| Area | Purpose | Current scope status |
|---|---|---|
| Discovery and module management | Discover, identify and track modules and topology changes | Retained |
| Data collection | Periodically collect module data and manage data validity | Retained |
| Current-state management | Provide a shared current representation in memory | Retained |
| Alarm management | Evaluate analog and discrete alarms at the master level | Retained |
| Module configuration | Read and modify supported module parameters | Retained |
| HTTPS API | Expose business and administrative operations securely | Retained |
| SNMP communication | Provide SNMP v3 monitoring, configuration and notifications | Retained |
| MIB management | Define the SNMP representation of dynamic module data | Additional analysis required |
| CMA configuration | Load, validate and manage CMA configuration | Retained |
| Network management | Administer selected Linux network parameters | Retained |
| Identity and access management | Authenticate users and control permissions | Retained |
| Audit logging | Record security-relevant and administrative actions | Retained |
| Application logging | Record technical operation and failures | Retained |
| Event history | Record significant business events | Retained |
| Module definitions | Provide shared metadata and compatibility definitions | Retained |
| System lifecycle | Manage startup, shutdown, health and recovery | Retained |
| Time management | Administer system time and synchronization | Retained |
| Persistence and storage | Preserve information that must survive restart | Retained |
| Graphical user interface | Provide a web-based operator interface | Analysis deferred |
| Real-time communication | Provide spontaneous HTTPS notifications | Pending |
| Import and export | Import or export module configurations | Retained |
| System diagnostics | Provide advanced diagnostics and support bundles | Post-V1 |
| Software update and maintenance | Provide advanced update and rollback features | Post-V1 |

These statuses describe the current planning baseline. A retained capability may still contain individual requirements that are pending definition, deferred or rejected.

## 6. State and Persistence Principles

CMA must maintain operational current state in memory, including:

- Currently detected modules.
- Module identification information.
- Most recently collected values.
- Data validity.
- Current alarm instances and states.

Operational values and current alarm states are not persisted solely to restore their previous values after a restart. CMA must rebuild current state from data actually collected during the new execution.

Information expected to survive a restart includes configuration, identities and credentials, SNMP configuration, certificates and keys, event history, audit logs and application logs. The final storage technology and allocation of information between storage mechanisms remain open.

The HTTPS API and SNMP interface should use a common current-state representation. A consultation request must not trigger a new backplane interrogation.

## 7. Performance and Availability Context

CMA is expected to support:

- Up to 16 modules.
- Approximately 50 supported module types.
- Approximately 100 data items per module.
- A target collection interval of three seconds.
- A normally tolerated maximum interval of five seconds.

Some modules may require longer response times. Collection tolerances and scheduling must account for such modules without allowing external consultation requests to control the internal collection frequency.

CMA must start with Linux, recover after an application crash and tolerate power loss or abrupt termination. The presence of a module must not be a prerequisite for CMA itself to start and operate; the detailed initialization and degraded-operation rules remain to be specified.

## 8. Security Context

The following security constraints are part of the current baseline:

- HTTPS is the default and normal business API mode. HTTP may be explicitly enabled for development, integration or troubleshooting; it is mutually exclusive with HTTPS and must never be selected through automatic fallback.
- The SNMP interface uses SNMP version 3 exclusively.
- Exposed operations require appropriate authentication and authorization.
- Credentials, private keys and other secrets must be protected.
- Sensitive information must not be written to logs.
- Repeated authentication attempts and excessive API requests must be controlled.
- CMA should not run entirely with Linux root privileges.
- Initial HTTPS trust establishment must prevent certificate substitution and man-in-the-middle attacks.

CMA must support both a locally managed certificate authority for an installation and certificates supplied by the customer. Provisioning, renewal, replacement and trust-establishment procedures remain to be specified.

## 9. Scope Boundaries

The current baseline explicitly excludes or defers the following capabilities:

- Composite alarms are rejected.
- An alarm specifically representing module communication loss is rejected.
- External transmission of CMA logs to a Syslog server is rejected.
- Advanced diagnostics are post-V1.
- Advanced software update and maintenance features are post-V1.
- Real-time HTTPS communication is pending and is not part of the confirmed V1 scope.
- Import and export are retained capabilities; their detailed formats, compatibility rules and failure behavior remain to be specified.
- The complete graphical user interface behavior is deferred for later analysis.

Pending or deferred capabilities must not be treated as V1 requirements until explicitly validated.

## 10. Terminology

| Term | Definition |
|---|---|
| Backplane | Electronic infrastructure that hosts and communicates with modules. |
| Master module | Hardware module hosting Linux and CMA. |
| Slot | Physical location used to address a module. |
| Module instance | A physical module identified by its serial number. |
| Module definition | Shared description of a supported module category or variant. |
| Current state | In-memory representation of the latest known operational state. |
| Detected | A module for which CMA has obtained the required identification or communication result; exact state semantics remain to be specified. |
| Non-detected | A module for which CMA cannot currently establish the required detection or communication; this does not prove physical removal. |
| Alarm instance | Current representation of an evaluated alarm associated with a detected module. |

The exact detection state model is still open and the terminology above must not be interpreted as validating the currently proposed `Unknown`, `Detected`, `NotDetected` and `Unsupported` state set.

## 11. Open Context Questions

The following questions affect the high-level interpretation of the system and remain open:

1. Does the maximum of 16 modules include the master module?
2. What exact backplane protocol, timing model and resource limits apply?
3. What is the definitive V1 boundary within the retained capability areas?
4. What degraded-operation behavior is required when individual modules, storage or system services are unavailable?
5. What regulatory, deployment or customer security requirements apply?

These questions must be resolved in the relevant functional, technical, interface or security specifications before the affected behavior is considered definitive.

## 12. References

- [Documentation structure and management rules](README.md)
