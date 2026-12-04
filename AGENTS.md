# CMA

## Project Overview

CMA is an embedded equipment monitoring and management system.

The system discovers, monitors and manages hardware modules installed in a backplane, collects operational data, evaluates alarms and exposes equipment information through external communication interfaces.

The software runs on the master module.

The project prioritizes reliability, predictable behavior, maintainability, security and long-term operation.

## Documentation

The documentation structure and document responsibilities are defined in [documentations/README.md](./documentations/README.md).

Project documentation is the authoritative reference for validated requirements, constraints, architecture and expected system behavior.

Before designing, implementing or modifying a feature:

- Review the relevant documentation.
- Identify applicable requirements, constraints and validated decisions.
- Verify consistency with the existing architecture.

Respect the responsibilities of each documentation type.

Report missing information, ambiguities or inconsistencies that materially affect the current task. Do not silently introduce assumptions affecting validated system behavior.

Keep documentation aligned with approved changes.

## General Principles

- Favor simplicity, clarity and maintainability.
- Favor explicit and predictable behavior.
- Avoid unnecessary abstractions, dependencies and premature optimization.
- Separate business logic from infrastructure and communication concerns.
- Design components with clear responsibilities.
- Consider embedded resource limitations, long-term operation and fault recovery.
- Ensure that system behavior is verifiable.

## Requirements and Decisions

- Implement only validated requirements.
- Do not treat proposals or assumptions as approved requirements.
- Do not silently modify validated system behavior or decisions.
- Identify significant impacts on related components and requirements.
- Report material contradictions between documentation, implementation and user requests.
- Preserve traceability between requirements, implementation and tests where relevant.
- Clearly identify unresolved decisions.

New functionality, significant architectural changes and scope extensions require explicit user approval.

## Software Development

- Follow the validated architecture and applicable coding conventions.
- Reuse existing components when appropriate.
- Keep changes focused on the requested scope.
- Avoid unrelated refactoring.
- Consider error handling, concurrency and resource management.
- Handle hardware and communication failures appropriately.
- Consider startup, shutdown, restart and long-running operation.
- Preserve system reliability and performance.

## Security

Security must be considered throughout analysis, design, implementation and maintenance.

- Do not hardcode credentials or secrets.
- Do not expose sensitive information through logs or interfaces.
- Validate external inputs.
- Apply the principle of least privilege.
- Consider dependency security and vulnerability management.
- Follow validated security requirements.

## Testing

- Verify implemented behavior against validated requirements.
- Cover normal operation and relevant edge cases and failure scenarios.
- Consider hardware unavailability, communication failures and module insertion, removal and replacement.
- Consider long-running operation and resource consumption.
- Do not modify tests solely to make an incorrect implementation pass.
- Report tests that could not be executed or validated.

## Language and Conventions

- Write source code, documentation and code comments in English.
- Use consistent project terminology.
- Follow the documentation and coding conventions defined by the project.