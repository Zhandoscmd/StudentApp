# StudentApp

ASP.NET Core MVC (.NET 10) жобасы: студенттер тізімі, іздеу, пагинация, сурет жүктеу және Identity арқылы рөлдермен қорғау (Admin / Student).

## Жүйелік талаптар

- .NET 10 SDK
- Visual Studio 2026 (немесе `dotnet` CLI)
- Дерекқор: SQLite (бөлек орнату керек емес)

## Іске қосу (Development)

1. Репозиторийді клондау:
   ```
   git clone <GitHub сілтемесі>
   cd StudentApp
   ```
2. Admin құпиясөзін User Secrets-ке жазу (репозиторийге түспейді):
   ```
   dotnet user-secrets init
   dotnet user-secrets set "SeedAdmin:Password" "<өз құпиясөзің>"
   ```
3. Жобаны іске қосу:
   ```
   dotnet run
   ```
   Қолданба іске қосылғанда миграциялар автоматты орындалады, `Admin` және `Student` рөлдері мен Admin пайдаланушы (`admin@studentapp.kz`) жасалады.

## Конфигурация және құпиялар

| Параметр | Development | Production |
|---|---|---|
| `ConnectionStrings:Default` | `appsettings.json` | environment variable `ConnectionStrings__Default` |
| `SeedAdmin:Password` | User Secrets | environment variable `SeedAdmin__Password` |

Нақты құпия мәндер репозиторийге салынбайды. `appsettings.Production.json`, `*.db` және `wwwroot/uploads/` файлдары `.gitignore` арқылы алынып тасталған.

## Миграциялар

Қолданба іске қосылғанда `Database.Migrate()` автоматты орындалады. Қолмен орындау үшін:

```
dotnet ef database update
```

## Рөлдер

- **Кірмеген пайдаланушы:** тек кіру және тіркелу беттері.
- **Student:** студенттер тізімін және толық мәліметін көреді.
- **Admin:** студентті қосады және өзгертеді (сурет жүктеуді қоса).

## Жариялау (Release)

```
dotnet publish -c Release -o ./publish
```

Production ортасында іске қосу (PowerShell):

```
$env:ASPNETCORE_ENVIRONMENT="Production"
$env:ConnectionStrings__Default="Data Source=prod_students.db"
$env:SeedAdmin__Password="<құпиясөз>"
dotnet ./publish/StudentApp.dll
```

IIS-те іске қосқанда: .NET Hosting Bundle орнатылады, Application Pool үшін **No Managed Code** таңдалады, ал environment variable-дарды сервер конфигурациясында береді.

## Production қауіпсіздігі

- Developer Exception Page тек Development ортасында қосылған.
- Production-да `UseExceptionHandler("/Home/Error")`, `UseHsts()` және `UseHttpsRedirection()` қолданылады. Пайдаланушыға Stack Trace көрсетілмейді.
- Файл жүктеу: тек `.jpg`, `.jpeg`, `.png`, ең көбі 2 МБ, файл аты `Guid` арқылы жасалады.
- Барлық