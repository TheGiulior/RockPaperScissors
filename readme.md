# Rock Paper Scissors

## Running the Application

This solution consists of two projects:

- **RockPaperScissorsApplication** (Web API)
- **RockPaperScissorsPresentation** (Blazor UI)

To run the application successfully, both projects must be started.

The Presentation project communicates with the API through the following configuration setting in `appsettings.json`:

```json
{
  "ConnectionSettings": {
    "ApiUrl": "https://localhost:xxxx"
  }
}
```

The `ConnectionSettings:ApiUrl` value should match the URL where the **RockPaperScissorsApplication** project is running.

## Database

The application uses **SQLite** together with **Entity Framework Core**.

No manual database setup is required.

Entity Framework automatically creates and updates the database schema when the application starts. The included `game.db` file is used automatically, so there is no need to run migrations or execute any setup commands before running the application.

## Requirements

- .NET 8 SDK or later

## Starting the Application

1. Start **RockPaperScissorsApplication**
2. Start **RockPaperScissorsPresentation**
3. Open the Presentation application's URL in your browser

The application should be ready to use immediately without any additional configuration.