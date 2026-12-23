# MyDesktop Studio — Preview 0.1

Стартовый проект программы оформления рабочего стола Windows.

## Что уже работает
- Современный тёмный интерфейс WPF.
- Выбор изображения через системный диалог.
- Предпросмотр выбранных обоев.
- Установка выбранного изображения как обоев Windows.
- Переключение акцентного цвета интерфейса.

## Что понадобится
- Windows 10 или Windows 11.
- .NET 8 SDK (Windows).
- Visual Studio 2022 с workload **.NET desktop development**.

## Запуск
1. Распакуй архив.
2. Открой `MyDesktopStudio.sln` (если создашь solution) или файл `MyDesktopStudio.csproj` в Visual Studio.
3. Выбери конфигурацию `Debug` и нажми `F5`.

Либо в PowerShell из папки `MyDesktopStudio` выполни:

```powershell
dotnet run
```

## Сборка EXE
В PowerShell из папки проекта:

```powershell
dotnet publish -c Release -r win-x64 --self-contained true
```

Готовые файлы будут в `bin\\Release\\net8.0-windows\\win-x64\\publish\\`.

## План развития
- Настраиваемые виджеты (часы, календарь, погода).
- Сохранение и загрузка тем.
- Управление наборами иконок.
- Опции панели задач с проверкой совместимости Windows.
- Живые обои как отдельный модуль.

Примечание: управление панелью задач и системными значками требует отдельных Windows API/настроек и будет добавляться осторожно, чтобы не ломать настройки пользователя.


## Автоматическая сборка EXE на Windows через GitHub Actions

В архив добавлен workflow `.github/workflows/build-windows.yml`.

1. Создай пустой репозиторий на GitHub.
2. Загрузи туда содержимое этой папки (включая `.github`).
3. Открой вкладку **Actions**.
4. Запусти **Build MyDesktop Studio for Windows** через **Run workflow**.
5. После завершения открой результат запуска и скачай artifact `MyDesktopStudio-win-x64`.

Внутри будет `MyDesktopStudio.exe` и необходимые файлы публикации. Сборка self-contained не требует установленного .NET Runtime на целевом ПК.
