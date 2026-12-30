# Task & Project Tracker

A C# console application for tracking projects and their tasks, written for CET2007.

## Progress

- [ ] 1. Setup and models (`IsOverdue` still to be written)
- [ ] 2. Create, view, edit and delete
- [ ] 3. JSON saving
- [ ] 4. Logging (Observer)
- [ ] 5. Sorting (Strategy)
- [ ] 6. Searching
- [ ] 7. CSV report
- [ ] 8. Undo (Command)
- [ ] 9. Task dependencies
- [ ] 10. Final review

## Run and test

Needs the .NET 10 SDK or later. Open `TaskTracker.sln` in Visual Studio 2026, or run:

```
dotnet run --project TaskTracker
dotnet test TaskTracker.sln
```

## Projects

| Project | Contents |
|---|---|
| `TaskTracker` | Console menus only |
| `TaskTracker.Core` | All logic and rules |
| `TaskTracker.Tests` | MSTest unit tests |

## Class diagram

```mermaid
classDiagram
    class WorkItem {
        <<abstract>>
        +int Id
        +int ProjectId
        +string Title
        +string Assignee
        +DateOnly Deadline
        +Priority Priority
        +WorkStatus Status
        +CalculateUrgency(today)* int
        +IsOverdue(today) bool
        +CanChangeStatusTo(newStatus) bool
        +ChangeStatus(newStatus) void
        #CalculateBaseUrgency(today) int
    }
    class BugTask {
        +Severity Severity
        +CalculateUrgency(today) int
    }
    class FeatureTask {
        +int EffortPoints
        +CalculateUrgency(today) int
    }
    class Project {
        +int Id
        +string Name
        +string Description
    }
    class TrackerException {
        <<abstract>>
    }
    WorkItem <|-- BugTask
    WorkItem <|-- FeatureTask
    Project "1" <-- "0..*" WorkItem : ProjectId
    TrackerException <|-- ValidationException
    TrackerException <|-- InvalidStatusChangeException
```

## Status rules

`ToDo → InProgress → InReview → Done`. Review can send work back to `InProgress`,
and a `Done` task can be reopened to `InProgress`. Every other move is refused.

## Urgency score

Every unfinished task scores priority level × 10, plus 50 if overdue, 30 if due within
2 days, or 15 if due within 7 days. Then:

- a bug adds severity level × 10
- a feature adds its effort points (1 to 20)

A finished task scores 0.
