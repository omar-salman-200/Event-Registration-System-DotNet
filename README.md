# Event Registration System (ASP.NET Core MVC)

I built this web application to manage event sign-ups. It’s a full-stack project that handles everything from the database backend to the user-facing views in the browser. It's a great way to practice the MVC pattern and see how data flows from a user's form submission into a SQL database.

## Website Demo Link: 
https://drive.google.com/file/d/16WOxJrepOqmzLYJ-jMXriI2jgVCRof26/view?usp=sharing

### The Tech Stack
* ASP.NET Core MVC: Used for the core architecture to keep the logic, data, and UI separated and clean.
* Entity Framework Core: I used EF Core to handle all the database work. I used Migrations to keep the SQL schema updated as I added new features.
* ViewModels: To keep my views clean, I used specific ViewModels to pass only the necessary data between the controllers and the browser.
* Dependency Injection: I implemented a `Services` layer to handle the business logic, which is injected into the controllers for better testing and organization.

### Key Features
* Event Management: Admins can create and manage events.
* User Registration: A streamlined process for users to register for specific events.
* Validation: Both client-side and server-side validation to make sure the data is clean before it hits the database.
* Responsive UI: Uses `wwwroot` assets to ensure the system looks good on different screen sizes.

### Folder Structure
* Controllers: Handles the logic and routing.
* Models & /ViewModels: Defines the data structures.
* Views: The HTML/Razor templates the user sees.
* Data: Contains the database context and configurations.
* wwwroot: Static files like CSS, JavaScript, and images.

### How to Run
1. Open the `.sln` file in Visual Studio 2022.
2. Update the connection string in `appsettings.json` to point to your local SQL Server.
3. Run `Update-Database` in the Package Manager Console.
4. Press F5 to launch the site in your browser.