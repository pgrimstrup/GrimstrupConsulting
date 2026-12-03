---
title: Using AI in software development to improve productivity, security and quality
date: 2026-12-04
author: Paul Grimstrup
summary: AI can speed up understanding, implementing and checking a change. Whether it actually helps depends on how you assign the work and how you measure the result through review and release.
---

A developer asks an AI assistant to add an endpoint. Within a minute, it produces a handler, a set of tests and a summary for the pull request. The code compiles. The tests pass. During review, someone notices that the handler authorises the caller to use the endpoint but never checks whether the requested record belongs to the caller’s organisation.

How productive was that minute? It depends on how much time the change takes to verify and correct, and whether the team catches the mistake before release. Now imagine using the same assistant earlier in the process to identify the trust boundary, list the cases the tests need to cover and find an existing endpoint that handles authorisation correctly. The tool can help with both jobs. The way you assign the work determines what you get back.

AI can improve software development by reducing the effort needed to understand a system, implement a change and check the result. The best way to judge it is to follow the work through review and release, where speed, security and quality meet.

## What the productivity studies actually measured

The headline numbers on AI coding productivity describe different kinds of work. Some experiments measure how long a developer takes to finish a defined task. Others count completed work in a business setting. Those outcomes answer different questions, so it’s worth looking at the study design alongside the result.

| Study | What researchers measured | Result |
|---|---|---|
| Peng and colleagues, GitHub Copilot experiment | Time to implement a JavaScript HTTP server in a controlled experiment | Developers with Copilot completed the task **55.8% faster** than the control group, as reported by the authors. [microsoft.com](https://www.microsoft.com/en-us/research/publication/the-impact-of-ai-on-developer-productivity-evidence-from-github-copilot/) |
| Cui and colleagues, workplace field experiments | Completed tasks across randomised experiments at Microsoft, Accenture and an unnamed Fortune 100 company | Across **4,867 developers**, the combined estimate was **26.08% more completed tasks** among developers using the assistant. The authors reported that individual experiments produced noisy estimates. [economics.mit.edu](https://economics.mit.edu/sites/default/files/inline-files/draft_copilot_experiments.pdf) |
| Becker and colleagues, METR open-source study | Time spent by **16 experienced developers** on **246 tasks** in mature repositories they already knew | Allowing AI increased completion time by **19%** in that early-2025 setting. After doing the work, developers estimated that AI had reduced their time by **20%**. [arxiv.org](https://arxiv.org/abs/2507.09089) |

A defined exercise with a clear finish line gives an assistant a different problem from a change in a mature repository, where the work includes compatibility constraints, project conventions and context a maintainer already knows. The workplace study shows that gains can extend into everyday development. METR shows why it pays to measure your own workflow, even when using the tool feels faster. In a later update, METR reported that developers were becoming more selective about which tasks they were willing to attempt without AI, complicating efforts to estimate the effect of newer tools.

## Productivity starts with choosing the right work

Suppose you inherit an ASP.NET Core service and need to change how it handles duplicate requests. You could ask an assistant to implement idempotency immediately. A more useful opening is to ask it to trace a request from the endpoint through the application service to persistence, identify where retries happen and point to the files supporting its explanation. That gives you a map you can check before deciding which behaviour needs to change.

Implementation is easier to delegate once the boundaries are clear. You can point the assistant to an existing handler, specify which contracts must stay compatible and define how the system should respond to repeat requests. Ask it to change one path, then inspect the diff. If it introduces a new abstraction or moves responsibility between layers, you can judge that decision while the change is still small enough to reason about.

The same approach works for routine tasks such as mapping data between types, updating repetitive call sites and drafting release notes from a reviewed diff. Give the tool a representative example, instruct it to follow local conventions and decide how you will check the output. For a migration, that might mean building every affected consumer. For release notes, it means checking the draft against what the release actually changes, including any migration steps a customer needs to take.

A practical test before delegating is to ask how you would recognise a correct answer. If the answer is an existing contract, a small set of acceptance tests or a verifiable reference, the tool has a clear target. If correctness depends on tacit business rules or a decision the team has yet to make, use the assistant to surface questions and compare options. Settling those questions first gives the implementation somewhere to go.

## Use AI to strengthen security review

AI can help with defensive review by tracing where data enters the system, identifying where trust changes and highlighting decisions that deserve inspection. For a multi-tenant API, ask it to map how tenant identity is established, passed through the application and applied in database queries. For a pull request, ask it to flag changes to authorisation, secret handling, dependencies and the data written to logs. Require a file reference and an explanation for each finding so the reviewer can examine the actual code.

Generated code deserves the same scrutiny. In a study of security-related programming tasks, Neil Perry and colleagues found that participants using the AI assistant under test produced less secure code and were more likely to believe their code was secure. The study examined an older model in a specific experimental setting. Its practical lesson still applies to review: confidence in a suggestion gives you little evidence about whether a security control works. [arxiv.org](https://arxiv.org/abs/2211.03622)

Put the important checks into the normal delivery workflow. Use secret scanning, dependency scanning and static analysis in CI where appropriate. Keep human review for changes to sensitive boundaries such as authentication, authorisation and data access. Where a control can be expressed as an automated test, make that test part of the suite. This fits the approach in NIST’s Secure Software Development Framework, which integrates security practices throughout development. [csrc.nist.gov](https://csrc.nist.gov/pubs/sp/800/218/final)

The coding assistant also needs its own access boundaries. For client work, agree which tools may receive source code, logs or internal documents, and check how the service handles retention and access. Give tools only the permissions needed for the task. An assistant reviewing a local diff has little reason to hold production credentials or deployment access. Use synthetic data or a sanitised example when you need help with an issue that involves customer records.

## Improve quality through better tests and smaller changes

One of the best uses of an assistant is to ask what your tests are missing. Start with the requirement and ask for a short list of cases that would distinguish correct behaviour from plausible mistakes. For a scheduled job, that might include running twice after a retry, encountering a partially completed operation, or being cancelled during shutdown. Decide what should happen in each case before asking the assistant to write the tests.

That order matters when the same tool drafts both the implementation and the test suite. Both can inherit the same misunderstanding. A test for an ASP.NET Core endpoint might verify that the handler calls the repository with a tenant identifier, for example. An integration test that exercises the real query path can check the outcome that matters: a caller from one tenant receives no data belonging to another. For a bug fix, run the regression test against the old code and confirm it fails for the expected reason before checking that it passes with the fix.

AI can also help with maintenance work where preserving behaviour is central. Before refactoring a legacy component, use it to identify callers and outline the observable behaviour worth capturing in tests. Make the refactor in a focused change. If you discover a separate bug or decide to alter a public contract, give that change its own discussion and review. A reviewer can assess a focused refactor with a clear question in mind: does the system still behave as expected?

The same principle applies to documentation. Ask an assistant to draft an architecture decision record from the options the team genuinely considered. Record why the decision was made and what would justify revisiting it. A future maintainer benefits from knowing that a dependency was chosen for compatibility with an existing client, especially when the code alone makes another option look simpler.

## Measure the whole delivery process

A tool can save a developer time while creating extra work for their reviewer. If implementation goes faster but pull requests grow, the team may spend longer assessing them, resolving feedback and diagnosing problems after release. DORA’s 2025 research describes AI as amplifying existing organisational strengths and weaknesses. Its findings on throughput and stability reinforce the value of measuring outcomes across the delivery process. [State of AI-assisted Software Development 2025](https://dora.dev/research/2025/dora-report/)

Start with a workflow you can observe. Pick a recurring task such as adding API endpoints that follow an established pattern, updating dependencies or writing tests for reported bugs. Agree what counts as done, then compare similar changes with and without AI assistance where practical. Record differences in scope or familiarity with the codebase so a straightforward change and a difficult one don’t quietly become equivalent data points.

| What to track | What it helps you see |
|---|---|
| Active development time | Whether time saved on implementation exceeds time spent prompting, checking and correcting suggestions. |
| Time to merge | Whether the change gets through the overall development and review workflow sooner. |
| Review and rework effort | Whether the assistant saves work for the team or shifts it from the author to someone else. |
| Defects and rollbacks after release | Whether faster delivery is accompanied by regressions or instability. |
| Confirmed security findings | Whether the workflow helps catch real issues before release and how much effort it takes to verify reported issues. |

For a freelancer or a small team, tracking this can be as simple as keeping a short record alongside the work. Note where the assistant helped, what you had to correct and whether you would delegate the same task next time. When you have enough comparable work, look for patterns. You may find that AI helps you get oriented in unfamiliar code and draft tests while adding overhead to changes in a module you know well. That’s an actionable result even without a single productivity percentage for the whole business.

## A workflow you can try on your next change

Consider a client request to add an export to an existing application. You could use AI at each stage while keeping the change easy to verify.

1. **Define the behaviour.** Specify who may export data, which records and fields they can access, and what should happen when there is nothing to export. Confirm any unresolved business decisions with the client.
2. **Inspect the existing code.** Ask the assistant to locate similar exports, identify their authorisation checks and point to the tests that establish current behaviour. Verify those references.
3. **Plan the checks.** Write down the acceptance cases, including a successful export, denied access and an export with no matching records. Decide which checks need to run against the actual persistence layer.
4. **Implement a focused change.** Have the assistant follow the existing pattern for the endpoint or service. Inspect the diff and check that the output contains only the fields the client approved.
5. **Review and release.** Run the build, tests and security checks. Review the change against the original requirement and record any work the assistant saved or added.

Each step gives you something concrete to inspect: a requirement, a reference in the repository, an executable test, a small diff or a release result. If a suggestion goes wrong, you can correct it close to where it was introduced.

The most valuable result might be the hour you save navigating an unfamiliar service, or the question about data access that comes up before anyone writes the endpoint. Both improve the work. Judge the tool by how efficiently you can deliver a change you understand, can verify and are prepared to maintain.
