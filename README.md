
# Sveznalica

Sveznalica is a web-based quiz application developed as a university project using C#, ASP.NET MVC and MySQL.

The application allows users to create an account, participate in quizzes, track their results and compete with other users. It also includes administrative functionality for managing the application's content.

## Features

- User registration and login
- User and administrator roles
- Quiz participation
- Categories and difficulty filtering
- Results tracking
- Leaderboards
- Challenge system
- Team functionality
- User profiles and statistics
- Administration panel
- CRUD operations for quizzes, categories, questions and answers

## Technologies

- C#
- ASP.NET MVC
- MySQL
- HTML
- CSS
- Bootstrap
- JavaScript

## Project Structure

The application follows the MVC architecture and separates the application into:

- Models
- Views
- Controllers
- Data access
- Filters
- Helpers

## Local setup (Windows)

This is a university project using classic ASP.NET MVC on .NET Framework 4.7.2, not ASP.NET Core.

1. Install Visual Studio with the ASP.NET and web development workload, the .NET Framework 4.7.2 targeting pack, and MySQL.
2. Clone the repository and create a fresh, empty development database named `sveznalica`. Import `Projekt/database/Dump20260409.sql` into that database. The script recreates tables; do not run it against an existing database with data you need to keep.
3. Create a dedicated local MySQL application user with access only to that database. Set the environment variable `SVEZNALICA_CONNECTION_STRING` to your own connection string before starting Visual Studio, for example:

   ```text
   server=localhost;port=3306;database=sveznalica;uid=sveznalica_app;pwd=YOUR_LOCAL_PASSWORD;
   ```

   Never commit actual credentials. Restart Visual Studio after changing environment variables.
4. Open `Projekt.sln`, restore NuGet packages, select IIS Express and start the project.
5. Register a new account. The development dataset contains quiz content but no pre-created users. To test administration locally, use your database administration tool to set the role of your own new account to `Admin`, then sign in again.

## Security and development notes

New accounts use salted PBKDF2-HMAC-SHA256 password hashes. Existing legacy hashes can be upgraded on successful authentication. Use fresh passwords for test accounts. The project is intended for local educational use; it is not presented as a production-ready deployment.

## Purpose

The project was developed as part of my Computer Science studies and gave me practical experience with backend development, relational databases, authentication, authorization and building a complete web application using the MVC architecture.

![Home page after signing in](Snimka%20zaslona%202026-08-31%20170124.png)

![Quiz management for administrators](Snimka%20zaslona%202026-08-31%20170142.png)

![Choosing a quiz by category and difficulty](Snimka%20zaslona%202026-08-31%20170157.png)

![Answering a quiz question](Snimka%20zaslona%202026-08-31%20170311.png)

![User profile with results](Snimka%20zaslona%202026-08-31%20170340.png)







## Author

**Luka Mikac**  
Computer Science student
