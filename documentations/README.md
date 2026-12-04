# CMA Documentation

## 1. Purpose

This documentation provides the authoritative reference for understanding, designing, developing, validating, deploying and maintaining CMA.

It is intended for human contributors and AI agents.

The objective is to maintain sufficient, accurate, consistent and accessible documentation without unnecessary complexity or duplication.

## 2. Documentation Structure

```text
documentations/
├── README.md
├── overview.md
├── architecture.md
│
├── functional-analysis/
│   ├── feature01.md
│   └── feature02.md
│
├── technical-analysis/
│   ├── topic01.md
│   └── topic02.md
│
├── decisions/
│   ├── ADR-001.md
│   └── ADR-002.md
│
├── interfaces/
│   ├── overview.md
│   ├── internal/
│   │   └── backplane.md
│   └── external/
│       ├── http-api.md
│       └── snmp.md
│
├── operations/
│   ├── installation.md
│   └── updates.md
│
└── security/
    ├── overview.md
    ├── authentication-authorization.md
    ├── credentials.md
    └── certificates-https.md
```

This structure defines the organization of the documentation, not the validated functional or technical scope of CMA.

The listed files are illustrative where their subject has not yet been specified. Additional files may be introduced within existing directories when justified.

## 3. Document Responsibilities

### README.md

Defines the documentation structure, document responsibilities and documentation management rules.

It must not contain product requirements or technical specifications.

### overview.md

Describes the product purpose, system context, target environments, main capabilities, scope, general system constraints and terminology.

It provides a high-level understanding of CMA without detailed technical knowledge.

### architecture.md

Describes the overall software architecture, technology stack, components, responsibilities, boundaries, dependencies, interactions and deployment architecture.

It defines the current architecture without reproducing detailed technical specifications or architectural decision records.

### functional-analysis/

Defines what CMA must do and how it must behave.

Each document covers a feature or coherent functional domain, including applicable requirements, business rules, states, transitions, expected outcomes and relevant failure or recovery behavior.

Functional specifications must remain independent of implementation mechanisms unless explicitly validated constraints require otherwise.

Implementation-specific decisions belong to technical analysis and are not prerequisites for completing functional analysis unless they affect functional feasibility.

### technical-analysis/

Defines how the validated functional requirements and architecture are implemented.

Each document covers a coherent technical subject, such as algorithms, data models, scheduling, concurrency, internal software communication, persistence or resource management.

Technical specifications must remain consistent with validated functional requirements, architecture and constraints.

### decisions/

Contains Architecture Decision Records (ADRs) documenting significant architectural and technical decisions.

An ADR describes the context, considered alternatives, decision, rationale and consequences.

ADRs preserve decision history and do not replace current specifications.

Superseded ADRs must be preserved and linked to their replacements.

### interfaces/

Defines communication contracts between CMA and hardware components or external systems.

- `overview.md`: Communication boundaries, supported interfaces and references to detailed specifications.
- `internal/`: Interfaces between CMA and hardware components within the equipment, including the backplane protocol.
- `external/`: Interfaces exposed to external consumers, including HTTP/HTTPS and SNMP.

Detailed interface specifications define applicable operations, addressing, formats, protocol semantics, errors, timing constraints and compatibility requirements.

Software interfaces between internal software components belong to `architecture.md` or `technical-analysis/`.

### operations/

Describes how CMA is installed, configured, deployed, operated, updated and maintained.

Operational procedures should include relevant prerequisites, actions, expected results and recovery instructions.

### security/

Defines the security requirements, architecture and mechanisms of CMA.

- `overview.md`: Security objectives, requirements, trust boundaries, risks and applicable regulatory constraints.
- `authentication-authorization.md`: Identity, authentication, authorization, roles and permissions.
- `credentials.md`: Credential and secret storage, protection and lifecycle.
- `certificates-https.md`: TLS, certificate architecture, provisioning, trust and lifecycle.

Additional security documents may be introduced when justified.

## 4. Documentation Management

### 4.1. Single Source of Truth

Each requirement, constraint, decision or specification must have one authoritative location.

Other documents must reference that location rather than reproduce its content.

Use relative Markdown links when referencing related documents.

### 4.2. Separation of Concerns

Respect the responsibilities defined in Section 3.

Cross-cutting subjects may appear in multiple documents when each document addresses a distinct concern.

Document constraints according to their nature and authoritative scope.

Do not combine functional behavior, technical mechanisms, interface contracts and architectural decisions into a single specification merely because they concern the same feature.

### 4.3. Structure and Naming

- Organize documents by coherent subject and responsibility.
- Prefer updating existing documents over creating redundant documents.
- Avoid unnecessary fragmentation, directory nesting and placeholder documents.
- Obtain explicit user approval before significantly modifying the documentation structure.
- Use descriptive English names in lowercase kebab-case.

Exceptions:

- `README.md` for documentation entry points.
- ADR files use `ADR-NNN-short-title.md`, with unique and sequential identifiers.

### 4.4. Requirements and Acceptance Criteria

Requirements must be clear, consistent, unambiguous and verifiable.

Use the following terminology:

| Keyword | Meaning |
|---|---|
| MUST | Mandatory requirement |
| MUST NOT | Mandatory prohibition |
| SHOULD | Recommended requirement |
| SHOULD NOT | Recommended prohibition |
| MAY | Optional capability or permitted behavior |

Integrate requirements into their relevant thematic sections.

Use requirement identifiers when they provide meaningful traceability. Identifiers must be stable and unique.

Preserve existing identifiers when requirements are modified. Retired identifiers must not be reassigned to unrelated requirements.

Define acceptance criteria only when they provide additional validation value.

Do not duplicate requirements in separate sections or acceptance criteria.

### 4.5. Decision and Validation Status

Clearly distinguish validated requirements and decisions from proposals, assumptions, open questions, out-of-scope capabilities and superseded decisions.

Do not present unapproved proposals as validated specifications.

Conflicts with validated decisions must be resolved before modifying authoritative specifications.

### 4.6. Consistency and Maintenance

When updating documentation:

- Review related documents.
- Identify and update affected specifications.
- Preserve consistency with validated requirements and architecture.
- Remove obsolete information from current specifications.
- Preserve historical architectural decisions.
- Report material discrepancies between documentation and implementation.

## 5. Writing Guidelines

- Write all documentation in English.
- Use concise, precise language and consistent terminology.
- Organize content according to its subject and complexity.
- Group related requirements and behaviors.
- Use tables, diagrams and examples when they improve understanding.
- Prefer Mermaid for diagrams embedded in Markdown.
- Avoid generic explanations, unnecessary repetition and excessive formalism.

Document sections are not mandatory templates. Include only sections that provide meaningful information.

Open questions must be relevant to the document's scope. Questions belonging to another documentation type should be deferred or referenced in their appropriate location.

Specifications must be sufficient, not exhaustive.

Conciseness must never result in the loss of validated requirements or decisions.

## 6. Documentation Lifecycle

Documentation evolves alongside CMA.

Validated requirements, constraints and decisions must be recorded and maintained throughout the project lifecycle.

Documentation must remain a reliable reference for development, validation, deployment and maintenance.