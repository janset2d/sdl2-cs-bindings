# Triage Labels

Date: 2026-12-26

What the labels on this repository's issues mean. Every new issue starts at `needs-triage`; the
rest describe where it went from there.

| Label | Meaning |
|---|---|
| `needs-triage` | Filed, not yet evaluated. The maintainer decides what it is and where it goes. |
| `needs-info` | Evaluated, but it cannot move until the reporter answers something. Stale ones are closed. |
| `ready-for-human` | It needs a person: a design call, a canon change, or a judgement that the issue cannot state for you. A pull request that waits for a decision of the maintainer has it too, until the answer. |
| `ready-for-agent` | Specified enough that the work is mechanical — the change, the files, and the passing condition are all named in the issue. |
| `type:bug` | Behaviour that contradicts what is documented. |
| `type:enhancement` | Something the packages do not do yet. |
| `type:documentation` | Only prose changes. |
| `type:question` | A usage question. Answered, then closed. |
| `type:good first issue` | Small, self-contained, and does not require reading the generator to start. |
| `type:help wanted` | Would be welcome from anyone; not on the maintainer's own queue. |
| `type:duplicate`, `type:invalid`, `type:wontfix` | Closed, with the reason in a comment. |

`ready-for-human` and `ready-for-agent` split what can move on by what
kind of attention the work needs, not by who is allowed to take it. Anyone may pick up either.
