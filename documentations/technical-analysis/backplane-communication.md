# Backplane Communication Technical Analysis

## 1. Status

**Status:** Pending protocol definition

This document records the technical information currently known about communication between CMA and the electronic backplane. It explicitly identifies information that is unavailable and prevents detailed implementation design.

No protocol behavior is assumed where the project has not yet provided a validated definition.

## 2. Scope

This document will eventually define the technical mechanism used by `CMA.Collection` to:

- Interrogate physical slots.
- Identify modules.
- Read operational and configurable data.
- Write configurable values.
- Verify module identity.
- Handle physical communication failures.

The functional behavior is defined in:

- [Module Discovery and Lifecycle](../functional-analysis/module-discovery.md)
- [Module Data Collection](../functional-analysis/data-collection.md)

## 3. Known Constraints

The backplane:

- Contains a family-specific number of physical slots.
- Uses physical slot addressing.
- Uses sequential communication.
- May change topology during execution.
- May not distinguish an empty slot from an unresponsive or faulty module.

`CMA.Collection` is the only CMA component allowed to communicate directly with it.

Physical operations must be serialized by the common scheduler.

## 4. Required Technical Capabilities

The final communication mechanism must support, or explicitly report the inability to support:

### 4.1. Slot interrogation

- Addressing a physical slot.
- Reading module identity information.
- Detecting successful identification.
- Reporting an empty or unreadable slot according to the functional rules.

### 4.2. Data reads

- Reading all data entries required by a supported module definition.
- Returning data values with sufficient information for validation.
- Returning the module identity, preferably with the requested data.
- Representing incomplete, invalid or unusable responses.

### 4.3. Configuration writes

- Writing supported configurable values.
- Verifying the target module identity immediately before a write.
- Reporting whether the operation was accepted, rejected, failed or completed.
- Reporting uncertain or partial write outcomes.

Conditional or atomic writes bound to a module identity are desirable but not yet validated as protocol capabilities.

## 5. Communication Boundaries

Only `CMA.Collection` may depend directly on the backplane protocol.

Other components must use application-level contracts and must not:

- Address physical slots directly.
- Construct physical requests.
- Interpret protocol-specific response formats.
- Implement protocol retries independently.

## 6. Failure Classification

The communication layer must eventually distinguish at least:

- Successful response.
- Empty or undetected slot.
- Unsupported or unknown module.
- Invalid identification response.
- Invalid individual data entry.
- Unusable collection response.
- Timeout.
- Communication failure.
- Write failure.
- Uncertain write result.

The mapping between protocol errors and these functional outcomes cannot yet be defined.

## 7. Identity Verification

The functional requirements distinguish reads and writes:

- Collection should preferably return identity with the collected data.
- A collection identity mismatch invalidates the complete module result.
- Configuration identity must be verified immediately before each physical write.
- A conditional identity-bound write should be considered if supported.

The following protocol capabilities are unknown:

- Identity in read responses.
- Identity in write responses.
- Atomic identity-bound writes.
- Conditional writes.
- Identity verification without an additional physical request.

## 8. Timing and Resource Management

The following values are not currently available:

- Normal response time.
- Worst-case response time.
- Maximum request size.
- Maximum response size.
- Maximum data entries per request.
- Timeout values.
- Safe retry behavior.
- Cancellation behavior.
- Backplane throughput.

Until these values are available, the scheduler cannot be technically dimensioned or fully validated against the preferred collection interval.

## 9. Pending Technical Decisions

| Subject | Status | Reason |
|---|---|---|
| Protocol format | Pending | No finalized backplane protocol is documented. |
| Encoding | Pending | Data and identity encoding are unknown. |
| Request aggregation | Pending | It is unknown whether all module data fits in one request. |
| Partial responses | Pending | Response semantics are not defined. |
| Invalid-value detection | Pending | Protocol validation information is unavailable. |
| Timeouts | Pending | Response-time measurements are unavailable. |
| Retries | Pending | Read and write retry safety is unknown. |
| Cancellation | Pending | Protocol cancellation guarantees are unknown. |
| Identity verification | Pending | Combined and conditional operations are not confirmed. |
| Write confirmation | Pending | Effective-write verification behavior is unknown. |
| Error mapping | Pending | Protocol error codes are unavailable. |

## 10. Required Inputs Before Completion

This analysis can be completed when the following information is available:

1. Backplane protocol specification.
2. Slot-addressing rules for each family.
3. Module identification request and response format.
4. Data-read request and response format.
5. Configuration-write request and response format.
6. Protocol error definitions.
7. Timing and size constraints.
8. Retry and cancellation semantics.
9. Identity-verification capabilities.
10. Representative response-time measurements from supported modules.

## 11. References

- [Collection scheduler technical analysis](collection-scheduler.md)
- [Module Discovery and Lifecycle](../functional-analysis/module-discovery.md)
- [Module Data Collection](../functional-analysis/data-collection.md)
- [CMA architecture](../architecture.md)
- [CMA overview](../overview.md)
