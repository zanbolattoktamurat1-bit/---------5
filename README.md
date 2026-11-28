# Student Portal

ASP.NET Core MVC және ASP.NET Core Identity негізіндегі, SQLite дерекқорымен жұмыс істейтін студенттік портал.

## Технологиялар

- .NET 8 / ASP.NET Core MVC
- ASP.NET Core Identity
- Entity Framework Core 8
- SQLite
- Razor Views, HTML5, CSS3, JavaScript

## Файл құрылымы

```text
Controllers/
  AccountController.cs
  HomeController.cs
  StudentsController.cs
Data/
  ApplicationDbContext.cs
Models/
  ApplicationUser.cs
  StudentViewModel.cs
ViewModels/
  LoginViewModel.cs
  RegisterViewModel.cs
Views/
  Account/Login.cshtml
  Account/Register.cshtml
  Home/Index.cshtml
  Shared/_Layout.cshtml
  Students/Index.cshtml
wwwroot/css/site.css
wwwroot/js/site.js
Migrations/
Program.cs
appsettings.json
```

## Орнату

```powershell
dotnet tool install --global dotnet-ef
dotnet restore
dotnet ef migrations add InitialCreate
dotnet ef database update
dotnet run
```

Қолданба әдетте `https://localhost:7071` мекенжайында немесе терминалда көрсетілген HTTP/HTTPS адресінде ашылады.

## Admin аккаунтын қауіпсіз жасау

Admin құпиясөзі кодқа немесе GitHub репозиториясына жазылмайды. Жеке PowerShell сессиясында енгізіңіз:

```powershell
$env:Admin__Email = "admin@example.com"
$env:Admin__Password = "Admin123!A"
dotnet run
```

PowerShell терезесін жапқанда environment айнымалысы өшеді. Құпиясөзді ортақ файлда сақтамаңіз.

## Негізгі сценарийлер

1. Басты беттен **Тіркелу** батырмасын басыңыз.
2. Бірегей Email және Identity талаптарына сай құпиясөз енгізіңіз.
3. Жаңа пайдаланушыға автоматты түрде `Student` рөлі беріледі.
4. `Student` пайдаланушы тізімді көре алады, бірақ жою батырмасын көрмейді.
5. `Admin` пайдаланушы тізімге еніп, қолданыстағы пайдаланушыларды жоя алады.
6. Шығу батырмасы POST және antiforgery арқылы жұмыс істейді.

## Қауіпсіздік

- Құпиясөздер UserManager арқылы хэштеледі.
- Email қайталануы тексеріледі.
- Пайдаланушы рөлі тіркелу формасынан қабылданбайды.
- Пайдаланушылар бетін `[Authorize]` қорғайды.
- Delete әрекеті `[Authorize(Roles = "Admin")]` және `[ValidateAntiForgeryToken]` арқылы қорғалған.
- Logout әрекеті POST арқылы орындалады.

## Тексеру

- Student ретінде тіркеліп, пайдаланушылар тізімін ашыңыз.
- Жою батырмасы Student интерфейсінде жоқ екенін тексеріңіз.
- Қайталанатын Email және қате құпиясөзбен тіркелуді тексеріңіз.
- Шықпай тұрып `/Students` бетіне кіріп көріңіз.
- Admin environment айнымалыларымен іске қосып, жою әрекетін тексеріңіз.
