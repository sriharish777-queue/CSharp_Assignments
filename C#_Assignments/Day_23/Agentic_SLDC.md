# Business Scenario

A product team wants an AI agent to implement a new “buy two, get 10 percent off” rule in an existing C# checkout service. The agent follows an Agentic Software Development Life Cycle (SDLC), with human supervision and controlled tool access.

## Task 1 – Agentic SDLC Flow Diagram

```mermaid
flowchart TD
    A[Understand requirement] --> B[Inspect repository and existing checkout rules]
    B --> C[Prepare implementation plan and acceptance criteria]
    C --> D{Product owner and tech lead approve plan?}
    D -->|No| C
    D -->|Yes| E[Create feature branch and implement discount]
    E --> F[Write and run unit and regression tests]
    F --> G{All tests pass?}
    G -->|No| E
    G -->|Yes| H[Prepare merge request and draft documentation]
    H --> I{Peer reviewer approves code and QA verifies tests?}
    I -->|No| E
    I -->|Yes| J[Maintainer merges approved changes]
    J --> K[Finalize documentation and update issue]
```

The agent reads the existing checkout code, proposes a plan, implements the approved change on a feature branch, runs tests, and prepares a merge request. Failed tests or review feedback trigger another implementation cycle. Documentation records the final behaviour.

**Example acceptance criteria (assumptions requiring product owner approval):** Two or more eligible items receive 10% off their eligible subtotal. One eligible item receives no discount. For two eligible items costing ₹100 each, the discount is ₹20 and the final subtotal is ₹180. Eligibility, rounding, discount stacking and whether discounts apply per pair or to all eligible items must be confirmed before implementation.

## Task 2 – Agent Tools and Permissions

| Tool | Read-only actions | Actions requiring approval |
|---|---|---|
| Repository (Git/GitLab) | Read source files, inspect history, view diffs | Create feature branch, edit files, commit, push and open merge request |
| Test runner (.NET/NUnit) | Read existing tests and test reports | Run approved local test commands in an isolated environment; approval may be granted with the implementation plan |
| Issue tracker | Read requirements, acceptance criteria and issue status | Add comments, update status or close the issue |

The agent must never merge its own changes or access production systems. Repository modifications and test execution must remain within the approved scope.

## Task 3 – Human-in-the-Loop Checkpoints

| Checkpoint | Approver | Responsibility |
|---|---|---|
| Requirements and acceptance criteria | Product owner | Confirm discount eligibility, calculation and expected behaviour |
| Implementation plan | Technical lead | Approve design, affected files and tool permissions |
| Code review | Peer developer | Verify correctness, maintainability and error handling |
| Test verification | QA engineer | Verify boundary cases and regression results |
| Merge and completion | Repository maintainer | Merge only after approvals and passing checks; authorize final issue update |

## Task 4 – Three Guardrails

1. **No direct commits to main:** All changes must be made on an approved feature branch and merged through a reviewed merge request. Branch protection must enforce this rule.
2. **No production data access:** Use synthetic test data only. The agent must not access customer records, payment details, production credentials or production databases.
3. **Mandatory test run:** Unit and regression tests must pass before merging. Test cases must cover one item, two items, more than two items, empty carts, ineligible items and existing discount behaviour. A failed test blocks the merge.

## Task 5 – Agentic AI vs. a Simple Chatbot

| Simple chatbot | AI agent |
|---|---|
| Suggests code based on a prompt | Inspects the existing repository and plans changes |
| Usually provides a text response | Uses authorized tools to edit files and execute tests |
| Depends on the developer to apply and verify suggestions | Uses test results and review feedback to revise its implementation |
| Does not independently complete the development workflow | Coordinates multiple SDLC stages within approved permissions |

For example, a chatbot may provide a C# discount calculation snippet. An AI agent can inspect the checkout service, identify where the discount belongs, propose a plan, implement the approved change, run tests and prepare documentation and a merge request. Human reviewers remain responsible for approving the business rules and final changes.

## Conclusion

Agentic AI can reduce repetitive development work and improve consistency by connecting requirements, implementation, testing and documentation. Human approval, restricted permissions and mandatory testing ensure that the checkout discount is introduced responsibly without unintended changes to existing behaviour.

*This is a proposed workflow, not evidence of an implemented or tested checkout change. The existing checkout repository was not supplied.*
