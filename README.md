# MultiHub — All-in-One Daily Dashboard App

A cross-platform mobile app built with **.NET MAUI** that brings live exchange rates, news, weather and a personal task list together behind one login.

![C#](https://img.shields.io/badge/C%23-512BD4?logo=csharp&logoColor=white)
![.NET MAUI](https://img.shields.io/badge/.NET_MAUI-512BD4?logo=dotnet&logoColor=white)
![Firebase](https://img.shields.io/badge/Firebase-FFCA28?logo=firebase&logoColor=black)
![Android](https://img.shields.io/badge/Android-3DDC84?logo=android&logoColor=white)
![iOS](https://img.shields.io/badge/iOS-000000?logo=apple&logoColor=white)

## Screenshots

| Login | Exchange rates |
|---|---|
| ![Login screen](docs/screenshots/login.png) | ![Exchange rates](docs/screenshots/rates.png) |

| News | Tasks |
|---|---|
| ![News feed](docs/screenshots/news.png) | ![Task list](docs/screenshots/tasks.png) |

## Features

| Module | What it does | Data source |
|---|---|---|
| 🔐 **Authentication** | Sign up, sign in and token refresh | Firebase Auth REST API |
| 💱 **Exchange rates** (Kurlar) | Live exchange rates with color-coded daily change | Truncgil Finance API |
| 📰 **News** (Haberler) | Headlines by category, with a detail page | TRT Haber RSS feeds, parsed directly |
| 🌤️ **Weather** (Hava Durumu) | Current conditions and 5-day forecast by city | Turkish State Meteorological Service (MGM) |
| ✅ **Tasks** (Yapılacaklar) | Add, edit and complete tasks | Firebase Realtime Database + local JSON |
| ⚙️ **Settings** (Ayarlar) | Profile and theme | Local storage |

## Architecture

```
MultiHub/
├── Config/        # Local secrets template (Secrets.example.cs)
├── Helpers/       # Value converters and TurkishNormalizer
├── Models/        # Currency, NewsItem, TaskItem, UserProfile, ...
├── Services/      # Firebase auth, exchange rates, weather, tasks, local storage
├── ViewModels/    # BaseViewModel and page view models
├── Views/         # XAML pages and code-behind
├── Resources/     # Icons, fonts, images, splash screen
└── Platforms/     # Android, iOS, Windows specific code
```


- **MVVM**: view models (`TasksViewModel`, `HaberlerViewModel`, `EditTaskViewModel`) on a shared `BaseViewModel`
- **Services**: `AuthService`, `CurrencyService`, `HavaDurumuServisi`, `TaskService`, `LocalProfileService`
- **Shell navigation** with a flyout menu
- **Value converters** for data-driven colors and formatting
- `TurkishNormalizer` to map city names with Turkish characters to API queries

## Run

Requirements: .NET 10 SDK with the MAUI workload (included in Visual Studio's ".NET Multi-platform App UI development" workload).

### Firebase setup

Sign-in uses the Firebase Authentication REST API, which needs your project's Web API key:

1. Copy `Config/Secrets.example.cs` to `Config/Secrets.cs`.
2. Replace `YOUR_FIREBASE_WEB_API_KEY` with the key from Firebase Console → Project settings → General.

`Config/Secrets.cs` is git-ignored, so the key stays on your machine. Without it the app still builds, but sign-in will not work.

### Build and run

```bash
dotnet workload install maui
dotnet build -t:Run -f net10.0-windows10.0.19041.0   # Windows
dotnet build -t:Run -f net10.0-android               # Android
```

On Windows, turn on Developer Mode (Settings → System → For developers) to run the app from Visual Studio.

---

Made by [Mariam Mahmoud](https://github.com/mar7233)
