# СпортПрокат

«СпортПрокат» – учебное приложение для пункта проката спортинвентаря. В нём можно посмотреть каталог, забронировать инвентарь, оформить выдачу и возврат. Также в системе ведётся учёт платежей, договоров, чеков и ремонтов.

Приложение написано на C# с использованием Windows Forms. Данные хранятся в MySQL. Для подключения используется пакет `MySql.Data`, для выгрузки каталога в Excel – `ClosedXML`.

## Кейс 6. Автоматическая сборка и тестирование

Цель кейса – настроить автоматическую проверку проекта после отправки изменений на GitHub. Для этого исходный код размещён в репозитории, а команды сборки и тестирования записаны в файле `ci.yml`.

## Что находится в проекте

```text
SportProkat-case6/
├── .editorconfig
├── .gitignore
├── README.md
├── SportProkat.sln
├── SportProkat.slnx
├── .github/
│   └── workflows/
│       └── ci.yml
├── Checks/
│   ├── Checks.csproj
│   └── Program.cs
├── Database/
│   └── Dump20261129.sql
└── SportProkat/
    ├── AppContainer.cs
    ├── Form1.cs
    ├── Form1.Designer.cs
    ├── Form1.resx
    ├── Program.cs
    ├── RentalNotesForm.cs
    ├── RentalNotesForm.Designer.cs
    ├── RentalNotesForm.resx
    ├── SportProkat.csproj
    ├── Data/
    │   ├── Database.cs
    │   └── Repository.cs
    ├── Models/
    │   ├── AppSettings.cs
    │   └── UserSession.cs
    ├── Properties/
    │   ├── Resources.Designer.cs
    │   └── Resources.resx
    ├── Services/
    │   ├── AccountService.cs
    │   ├── AuthService.cs
    │   ├── ExportService.cs
    │   ├── Passwords.cs
    │   ├── PrintService.cs
    │   ├── RentalService.cs
    │   └── SimpleCipher.cs
    └── Views/
        ├── AdminScreen.cs
        ├── AdminScreen.Designer.cs
        ├── AdminScreen.resx
        ├── BookingScreen.cs
        ├── BookingScreen.resx
        ├── CatalogScreen.cs
        ├── CatalogScreen.resx
        ├── EntryDialog.cs
        ├── EntryDialog.resx
        ├── LoginScreen.cs
        ├── LoginScreen.resx
        ├── RecordsScreen.cs
        ├── RecordsScreen.resx
        ├── RegisterScreen.cs
        ├── RegisterScreen.resx
        ├── SettingsScreen.cs
        ├── SettingsScreen.resx
        ├── UiScreen.cs
        ├── UiScreen.resx
        ├── UsersScreen.cs
        └── UsersScreen.resx
```

| Файл или папка | Для чего нужен |
| --- | --- |
| [SportProkat.sln](SportProkat.sln) | Решение Visual Studio. Объединяет приложение и проект с автотестами. Этот файл используется при сборке в GitHub Actions. |
| [SportProkat.slnx](SportProkat.slnx) | То же решение в новом формате Visual Studio. |
| [SportProkat/SportProkat.csproj](SportProkat/SportProkat.csproj) | Настройки приложения, версия .NET и список пакетов NuGet. |
| [SportProkat/Program.cs](SportProkat/Program.cs) | Точка входа в приложение. |
| [SportProkat/Views](SportProkat/Views) | Экраны входа, регистрации, каталога, бронирования, учёта и настройки приложения. |
| [SportProkat/Data](SportProkat/Data) | Код подключения к MySQL и запросы к БД. |
| [SportProkat/Services](SportProkat/Services) | Код авторизации, работы с арендой, печати документов и экспорта в Excel. |
| [SportProkat/Models](SportProkat/Models) | Настройки приложения и данные о текущем пользователе. |
| [Checks/Checks.csproj](Checks/Checks.csproj) | Настройки проекта автотестов. Он использует часть классов основного приложения. |
| [Checks/Program.cs](Checks/Program.cs) | Девять автотестов и вывод их результатов. |
| [Database/Dump20261129.sql](Database/Dump20261129.sql) | Дамп для восстановления БД со структурой и данными. |
| [.github/workflows/ci.yml](.github/workflows/ci.yml) | Настройки GitHub Actions. В файле указаны условия запуска и шаги проверки. |
| [.gitignore](.gitignore) | Исключает из Git папки сборки, временные файлы Visual Studio, локальные настройки и другие дампы. |

## Как работает проверка на GitHub

Проверка запускается после отправки коммитов (`push`), при открытии или обновлении запроса на слияние (`pull request`). Её можно запустить вручную во вкладке **Actions** через **Run workflow**.

| Шаг | Что происходит |
| --- | --- |
| Получение исходного кода | `actions/checkout` загружает файлы репозитория. |
| Установка .NET | `actions/setup-dotnet` подготавливает .NET 8 на Windows. |
| Восстановление зависимостей | `dotnet restore` загружает пакеты NuGet для обоих проектов. |
| Сборка | `dotnet build` собирает приложение и проект автотестов в режиме Release. |
| Автотесты | `dotnet run` запускает проверки паролей, регистрации, прав пользователей и обработки почты. Для этих проверок подключение к MySQL не требуется. |
| Сохранение сборки | После успешных тестов `dotnet publish` подготавливает файлы приложения. Их можно скачать в разделе **Artifacts** под названием **SportProkat-Windows**. |

Чтобы увидеть результат, откройте **Actions → Сборка и автотесты**, выберите запуск и раскройте шаг **Выполнить автотесты**. При успешной проверке в журнале будет строка `Проверок пройдено: 9`.

## Как собрать проект на компьютере

Для сборки нужны Windows и .NET 8 SDK. Решение можно открыть в Visual Studio или выполнить команды из папки с файлом `SportProkat.sln`.

```powershell
dotnet restore SportProkat.sln
dotnet build SportProkat.sln --configuration Release --no-restore
dotnet run --project Checks/Checks.csproj --configuration Release --no-build
```

## Как запустить приложение с БД

1. Импортируйте `Database/Dump20261129.sql` в локальный MySQL 8 через MySQL Workbench. Если на компьютере уже есть рабочая БД «СпортПрокат», перед импортом сохраните её резервную копию.
2. Проверьте, что на сервере есть учётные записи MySQL, используемые приложением. Дамп восстанавливает таблицы, представления, триггеры и данные. Учётные записи сервера MySQL настраиваются отдельно.
3. Укажите пароли учётных записей `app_reader` и `app_register` в полях `ReaderPassword` и `RegisterPassword` локального файла `%LOCALAPPDATA%\SportProkat\settings.json`.
4. Запустите проект `SportProkat` в Visual Studio или распакуйте сборку из GitHub Actions и откройте `SportProkat.exe`. Для запуска скачанной сборки на компьютере нужна среда .NET 8 Desktop Runtime.
5. В окне **Настройки подключения** проверьте сервер, порт и имя БД. Для локального MySQL обычно используются адрес `127.0.0.1` и порт `3306`.

Дамп содержит данные учебной БД, поэтому репозиторий закрытый. Файл с локальными паролями в Git не добавляется.
