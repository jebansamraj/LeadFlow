# LeadFlow

CRM and sales pipeline demo planned with ASP.NET Core MVC, .NET 10, EF Core and SQL Server.

## Planned demo capabilities
- Lead capture with validation and normalized email addresses
- Search by contact, company and email
- Pipeline stages: New, Contacted, Qualified, Proposal, Won and Lost
- Expected deal value and follow-up tracking
- Activity history and pipeline summaries
- Service-layer separation and EF Core query optimization

## Local setup
Install .NET 10 SDK and SQL Server LocalDB. Restore packages, create an EF Core migration, update the database, and run the web project.

Portfolio demonstration only. Add authentication, role-based access, privacy controls, automated tests and audit retention policies before production. Use fictional contact data.
