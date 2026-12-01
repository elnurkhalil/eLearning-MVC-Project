# eLearning MVC

Учебный сайт на ASP.NET Core MVC (.NET 8), Entity Framework Core и SQL Server.
Сайт содержит курсы, категории, преподавателей, отзывы и отдельную админку.

## Запуск

1. Установите .NET 8 SDK и SQL Server / SQL Server LocalDB. Для работы в IDE откройте `eLearning MVC/eLearning MVC.csproj` в Visual Studio.
2. Проверьте `ConnectionStrings:DefaultConnection` в `eLearning MVC/appsettings.json`. Сервер и имя базы должны соответствовать вашему подключению.
3. Импортируйте `Database/eLearning.bacpac` через SSMS: **Базы данных → Импорт приложения уровня данных**.
4. После импорта примените миграции к этой же базе. В Package Manager Console выберите проект **eLearning MVC** и выполните:

   ```powershell
   Update-Database
   ```

   Это также добавляет `IconCssClass`, если его ещё нет в импортированной базе. Новую миграцию создавать не нужно.
5. Запустите проект через HTTPS. Сайт находится на `/`, админка — на `/Admin`. Для админки требуется пользователь с ролью `Admin`.

Для сборки из терминала:

```sh
dotnet restore "eLearning MVC/eLearning MVC.csproj"
dotnet build "eLearning MVC/eLearning MVC.csproj"
dotnet run --project "eLearning MVC/eLearning MVC.csproj"
```

Без импорта `.bacpac` можно создать пустую базу через `Update-Database`, но в ней не будет содержимого и пользователей из экспорта.
`Database/UPDATE-DATABASE.sql` — прежний скрипт для конкретной предыдущей схемы. При стандартном запуске используйте миграции EF Core; выполнять оба способа подряд не требуется.

## Изображения

18 фотографий из присланного `img.zip` уже находятся в `eLearning MVC/wwwroot/img`. Они включены без дублирования.

Загруженные через админку изображения приложение хранит отдельно:

```text
%LOCALAPPDATA%\eLearningStudio\uploads
```

**В присланных архивах этой папки нет**, хотя `.bacpac` содержит ссылки `/uploads/courses/...`, `/uploads/categories/...`, `/uploads/instructors/...`, `/uploads/about/...` и `/uploads/slides/...`.
Для отображения этих изображений на другом компьютере перенесите исходную папку `uploads`, сохранив подпапки и имена файлов, в такое же расположение. Стандартные фотографии `wwwroot/img` сами по себе не восстанавливают эти файлы. Альтернатива — повторно загрузить нужные фото в админке.

## Структура

- `eLearning MVC/Controllers` — контроллеры сайта.
- `eLearning MVC/Areas/Admin/Controllers` и `Areas/Admin/Views` — отдельная админка.
- `eLearning MVC/Services` и `Services/Interfaces` — логика и интерфейсы разделов.
- `eLearning MVC/ViewComponents` — блоки страниц.
- `eLearning MVC/Models`, `ViewModels`, `Data`, `Migrations` — модели, формы и база.
- `eLearning MVC/Views` и `wwwroot` — Razor-представления и ресурсы сайта.
- `Database/eLearning.bacpac` — экспорт базы из присланного проекта.
- `docs/FEATURE-ICONS.txt` — инструкция по выбору иконок Feature Cards.

Отзывы отправляются авторизованными пользователями и проходят модерацию в админке. Feature Cards используют выбор иконки с предпросмотром.

## История импорта

Проект импортирован в 30 последовательных коммитах по разделам: основа, модели, база, сервисы, контроллеры, страницы, ресурсы, фотографии, экспорт базы и документация. Исходный код перенесён из присланного архива; сборочные папки и персональные настройки IDE исключены.
