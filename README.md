# WorkoutTracker

## Project Overview
WorkoutTracker is a cross-platform .NET MAUI application designed to help users track their workouts, manage categories and tags, and calculate plate weights for barbell exercises. The app stores data locally and provides a simple yet functional interface for daily workout management.

---

## Features
- **Today's Workout**: Add, edit, and view exercises for the current day.
- **Workout History**: Track all past workouts.
- **Plate Calculator**: Enter a target weight and calculate the required barbell plates per side.
- **Category & Tag Management**: Organize exercises using categories and tags.
- **Local Data Storage**: Data is persisted locally for offline use.
- **User-Friendly UI**: Clean interface optimized for both desktop and mobile screens.

---

## File Structure
WorkoutTracker/
│
├─ Pages/ # XAML pages for the UI
│ ├─ PlateCalculatorPage.xaml
│ ├─ PlateCalculatorPage.xaml.cs
│ ├─ ProjectDetailPage.xaml
│ └─ ProjectDetailPage.xaml.cs
│
├─ PageModels/ # MVVM ViewModels
│ ├─ PlateCalculatorPageModel.cs
│ └─ ManageMetaPageModel.cs
│
├─ Models/ # Data models
│ ├─ Category.cs
│ ├─ Tag.cs
│ └─ Workout.cs
│
├─ Services/ # Data and seed services
│ └─ SeedDataService.cs
│
├─ Data/ # Repositories
│ ├─ CategoryRepository.cs
│ ├─ TagRepository.cs
│ └─ WorkoutRepository.cs
│
├─ README.md # Project documentation
└─ .gitignore # Git ignore file
---

## Installation Instructions
1. **Clone the repository**:
```bash
## git clone https://github.com/neilscarberry/WorkoutTracker.git
Open in Visual Studio 2022+ with the .NET MAUI workload installed.

Restore NuGet packages (CommunityToolkit.MVVM, Syncfusion MAUI).

Build and run:

Windows: Press F5

Android/iOS: Deploy to emulator or physical device

API Usage
No external APIs are used. All operations are handled locally within the app, including:

Adding workouts

Calculating plates

Managing categories and tags

How Data is Stored
Workouts, categories, and tags are stored locally using repositories (either in-memory, JSON, or SQLite depending on implementation).

Seed data is loaded on the first run for default categories and tags.

Plate calculations are computed in-memory.

Known Issues / Limitations
Adding workouts updates the page but may not persist across app restarts yet.

Plate Calculator only supports standard 45 lb bars.

UI scaling may have inconsistencies on smaller mobile screens.

Debugging Summary
Ensure all NuGet packages are restored.

If XAML pages fail to load, delete bin/ and obj/ folders, then rebuild.

Recommended debugging platform: Windows with Visual Studio 2022.

Credits & Acknowledgements
CommunityToolkit.MVVM – NuGet

Syncfusion MAUI Toolkit – Documentation

Instructor and class materials from Software Engineering 1

Inspiration from personal workout routines

License
This project is licensed under the MIT License – see the LICENSE file for details.

Future Improvements
Persist workouts across sessions using SQLite.

Add exercise history analytics and charts.

Allow custom barbell and plate configurations.

Improve mobile UI scaling for smaller screens.

