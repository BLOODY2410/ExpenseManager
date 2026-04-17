# Expense Manager MAUI - Лабораторна робота №2

## Огляд проєкту

Цей проєкт є графічною версією "Менеджера витрат" з Лабораторної №1, реалізованою на **.NET MAUI** для Windows та Android.

## Архітектура

### Шари проєкту:

1. **ExpenseManager.Storage** (Data Layer)
   - WalletData, TransactionData
   - WalletType, TransactionCategory (enum)

2. **ExpenseManager.Models** (UI Layer)
   - WalletViewModel, TransactionViewModel
   - Обчислювані властивості: Balance, IsIncome, TransactionsCount

3. **ExpenseManager.Services** (Business Logic / Data Access Layer)
   - IStorageService, StorageService
   - FakeStorage з тестовими даними (3 гаманці, 12 транзакцій)

4. **ExpenseManager.UI** (Presentation Layer)
   - Графічний UI на .NET MAUI
   - 3 сторінки: WalletsPage, WalletDetailsPage, TransactionDetailsPage

## Структура MAUI проєкту

```
ExpenseManager.UI/
├── MauiProgram.cs              # Точка входу з DI
├── App.xaml                    # Головний додаток
├── AppShell.xaml               # Навігація через AppShell
├── Pages/
│   ├── WalletsPage.xaml        # Список гаманців
│   ├── WalletDetailsPage.xaml  # Деталі гаманця
│   └── TransactionDetailsPage.xaml  # Деталі транзакції
├── Converters/
│   └── BoolToColorConverter.cs # Конвертер для кольорів
└── Resources/
    ├── Styles/
    │   ├── Colors.xaml
    │   └── Styles.xaml
    ├── AppIcon/
    ├── Images/
    ├── Fonts/
    └── Raw/
```

## Dependency Injection

У файлі `MauiProgram.cs` налаштовано IoC-контейнер:

```csharp
// Реєстрація сервісів
builder.Services.AddSingleton<IStorageService, StorageService>();

// Реєстрація сторінок
builder.Services.AddTransient<WalletsPage>();
builder.Services.AddTransient<WalletDetailsPage>();
builder.Services.AddTransient<TransactionDetailsPage>();
```

## Навігація

Використовується **AppShell** з маршрутизацією:

- `WalletsPage` - головна сторінка (ShellContent)
- `WalletDetailsPage` - маршрут (Route)
- `TransactionDetailsPage` - маршрут (Route)

Перехід між сторінками здійснюється через `Shell.Current.GoToAsync()`.

## Запуск проєкту

### Вимоги:
- .NET 8.0 SDK
- Visual Studio 2022 з підтримкою .NET MAUI (для Windows)
- Або Visual Studio Code з розширенням C# Dev Kit

### Команди:

```bash
# Збірка проєкту
dotnet build ExpenseManager.sln

# Запуск для Windows
dotnet run -p ExpenseManager.UI -f net8.0-windows10.0.19041.0

# Запуск для Android (потрібен емулятор або пристрій)
dotnet run -p ExpenseManager.UI -f net8.0-android
```

### У Visual Studio:
1. Відкрийте `ExpenseManager.sln`
2. Виберіть `ExpenseManager.UI` як стартовий проєкт
3. Виберіть платформу (Windows або Android)
4. Натисніть F5

## Функціонал

### Сторінка 1: WalletsPage (Гаманці)
- Відображає список всіх гаманців
- Показує: назву, тип, баланс
- Клік на гаманець → перехід до деталей

### Сторінка 2: WalletDetailsPage (Деталі гаманця)
- Інформація про гаманець (назва, тип, баланс, дата створення)
- Список транзакцій (відсортований за датою)
- Клік на транзакцію → перехід до деталей транзакції
- Кнопка "Назад" (системна навігація Shell)

### Сторінка 3: TransactionDetailsPage (Деталі транзакції)
- Повна інформація про транзакцію:
  - Сума (з кольоровим індикатором: зелений = дохід, червоний = витрата)
  - Тип операції (Дохід/Витрата)
  - Дата і час
  - Категорія
  - Коментар
  - ID транзакції
  - Назва гаманця
- Кнопка "Назад"

## Тестові дані

Проєкт використовує FakeStorage з такими даними:
- **3 гаманці**: Monobank, Готівка, Крипто
- **12 транзакцій**:
  - 10 для Monobank
  - 2 для Готівка
  - 0 для Крипто

## Особливості реалізації

1. **Гроші**: тип `decimal` для точності обчислень
2. **Мапінг**: "на льоту" при запиті (Storage → ViewModel)
3. **Constructor Chaining**: у Data-моделях для уникнення дублювання
4. **CollectionView**: для відображення списків
5. **Grid, VerticalStackLayout, HorizontalStackLayout**: для розмітки
6. **QueryProperty**: для передачі параметрів навігації
