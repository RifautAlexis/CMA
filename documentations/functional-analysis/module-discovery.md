# Module Discovery and Lifecycle

## 1. Purpose and Scope

This specification defines how CMA discovers modules, builds the physical topology and reconciles logical module instances.

It covers:

- Backplane-family-driven slot discovery.
- Module identity and slot association.
- Physical topology representation.
- Duplicate identity resolution.
- Module insertion, removal, replacement and relocation.
- Supported, unsupported, empty and unreadable slot states.
- Reconciliation between `CMA.Collection` and `CMA.Core`.

The physical backplane protocol and collection-failure algorithm are specified separately.

## 2. Component Responsibilities

### `CMA.Collection`

`CMA.Collection`:

- Interrogates physical slots.
- Maintains the latest reconciled physical topology in memory.
- Resolves Discovery inconsistencies and duplicate identities.
- Assigns slot statuses.
- Sends one complete topology result to `CMA.Core`.

`CMA.Collection` is the only component allowed to communicate directly with the backplane.

### `CMA.Core`

`CMA.Core`:

- Reconciles logical module instances with the received topology.
- Owns logical module lifecycle.
- Maintains current operational and configurable values.
- Restores and manages alarm configurations.
- Evaluates alarms.

`CMA.Core` must not resolve inconsistencies originating from physical Discovery.

### `CMA.Host`

`CMA.Host` provides the active backplane-family definition during initialization and after authorized family changes.

## 3. Module Identity

The persistent identity of a module is:

```text
Type + Subtype + FirmwareVersion + SerialNumber
```

The physical slot is not part of the identity. It represents the module's current physical location.

Different firmware versions of the same physical module are distinct persistent identities.

## 4. Backplane Family and Topology

Each backplane family defines:

- Family identifier.
- Number of physical slots.
- Physical slot addressing.

The active family is defined in application configuration. The Discovery mechanism must not hardcode the number of slots.

`CMA.Collection` maintains one in-memory topology entry for every physical slot:

| Property | Meaning |
|---|---|
| Slot | Physical slot address |
| Status | `Empty`, `Available`, `Unreadable` or `Unsupported` |
| Type | Detected type, or `null` |
| Subtype | Detected subtype, or `null` |
| Firmware version | Detected firmware, or `null` |
| Serial number | Detected serial number, or `null` |

An explicit `IsOccupied` property is not required.

The physical topology is not persisted and is distinct from the logical module instances maintained by `CMA.Core`.

### Slot statuses

- `Empty`: no module was detected during Discovery.
- `Available`: a supported module was detected and is eligible for normal collection and configuration.
- `Unreadable`: a supported module was detected, but complete collection has reached the configured failure threshold.
- `Unsupported`: a module was detected, but no compatible definition exists.

## 5. Discovery Run

During each Discovery run, `CMA.Collection`:

1. Interrogates every physical slot sequentially in ascending slot order.
2. Builds a new topology representation.
3. Resolves duplicate module identities.
4. Replaces the previous topology with the reconciled topology.
5. Sends one complete topology result to `CMA.Core`.
6. Begins collection and configuration.

Discovery must complete before collection or configuration begins.

The result includes every physical slot, including empty slots. Results are not sent individually per slot.

If a slot cannot be successfully interrogated for any reason, including timeout, communication failure or malformed identification response:

- The slot status is `Empty`.
- Type, Subtype, Firmware version and Serial number are set to `null`.
- CMA does not distinguish an empty slot from an unresponsive module.

No additional Discovery attempt or absence-confirmation mechanism is required.

Unsupported modules are logged with their physical slots and excluded from operational collection and module configuration. They must not prevent processing of other slots.

Sequential Discovery cannot guarantee an exact instantaneous representation of physical topology. A module moved during Discovery may temporarily escape detection. This limitation is accepted and is corrected by later cycles.

## 6. Duplicate Identity Resolution

A module may appear on multiple slots if it is physically relocated during sequential Discovery.

When one identity is detected on multiple slots:

1. If the identity existed in the previous topology and its previous slot is detected, exclude that slot from candidates.
2. If the identity did not exist previously, retain the highest detected slot.
3. If the identity existed previously but its previous slot is absent, retain the highest detected slot.
4. If multiple candidates remain, retain the highest remaining slot.
5. Clear all other occurrences.
6. Log a warning.

A reconciled topology must never associate one identity with multiple slots.

The reconciled topology is used both for the result sent to `CMA.Core` and for the following collection and configuration run.

## 7. Functional Requirements

### DSC-FR-001 — Continuous Discovery

CMA MUST perform Discovery during every common scheduling cycle while `CMA.Collection` is running.

### DSC-FR-002 — Family-driven addressing

Discovery MUST interrogate the slots and use the addressing scheme defined by the active backplane family.

### DSC-FR-003 — Complete topology result

Each Discovery run MUST produce one complete topology result containing one entry for every physical slot.

### DSC-FR-004 — Ordered interrogation

Slots MUST be interrogated sequentially in ascending slot order.

### DSC-FR-005 — Duplicate resolution

`CMA.Collection` MUST resolve duplicate identities before replacing its topology or transmitting the result to `CMA.Core`.

### DSC-FR-006 — Unsupported module handling

Unsupported modules MUST be logged with their physical slots and MUST be excluded from collection and module configuration operations.

Their topology status MUST be `Unsupported`.

### DSC-FR-007 — Atomic topology reconciliation

`CMA.Core` MUST reconcile its logical module instances using the complete topology received from `CMA.Collection`.

The reconciliation MUST be applied atomically so external consumers cannot observe an inconsistent intermediate topology.

### DSC-FR-008 — Unchanged module

When a supported identity remains detected at the same slot, `CMA.Core` MUST retain its module instance, current data and alarm states.

### DSC-FR-009 — Relocated module

When an existing supported identity is detected at a different slot, `CMA.Core` MUST:

- Retain the module instance.
- Update its slot association.
- Retain current operational and configurable values.
- Retain alarm configuration and alarm states.

The following collection result updates its data and triggers alarm evaluation.

### DSC-FR-010 — Newly discovered supported module

When a supported identity is not currently present in memory, `CMA.Core` MUST:

- Create a module instance using the catalog definition.
- Initialize data values to `null`.
- Instantiate alarms in the `Unknown` state.
- Restore persisted alarm configuration when available.
- Apply catalog defaults when no persisted configuration exists.

The slot status is `Available` when the module is eligible for normal operations.

### DSC-FR-011 — Module no longer detected

When an existing identity is absent from the reconciled topology, `CMA.Core` MUST:

- Remove its module instance from memory.
- Discard current operational and configurable values.
- Remove current alarm instances.
- Retain persisted identity and alarm configuration.

CMA MUST NOT claim physical removal unless the protocol provides evidence for that conclusion.

### DSC-FR-012 — Module replacement

When a different identity occupies a previously occupied slot, reconciliation MUST be based on module identity rather than slot number.

The previous identity is removed from current memory if absent from the topology. The new supported identity is instantiated independently.

### DSC-FR-013 — Module reinsertion

When a previously removed identity is rediscovered, `CMA.Core` MUST restore its persisted alarm configuration regardless of absence duration or physical slot.

The module is instantiated with data values set to `null` and alarm states set to `Unknown`.

### DSC-FR-014 — Unreadable module retention

When a supported module reaches the configured complete-collection-failure threshold while remaining detected, its status MUST become `Unreadable`.

When `CMA.Core` applies this status, it MUST:

- Retain the module instance, identity, slot and alarm configuration.
- Set operational and configurable values to `null`.
- Set dependent alarms to `Unknown`.
- Retain the previous collection timestamp.

The persisted identity and alarm configuration remain unchanged.

### DSC-FR-015 — Unreadable recovery

When collection succeeds for an `Unreadable` module, `CMA.Collection` MUST set its status to `Available` and reset its slot failure counter.

The accepted collection result is sent to `CMA.Core`. The `Available` status is sent in the next Discovery result.

An accepted result with all data entries equal to `null` is sufficient for recovery.

### DSC-FR-016 — Unreadable retry cadence

If the last failed collection occurred during cycle `N`, the next retry MUST occur during:

```text
NextRetryCycle = LastFailedCollectionCycle + unreadableRetryIntervalCycles
```

With an interval of `5`, retries occur during cycles `N+5`, `N+10`, `N+15`, and so on. An interval of `1` means every subsequent cycle.

Discovery MUST continue interrogating an `Unreadable` slot during every cycle, independently of this retry interval.

### DSC-FR-017 — Unreadable removal

When Discovery no longer detects an `Unreadable` module, the slot MUST become `Empty`, counters MUST be reset and `CMA.Core` MUST remove the current module instance while retaining persisted records.

### DSC-FR-018 — Unreadable replacement

When a different identity is detected on an `Unreadable` slot, the slot counters MUST be reset and the new module MUST follow the standard lifecycle rules.

### DSC-FR-019 — Unreadable relocation

When an `Unreadable` module is detected at another slot:

- Its failure and retry counters MUST NOT transfer to the destination slot.
- The destination slot MUST start with a reset counter.
- The module MUST be eligible for normal collection.
- Persisted alarm configuration MUST remain associated with the module identity.

### DSC-FR-020 — Discovery failure means empty

If a slot cannot be successfully interrogated, CMA MUST represent it as `Empty` with all identity properties set to `null`.

### DSC-FR-021 — No implicit physical configuration restore

Discovery MUST NOT write persisted or default configurable data values to physical modules.

The physical module remains the source of truth for configurable data values unless an explicit configuration request is executed.

### DSC-FR-022 — External consultation

External HTTP, HTTPS and SNMP reads MUST read current CMA state and MUST NOT trigger physical Discovery.

### DSC-FR-023 — Persistent-record retention

Non-detection, replacement and relocation MUST NOT delete persisted module identities or alarm configurations.

Explicit deletion of obsolete persisted records remains required.

## 8. Communication with `CMA.Core`

Communication from `CMA.Collection` to `CMA.Core` is asynchronous and FIFO ordered.

`CMA.Core` processes messages sequentially and fully processes each message before processing the next one.

This ordering preserves:

- Discovery before corresponding collection results.
- Collection-result emission order.
- Ordering between cycles.
- Ordering around topology-reset messages.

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
8. `CMA.Collection` resumes with a new Discovery.

When `CMA.Core` processes the reset, it removes current module instances and runtime state without deleting persisted identities or alarm configurations.

FIFO ordering places previous-family results before the reset and new-family results after it. `CMA.Collection` does not wait for reset processing before resuming.

The HTTP/HTTPS API and SNMP remain available during reinitialization.

Manual configuration-file changes require an application restart.

## 10. Open Questions

The following points remain dependent on the backplane protocol or later specifications:

- How are slot interrogations encoded?
- How are module identity fields encoded?
- How are incomplete or contradictory identities handled?
- How are duplicate serial numbers handled across different Type/Subtype values?
- How is an unsupported module distinguished from an invalid identification response?
- What protocol result represents an empty slot?
- What timeout applies to slot interrogation?
- What happens if a physical operation cannot terminate during family reconfiguration?
- How are topology changes represented externally?
- What Event History entries are generated for topology changes?
- What FIFO mechanism, queue capacity and backpressure policy are used?
- What happens if `CMA.Core` processes messages slower than `CMA.Collection` emits them?

## 11. Status and Traceability

This document defines the current functional baseline for module Discovery and lifecycle reconciliation.

It is consistent with:

- [CMA overview](../overview.md)
- [CMA architecture](../architecture.md)
- [Documentation structure and management rules](../README.md)

The `DSC-FR-*` identifiers are stable requirement identifiers for this functional domain.
