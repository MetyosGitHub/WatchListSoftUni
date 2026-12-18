# WatchListSoftUni

WatchList is an ASP.NET Core MVC web application for discovering movies, writing reviews, rating movies, and managing personal watchlists.

The project was developed as an individual project assignment for the ASP.NET Advanced course at SoftUni.

## Project Overview

WatchList is a platform where movie lovers can discover movies, share their opinions, track watched movies, and explore other users' public profiles.

The application combines a movie catalog, a personal movie tracking system, a community review system, and an administration panel.

## Features

### Public Features

- Browse the movie catalog.
- View detailed movie information.
- Search movies by title.
- Filter movies by genre.
- Sort movies by title, release year, or average rating.
- Navigate the catalog using pagination.
- Discover the top 10 highest-rated movies.
- Read movie reviews and explore public user profiles.
- View average movie ratings.

### Registered User Features

- Register and log in using ASP.NET Core Identity.
- Choose a unique public username.
- Add and remove movies from a personal watchlist.
- Mark movies as watched or unwatched.
- Write, edit, and delete personal reviews.
- Rate movies on a scale from 1 to 10.
- Mark reviews as containing spoilers.
- View personal profile statistics, including review count, watched movies, and favorite genre.

### Administrator Features

- Access a dedicated administration area.
- Add new movies to the catalog.
- Edit existing movie information.
- Assign directors and genres to movies.
- Delete movies.
- Moderate user reviews.
## Screenshots

### Home Page

![Home Page](WatchList.Web/docs/screenshots/homepage.png)

### Movie Catalog

![Movie Catalog](WatchList.Web/docs/screenshots/moviespage.png)

### Movie Details

![Movie Details](WatchList.Web/docs/screenshots/moviedetails.png)

### Personal Watchlist

![Personal Watchlist](WatchList.Web/docs/screenshots/watchlistpage.png)

### User Profile

![User Profile](WatchList.Web/docs/screenshots/myprofilepage.png)

### Administration Panel

![Administration Panel](WatchList.Web/docs/screenshots/adminmanagepage.png)

## Technologies Used

| Technology | Purpose |
|---|---|
| .NET 8 | Application platform |
| ASP.NET Core MVC | Web application framework |
| Entity Framework Core 8 | Object-relational mapping |
| Microsoft SQL Server 2022 | Relational database |
| ASP.NET Core Identity | Authentication and authorization |
| Razor | Server-side view rendering |
| Bootstrap 5 | Responsive user interface |
| HTML5 and CSS3 | User interface and custom styling |
| JavaScript | Client-side functionality |
| NUnit | Automated testing |
| EF Core InMemory | Isolated test databases |
| Coverlet | Code coverage measurement |
| Git and GitHub | Version control |
| Visual Studio 2022 | Development environment |

## Architecture

The application follows a layered architecture that separates responsibilities and promotes maintainability, testability, and loose coupling.

```text
WatchList
|
|-- WatchList.Web
|-- WatchList.Web.ViewModels
|-- WatchList.Services
|-- WatchList.Data
|-- WatchList.Data.Models
|-- WatchList.Common
|-- WatchList.Tests
```

### Project Responsibilities

| Project | Responsibility |
|---|---|
| WatchList.Web | Controllers, Razor views, Identity, MVC Areas, middleware, and application configuration |
| WatchList.Web.ViewModels | View models, form models, and presentation-layer validation |
| WatchList.Services | Business logic, service interfaces, and implementations |
| WatchList.Data | Database context, entity configurations, migrations, and seed data |
| WatchList.Data.Models | Database entities and relationships |
| WatchList.Common | Shared constants and validation rules |
| WatchList.Tests | Automated tests for the service layer |

### Design Decisions

- Business logic is separated from controllers through dedicated services.
- Service interfaces and dependency injection reduce coupling between application components.
- View models separate presentation data from database entities.
- Asynchronous database operations are used throughout the service layer.
- Read-only queries use `AsNoTracking()` where appropriate.
- Many-to-many relationships are represented through explicit junction entities.
- Database constraints and unique indexes protect data integrity.
- MVC Areas separate administrative functionality from public functionality.
- A custom dark theme provides a consistent and responsive user experience.

## Services

| Service | Responsibility |
|---|---|
| MovieService | Movie catalog, search, filtering, sorting, pagination, movie details, and top-rated movies |
| WatchlistService | Personal watchlist management and watched status |
| ReviewService | Review creation, editing, deletion, retrieval, and ownership checks |
| ProfileService | Public user profiles and profile statistics |
| AdminMovieService | Administrative movie management and movie data validation |

All services are registered through the built-in ASP.NET Core dependency injection container.

## Database Design

The application uses Microsoft SQL Server and Entity Framework Core with a Code First approach.

### Main Entities

| Entity | Description |
|---|---|
| Movie | Movie information, release year, duration, description, and poster |
| Director | Movie director information |
| Genre | Movie genre information |
| MovieGenre | Many-to-many relationship between movies and genres |
| Review | User reviews, ratings, creation dates, and spoiler flags |
| WatchlistItem | User-specific movie tracking and watched status |
| ApplicationUser | Extended ASP.NET Core Identity user with a public display name |

### Database Relationships

- One director can be associated with multiple movies.
- Movies can belong to multiple genres.
- Users can write reviews for multiple movies.
- Movies can receive reviews from multiple users.
- Users can add multiple movies to their personal watchlists.
- Each user can review a particular movie only once.
- Each movie can appear only once in a user's watchlist.

Composite primary keys, foreign keys, unique indexes, and check constraints are used to maintain data integrity.

## Database Seeding

The database is initialized with relevant movie data through Entity Framework Core entity configurations.

The initial dataset contains:

- 15 movies
- 9 genres
- 8 directors
- Movie-to-genre relationships

The application also initializes the User and Administrator roles at startup.

Movie posters for the initial catalog are stored locally within the application.

## Security

The application implements multiple security mechanisms:

- ASP.NET Core Identity authentication.
- Role-based authorization.
- Administrator-only MVC Area.
- Ownership checks for personal watchlists and reviews.
- Anti-forgery tokens for state-changing POST requests.
- Parameterized database queries through Entity Framework Core and LINQ.
- Razor HTML encoding to reduce the risk of cross-site scripting.
- Server-side validation of submitted data.
- Database constraints and unique indexes.
- User Secrets for local administrator configuration.

Administrative permissions are checked on the server and are not based solely on the visibility of user interface elements.

## Validation

Validation is implemented at multiple application layers.

### Client-Side Validation

- Required fields.
- String length restrictions.
- Numeric range validation.
- Validation messages for invalid form inputs.

### Server-Side Validation

- Data annotations and ModelState validation.
- Movie existence checks.
- Director and genre existence checks.
- Duplicate review and watchlist prevention.
- Unique public username validation.
- Review ownership verification.
- Movie poster URL validation.

### Database Validation

- Primary and foreign keys.
- Required columns and maximum string lengths.
- Composite primary keys for junction entities.
- Unique indexes for reviews and public usernames.
- Check constraints for movie duration, release year, and review rating.

## Error Handling

The application provides custom error pages for:

- 404 Not Found
- 500 Internal Server Error
- Other HTTP error status codes

Centralized exception handling and status code middleware provide a consistent error-handling experience.

## User Interface

WatchList features a custom dark theme inspired by modern movie platforms.

The interface includes:

- Responsive navigation.
- Movie cards with poster images.
- Movie catalog filters.
- Pagination controls.
- Public user profiles.
- Personal watchlists.
- Administrative management pages.
- Responsive layouts for desktop and mobile devices.

## Getting Started

### Prerequisites

- Visual Studio 2022
- .NET 8 SDK
- Microsoft SQL Server
- Git

### Installation

1. Clone the repository:

```bash
git clone https://github.com/MetyosGitHub/WatchListSoftUni.git
```

2. Open `WatchList.sln` in Visual Studio.

3. Restore the NuGet packages.

4. Configure the database connection string in `WatchList.Web/appsettings.json`.

The default connection string is:

```json
{
  "ConnectionStrings": {
    "DefaultConnection": "Server=localhost;Database=WatchListDb;Trusted_Connection=True;TrustServerCertificate=True;"
  }
}
```

Adjust the SQL Server instance name if necessary.

5. Set `WatchList.Web` as the startup project.

6. Open the Package Manager Console and select `WatchList.Data` as the default project.

7. Apply the database migrations:

```powershell
Update-Database
```

8. Build and run the application.

The database migrations populate the initial movie catalog, while the application initializes the required Identity roles at startup.

### Administrator Configuration

1. Run the application and register an account that you control and intend to use for administration.
2. Stop the application.
3. Right-click the `WatchList.Web` project in Visual Studio.
4. Select **Manage User Secrets**.
5. Add the following configuration using the registered account's email address:

```json
{
  "Administrator": {
    "Email": "admin@example.com"
  }
}
```

6. Restart the application.
7. Log in again using the configured account.

The application assigns the Administrator role to the existing account matching the configured email address.

Administrator credentials are not hardcoded in the source code. Changing the configured email does not automatically revoke administrator privileges from previously assigned accounts.

## Automated Testing

The business logic is tested using NUnit and Entity Framework Core InMemory.

Each test uses an isolated database to prevent interference between tests and avoid modifying the application's SQL Server database.

### Test Results

| Service | Tests |
|---|---:|
| MovieService | 18 |
| WatchlistService | 17 |
| ReviewService | 23 |
| ProfileService | 11 |
| AdminMovieService | 32 |
| **Total** | **101** |

All 101 tests passed during the final service-layer test run.

### Code Coverage

| Metric | WatchList.Services |
|---|---:|
| Line Coverage | 100% |
| Branch Coverage | 98.33% |

The measured service-layer coverage exceeds the required minimum of 65%.

The tests cover successful operations, invalid input, missing entities, duplicate prevention, ownership restrictions, administrative review moderation, and other business rules.

### Running the Tests

Run the following command from the solution directory:

```bash
dotnet test
```

To generate a code coverage report:

```bash
dotnet test ./WatchList.Tests/WatchList.Tests.csproj --collect:"XPlat Code Coverage"
```

The coverage report is generated inside the `WatchList.Tests/TestResults` directory.

EF Core InMemory is used to test service behavior. SQL Server-specific constraints and relational behavior are verified separately through manual testing.

## Future Improvements

Potential improvements include:

- Movie recommendations based on user preferences.
- Custom user-created movie lists.
- Additional movie catalog management features.
- Integration with an external movie database API.
- Cloud deployment.

## Author

Developed by [MetyosGitHub](https://github.com/MetyosGitHub), Dimitar Gramenov.

Individual project for the SoftUni ASP.NET Advanced course — October 2026.
