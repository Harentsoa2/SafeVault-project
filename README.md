# SafeVault Secure Code Project

SafeVault is a secure ASP.NET Core MVC application created to demonstrate secure coding practices, input validation, SQL injection prevention, authentication, authorization, role-based access control, and vulnerability testing.

## Features

- Secure user input form
- Username validation
- Email validation
- SQL injection prevention
- Parameterized SQL queries
- Login system
- Password hashing with BCrypt
- Cookie authentication
- Role-based authorization
- Admin dashboard protected by role
- XSS risk reduction through Razor encoding
- Anti-forgery token protection
- Security headers
- Unit tests for authentication and security behavior

## Demo Accounts

Admin account:

```text
Username: admin
Password: Admin123!
```

Normal user account:

```text
Username: normaluser
Password: User123!
```

## How to Build

```bash
cd SafeVault
dotnet restore
dotnet build
```

## How to Run

```bash
dotnet run
```

Then open `/Account/Login` in the browser.

## How to Run Tests

```bash
cd SafeVault.Tests
dotnet restore
dotnet test
```

## Activity 1: Secure Code for Input Validation and SQL Injection Prevention

In Activity 1, I created secure input validation for the SafeVault application. The application validates user input using data annotations such as `Required`, `StringLength`, `EmailAddress`, and `RegularExpression`.

The application prevents SQL injection by using parameterized SQL queries. User input is passed through SQL parameters such as `@Username` and `@Email`, instead of being concatenated into SQL strings.

## Activity 2: Authentication and Authorization

In Activity 2, I added authentication and role-based authorization to SafeVault. The application verifies usernames and passwords during login. Passwords are not stored in plain text. They are hashed using BCrypt before being saved in the database.

The application uses cookie authentication. When a user logs in successfully, the system creates claims for the username and role.

Role-based access control is implemented with two roles:

- admin
- user

The Admin Dashboard is protected with `[Authorize(Roles = "admin")]`. Only users with the admin role can access it.

## Activity 3: Debugging and Resolving Security Issues

In Activity 3, I debugged and secured the SafeVault application against common vulnerabilities.

### Vulnerabilities Identified

1. SQL injection risks caused by unsafe SQL query construction.
2. XSS risks caused by unsafe output handling of user-generated content.
3. Weak validation that could allow malicious characters in form fields.
4. Error messages that could expose too much internal information.

### Fixes Applied

To fix SQL injection risks, all database operations use parameterized SQL queries.

To reduce XSS risks, the application avoids `Html.Raw()` when displaying user-generated content. Razor output encoding is used when displaying usernames and emails.

To improve input security, validation attributes were added:

- Required
- StringLength
- EmailAddress
- RegularExpression

To improve general security, HTTP security headers were added in `Program.cs`:

- X-Content-Type-Options
- X-Frame-Options
- Referrer-Policy

## Tests Completed

1. SQL injection-style username input is rejected.
2. Script tag input is rejected.
3. Invalid email input is rejected.
4. Valid user input passes validation.
5. Parameterized queries save users correctly.
6. SQL injection-like search input does not return all users.
7. Passwords are stored as hashes, not plain text.
8. Invalid login attempts fail.
9. Valid login attempts succeed.

## Copilot Assistance Summary

Microsoft Copilot assisted throughout the SafeVault project.

In Activity 1, Copilot helped generate secure code for input validation and SQL injection prevention. It helped create the input model, validation attributes, and parameterized database queries.

In Activity 2, Copilot helped implement authentication and authorization. It assisted with cookie authentication, BCrypt password hashing, login logic, claims, roles, and RBAC protection for the Admin Dashboard.

In Activity 3, Copilot helped identify and fix security vulnerabilities such as SQL injection risks and XSS risks. It suggested replacing unsafe SQL patterns with parameterized queries, avoiding unsafe output rendering, and adding tests for SQL injection and script injection attempts.

## GitHub Submission

Create a public GitHub repository named `SafeVault`, upload this project, and submit the repository URL for peer review.
