# CMA

## Project Overview

CMA is an embedded equipment monitoring and management system.

The system is responsible for discovering, monitoring and managing hardware modules installed in a backplane, collecting operational data, evaluating alarms and exposing equipment information through external communication interfaces.

The software runs on the master module.

The project prioritizes reliability, predictable behavior, maintainability, security and long-term operation.

## Documentation

The documentation structure and document responsibilities are defined in [documentations/README.md](./documentations/README.md).

All project documentation MUST comply with this structure.

Before designing, implementing or modifying a feature:

- Review the relevant project documentation.
- Identify applicable requirements, constraints and decisions.
- Verify consistency with the existing architecture.

Documentation is the reference for expected system behavior.

If documentation is missing, ambiguous or inconsistent, report the issue rather than silently making assumptions.

## General Principles

- Keep the system simple and maintainable.
- Favor explicit and predictable behavior.
- Avoid unnecessary abstractions and dependencies.
- Avoid premature optimization.
- Separate business logic from infrastructure and communication concerns.
- Design components with clear responsibilities.
- Consider resource limitations associated with embedded environments.
- Consider long-term operation, fault recovery and software maintenance.
- Ensure that system behavior is testable.

## Working with Requirements

- Implement only validated requirements.
- Do not interpret proposed features as approved requirements.
- Do not introduce new functionality without user approval.
- Do not silently change existing system behavior.
- Identify the impact of changes on related components and requirements.
- Report contradictions between documentation, implementation and user requests.
- Preserve traceability between requirements, implementation and tests where relevant.

## Software Development

- Follow the validated software architecture.
- Follow project-specific coding standards and conventions.
- Reuse existing components when appropriate.
- Keep changes focused on the requested scope.
- Avoid unrelated refactoring.
- Consider error handling, concurrency and resource management.
- Ensure appropriate handling of hardware and communication failures.
- Consider startup, shutdown and restart behavior.
- Consider the impact of changes on performance and system reliability.

## Security

Security MUST be considered throughout analysis, design, implementation and maintenance.

- Do not hardcode credentials or secrets.
- Do not expose sensitive information through logs or external interfaces.
- Validate external inputs.
- Apply the principle of least privilege.
- Consider dependency security and vulnerability management.
- Follow the validated project security requirements.

## Testing

- Ensure that implemented behavior can be verified.
- Cover normal operation, edge cases and failure scenarios.
- Consider hardware unavailability and communication failures.
- Consider module insertion, removal and replacement.
- Consider long-running operation and resource consumption.
- Do not modify tests solely to make an incorrect implementation pass.
- Report tests that could not be executed or validated.

## Documentation and Language

- Write source code, technical documentation and code comments in English.
- Use consistent project terminology.
- Keep documentation concise and understandable.
- Avoid duplicating information across documents.
- Keep documentation aligned with validated requirements and decisions.
- Update affected documentation when approved system behavior changes.

## Scope Control

Do not introduce architectural changes, new technologies, external dependencies or additional features without justification.

Significant architectural changes and scope extensions require explicit user approval.

When a decision remains open, clearly identify it as such.
