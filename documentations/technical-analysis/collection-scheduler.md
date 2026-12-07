# Collection Scheduler Technical Analysis

## 1. Status

**Status:** Draft — partially defined

This document records the technical mechanisms that can currently be established for the `CMA.Collection` scheduler. It also records implementation decisions that are intentionally waiting for missing information, especially the backplane protocol.

Undecided subjects are not treated as implementation requirements.

## 2. Purpose and Scope

The scheduler coordinates:

- Physical module Discovery.
- Module data collection.
- Module configuration operations.
- Collection failure tracking and retries.
- Delivery of Discovery and collection results to `CMA.Core`.

This document does not define:

- The backplane protocol.
- Physical request and response formats.
- Persistence schemas.
- External HTTP/HTTPS or SNMP contracts.
- Alarm algorithms.

## 3. Validated Constraints

The implementation must respect the following validated behavior:

- `CMA.Collection` is the only component communicating directly with the backplane.
- Physical communication operations are serialized.
- One scheduling cycle contains:
  1. Discovery.
  2. Collection and configuration.
- Discovery completes before collection and configuration begin.
- Cycles do not overlap.
- Missed cycles do not accumulate.
- The first cycle starts immediately after initialization.
- `cycleIntervalSeconds` defines the target interval between cycle starts.
- Cycle duration includes physical execution time but excludes `CMA.Core` message-processing time.
- Discovery interrogates slots in ascending order.
- Collection processes eligible modules sequentially.
- Configuration operations for a module precede its collection.
- Collection results are sent individually as modules are processed.
- Communication from `CMA.Collection` to `CMA.Core` is asynchronous and FIFO ordered.
- `CMA.Core` processes messages sequentially.
- External reads must not trigger physical collection.

## 4. Scheduler Model

The scheduler executes a single cycle at a time:

```text
Cycle:
    Discovery
    Collection and configuration
    Wait for remaining interval
```

The waiting time is:

```text
WaitingTime = Max(0, CycleInterval - CycleDuration)
```

If physical execution consumes the configured interval or exceeds it, the next cycle starts immediately after the current cycle ends.

Processing delays in `CMA.Core` do not extend the scheduler cycle duration. Results remain ordered in the asynchronous delivery path.

### 4.1. Cycle state

The scheduler needs a runtime representation containing at least:

- Current cycle number.
- Cycle start time.
- Discovery completion state.
- Collection/configuration execution state.
- Cycle completion time.
- Next eligible cycle start time.

The exact data structure is not defined.

### 4.2. Cycle numbering

Cycle numbering is required to calculate unreadable-module retry cycles:

```text
NextRetryCycle = LastFailedCollectionCycle + unreadableRetryIntervalCycles
```

Cycle numbers and retry information are runtime state and must not be persisted.

## 5. Discovery Execution

During the Discovery phase, the scheduler must:

1. Obtain the active backplane-family definition.
2. Enumerate its physical slots in ascending order.
3. Interrogate each slot sequentially.
4. Build the new topology.
5. Resolve duplicate identities.
6. Replace the previous physical topology.
7. Enqueue one complete topology result for `CMA.Core`.

Collection and configuration operations must not execute while Discovery is in progress.

The detailed slot-interrogation mechanism is pending the backplane protocol.

## 6. Collection and Configuration Execution

After Discovery is complete, the scheduler processes eligible modules from the reconciled topology.

For each module:

1. Check whether its status permits processing.
2. Process eligible pending configuration operations.
3. Verify the target identity where required.
4. Execute the collection request.
5. Validate the response.
6. Generate the collection timestamp.
7. Enqueue the collection result for `CMA.Core`.
8. Continue with the next module.

Modules with status:

| Status | Scheduler behavior |
|---|---|
| `Empty` | Do not process |
| `Unsupported` | Do not process |
| `Available` | Collect during the current cycle |
| `Unreadable` | Collect only when its retry cycle is due |

## 7. Collection Failure Tracking

Failure tracking is maintained in memory by physical slot.

The counter is incremented for:

- Collection timeout.
- Communication failure.
- Unusable collection response.

An accepted collection result does not increment the counter, even when all data entries are `null`.

The counter is reset when:

- A collection result is accepted.
- The module is no longer detected.
- A different identity is detected on the slot.
- The module relocates to another slot.
- `CMA.Collection` is reinitialized.

The required configuration is:

| Property | Constraint | Default |
|---|---|---:|
| `unreadableAfterFailures` | Strictly positive integer | `3` |
| `unreadableRetryIntervalCycles` | Strictly positive integer | `5` |

When the counter reaches `unreadableAfterFailures`, the slot becomes `Unreadable`. The next Discovery result communicates the status to `CMA.Core`.

## 8. Unreadable Retry Scheduling

An `Unreadable` slot is interrogated during every Discovery phase.

Its data collection is attempted only when:

```text
CurrentCycle >= NextRetryCycle
```

where:

```text
NextRetryCycle =
    LastFailedCollectionCycle + unreadableRetryIntervalCycles
```

After a failed retry, the next retry cycle is calculated from the failed retry cycle using the same formula.

After an accepted retry result:

- The slot becomes `Available`.
- The failure counter is reset.
- Normal collection resumes.

An all-`null` accepted collection result is sufficient for recovery.

## 9. Result Delivery to `CMA.Core`

The scheduler must submit results asynchronously:

- One complete topology message after Discovery.
- One collection message per processed module.
- Configuration-operation results associated with their originating requests.

The delivery path must preserve FIFO order. `CMA.Collection` must not wait for `CMA.Core` to process a message before continuing physical operations.

`CMA.Core` must process messages sequentially.

## 10. Configuration Operation Scheduling

Configuration operations are externally requested and validated by `CMA.Core` before reaching `CMA.Collection`.

Before queue insertion, `CMA.Collection` independently verifies that the target status permits configuration.

Configuration operations:

- Are processed before collection of the target module.
- Must not execute for an `Unreadable` module.
- Are cancelled when the target module becomes `Unreadable`.
- Return `Cancelled` with reason `ModuleUnreadable` when cancelled.
- Are rejected with `Rejected` and reason `ModuleUnreadable` when submitted while unreadable.
- Must not be automatically restored after cancellation.

The following are not yet defined:

- Queue ordering and priority.
- Maximum operations per cycle.
- Queue capacity.
- Cancellation behavior after physical execution begins.
- Operation timeout and retry behavior.

## 11. Backplane-Family Reinitialization

The scheduler participates in controlled family reinitialization:

1. Complete the current cycle.
2. Suspend the scheduler.
3. Cancel pending module configuration operations.
4. Receive the new family definition.
5. Clear and rebuild physical topology state.
6. Enqueue a topology-reset message for `CMA.Core`.
7. Resume with a new Discovery.

The scheduler does not wait for `CMA.Core` to process the reset message.

Runtime counters and retry information are reset during reinitialization.

## 12. Resource and Reliability Considerations

The scheduler must:

- Avoid concurrent physical operations.
- Prevent one unresponsive module from blocking indefinitely.
- Continue processing other slots and modules after an individual failure.
- Bound runtime memory used by topology, counters and pending operations.
- Avoid accumulating missed cycles.
- Avoid persisting transient scheduler state.

Quantitative CPU, memory, queue and communication limits are not yet defined.

## 13. Pending Technical Decisions

| Subject | Status | Reason |
|---|---|---|
| Physical request execution | Pending | Backplane protocol is not finalized. |
| Physical timeout values | Pending | Module response-time characteristics are unavailable. |
| Physical retry policy | Pending | Read/write safety and protocol semantics are unknown. |
| Collection request size | Pending | Maximum protocol request and response sizes are unknown. |
| Identity verification mechanism | Pending | Protocol support for combined or conditional operations is unknown. |
| FIFO communication mechanism | Pending | Internal messaging technology has not been selected. |
| Queue capacity and backpressure | Pending | Expected production and consumption rates are not quantified. |
| Configuration queue priority | Pending | Configuration-operation volume and service expectations are not defined. |
| Maximum configuration operations per cycle | Pending | Collection performance impact is not yet measured. |
| Cancellation mechanism | Pending | Physical cancellation guarantees are unknown. |
| Cycle tracking implementation | Pending | The functional formula is validated, but the runtime representation is not. |
| Overrun monitoring | Pending | Required operational metrics are not defined. |
| CPU and memory limits | Pending | Target hardware resource limits are not available. |

## 14. References

- [Module Discovery and Lifecycle](../functional-analysis/module-discovery.md)
- [CMA architecture](../architecture.md)
- [CMA overview](../overview.md)
- [Documentation structure and management rules](../README.md)
