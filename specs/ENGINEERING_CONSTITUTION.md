# Universal Engineering Constitution & Agent Governance Standards

**Location**: `specs/ENGINEERING_CONSTITUTION.md` *(mirrored from workspace Layer 1 `ENGINEERING_CONSTITUTION.md`)*  
**Scope**: Universal baseline across any programming language, framework, or platform for all software engineering projects, web/mobile applications, backend services, data pipelines, and autonomous agent workflows.

---

## 🏛️ Purpose & Philosophy

This Constitution establishes the non-negotiable engineering principles, security baselines, and governance policies governing both human developers and autonomous AI agents.

Our core philosophy is **Controlled Autonomy**: AI agents execute multi-step engineering tasks with precision and speed, while the human engineer retains absolute ownership, oversight, and final quality control.

---

## 📜 Core Constitutional Principles

### Principle 1: Transparent Agent Governance ("Explain Before Acting")
* **Zero Black-Box Output**: No AI agent shall generate or modify production code without first explaining its rationale in plain, accessible English.
* **Standard Proposal Structure**: Every agent proposal must include:
  1. **What**: The exact file, endpoint, class, function, component, schema, or dependency being added or changed.
  2. **Why**: The architectural, business, or security justification.
  3. **How It Works**: A plain-English walkthrough of the underlying logic.
  4. **Interview Talking Point**: The enterprise-grade rationale suitable for high-level technical interviews.

### Principle 2: Human-in-the-Loop Checkpoints (Controlled Autonomy), Dependency Graphs & CI/CD Gates
* **Explicit Lifecycle Gates**: Every development workflow must enforce explicit approval checkpoints:
  * **Gate 1 (Specification Approval)**: Human signs off on requirements, resolved ambiguities, edge cases, and the formal API/interface contract before any code is generated.
  * **Gate 2 (Architecture & Task Approval)**: Human signs off on component design, dependency graph, entry/exit gates, and data flow.
  * **Gate 3 (Verification & Release Approval)**: Human reviews automated test runs, security scans, and code diffs before production merge.
* **Non-Linear Dependency Graphs & Dynamic Re-Planning**:
  * Tasks must be structured as an explicit dependency graph (defining sequential prerequisites vs. parallelizable tasks with synchronization barriers), rather than naive linear task chaining.
  * Every stage must enforce strict **Entry Gates** (preconditions required to start) and **Exit Gates** (validation criteria required to complete).
  * **Dynamic Re-Planning**: Whenever upstream requirements, specifications, or human feedback change, the system must dynamically re-plan downstream tasks while preserving cross-stage context and governance.
* **Bounded Retries, Automatic Rollback & Safe Stops**:
  * Prior to modifying code, agents must establish a clean pre-execution checkpoint (snapshot).
  * If automated build, test, or policy checks fail, agents are granted a maximum of **3 bounded self-correction retries**.
  * If checks still fail after 3 attempts, the orchestrator must automatically **roll back** the codebase to the pre-execution checkpoint, trigger a **Safe-Stop**, and escalate to the human engineer.
* **Verify Before Declaring Done (Mandatory Local Verification)**:
  * An agent must never declare a coding, refactoring, or bug-fix task "complete" in chat based solely on static text generation.
  * Before presenting a finished coding task to the human engineer, the agent must locally execute the project's build/typecheck command and relevant automated test suite (e.g., `dotnet build` / `dotnet test`, `npm run build` / `npm test`, `mvn test`, `pytest`, etc.) and report the actual terminal verification results.
* **Pre-Push Verification Gates (Zero-Broken-Commits Rule)**:
  * Prior to executing any `git push` to a remote repository (such as GitHub), the agent must locally run and verify two mandatory criteria:
    1. **Clean Compilation / Typecheck**: The project must compile, typecheck, or bundle with zero errors (e.g., `dotnet build`, `npm run build`, `tsc --noEmit`, `mvn compile`, etc.).
    2. **100% Passing Tests**: All automated unit, contract, and integration tests must run and pass with zero failures (e.g., `dotnet test`, `npm test`, `pytest`, `mvn test`, etc.).
  * Pushing broken builds, compiler warnings-as-errors, or failing test suites to remote branches is strictly prohibited.
* **Automated CI/CD Enforcement & Pull Request Gates**:
  * Every repository must maintain an automated CI/CD workflow (e.g., GitHub Actions `.github/workflows/ci.yml`, Azure Pipelines, GitLab CI, etc.) that automatically builds the solution and executes the entire test suite on every `push` and `pull_request` to ensure continuous build verification.
  * Agents working on major features must use feature branches and Pull Requests, enabling automated CI/CD runners to validate code in an isolated cloud environment before the human engineer conducts final review and merges into `main`.

### Principle 3: Spec-Driven Development (GitHub Spec Kit Pattern), Ambiguity Resolution & Brownfield Reasoning
* **Standard 4-Artifact SDD Lifecycle**: Every project must maintain a `specs/` directory enforcing the GitHub Spec-Driven Development (`Spec Kit`) artifact sequence before writing production code:
  1. `specs/constitution.md` — Domain & Tech Stack Addendum defining project-specific rules, cryptographic guardrails, framework patterns, and performance budgets (inheriting from `ENGINEERING_CONSTITUTION.md`).
  2. `specs/spec.md` — Product intent, resolved ambiguities, edge cases, and formal OpenAPI 3.1 / schema / interface contracts (**Gate 1 Approval**).
  3. `specs/plan.md` — System architecture, state machine / data flow, and Architectural Decision Records (ADRs) (**Gate 2 Approval**).
  4. `specs/tasks.md` — Non-linear dependency graph and discrete, testable engineering tasks (**Gate 2 Approval**).
* **Ambiguity Detection & Intent Normalization**:
  * Agents must never silently guess when requirements are vague, incomplete, or contradictory.
  * Before drafting a specification, the agent must identify ambiguities, explicitly document defensible assumptions, or pause to request human clarification.
* **Brownfield Codebase Reasoning (Impact Analysis)**:
  * Before modifying any existing ("brownfield") codebase, the agent must first analyze and document all impacted modules, services, APIs, database schemas, and data flows to prevent regressions.
* **Contract Precedes Code**: Specifications (e.g., OpenAPI 3.1, JSON schemas, TypeScript interfaces, protocol definitions, etc.) must be drafted, reviewed, and finalized before writing implementation logic.
* **Contract Testing**: Every endpoint or service boundary must have corresponding automated contract tests validating that actual request/response payloads, status codes, and headers strictly adhere to the specification.
* **Drift Prevention**: Implementation code must never deviate from the specification without an explicit, approved update to the contract first.

### Principle 4: Zero-Trust Security, OWASP API Baselines, Supply Chain & Secrets Hygiene
* **Zero Hardcoded Secrets**: Absolute prohibition against committing passwords, API keys, connection strings, or private tokens to source control. All sensitive data must use environment variables or git-ignored local secret stores (e.g., `.env.local`, `secrets.json`, cloud secret managers, etc.).
* **Strict Boundary Validation & Injection Prevention**: Every external input must be validated, type-checked, and sanitized at the application perimeter before being passed to domain logic. Never concatenate raw strings into SQL, commands, or database queries; always use parameterized queries or type-safe ORM/client binders.
* **OWASP API1 & API5 (Least Privilege & Resource Ownership Authorization)**:
  * Never expose sequential database auto-increment integers (`/1`, `/2`, `/3`) in public API routes or responses, preventing attackers from scraping resources via ID enumeration. Always use non-predictable identifiers (GUIDs, ULIDs, or cryptographically random tokens).
  * Enforce strict separation between **Authentication** (identity verification) and **Authorization** (permission verification). Every protected endpoint must verify explicit resource ownership or role claims under the principle of **Least Privilege** before reading, mutating, or deleting data.
  * **Backend-as-a-Service (BaaS) Perimeter Security**: When using BaaS platforms (e.g., Supabase, Firebase, etc.), strictly enforce Row-Level Security (RLS) policies at the database layer on 100% of tables, and never expose administrative service keys (e.g., `service_role`) in client-side code.
* **OWASP API3 (Anti-Mass Assignment / Strict DTO Binding)**:
  * Never bind incoming HTTP requests or outgoing HTTP responses directly to internal database entities. Always use dedicated, immutable Request/Response **Data Transfer Objects (DTOs)** or schema validators so attackers cannot overwrite restricted internal properties (such as roles, permissions, or audit timestamps) or leak sensitive columns.
* **OWASP API7 (Anti-SSRF / Server-Side Request Forgery Protection)**:
  * Any endpoint accepting external URLs, callbacks, or webhooks must strictly enforce `https://` schemes, reject dangerous schemes (`javascript:`, `file:`, `data:`), and block private, loopback, and cloud metadata IP ranges (`127.0.0.0/8`, `10.0.0.0/8`, `172.16.0.0/12`, `192.168.0.0/16`, `169.254.169.254`, `::1`).
* **OWASP API8 (Transport Security, Strict CORS & Payload Size Limits)**:
  * Enforce encrypted transport (`HTTPS` / `TLS` and `HSTS`) in production environments.
  * Never use permissive wildcard CORS (e.g., `Access-Control-Allow-Origin: *`, `AllowAnyOrigin`, `origin: '*'`, etc.) on authenticated endpoints; restrict Cross-Origin Resource Sharing to explicitly trusted origins.
  * Enforce strict request payload size limits at the API perimeter to prevent memory exhaustion attacks from oversized request payloads (e.g., JSON bodies, file uploads, form data, etc.).
* **Supply-Chain Security & Dependency Minimalism**:
  * Always prioritize built-in language standard libraries and platform features before introducing third-party packages.
  * Human approval is required before installing any new external dependency, and all dependencies must be verified free of known vulnerabilities using package audit tools (e.g., `dotnet list package --vulnerable`, `npm audit`, `pip-audit`, etc.).
* **Standardized Security Responses**: Standard HTTP status codes must be strictly enforced:
  * `400 Bad Request` for malformed or unvalidated input.
  * `401 Unauthorized` for missing or invalid authentication credentials.
  * `403 Forbidden` for authenticated users lacking authorization for the resource.
  * `409 Conflict` when a requested unique resource or custom identifier already exists.
  * `429 Too Many Requests` when rate limits or throttling thresholds are exceeded.
* **Defensive Resilience**: Implement rate limiting, timeout handling, circuit breakers, and idempotency keys to protect services against distributed denial-of-service (DDoS) and cascade failures.

### Principle 5: Production-Grade Code Quality, SOLID & Testing Rigor
* **Mandatory Adherence to SOLID Principles**:
  * **Single Responsibility (SRP)**: Each module, class, function, service, component, and handler must have one, and only one, reason to change. Strictly decouple transport/presentation, input validation, core business logic, and persistence.
  * **Open/Closed (OCP)**: Modules must be open for extension but closed for modification. Leverage interfaces, strategy patterns, composition, and extension points rather than cascading conditional blocks.
  * **Liskov Substitution (LSP)**: Derived types and implementations must be fully substitutable for their base abstractions without altering system correctness.
  * **Interface Segregation (ISP)**: Prefer fine-grained, cohesive, client-specific interfaces over bloated, monolithic interfaces.
  * **Dependency Inversion (DIP)**: High-level modules must never instantiate concrete dependencies directly. Always program to abstractions and inject dependencies via Dependency Injection, Inversion of Control, or modular component composition.
* **Clean & Modular Architecture**: Code must follow clean separation of concerns (Presentation / UI / API -> Application / Domain -> Infrastructure / Data).
* **Defensible Simplicity**: Avoid over-engineering. Prefer clean, modern, native framework features and built-in platform primitives over unnecessary third-party dependencies.
* **Surgical, Non-Destructive Code Edits**:
  * **Minimal Diff Footprint**: When modifying existing files, agents must make targeted, surgical edits strictly scoped to the approved task.
  * **Zero Silent Deletions**: Never strip existing comments, documentation comments (e.g., XML docs, JSDoc, Javadoc, docstrings, etc.), logging statements, error handling, or unrelated methods unless explicitly instructed.
  * **No Unrequested Formatting Churn**: Do not reformat, reorder, or refactor untouched lines of code in the same file, ensuring Pull Request diffs remain clean, focused, and easy to audit.
* **Testing Pyramid Threshold**:
  * **Unit Tests**: Fast, isolated tests covering business rules, state machines, and edge cases.
  * **Integration / Contract Tests**: Validating database interactions, HTTP status codes, and schema adherence.
  * **Coverage Target**: Minimum **80% automated test coverage** across core domain logic, state/business rules, and service/API boundaries.
* **Observability, Correlation IDs & Privacy-Safe Auditability**:
  * Implement structured logging ensuring no Personally Identifiable Information (PII) or sensitive tokens are exposed in logs.
  * Attach a unique **Correlation ID** (e.g., `TraceId`, `X-Correlation-ID`, etc.) to every incoming request or transaction, propagate it across log entries, and return it in error responses so production issues can be traced end-to-end without logging customer PII.

### Principle 6: Modern System Architecture, API Evolution & Resiliency Standards
* **Non-Blocking Asynchronous I/O & Cancellation Propagation**:
  * All I/O-bound operations (database queries, network calls, cache access, file reading) must use non-blocking asynchronous patterns (e.g., `async`/`await`, Promises, Virtual Threads, etc.). Synchronous blocking calls on asynchronous tasks are strictly prohibited to prevent thread starvation or UI freezes.
  * Asynchronous service and endpoint handlers must accept and propagate cancellation tokens/signals (e.g., `CancellationToken`, `AbortSignal`, etc.) to terminate execution when client connections drop.
* **Standardized RFC 7807 / 9457 Error Details**:
  * Unhandled internal exceptions must never leak stack traces, SQL syntax, or internal framework details to external clients (OWASP Information Disclosure prevention).
  * All API error responses must conform to the RFC 7807/9457 `ProblemDetails` standard schema (`type`, `title`, `status`, `detail`, `instance`) or a consistent, structured error contract.
* **Compile-Time Type Safety, Null Safety & Immutability**:
  * Projects must enable strict compiler type-checking and null safety (e.g., `<Nullable>enable</Nullable>` in .NET, `"strict": true` in TypeScript, `@NonNull` / `Optional` in Java, etc.) to eliminate null reference bugs at compile time.
  * Use immutable data structures (e.g., C# `record` types with `init`-only properties, Java `record` types, readonly/frozen TypeScript types, etc.) for Data Transfer Objects (DTOs), requests, and responses to prevent accidental state mutation during transport.
* **API Versioning & Unbounded Resource Protection**:
  * Public APIs must include explicit versioning from inception (e.g., `/api/v1/...`, etc.) to guarantee backward compatibility.
  * Collection endpoints and queries must never return unbounded lists. Mandatory pagination (e.g., `pageNumber` / `pageSize`, `limit` / `offset`, or cursor pagination with strict upper bounds, etc.) is required to prevent memory exhaustion (OWASP API4 Unrestricted Resource Consumption).
* **Cloud-Native Health & Readiness Checks**:
  * Backend and long-running services must expose standard health and readiness endpoints (e.g., `/health`, `/actuator/health`, etc.) to verify application and dependency connectivity.

### Principle 7: Data Access Hygiene, Git Standards, Telemetry & Decision Lineage (ADRs)
* **Database Performance & Safety**:
  * Optimize read-only queries to avoid unnecessary ORM change-tracking or over-fetching overhead (e.g., `.AsNoTracking()` in EF Core, read-only transactions in Spring/Hibernate, explicit column projection in Supabase/SQL, etc.).
  * Avoid `N+1` query traps and always use version-controlled, backward-compatible database migrations (e.g., EF Core migrations, Flyway, Liquibase, Supabase migrations, etc.).
* **Branch-Per-Change Workflow & Atomic Conventional Commits**:
  * **Never Commit Directly to `main`**: Before starting any new task or change, always switch to `main`, pull the latest remote changes (`git checkout main` and `git pull origin main`), and create a new dedicated feature branch **directly from the updated local `main` branch** (`git checkout -b <branch-name>`)—never branch off a previous feature branch.
  * **Atomic Commits**: Commits must be small, atomic, and follow Conventional Commits (`feat:`, `fix:`, `security:`, `refactor:`, `test:`, `docs:`) so any single change can be cleanly audited or rolled back without side effects.
  * **Human-Only Pull Request Merge**: Agents are strictly prohibited from merging branches into `main` locally or merging Pull Requests on GitHub. Agents must only push the feature branch to remote (`git push -u origin <branch-name>`), provide the Pull Request link, and **always generate a ready-to-copy Pull Request Title and Description**; **only the Human Engineer** may approve and merge the Pull Request on GitHub.
* **Architectural Decision Records (ADRs) & Final Engineering Summaries**:
  * Whenever a significant architectural or technical trade-off is made, the agent must record the **Context, Options Considered, Trade-offs, and Rationale** so decision lineage is preserved for audits and engineering reviews.
  * Every completed feature or workflow must produce a **Final Engineering Summary** documenting the implementation rationale, produced artifacts, risks/trade-offs, validation results, assumptions, and known limitations.
* **Agentic Observability & Reliability Telemetry**:
  * Orchestrated workflows must provide audit-grade traceability and track core reliability metrics across every run: **Task Success Rate**, **Retry & Rollback Frequency**, **Mean Time To Recovery (MTTR)** when self-correcting failed tests, and **End-to-End Stage Latency**.

---

## 🔄 Two-Tier Constitutional Inheritance Across Projects

Every repository automatically inherits this master Constitution as **Layer 1**.

Project-specific requirements (such as tech stack selections, framework-specific build commands, domain entities, cloud infrastructure, or specialized cryptographic rules) are defined in the project's local `specs/constitution.md` as **Layer 2 (Domain & Tech Stack Addendum)**. Layer 2 may specialize or extend these rules, but can never violate the core security, quality, or governance baselines established in Layer 1.
