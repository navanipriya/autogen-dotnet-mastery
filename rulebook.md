# Phase 1, Day 2: Architectural Topology Rulebook

## 1. Team Persona Constraints
* **ArchitectAgent:** Restrained strictly to macro-architecture design, interface construction (`public interface`), and Data Transfer Objects (DTOs). It is physically banned from writing method bodies or concrete logic.
* **EngineerAgent:** Restrained to implementing contracts provided by the Architect. It cannot alter the architecture or design interfaces.
* **QaAgent:** Restrained to evaluation, code compilation verification, and test execution. It acts as the final gatekeeper.

## 2. Finite State Machine (FSM) Graph Definition
The runtime environment must programmatically enforce the following state transition matrix. Any message broadcast outside these mapped edges will throw a routing exception.

```text
+-------------------+-------------------+-------------------+
| Source State      | Allowed Transition| Target State      |
+-------------------+-------------------+-------------------+
| [User / Input]    | ------>           | [ArchitectAgent]  |
| [ArchitectAgent]  | ------>           | [EngineerAgent]   |
| [EngineerAgent]   | ------>           | [QaAgent]         |
| [QaAgent]         | (If Build Fails)  | [EngineerAgent]   |
| [QaAgent]         | (If Build Passes) | [User / Terminal] |
+-------------------+-------------------+-------------------+

## 3.  Rules of Engagement & Edge Logic
* **The Anti-Bypass Rule:** The EngineerAgent has no outbound edge to the User. It is structurally impossible for the engineer to deliver unverified code to the client.

* **The ReAct Loop Boundary:** If the QaAgent detects a failure, it returns the error log to the EngineerAgent. The EngineerAgent must immediately consume the error, modify the script, and return it only to the QaAgent. This loop is allowed to iterate a maximum of 3 times before throwing a timeout exception.

* **The Termination Protocol:** Only the QaAgent is permitted to issue the TERMINATE string command. No other agent can end the conversation thread.