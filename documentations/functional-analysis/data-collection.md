# Module Data Collection

## 1. Purpose and Scope

This specification defines how CMA collects data from supported modules, represents collection results, handles collection failures and updates current state.

It also defines the interaction between collection, module status, configuration operations and alarm evaluation.

Physical protocol formats, implementation mechanisms, timeout values and retry algorithms are outside this document. The applicable discovery and topology behavior is defined in [Module Discovery and Lifecycle](module-discovery.md).

## 2. Functional Context

`CMA.Collection`:

- Performs physical collection operations.
- Validates returned data.
- Maintains collection failure and retry state in memory.
- Generates collection timestamps.
- Sends discovery and collection results to `CMA.Core`.

`CMA.Core`:

- Maintains logical module state.
- Applies collection results atomically.
- Maintains current operational and configurable values.
- Evaluates alarms.

Only `CMA.Collection` communicates directly with the backplane. External reads use current state and MUST NOT trigger physical collection.

## 3. Collection Cycle

Each common cycle consists of:

1. Discovery.
2. Collection and configuration.

Discovery MUST complete before collection begins. Collection uses the reconciled topology produced by the preceding Discovery.

The collection and configuration run processes supported modules sequentially. For each eligible module:

1. Execute eligible configuration operations for that module.
2. Collect all readable data defined by its module definition.
3. Validate the result.
4. Send the result to `CMA.Core`.
5. Continue with the next module.

Collection results are sent individually; CMA.Collection does not wait for the complete run before sending a result.

The cycle timing and topology input are defined in [Module Discovery and Lifecycle](module-discovery.md). The cycle interval includes physical execution time, not processing time inside `CMA.Core`.

## 4. Ordering and State Publication

Messages sent by `CMA.Collection` to `CMA.Core` MUST preserve FIFO ordering.

`CMA.Core` MUST process messages sequentially and complete one message before processing the next.

This ordering MUST preserve:

- Discovery before its corresponding collection results.
- Collection-result emission order.
- Ordering between cycles.

The communication mechanism is a technical decision and is not specified here.

Each accepted module collection result MUST be applied atomically before its alarms are evaluated. External consumers MUST NOT observe a partially applied module result.

## 5. Collection Scope

### COL-FR-001 — Complete discovery input

Each collection run MUST use the complete topology result produced by the preceding Discovery.

The topology result contains every physical slot of the active backplane family.

### COL-FR-002 — Sequential slot interrogation

Slots MUST be interrogated sequentially in ascending slot order during Discovery.

Discovery MUST complete before collection or configuration begins.

### COL-FR-003 — Reconciled topology ownership

`CMA.Collection` MUST resolve duplicate identities and maintain the reconciled topology used by the collection run.

`CMA.Core` MUST receive only the reconciled result and MUST NOT resolve physical discovery inconsistencies.

### COL-FR-004 — Collection scope

The collection and configuration run MUST process only modules identified as supported by the preceding Discovery.

Modules with status `Empty` or `Unsupported` MUST NOT be collected.

Modules with status `Available` MUST be collected during the current cycle.

Modules with status `Unreadable` MUST be collected only when their configured retry cycle is due.

### COL-FR-005 — Per-module processing

For each eligible module, `CMA.Collection` MUST execute configuration operations before collecting that module's data.

The detailed configuration request lifecycle is defined by the module-configuration specification.

### COL-FR-006 — Complete readable-data collection

All readable operational and configurable data defined by the applicable module definition MUST be requested during every normal collection attempt.

There is no validated requirement for collection groups, per-entry frequencies, module-specific frequencies or adaptive collection scheduling.

A single physical request containing all required entries is the intended approach, subject to backplane protocol capabilities.

After validating a module's collection result, `CMA.Collection` MUST transmit it immediately to `CMA.Core`. It MUST NOT wait for other modules to complete before transmitting the result.

### COL-FR-007 — External consultation

HTTP, HTTPS and SNMP reads MUST use current state and MUST NOT trigger immediate physical collection.

### COL-FR-008 — FIFO result delivery

Discovery and collection messages sent from `CMA.Collection` to `CMA.Core` MUST preserve FIFO ordering.

`CMA.Core` MUST process each message fully before processing the next one.

This ordering MUST preserve discovery before its corresponding collection results, collection-result emission order and ordering between cycles.

### COL-FR-009 — Collection result validity

A collection result MUST contain a typed value or `null` for every requested data entry.

If an entry is invalid, corrupted, inconsistent or missing, `CMA.Collection` MUST assign `null`.

The complete module result MUST be transmitted even when zero, one, several or all entries are invalid. Previous values MUST NOT be retained for individual invalid entries.

An accepted result in which all entries are `null` remains a valid collection result for failure-counter and recovery purposes.

Additional per-entry validity metadata is not required.

### COL-FR-010 — Atomic state update

`CMA.Core` MUST apply each accepted result atomically before evaluating alarms.

External consumers MUST NOT observe a partially applied module result.

Operational and configurable values are maintained in memory and are not persisted as operational state.

## 7. Collection Timestamp

### COL-FR-011 — Module timestamp

Each module MUST have one collection timestamp.

The timestamp MUST:

- Be generated by `CMA.Collection`.
- Represent reception of the complete module response.
- Use UTC.
- Be transmitted with the collection result.
- Be updated for every accepted result, including an all-`null` result.

Individual data-entry timestamps are not required.

## 8. Complete Collection Failure

### COL-FR-012 — Failure handling

A complete collection failure occurs when no usable response is received from the module.

In this case:

- No collection result is transmitted.
- The collection timestamp is not updated.
- Previously collected values remain unchanged.
- Alarm states remain unchanged until the module becomes `Unreadable`.
- Processing continues with other modules.

Timeouts, communication failures and unusable collection responses are complete collection failures.

The physical timeout MUST prevent an unresponsive module from blocking the scheduler indefinitely.

## 9. Failure Threshold and Unreadable Status

### COL-FR-013 — Failure configuration

The application configuration MUST contain the following strictly positive integer properties:

| Property | Meaning | Default |
|---|---|---:|
| `unreadableAfterFailures` | Consecutive complete failures before `Unreadable` | `3` |
| `unreadableRetryIntervalCycles` | Number of cycles between retries for an `Unreadable` slot | `5` |

Failure counters and retry information MUST remain in memory and MUST NOT be persisted.

There is no maximum retry count.

### COL-FR-014 — Failures below threshold

When a complete collection failure occurs below the configured threshold:

- The slot remains `Available`.
- Its failure counter is incremented.
- No collection result is sent to `CMA.Core`.
- Previously collected values remain unchanged.
- The collection timestamp remains unchanged.
- Alarm states remain unchanged.
- Processing continues with other modules.

Normal collection is attempted during the next cycle if Discovery still detects the same module.

### COL-FR-015 — Transition to unreadable

When the counter reaches `unreadableAfterFailures`, the slot becomes `Unreadable`.

The status is communicated to `CMA.Core` through the next complete Discovery result.

When `CMA.Core` applies this status, it MUST:

- Retain the module instance, identity, slot and alarm configuration.
- Set operational and configurable values to `null`.
- Set dependent analog and discrete alarms to `Unknown`.
- Retain the previous collection timestamp.

### COL-FR-016 — Unreadable retry

An `Unreadable` slot MUST continue to be interrogated during every Discovery run, but its data MUST be collected only when its retry is due.

If the last failed collection occurred during cycle `N`:

```text
NextRetryCycle = LastFailedCollectionCycle + unreadableRetryIntervalCycles
```

With an interval of `5`, retries occur during `N+5`, `N+10`, `N+15`, and so on. An interval of `1` retries during every subsequent cycle.

Retries continue indefinitely while Discovery detects the same identity on the same slot.

If a retry fails:

- The slot remains `Unreadable`.
- Current data remains `null`.
- Alarms remain `Unknown`.
- The collection timestamp remains unchanged.

Discovery continues to interrogate the slot every cycle regardless of the retry interval.

### COL-FR-017 — Recovery from unreadable

An accepted collection result is sufficient to recover an `Unreadable` slot, including an all-`null` result.

On recovery:

- The slot becomes `Available` in `CMA.Collection`.
- The slot failure counter is reset.
- The collection result and timestamp are sent to `CMA.Core`.
- `CMA.Core` updates state and evaluates alarms.
- The `Available` status is sent in the next Discovery result.
- Normal collection resumes.

### COL-FR-018 — Counter ownership and reset

The collection failure counter MUST be associated with the physical slot, not the persistent module identity.

The counter MUST be reset when:

- A collection result is accepted.
- The module is no longer detected.
- A different identity is detected on the slot.
- The module relocates to another slot.
- `CMA.Collection` is reinitialized.

Successful Discovery alone MUST NOT reset the counter.

The exact implementation of cycle tracking is technical.

## 10. Identity Verification

### COL-FR-019 — Collection identity verification

Collected data MUST be associated with the expected module identity before acceptance.

The preferred approach is to return the identity with all requested data in the same physical request.

If an identity mismatch is detected:

- The entire module result MUST be discarded.
- The previous current state MUST remain unchanged.
- The collection timestamp MUST remain unchanged.
- The next Discovery determines the resulting topology.

If multiple physical requests are required, a mismatch in any request MUST discard the complete module result.

### COL-FR-020 — Configuration identity verification

The target identity MUST be verified immediately before every physical write.

If the identity does not match or the target is unreachable:

- The write MUST NOT be applied to an unintended module.
- The operation MUST fail.
- The failure MUST be reported to the requesting consumer.

Conditional writes based on identity SHOULD be considered if supported by the final protocol.

## 11. Configuration Interaction

Configuration requests are validated by `CMA.Core` and executed by `CMA.Collection` before collection of the target module.

`CMA.Collection` MUST independently verify the target status before accepting a request into its queue.

Configuration operations MUST NOT be executed for an `Unreadable` slot.

When a slot becomes `Unreadable`:

- All pending requests targeting that module MUST be cancelled immediately.
- Each cancellation MUST be reported to its originating consumer.
- A cancelled request MUST NOT be restored or executed after recovery.

New requests targeting an `Unreadable` slot MUST be rejected.

Results remain protocol-independent:

- Queued request cancelled by the transition: `Cancelled` with reason `ModuleUnreadable`.
- New request rejected while unreadable: `Rejected` with reason `ModuleUnreadable`.

`CMA.Communication` maps these results to HTTP/HTTPS and SNMP representations.

## 12. Alarm Interaction

### COL-FR-021 — Alarm evaluation input

Alarm evaluation MUST occur in `CMA.Core` after the corresponding collection result has been applied.

If an alarm's underlying value is `null`, the alarm MUST transition to `Unknown`.

Alarm definitions are supplied by the module catalog and are not collected from physical modules.

## 13. Remaining Functional Ambiguities

The following questions materially affect this functional domain and remain open:

1. What should happen to a configuration request targeting an `Empty` slot?
2. What should happen to a configuration request targeting an `Unsupported` slot?
3. Should those requests use distinct protocol-independent rejection reasons?
4. What happens if a module becomes `Unreadable` between request validation and queue acceptance?
5. What happens if cancellation occurs after physical execution has started?
6. What happens if a physical write succeeds but its response is lost or only partially succeeds?
7. What happens if the module changes between identity verification and write execution?
8. What happens if a retry response arrives after Discovery has removed or replaced the module?
9. Does a successful configuration operation require an immediate read-back before the next collection?

Event History, SNMP notifications and external status representations must be defined in their respective specifications rather than here.

## 14. Related Technical Specifications

The following technical subjects remain open and must be specified separately:

- Backplane request and response formats.
- Maximum request and response sizes.
- Value-validation and corruption detection.
- Physical timeouts, retries and cancellation.
- FIFO message delivery, queue capacity and backpressure.
- Cycle tracking and message correlation.
- Resource and performance limits.

## 15. Status

This specification contains the validated data-collection behavior currently established by the project. Protocol-dependent mechanisms and the remaining functional ambiguities above must be resolved in the appropriate specifications before implementation is finalized.

## 16. Traceability

- [Module Discovery and Lifecycle](module-discovery.md)
- [CMA architecture](../architecture.md)
- [CMA overview](../overview.md)
