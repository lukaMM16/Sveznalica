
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

<img width="2877" height="1380" alt="Snimka zaslona 2026-08-31 170105" src="https://github.com/user-attachments/assets/afa8a8c4-78dc-4824-b9d0-18a0275713b9" />
<img width="2878" height="1440" alt="Snimka zaslona 2026-08-31 170124" src="https://github.com/user-attachments/assets/8f72149e-7ee4-4e6e-9063-3c32ff095225" />
<img width="2863" height="1382" alt="Snimka zaslona 2026-08-31 170142" src="https://github.com/user-attachments/assets/51b19fdd-68c8-4818-bdbb-cdf4787991c5" />
<img width="2878" height="1394" alt="Snimka zaslona 2026-08-31 170157" src="https://github.com/user-attachments/assets/ce137a4b-e4fa-4987-8783-868eb4ddd627" />
<img width="2854" height="1382" alt="Snimka zaslona 2026-08-31 170250" src="https://github.com/user-attachments/assets/e2094cd3-8e04-4124-882e-bd7b6e432f85" />
<img width="2868" height="1400" alt="Snimka zaslona 2026-08-31 170311" src="https://github.com/user-attachments/assets/c394a75b-0685-4dad-8646-d2904ae850dd" />
<img width="2859" height="1387" alt="Snimka zaslona 2026-08-31 170340" src="https://github.com/user-attachments/assets/603a9472-e08e-4d20-8168-012d188b151e" />







## Author

**Luka Mikac**  
Computer Science student
