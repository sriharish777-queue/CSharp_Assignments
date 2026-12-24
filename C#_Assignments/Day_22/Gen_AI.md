# Set 1 – IT Service Desk Team

## Business Scenario

A software support team is evaluating how Generative AI (GenAI) can assist engineers who handle incidents and prepare release notes. GenAI can reduce repetitive work, but its output must be verified by humans, and sensitive information must be protected.

## Task 1: Classification of GenAI Activities

| No. | Activity | Classification | Justification |
|---|---|---|---|
| 1 | Summarising an incident ticket | Suitable | Produces a concise overview of the issue, impact and actions taken, provided sensitive information is removed. |
| 2 | Drafting release notes | Suitable | Converts verified change descriptions into clear, readable release notes. |
| 3 | Deciding who receives a production access grant | Unsuitable | Access decisions require authorised personnel, security policies and accountability. |
| 4 | Explaining an unfamiliar error message | Suitable | Suggests possible causes and troubleshooting approaches, which engineers must verify. |
| 5 | Approving a code change without review | Unsuitable | AI may overlook defects, security vulnerabilities or incorrect business logic. |
| 6 | Generating test-case ideas | Suitable | Suggests positive, negative, boundary and edge cases for engineers to evaluate. |
| 7 | Pasting customer data to get a faster answer | Unsuitable | Sharing confidential customer information with an unapproved AI tool can violate privacy and security policies. |
| 8 | Drafting user documentation | Suitable | Helps create clear instructions and explanations that can be checked against the actual software. |

Suitable activities still require an approved AI tool, appropriate data handling and human verification.

## Task 2: Three Suitable Use Cases

| Use case | Benefit | Risk | Human check required |
|---|---|---|---|
| Incident ticket summarisation | Saves time during incident handovers and helps engineers identify important details. | AI may omit critical information or invent a root cause. | Compare the summary with the original ticket and verified incident timeline. Remove sensitive information before submission. |
| Drafting release notes | Reduces writing effort and improves consistency across releases. | AI may describe unreleased features or incorrectly claim that defects were fixed. | Verify every change against approved work items, merged changes and the actual release version. |
| Generating test-case ideas | Helps engineers discover additional scenarios and improve test coverage. | Suggested tests may be redundant, incomplete or based on incorrect requirements. | Review the ideas against business requirements, define expected results and execute the selected tests. |

## Task 3: Three Unsuitable Use Cases

### 3.1 Deciding Production Access Grants – Accountability Risk

Generative AI should not independently decide who receives production access. It may misunderstand access policies, job responsibilities or approval requirements and recommend excessive permissions. Such decisions must follow role-based access control, the principle of least privilege and formal approval procedures. An authorised manager or security administrator must remain accountable for the final decision.

### 3.2 Approving Code Changes Without Review – Hallucination Risk

Generative AI can produce confident but incorrect explanations about code. It may claim that a change is safe even when the code contains defects or security vulnerabilities. Automatically approving changes based on AI output could introduce production incidents. Human peer review, automated tests and security checks are necessary before a change is approved and merged.

### 3.3 Pasting Customer Data into AI Tools – Privacy Risk

Customer information may include names, contact details, account information and confidential records. Sending such information to an unapproved AI tool can expose sensitive data or violate organisational policies and applicable privacy requirements. Engineers should use anonymised or synthetic data whenever possible and only process necessary customer information through explicitly authorised systems with appropriate safeguards.

## Task 4: Traditional AI vs Generative AI

Traditional AI generally focuses on recognising patterns, classifying information, making predictions or supporting decisions. Generative AI learns patterns from data to create new content such as text, code, images or summaries. Both can make mistakes, but their typical outputs and purposes differ.

| Aspect | Traditional AI | Generative AI |
|---|---|---|
| Main purpose | Classification, prediction or decision support | Creation of new content |
| Typical output | Category, score or prediction | Text, code, image or summary |
| Service desk example | Classifies an incident ticket as a network, database or application issue. | Generates a readable incident summary from verified ticket details. |

**Traditional AI example:** A ticket classification system analyses incoming support tickets and predicts the appropriate support category so that tickets can be routed to the relevant team.

**Generative AI example:** An engineer provides sanitised incident details to an approved AI tool, which drafts a summary containing the reported issue, troubleshooting actions and current status. The engineer verifies the draft before sharing it.

## Conclusion

Generative AI is useful for summarisation, documentation, explanations and test-case generation in an IT service desk. However, it should support engineers rather than replace human judgement in security-sensitive or accountable decisions. Human verification, privacy protection and adherence to organisational policies are essential for responsible AI adoption.
