<div align="center">

# C# Developer Roadmap

### From first console app to production-ready .NET developer

<a href="https://dotnet.microsoft.com/">
  <img src="https://img.shields.io/badge/.NET-10-512BD4?logo=dotnet&logoColor=white" alt=".NET 10">
</a>
<a href="https://learn.microsoft.com/dotnet/csharp/">
  <img src="https://img.shields.io/badge/Language-C%23-68217A?logo=csharp&logoColor=white" alt="C Sharp">
</a>
<a href="https://git-scm.com/">
  <img src="https://img.shields.io/badge/Workflow-Git-F05032?logo=git&logoColor=white" alt="Git">
</a>
<a href="https://github.com/features/actions">
  <img src="https://img.shields.io/badge/CI-GitHub%20Actions-2088FF?logo=githubactions&logoColor=white" alt="GitHub Actions">
</a>

<br>

<a href="https://readme-typing-svg.demolab.com/">
  <img src="https://readme-typing-svg.demolab.com?font=Fira+Code&size=20&duration=3000&pause=850&color=8B5CF6&center=true&vCenter=true&width=720&lines=Learn+the+fundamentals.;Build+real+software.;Test+it.+Ship+it.+Improve+it." alt="Animated tagline: Learn the fundamentals. Build real software. Test it. Ship it. Improve it.">
</a>

<br>

**A practical, project-driven learning path for becoming a capable C# and .NET developer.**

[Start here](#-start-here) · [Roadmap](#-the-roadmap) · [Projects](#-portfolio-projects) · [Resources](#-learning-resources)

</div>

---

## 👋 Welcome

This repository is my public learning log as I grow from writing C# console applications to building, testing, and deploying production-quality .NET software.

The goal is not to collect tutorial certificates or rush through frameworks. It is to learn core concepts, apply them in progressively more realistic projects, and be able to explain the decisions behind my code.

> **Learning principle:** understand a concept → use it in a project → test it → document it → improve it.

## 🎯 Goals

- Build a strong foundation in C# and software engineering.
- Become comfortable with .NET, SQL, ASP.NET Core, and automated testing.
- Develop and deploy a complete application with professional engineering practices.
- Create a portfolio that makes my skills and decision-making easy to evaluate.
- Practice communicating technical work clearly through documentation, issues, and pull requests.

## 🚀 Start here

I am starting with a console application. I’ll build the first version with in-memory data, then add persistence and a web API as I learn the concepts needed for each step.

### Suggested setup

- A currently supported .NET SDK (this roadmap targets **.NET 10**; use another supported release if that is what your environment provides).
- Visual Studio or Visual Studio Code.
- Git and a GitHub account.
- A terminal and a willingness to read compiler errors.

Check the installed SDK:

```bash
dotnet --info
```

Create and run a console application:

```bash
dotnet new console -n LearningConsole
cd LearningConsole
dotnet run
```

## 🗺️ The roadmap

Move forward when you can build and explain the stage project—not just when you have watched the lessons. The time estimates are intentionally flexible; steady practice matters more than speed.

<details open>
<summary><strong>Stage 0 — Tools, Git, and the development loop</strong></summary>

**Objective:** Become comfortable creating, running, debugging, and saving a small project.

**Learn**
- .NET SDK, project files, the command line, and your IDE’s debugger
- Git basics: status, add, commit, branches, and pushing to GitHub
- How to read compiler errors and find answers in official documentation

**Build:** A tiny command-line task list or expense logger. Give it a README and commit the work in small, understandable steps.

**Ready to move on when:** You can create, run, debug, and commit a small C# project without copying a complete tutorial.

</details>

<details>
<summary><strong>Stage 1 — C# and programming fundamentals</strong></summary>

**Objective:** Learn to express a problem as clear, correct program logic.

**Learn**
- Variables, types, operators, strings, input, and output
- Conditions, loops, methods, parameters, and return values
- Arrays, lists, dictionaries, and basic collection operations
- Input validation, exceptions, and debugging
- Decomposing a problem and checking edge cases

**Build:** A console-based service-request tracker. Add, list, search, update, and remove requests; validate user input and save/load data from a file.

**Ready to move on when:** Invalid input is handled deliberately, and you can explain the main flow of the program.

</details>

<details>
<summary><strong>Stage 2 — Object-oriented C# and maintainable code</strong></summary>

**Objective:** Model a small business problem and separate its rules from the console interface.

**Learn**
- Classes, objects, properties, constructors, access modifiers, and encapsulation
- Interfaces and composition; inheritance where it genuinely fits
- Enums, records, nullable reference types, and basic generics
- Separation of responsibilities, naming, and refactoring

**Build:** Turn the tracker into a work-order console application with concepts such as `WorkOrder`, `Customer`, and `Technician`. Add rules for required fields and valid status changes.

**Ready to move on when:** Business rules are not buried inside console prompts, and you can change a rule without rewriting the whole application.

</details>

<details>
<summary><strong>Stage 3 — .NET application development</strong></summary>

**Objective:** Use common .NET tools and application patterns without losing sight of the fundamentals.

**Learn**
- Solutions, projects, NuGet packages, and project references
- LINQ and collection operations
- JSON serialization, file I/O, and configuration
- Logging and dependency injection
- Asynchronous programming with `async` and `await`

**Build:** Improve the console app with JSON persistence, configuration, useful logging, and an asynchronous import or export operation.

**Ready to move on when:** You can explain where configuration comes from, how dependencies are provided, and when asynchronous code is useful.

</details>

<details>
<summary><strong>Stage 4 — SQL and data persistence</strong></summary>

**Objective:** Store and query application data reliably.

**Learn**
- Relational databases, tables, keys, constraints, and relationships
- SQL: filtering, joins, grouping, indexes, and transactions
- Entity Framework Core: entities, `DbContext`, migrations, and queries
- Database design, pagination, and avoiding inefficient queries

**Build:** Persist customers, equipment, and work orders in **one** relational database. Start with SQL Server or PostgreSQL; learn the other later if your goals require it.

**Ready to move on when:** You can inspect the schema, write a useful SQL query, and describe how application objects map to stored data.

</details>

<details>
<summary><strong>Stage 5 — ASP.NET Core and HTTP APIs</strong></summary>

**Objective:** Make the application usable by clients other than its console interface.

**Learn**
- HTTP requests, responses, methods, status codes, and headers
- ASP.NET Core routing, controllers or minimal APIs, validation, and dependency injection
- REST conventions, pagination, and OpenAPI
- Authentication versus authorization
- Configuration and safe secret management

**Build:** Add an API for creating, viewing, updating, and closing work orders. Include validation, useful error responses, filtering, and an OpenAPI page for trying the endpoints.

**Ready to move on when:** You can trace a request from the API endpoint through the business rules to the database.

</details>

<details>
<summary><strong>Stage 6 — Automated testing and code quality</strong></summary>

**Objective:** Make changes safer and catch regressions automatically.

**Learn**
- Unit tests for business rules
- Integration tests for API and database behavior
- Test doubles, test data, and deterministic tests
- Formatting, analyzers, and reviewing code changes
- The purpose and limits of code coverage

**Build:** Test important status-transition rules and add integration tests for representative API endpoints. Configure GitHub Actions to build the solution and run tests on each change.

**Ready to move on when:** Your tests detect a broken business rule, and they run automatically in CI.

</details>

<details>
<summary><strong>Stage 7 — Application design, security, and reliability</strong></summary>

**Objective:** Make the application easier to change and safer to use.

**Learn**
- Layering, separation of concerns, and domain modeling
- Transactions, concurrency, and consistent data changes
- Authorization and least privilege
- Secure handling of credentials and user input
- Audit history, background jobs, retries, and reliable notifications
- Design patterns as tools for specific problems—not as a checklist

**Build:** Add requester, technician, and administrator roles; enforce permissions; record important status changes; and send assignment notifications through a background process.

**Ready to move on when:** You can explain the important design choices and how the application behaves when an operation fails.

</details>

<details>
<summary><strong>Stage 8 — Deployment and operations</strong></summary>

**Objective:** Make the application runnable and diagnosable outside your development machine.

**Learn**
- Docker fundamentals and environment-specific configuration
- CI/CD and deployment workflows
- Cloud hosting, managed databases, and deployment costs
- Structured logs, health checks, and basic monitoring
- Database migrations, backups, and recovery considerations

**Build:** Deploy a working API and database. Add a health endpoint, safe demo data, useful logs, and clear instructions for running the project locally.

**Ready to move on when:** Another developer can follow your instructions to run the project, and a reviewer can try a deployed demo.

</details>

<details>
<summary><strong>Stage 9 — Enterprise-level depth</strong></summary>

**Objective:** Learn how to make deliberate trade-offs as a system and team grow.

**Explore based on your goals**
- Modular monoliths, domain-driven design, and event-driven architecture
- Caching, queues, idempotency, rate limiting, and retry strategies
- Cloud identity, storage, networking, observability, and cost control
- Performance profiling and query optimization
- Threat modeling, dependency maintenance, and secure defaults
- Code review, technical proposals, incident response, and team workflows
- Distributed systems and microservices—after understanding their operational cost

**Build:** Choose one real limitation in the project and address it. For example, improve a measured slow query, add a queue for notifications, or create an audit report. Document the reason, alternatives, and validation.

**Ready to move on when:** You can explain the trade-offs and why a simpler design might be the better choice.

</details>

## 🧩 Portfolio projects

These projects are designed to grow with the roadmap. Keep early versions small; add complexity only when you have learned the concepts that justify it.

| Project | Skills demonstrated | Portfolio evidence |
|---|---|---|
| **Console Service-Request Tracker** | C# fundamentals, input validation, collections, file I/O, Git | Clear CLI flow, sample data, README, and focused commits |
| **Work-Order Management API** | ASP.NET Core, HTTP, SQL, EF Core, validation, testing | OpenAPI docs, database migrations, test suite, CI badge |
| **Service Desk Platform** *(flagship)* | Roles, permissions, audit history, background work, deployment, observability | Live demo, architecture diagram, seeded demo account, design notes |
| **Optional: API client or small dashboard** | Consuming an API, error handling, usability, end-to-end testing | Short walkthrough and a working flow from UI to API |

### Flagship application: Service Desk & Work Order Platform

**Problem:** Teams need a reliable way to report equipment issues, assign work, and track progress.

**Core features**
- Manage customers, equipment, service requests, and work orders
- Assign work and move it through a defined status workflow
- Add comments and record a history of important changes
- Search, filter, sort, and paginate results
- Protect actions with role-based authorization
- Notify the assigned technician
- Provide operational logs, health checks, and useful error responses

**Suggested implementation order**

```text
Console prototype
      ↓
Domain rules and automated tests
      ↓
Relational database and EF Core
      ↓
ASP.NET Core API and OpenAPI
      ↓
Authentication, authorization, and audit history
      ↓
CI, containerization, deployment, and monitoring
```

Keep it a **modular monolith** while that is sufficient. A well-tested, deployed application is a stronger learning outcome than several unfinished services.

## ✅ Progress tracker

Update this list as I complete each milestone. “Complete” means the project runs, the important behavior is tested, and I can explain how it works.

- [x] Set up .NET, an IDE, Git, and a GitHub repository
- [x] Build and document a small console application ([Expense-tracker](./Expense-tracker/))
- [ ] Complete the console service-request tracker
- [ ] Model work orders and enforce business rules
- [ ] Add JSON persistence, configuration, and logging
- [ ] Persist data in a relational database
- [ ] Build the ASP.NET Core API
- [ ] Add unit and integration tests
- [ ] Add CI with GitHub Actions
- [ ] Add authorization and audit history
- [ ] Deploy the flagship project
- [ ] Publish a polished README, demo, and architecture overview

## 🏆 What “portfolio-ready” means

For each project, aim to provide:

- A concise README explaining the problem, features, setup, and key decisions
- Screenshots, a short GIF, or a brief demo video where useful
- Clear steps to run the project locally
- Sample data that contains no real personal information
- Tests for important behavior and an automated build
- A simple architecture diagram for the flagship project
- Known limitations and a short list of sensible next steps
- A clean Git history that shows steady, understandable progress

## 📅 A sustainable study routine

For each study session:

1. Learn one concept from documentation, a course, or a book.
2. Apply it to the current project instead of only taking notes.
3. Test an important behavior or edge case.
4. Commit the work with a message that explains the change.
5. Write down what you learned and what still feels unclear.

At around **8–12 focused hours per week**, this roadmap may take roughly **9–15 months**. This is only a planning estimate: the goal is durable understanding, not a deadline.

## 📚 Learning resources

Prefer current, official documentation for version-sensitive details.

- [C# documentation](https://learn.microsoft.com/dotnet/csharp/)
- [.NET documentation](https://learn.microsoft.com/dotnet/)
- [C# beginner tutorials](https://learn.microsoft.com/dotnet/csharp/tour-of-csharp/tutorials/)
- [ASP.NET Core documentation](https://learn.microsoft.com/aspnet/core/)
- [Entity Framework Core documentation](https://learn.microsoft.com/ef/core/)
- [SQL learning paths](https://learn.microsoft.com/training/browse/?products=sql-server)
- [GitHub Actions documentation](https://docs.github.com/actions)
- [Git documentation](https://git-scm.com/doc)

## 🤝 Feedback and collaboration

Constructive feedback is welcome. Suggestions that include a reproducible issue, a clear explanation, or a helpful reference are especially useful.

If you are reviewing this repository:

- Please point out unclear code or documentation.
- Suggest improvements with the learning stage in mind.
- Explain trade-offs when recommending a different approach.

## 📌 Guiding principles

- Fundamentals before frameworks.
- Build small, working increments.
- Test behavior that matters.
- Prefer clarity over cleverness.
- Learn the reason behind a pattern before adopting it.
- Treat security, accessibility, and maintainability as part of software quality.
- Measure before optimizing.
- Finish and explain projects; don’t just start them.

---

<div align="center">

**Learn deliberately. Build consistently. Ship with confidence.**

*This roadmap is a living document. I’ll update it as my goals and experience grow.*

</div>
