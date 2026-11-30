# ITMO OOP — C#

Лабораторные работы по курсу «Объектно-ориентированное программирование» в Университете ИТМО.
Автор — [Александр Плотников](https://github.com/Alexandr-prog34).

Четыре проекта на C#: от моделирования движения поездов до консольного файлового менеджера.
В работах используются композиция, полиморфизм, структурные и порождающие паттерны, разделение логики и внешних зависимостей. Для проверки поведения написаны тесты на xUnit; в тестах отдельных работ используется NSubstitute.

## Лабораторные работы

| № | Проект и описание | Основные темы | Тесты |
| --- | --- | --- | --- |
| 1 | [Симулятор маршрута поездов](src/Lab1/README.md) | Инкапсуляция, композиция, полиморфизм, результаты операций | [Lab1.Tests](tests/Lab1.Tests) |
| 2 | [Корпоративная система сообщений](src/Lab2/README.md) | SOLID, Composite, Proxy, Adapter, mocking | [Lab2.Tests](tests/Lab2.Tests) |
| 3 | [Симулятор сражений фэнтези-существ](src/Lab3/README.md) | Builder, Factory Method, Prototype, Decorator, Adapter | [Lab3.Tests](tests/Lab3.Tests) |
| 4 | [Консольный файловый менеджер](src/Lab4.Core/README.md) | Command, Chain of Responsibility, Composite, Visitor | [Lab4.Tests](tests/Lab4.Tests) |

Пятая лабораторная развита в отдельный проект — [ATM Backend на ASP.NET Core](https://github.com/Alexandr-prog34/aspnet-atm-backend).

## Стек

- C#, .NET 9.
- xUnit, NSubstitute, Coverlet.
- MSBuild Central Package Management.
- StyleCop и SourceKit для статического анализа.

## Сборка и тестирование

Нужен .NET 9 SDK версии 9.0.200 или новее с поддержкой формата `.slnx`.
При использовании более нового SDK для запуска проектов с целевой платформой `net9.0` также установите .NET 9 Runtime.

Из корня репозитория:

```bash
dotnet restore ITMO-OOP.slnx
dotnet build ITMO-OOP.slnx --no-restore
dotnet test ITMO-OOP.slnx --no-build
```

Для запуска тестов одной работы:

```bash
dotnet test tests/Lab3.Tests/Lab3.Tests.csproj
```

## Запуск файлового менеджера

```bash
dotnet run --project src/Lab4.Presentation/Lab4.Presentation.csproj
```

В открывшейся консоли:

```text
connect /tmp local
tree list -d 2
disconnect
exit
```

Подробные команды и ограничения парсера — в [описании работы №4](src/Lab4.Core/README.md).
Лабораторные №1–3 являются библиотеками: их сценарии использования представлены в тестах.

## Структура

| Путь | Содержание |
| --- | --- |
| `src/Lab1` — `src/Lab3` | Модели предметных областей, описания и задания |
| `src/Lab4.Core` | Команды, файловая система, парсер и построение дерева |
| `src/Lab4.Presentation` | Точка входа консольного приложения |
| `tests` | Тесты четырёх лабораторных |
| `Directory.Build.props` | Общая конфигурация проектов и анализаторов |
| `Directory.Packages.props` | Централизованные версии NuGet-пакетов |
| `ITMO-OOP.slnx` | Решение, объединяющее проекты |
