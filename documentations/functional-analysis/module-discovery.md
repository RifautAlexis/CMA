# Module Discovery and Lifecycle

## 1. Purpose and Scope

This document specifies the functional behavior for discovering physical modules and reconciling their logical lifecycle in CMA.

Discovery is performed by `CMA.Collection`. Physical-topology reconciliation is performed by `CMA.Collection`; logical module-instance reconciliation is performed by `CMA.Core`.

The physical backplane protocol remains outside the scope of this document.

## 2. Responsibilities

### `CMA.Collection`

`CMA.Collection`:

- Interrogates physical slots.
- Maintains the latest reconciled physical topology in memory.
- Resolves discovery inconsistencies and duplicate identities.
- Excludes unsupported modules from operational processing.
- Maintains per-slot collection failure and retry counters in memory.
- Determines collection eligibility and retry scheduling.
- Sends one complete topology result to `CMA.Core`.

### `CMA.Core`

`CMA.Core`:

- Reconciles module instances with received topology.
- Owns logical module lifecycle.
- Maintains current operational and configurable values.
- Restores and manages alarm configurations.
- Evaluates alarms.
- Applies `Unreadable` state transitions to current module state.

`CMA.Core` does not resolve inconsistencies caused by physical discovery.

### `CMA.Host`

`CMA.Host`:

- Provides the active backplane family definition to `CMA.Collection`.
- Provides it during initialization and after family changes.
- Coordinates configuration changes and component reinitialization.

## 3. Module Identity

The persistent identity of a module is:

```text
Type + Subtype + FirmwareVersion + SerialNumber
```

The slot is not part of the identity. It represents the module's current physical location.

Different firmware versions of the same physical module are distinct persistent identities.

## 4. Backplane Families and Topology

Each predefined backplane family defines:

- Family identifier.
- Number of physical slots.
- Physical slot addressing.

The active family is configured in the application configuration. The number of slots must not be hardcoded in the discovery mechanism.

`CMA.Collection` maintains one in-memory topology entry per physical slot:

| Property | Meaning |
|---|---|
| Slot | Physical slot |
| Status | `Empty`, `Available`, `Unreadable` or `Unsupported` |
| Type | Detected type, or `null` |
| Subtype | Detected subtype, or `null` |
| Firmware version | Detected firmware, or `null` |
| Serial number | Detected serial number, or `null` |

An explicit `IsOccupied` property is not required.

The status values mean:

- `Empty`: no module was detected during Discovery.
- `Available`: a supported module was detected and is eligible for normal operations.
- `Unreadable`: a supported module was detected, but complete collection has failed the configured number of consecutive times.
- `Unsupported`: a module was detected without a corresponding supported definition.

This topology is not persisted and is distinct from the logical module instances and current states maintained by `CMA.Core`.

## 5. Discovery Run

During Discovery:

1. All physical slots are interrogated sequentially.
2. Slots are processed in ascending slot order.
3. Collection and configuration operations do not interrupt Discovery.
4. A new topology representation is built.
5. Duplicate identities are resolved.
6. The previous topology is replaced by the reconciled topology.
7. One complete topology result is submitted to `CMA.Core`.
8. The collection and configuration run begins immediately.

Discovery results are not sent individually per slot. The result contains every physical slot, including empty slots.

Unsupported modules are logged with their physical slots and excluded from operational collection and module configuration. No generic module definition or raw-data collection is required for them.

Sequential discovery cannot guarantee an exact instantaneous representation of physical topology. A module moved during Discovery may temporarily escape detection. This limitation is accepted and is corrected by later cycles. No additional discovery pass or absence-confirmation mechanism is required.

## 6. Duplicate Identity Resolution

A module may appear more than once if it is physically relocated during sequential Discovery.

When one identity is detected on multiple slots:

1. If it existed in the previous topology and its previous slot is detected, exclude that previous slot from candidates.
2. If it did not exist previously, retain the highest detected slot.
3. If it existed previously but its previous slot is absent, retain the highest detected slot.
4. If multiple candidates remain, retain the highest remaining slot.
5. Clear every other occurrence.
6. Log a warning.

A reconciled topology must never associate one identity with multiple slots.

The reconciled topology is used for both the result sent to `CMA.Core` and the subsequent collection and configuration run.

## 7. Functional Requirements

### DSC-FR-001 — Continuous discovery

CMA MUST perform Discovery during every common scheduling cycle while `CMA.Collection` is running.

### DSC-FR-002 — Family-driven addressing

Discovery MUST interrogate the slots defined by the active backplane family and MUST use that family's addressing scheme.

### DSC-FR-003 — Complete topology result

Each Discovery run MUST produce one complete result containing one entry for every physical slot.

### DSC-FR-004 — Ordered interrogation

Slots MUST be interrogated sequentially in ascending slot order.

### DSC-FR-005 — Duplicate resolution

`CMA.Collection` MUST resolve duplicate identities before replacing its topology or transmitting the result to `CMA.Core`.

### DSC-FR-006 — Unsupported module handling

Unsupported modules MUST be logged with their physical slots and MUST be excluded from collection and module configuration operations.

Unsupported modules MUST NOT prevent processing of other slots.

Their topology status MUST be `Unsupported`.

### DSC-FR-007 — Supported module reconciliation

`CMA.Core` MUST reconcile its logical module instances using the complete topology received from `CMA.Collection`.

The reconciliation MUST be applied atomically so external consumers cannot observe an inconsistent intermediate topology.

The topology status MUST be applied together with the identity and slot information.

### DSC-FR-008 — Unchanged module

When a supported identity remains detected at the same slot, `CMA.Core` MUST retain its module instance, current data and alarm states.

### DSC-FR-009 — Relocated module

When an existing supported identity is detected at a different slot, `CMA.Core` MUST:

- Retain the module instance.
- Update its slot association.
- Retain current operational and configurable values.
- Retain alarm configuration and alarm states.

The subsequent collection result updates its data and triggers alarm evaluation.

### DSC-FR-010 — Newly discovered supported module

When a supported identity is not currently present in memory, `CMA.Core` MUST:

- Create a module instance using the catalog definition.
- Initialize data values to `null`.
- Instantiate alarms in the `Unknown` state.
- Restore persisted alarm configuration when available.
- Otherwise apply catalog defaults.

### DSC-FR-011 — Module no longer detected

When an existing identity is absent from the reconciled topology, `CMA.Core` MUST:

- Remove its module instance from memory.
- Discard current operational and configurable values.
- Remove current alarm instances.
- Retain persisted identity and alarm configuration.

The slot status MUST be `Empty`, with all identity properties set to `null`.

CMA MUST NOT claim physical removal unless the protocol provides evidence for that conclusion.

### DSC-FR-012 — Module replacement

When a different identity occupies a previously occupied slot, reconciliation MUST be based on module identity rather than slot number.

The previous identity is removed from current memory if absent from the topology. The new supported identity is instantiated independently.

### DSC-FR-013 — Module reinsertion

When a previously removed identity is rediscovered, `CMA.Core` MUST restore its persisted alarm configuration regardless of absence duration or slot.

The module is instantiated as a newly present module, with data values initialized to `null` and alarm states initially `Unknown`.

The slot status MUST be `Available` when the module is eligible for normal collection.

### DSC-FR-014 — Unreadable module retention

When a supported module remains detected but reaches the configured complete-collection-failure threshold, the slot status MUST become `Unreadable`.

`CMA.Core` MUST retain the module instance, identity, slot association and alarm configuration. It MUST set operational and configurable values to `null`, set dependent alarms to `Unknown` and retain the previous collection timestamp.

The persisted identity and alarm configuration MUST remain unchanged.

### DSC-FR-015 — Unreadable recovery

When collection succeeds for an `Unreadable` module, `CMA.Collection` MUST reset its slot counter and make the slot `Available`.

The accepted collection result MUST be transmitted to `CMA.Core`, and the `Available` status MUST be transmitted in the next Discovery result.

An accepted result with all data entries equal to `null` is sufficient for recovery.

### DSC-FR-016 — Unreadable retry cadence

If the last failed collection for an `Unreadable` slot occurred during cycle `N`, the next collection retry MUST occur during:

```text
NextRetryCycle = LastFailedCollectionCycle + unreadableRetryIntervalCycles
```

Retries MUST therefore occur during cycles `N + 5`, `N + 10`, `N + 15`, and so on when the configured interval is `5`. An interval of `1` means every subsequent cycle.

Discovery MUST continue interrogating the slot during every cycle, independently of this retry interval.

### DSC-FR-017 — Unreadable removal

When Discovery no longer detects an `Unreadable` module, the slot MUST become `Empty`, its counters MUST be reset and `CMA.Core` MUST remove the current module instance while retaining persisted records.

### DSC-FR-018 — Unreadable replacement

When a different identity is detected on an `Unreadable` slot, the slot counters MUST be reset and the new module MUST be processed using the normal lifecycle rules.

### DSC-FR-019 — Unreadable relocation

When an `Unreadable` module is detected at another slot, its failure and retry counters MUST NOT transfer to the destination slot.

The destination slot MUST start with a reset counter and the module MUST be eligible for normal collection. Persisted alarm configuration remains associated with the module identity.

### DSC-FR-020 — Discovery failure means empty

If a slot cannot be successfully interrogated for any reason, including timeout, communication failure or malformed identification response, `CMA.Collection` MUST represent it as `Empty` with all identity properties set to `null`.

CMA MUST NOT distinguish an empty slot from an unresponsive module through this representation.

No additional discovery attempt or absence-confirmation mechanism is required.

### DSC-FR-021 — No implicit physical configuration restore

Discovery MUST NOT write persisted or default configurable data values to physical modules.

The physical module remains the source of truth for configurable data values unless an explicit configuration request is executed.

### DSC-FR-022 — External consultation

External HTTP, HTTPS and SNMP reads MUST read CMA current state and MUST NOT trigger physical Discovery.

### DSC-FR-023 — Persistent-record retention

Non-detection, replacement and relocation MUST NOT delete persisted module identities or alarm configurations.

Explicit deletion of obsolete persisted records remains required.

## 8. Discovery and Core Communication

Communication from `CMA.Collection` to `CMA.Core` is asynchronous and FIFO ordered.

`CMA.Core` processes messages sequentially and fully processes each message before the next.

This guarantees ordering between:

- Discovery and corresponding collection results.
- Collection results within a cycle.
- Results from different cycles.
- Topology-reset messages and results from different backplane families.

`CMA.Collection` does not wait for `CMA.Core` before continuing physical operations.

## 9. Backplane Family Changes

Changing the active family through the authorized API must not require a complete application restart.

The controlled sequence is:

1. `CMA.Host` validates the new configuration.
2. `CMA.Collection` completes its current cycle.
3. `CMA.Collection` suspends its scheduler.
4. Pending module configuration operations are cancelled.
5. `CMA.Host` provides the new family definition.
6. `CMA.Collection` clears and reinitializes its topology.
7. `CMA.Collection` submits a topology-reset message to `CMA.Core`.
8. `CMA.Collection` resumes, starting immediately with Discovery.

When `CMA.Core` processes the reset, it removes current module instances and runtime states without deleting persisted identities or alarm configurations.

FIFO ordering ensures that old results precede the reset and new-family results follow it.

`CMA.Collection` does not wait for reset processing before resuming.

The HTTP/HTTPS API and SNMP remain available during reinitialization.

Manual configuration-file changes require an application restart.

## 10. Acceptance Criteria

The discovery implementation satisfies this specification when:

1. Discovery runs every cycle.
2. The active family determines the slots and addressing.
3. Slots are interrogated in ascending order.
4. One complete topology result is emitted per Discovery run.
5. Empty slots are represented with null identity properties.
6. Duplicate identities are resolved before transmission.
7. Unsupported modules are logged and excluded from operational processing.
8. `CMA.Core` reconciles topology atomically.
9. Relocation retains the module instance, data and alarm states.
10. Removal discards current state but retains persisted records.
11. Reinsertion restores persisted alarm configuration.
12. Discovery failures produce `Empty` slots with null identity properties.
13. Supported modules can transition to `Unreadable` without being removed from memory.
14. Unreadable modules recover after an accepted retry result.
15. Unreadable modules are removed when Discovery no longer detects them.
16. Discovery never writes module configuration implicitly.
17. Results are delivered to `CMA.Core` asynchronously and FIFO.
18. Family changes preserve persisted identity and alarm configuration.

## 11. Open Questions

The following remain dependent on the backplane protocol or later specifications:

- How are physical slot interrogations encoded?
- How are Type, Subtype, Firmware version and Serial number encoded?
- How are incomplete, malformed or contradictory identities handled?
- How are duplicate serial numbers handled across different Type/Subtype values?
- How is an unsupported module distinguished from an invalid identification response?
- What protocol result represents an empty slot?
- What timeout applies to a slot interrogation?
- Does a failed slot interrogation prevent or affect the complete topology result?
- What happens if a physical operation cannot terminate during family reconfiguration?
- What exact persisted records are deleted by the explicit deletion operation?
- How are discovery, relocation, replacement, removal and reinsertion represented externally?
- What event-history entries are generated for topology changes?
- What is the exact FIFO mechanism and queue-capacity behavior?
- What happens if `CMA.Core` processes messages slower than `CMA.Collection` emits them?
- Is backpressure required?
- Can messages be dropped?
- How are queue failures handled?

## 12. Status and Traceability

This document incorporates the latest discovery decisions and supersedes conflicting earlier discovery behavior.

It is consistent with:

- [CMA architecture](../architecture.md)
- [Data Collection](data-collection.md)
- [CMA overview](../overview.md)

The `DSC-FR-*` identifiers are document-level identifiers and must be reconciled with the project-wide DSC requirement baseline.
