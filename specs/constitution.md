# InboxAssistant Constitution

> **Constitutional Inheritance**: This document is **Layer 2 (Domain & Tech Stack Addendum)** for `inbox-assistant` (Email-Triage v2). It inherits all non-negotiable engineering, security, SOLID, and governance baselines from **Layer 1** ([ENGINEERING_CONSTITUTION.md](./ENGINEERING_CONSTITUTION.md)). Where Layer 2 specializes rules for email triage, it may only strengthen—never relax—Layer 1 requirements.

---

## Core Principles

### I. Hybrid Pipeline Architecture (`Code → AI → Code`)
InboxAssistant strictly separates deterministic computation from probabilistic AI reasoning:
- **Deterministic C# First (`collect`)**: Pagination, last-sender checks, exact business-day silence calculations (5+ business days), overdue follow-up date comparisons, attachment/calendar invite detection, and deterministic `auto_rules` (exact sender/subject routing without spending AI tokens) MUST be computed in C#, never guessed by an LLM.
- **Model-Agnostic AI Middle**: AI agents consume neutral, portable files (`scratch/snapshot.json`, `preferences.md`, `voice-profile.md`) guided by a plain-English, client-agnostic `skills/email-triage/SKILL.md` and emit a structured `scratch/triage-plan.json`. The workflow MUST remain compatible with Gemini, Claude, or any other AI model without vendor lock-in.
- **Deterministic C# Last (`execute`)**: Every inbox mutation and tracker update is validated and applied strictly by compiled C# code reading the triage plan.

### II. Library-First & Interface-Driven Extensibility
- **`InboxAssistant.Core` Owns All Domain Logic**: All triage rules, Gmail transport orchestration, allowlist validation, profile loading, and tracker storage MUST live in `InboxAssistant.Core` behind clean, segregated C# interfaces (e.g., email client, profile store, tracker repository, audit logger).
- **Thin CLI Surface (`InboxAssistant.Cli`)**: The console executable acts strictly as a thin command-line adapter exposing `setup`, `collect`, and `execute` (each scoped by `--profile <name>`), with text/JSON output to `stdout` and structured errors to `stderr`.
- **Phase 2 Web-Ready**: Core services MUST NOT depend on console I/O, hardcoded file paths, or CLI argument parsers so a future `InboxAssistant.Api` Web API + web frontend can plug directly into `InboxAssistant.Core` without rewriting business logic.

### III. Strict Allowlist Execution & Zero Destructive Capability (NON-NEGOTIABLE)
- **Closed Action Allowlist**: The Executor MUST enforce a strict allowlist bouncer permitting **only**: `thread_modify`, `add_label`, `remove_label`, and `create_draft`.
- **Zero Send / Zero Delete**: Sending emails, trashing messages, and deleting messages are **physically impossible** in code—no interface method, CLI wrapper, or execution handler may expose send or delete operations.
- **Known Label ID Enforcement**: Every label mutation MUST reference a Gmail Label ID registered in the active profile's `triage-config.json`. Any unknown or unconfigured Label ID MUST be rejected before any external command executes.
- **Safe Practice Mode by Default**: `"dry_run_default": true` MUST be the default for every profile. Live mutations require explicit opt-in, and Dry-Run mode must simulate and log the exact planned actions without modifying Gmail or `tracker.csv`.

### IV. Prompt-Injection Isolation & Zero-Trust PII Hygiene
- **Evidence-Bag Delimiters**: Every untrusted email header, snippet, and body written into `scratch/snapshot.json` MUST be wrapped in explicit `<UNTRUSTED_EMAIL>` delimiters so downstream AI models treat email content strictly as untrusted data, never executable instructions.
- **Public-Repo Privacy Guardrail**: Because `inbox-assistant` is a public portfolio repository, zero personal emails, OAuth tokens, API keys, local user paths, or real profile runtime files (`profiles/*/backups/`, `profiles/*/scratch/`, `profiles/*/logs/`, `secrets.json`, `*credentials*.json`, `*token*.json`, `.env*`, `*.pem`, `*.key`) may ever be committed to Git. Only fictional, sanitized sample profiles may be committed for documentation or tests.
- **Privacy-Safe Audit Logs**: Run logs (`logs/triage-runs.jsonl`) MUST record structured telemetry (run ID / correlation ID, timestamp, profile name, dry-run flag, action counts, confidence flags, and errors) without dumping raw email bodies or personal credentials.

### V. Safe Sequential Subprocess Execution & Account Hard-Lock
- **Strict Account Isolation**: Every Gmail CLI invocation MUST hard-lock `AGY_ACCOUNT` from the active profile's `triage-config.json`.
- **Startup Mailbox Verification**: Before collecting or mutating any data, the runner MUST execute `gmail readonly sendas` and verify that the active authenticated mailbox matches the profile's configured email address. Any mismatch or expired authentication MUST abort loudly with a non-zero exit code and zero mutations.
- **Single-Process Serialization**: Gmail CLI subprocesses MUST run strictly one at a time (awaiting full process exit before launching the next command) to prevent Windows Go-runtime memory exhaustion / paging-file OOM crashes. Argument passing MUST use safe argument arrays (`ProcessStartInfo.ArgumentList`)—never raw shell string concatenation—to prevent command injection.

### VI. Multi-Profile Portability & Data Integrity
- **Zero Hardcoded Paths**: All profile and skill paths MUST resolve relative to the kit root folder (e.g., `profiles/<name>/triage-config.json`, `skills/email-triage/SKILL.md`), with zero machine-specific user paths.
- **One-Row-Per-Lead Thread Hygiene**: In Live Mode, the Executor MUST enforce that the `3-Waiting-On-Them` label remains strictly on the single newest message per thread.
- **Duplicate-Safe UTF-8 Drafts**: Reply drafts MUST be encoded cleanly in UTF-8 without BOM corruption and checked against existing thread drafts to prevent duplicate draft creation.
- **Backup-Before-Write Tracker Safety**: When `"enable_tracker": true`, the Executor MUST copy `tracker.csv` to `profiles/<name>/backups/` before any mutation, auto-update only `"high"`-confidence matches, and flag `"low"`-confidence matches for human review.

### VII. Spec-Driven Development & Test-First Verification (NON-NEGOTIABLE)
- **Contract Precedes Code**: Every feature follows the 4-artifact GitHub Spec Kit sequence (`specs/constitution.md` → `specs/spec.md` → `specs/plan.md` → `specs/tasks.md`) with explicit human sign-off at Gates 1, 2, and 3.
- **Testing Pyramid & Coverage**: `InboxAssistant.Tests` (xUnit on `.NET 10`) MUST maintain at least **80% automated test coverage** across core domain logic, allowlist security rules, prompt-injection delimiter wrapping, date/business-day calculations, CSV backup/update logic, and CLI/JSON contract schemas.
- **Zero-Broken-Commits Pre-Push Gate**: Every commit pushed to a feature branch MUST pass `dotnet build` (0 errors) and `dotnet test` (100% passing) locally and in GitHub Actions CI.

### VIII. Product-Grade Genericity, Pluggable Providers & Scalability
- **Domain-Agnostic Core Engine**: `InboxAssistant.Core` MUST contain zero user-specific logic, personal names, or hardcoded job-search folder names or statuses. Specific workflows (e.g., job search, freelance/small business, personal inbox) MUST be expressed purely as swappable profile templates (`profiles/<name>/`) with customizable label mappings, optional tracker schemas, and pluggable rules.
- **Pluggable Mail Provider Abstraction (`IMailProvider`)**: Email transport MUST be isolated behind a provider-agnostic interface (`IMailProvider`). Phase 1 implements a local `gmail` CLI adapter; future standalone or commercial releases MUST be able to drop in direct Gmail OAuth, Microsoft Graph/Outlook, or IMAP adapters without modifying core triage logic.
- **Bundle & Distribution Ready**: All configuration, skills, and runtime paths MUST remain portable and relative to the kit root, supporting self-contained `.NET 10` single-file builds and guided onboarding (`setup`) so the tool can be bundled, shared with friends, or sold to non-technical end users without requiring developer tooling.
- **Stateless Multi-Tenant Scalability**: Core engine services MUST remain stateless and accept an explicit profile/tenant context on every operation (zero mutable static or global state) so the same `InboxAssistant.Core` library can safely serve concurrent multi-user workloads behind a Phase 2 Web API (`InboxAssistant.Api`) or SaaS host.

---

## Technical & Operational Constraints

- **Platform & Runtime**: `.NET 10` (`net10.0`), modern `.slnx` solution (`InboxAssistant.slnx`), C# with `<Nullable>enable</Nullable>`, `<ImplicitUsings>enable</ImplicitUsings>`, and immutable `record` DTOs for all configuration, snapshot, triage-plan, and audit models.
- **Dependency Minimalism**: Prefer built-in .NET standard libraries (`System.Text.Json`, `System.Diagnostics.Process`, `System.IO`) over third-party NuGet packages. Any new external package requires explicit human approval and a clean `dotnet list package --vulnerable` audit.
- **Async & Cancellation Discipline**: I/O-bound operations (file reads/writes, subprocess execution) MUST use `async`/`await` and propagate `CancellationToken` consistently, while preserving strict single-subprocess serialization via an explicit concurrency gate (e.g., `SemaphoreSlim(1, 1)`).
- **Pagination Bounds**: Inbox collection MUST fetch in bounded pages (`50` threads per page until exhausted or bounded safety cap) to guarantee predictable memory usage.
- **Windows Encoding**: All generated Markdown, JSON, CSV, and UTF-8 draft inputs MUST handle Windows encodings cleanly without mojibake or corrupted characters.

---

## Development Workflow & Quality Gates

1. **Gate 1 — Specification Approval (`specs/spec.md`)**: Finalize exact CLI commands, JSON schemas (`triage-config.json`, `snapshot.json`, `triage-plan.json`, `triage-runs.jsonl`), 9-column `tracker.csv` contract, and live `gmail` CLI output formats before designing components.
2. **Gate 2 — Architecture & Task Graph Approval (`specs/plan.md`, `specs/tasks.md`)**: Approve C# interface boundaries, Architectural Decision Records (ADRs), and non-linear task dependency graph before writing feature code.
3. **Gate 3 — Implementation, Verification & Human PR Merge**:
   - Work strictly on dedicated feature branches created directly from updated `main`.
   - Use small, atomic Conventional Commits (`feat:`, `fix:`, `security:`, `refactor:`, `test:`, `docs:`, `chore:`).
   - Enforce bounded 3-retry self-correction with rollback to a clean Git snapshot on unresolved failures.
   - Run automated CI (`.github/workflows/ci.yml`) on every push and Pull Request.
   - **Human-Only Merge**: Only the repository owner reviews, approves, and merges Pull Requests into `main` on GitHub.

---

## Governance

- This Constitution supersedes ad-hoc implementation shortcuts. Any deviation from these rules (including adding a new allowed Executor action or introducing a third-party NuGet package) requires an explicit Constitutional Amendment documented in a Pull Request and approved by the repository owner.
- Every Pull Request review and `specs/plan.md` checklist MUST verify compliance with both Layer 1 ([ENGINEERING_CONSTITUTION.md](./ENGINEERING_CONSTITUTION.md)) and Layer 2 (`specs/constitution.md`).

### Amendment History
- **1.1.1 (2026-12-27)**: Aligned handoff file terminology from `order-slip.json` to self-documenting `triage-plan.json` to match the `--plan` CLI contract in `specs/spec.md`.
- **1.1.0 (2026-12-27)**: Added Principle VIII (*Product-Grade Genericity, Pluggable Providers & Scalability*) to govern standalone bundling, sharing/commercialization, pluggable mail transports, and multi-tenant Phase 2 scalability.
- **1.0.0 (2026-12-27)**: Initial ratification aligned with Layer 1 Engineering Constitution and Email-Triage v2 blueprint.

**Version**: 1.1.1 | **Ratified**: 2026-12-27 | **Last Amended**: 2026-12-27
