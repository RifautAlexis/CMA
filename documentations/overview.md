# CMA Overview

## 1. Purpose

CMA is an embedded equipment monitoring and management system. It runs on a Linux-based master module and supervises electronic modules installed in an equipment backplane.

CMA centralizes module discovery, data collection, current-state management, alarm evaluation, module configuration and access through external interfaces.

This document provides the high-level context and scope of CMA. Detailed behavior, implementation mechanisms, communication contracts and architectural decisions belong in the corresponding documentation areas.

## 2. System Context

CMA is the intermediary between the backplane modules and external users or supervision systems.

External clients may include:

- Operators using a web graphical user interface.
- Applications using the HTTP/HTTPS API.
- Network Management Systems using SNMP version 3.

The graphical user interface consumes the CMA API and does not access the backplane or business storage directly.

```mermaid
flowchart LR
    Clients[External clients]
    GUI[Web GUI]
    API[HTTP/HTTPS API]
    SNMP[SNMP v3]
    CMA[CMA]
    Backplane[Backplane]
    Modules[Electronic modules]

    Clients --> GUI
    Clients --> API
    Clients --> SNMP
    GUI --> API
    API --> CMA
    SNMP --> CMA
    CMA --> Backplane
    Backplane --> Modules
```

## 3. Objectives

CMA is intended to:

- Discover modules installed in the backplane.
- Identify modules and determine whether they are supported.
- Collect module data periodically.
- Maintain the current operational state in memory.
- Evaluate analog and discrete alarms at the master-module level.
- Read and modify supported module parameters.
- Expose data, alarms and permitted operations to external systems.
- Administer CMA and selected Linux system parameters.
- Maintain audit logs, technical logs and significant event history.
- Operate autonomously, including without Internet access.
- Recover predictably from communication failures, module changes and application restarts.

## 4. Equipment and Module Model

The backplane provides physical slots for electronic modules. Current constraints are:

| Property | Current constraint |
|---|---|
| Maximum number of modules | Approximately 16; whether the master module is included remains open |
| Approximate module types | 50 |
| Approximate data entries per module | 10 to 100 |
| Addressing | Determined by physical slot |
| Communication | Sequential |
| Topology | May change during operation |

Modules may be inserted, removed, replaced or relocated while CMA is running.

Each module is identified by:

- Type
- Subtype
- Firmware version
- Serial number
- Physical slot

The persistent identity of a module is:

```text
Type + Subtype + FirmwareVersion + SerialNumber
```

The slot identifies the current physical location and is not part of the persistent identity.

The backplane may not distinguish an empty slot from an unresponsive or faulty module. CMA must not claim physical removal unless the communication protocol provides evidence for that conclusion.

## 5. Main Capabilities

| Capability | Purpose | Current status |
|---|---|---|
| Discovery and module lifecycle | Discover modules and track topology changes | Retained |
| Data collection | Periodically collect and validate module data | Retained |
| Current-state management | Maintain the latest operational representation in memory | Retained |
| Alarm management | Evaluate analog and discrete alarms | Retained |
| Module configuration | Read and modify supported parameters | Retained |
| HTTP/HTTPS API | Provide external business and administration operations | Retained |
| SNMP communication | Provide SNMP v3 monitoring, configuration and notifications | Retained |
| Module definitions | Provide shared metadata and compatibility information | Retained |
| CMA configuration | Manage CMA application settings | Retained |
| Network management | Administer selected Linux network parameters | Retained |
| Identity and access management | Authenticate users and control permissions | Retained |
| Audit logging | Record security-relevant and administrative actions | Retained |
| Application logging | Record technical operation and failures | Retained |
| Event history | Record significant business events | Retained |
| System lifecycle | Manage startup, shutdown, health and recovery | Retained |
| Time management | Administer system time and synchronization | Retained |
| Persistence and storage | Preserve information that must survive restart | Retained |
| Configuration import and export | Exchange module configurations | Retained; detailed behavior open |
| Real-time HTTPS communication | Provide spontaneous HTTPS notifications | Pending |
| Graphical user interface behavior | Define operator workflows and screens | Deferred analysis |
| Advanced diagnostics | Provide diagnostic and support features | Post-V1 |
| Software update and maintenance | Provide advanced update and rollback features | Post-V1 |

A retained capability may still contain requirements whose detailed behavior has not been defined.

## 6. State and Persistence Principles

CMA maintains current operational state in memory, including:

- Detected module instances.
- Module identification and slot association.
- Latest collected values.
- Data validity.
- Current alarm instances and states.

Operational values and current alarm states are not persisted solely to restore them after a restart. CMA rebuilds current state from information collected during the new execution.

Information expected to survive a restart includes:

- Supported module identities.
- Alarm configurations.
- CMA configuration.
- Users, permissions and authentication information.
- SNMP configuration.
- Certificates and required keys.
- Event history.
- Audit logs.
- Application logs.

The physical module is the source of truth for its configurable data values. CMA is the source of truth for alarm configuration.

## 7. Communication and Security Context

The normal business API is HTTPS. HTTP may be explicitly enabled for development, integration or troubleshooting, but HTTP and HTTPS are mutually exclusive and CMA must never fall back automatically from HTTPS to HTTP.

The SNMP interface uses SNMP version 3 exclusively.

Exposed operations require appropriate authentication and authorization. Credentials, private keys and other secrets must be protected and must not be exposed in logs.

CMA must support both:

- A locally managed certificate authority for an installation.
- Certificates supplied by a customer.

Initial trust establishment must protect against certificate substitution and man-in-the-middle attacks.

## 8. Availability and Performance Context

CMA must:

- Start automatically with Linux.
- Recover after an application crash.
- Support orderly shutdown.
- Tolerate module availability changes and power interruptions.
- Continue operating when no supported module is detected.
- Avoid allowing an unsupported or unresponsive module to prevent processing of other modules.

The preferred common collection interval is three seconds. A normally acceptable maximum is five seconds, with exceptions for slower modules.

External consultation must use current state and must not control or trigger the physical collection frequency.

## 9. Scope Boundaries

The following capabilities are not currently part of the confirmed V1 scope:

- Composite alarms are not supported.
- A dedicated module communication-loss alarm is not supported.
- External transmission of CMA logs to a Syslog server is not supported.
- Advanced diagnostics are post-V1.
- Advanced software update and maintenance features are post-V1.
- Real-time HTTPS communication remains pending.
- Detailed GUI behavior is deferred.

Pending, deferred and post-V1 capabilities must not be treated as validated V1 requirements.

## 10. Terminology

| Term | Definition |
|---|---|
| Backplane | Electronic infrastructure hosting and communicating with modules. |
| Master module | Hardware module hosting Linux and CMA. |
| Slot | Physical location used to address a module. |
| Module instance | Logical representation of a physical module identified by its persistent identity. |
| Module definition | Description of a supported module type, variant or firmware version. |
| Current state | In-memory representation of the latest known operational state. |
| Empty | No module was detected during Discovery. |
| Available | A supported module is detected and eligible for normal operations. |
| Unreadable | A supported module is detected, but complete collection has failed the configured threshold. |
| Unsupported | A module is detected but no compatible definition exists. |

The detailed state transitions and collection behavior are defined in the functional-analysis documents.

## 11. Open Context Questions

The following questions remain open at overview level:

1. Does the maximum of 16 modules include the master module?
2. What exact backplane protocol and resource limits apply?
3. What is the definitive V1 boundary within retained capabilities?
4. What regulatory or customer security requirements apply?
5. What persistence technology and deployment constraints apply?

These questions must be resolved in the relevant specifications before affected behavior is considered final.

## 12. References

- [Documentation structure and management rules](README.md)
