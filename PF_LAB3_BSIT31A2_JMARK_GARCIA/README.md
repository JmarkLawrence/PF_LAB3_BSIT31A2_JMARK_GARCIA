# Greed Island Cards Collection

A web application for managing Hunter x Hunter character cards, built with ASP.NET Core MVC and Entity Framework Core.

## 🎯 Project Overview

This application allows users to collect, manage, and organize their digital collection of Hunter x Hunter character cards inspired by the Greed Island game from the anime/manga series. Users can create, view, edit, and delete character cards with detailed information including stats, abilities, and images.

## 🏗️ Architecture

- **Framework**: ASP.NET Core 8.0 MVC
- **Database**: SQL Server (LocalDB)
- **ORM**: Entity Framework Core
- **Authentication**: ASP.NET Core Identity
- **Frontend**: Bootstrap 5, Font Awesome Icons
- **Design Pattern**: MVC (Model-View-Controller)

## 📁 Project Structure

```
PF_LAB3_BSIT31A2_JMARK_GARCIA/
├── Controllers/
│   ├── HomeController.cs          # Home page controller
│   └── CardsController.cs         # Card management controller
├── Data/
│   ├── ApplicationDbContext.cs    # Identity database context
│   └── GreedDbContext.cs          # Cards database context
├── Models/
│   ├── Card.cs                    # Card entity model
│   └── ErrorViewModel.cs          # Error handling model
├── Views/
│   ├── Shared/
│   │   ├── _Layout.cshtml         # Main layout template
│   │   └── _LoginPartial.cshtml   # Authentication partial
│   ├── Home/
│   │   └── Index.cshtml           # Home page view
│   └── Cards/
│       ├── Index.cshtml           # Cards listing view
│       ├── Details.cshtml         # Card details view
│       ├── Create.cshtml          # Create card view
│       ├── Edit.cshtml            # Edit card view
│       └── Delete.cshtml          # Delete confirmation view
└── wwwroot/
    └── css/
        └── site.css               # Custom styling
```

## 🚀 Getting Started

### Prerequisites

- .NET 8.0 SDK
- Visual Studio 2022 or Visual Studio Code
- SQL Server LocalDB (included with Visual Studio)

### Installation

1. **Clone the repository**
   ```bash
   git clone <repository-url>
   cd PF_LAB3_BSIT31A2_JMARK_GARCIA
   ```

2. **Restore NuGet packages**
   ```bash
   dotnet restore
   ```

3. **Update connection strings** (if needed)
   - Edit `appsettings.json` to modify database connection strings
   - Default uses LocalDB: `Server=(localdb)\\mssqllocaldb`

4. **Run database migrations**
   ```bash
   # Create and apply migrations for Identity database
   dotnet ef migrations add InitialIdentityCreate --context ApplicationDbContext
   dotnet ef database update --context ApplicationDbContext

   # Create and apply migrations for Cards database
   dotnet ef migrations add InitialCardsCreate --context GreedDbContext
   dotnet ef database update --context GreedDbContext
   ```

5. **Run the application**
   ```bash
   dotnet run
   ```

6. **Access the application**
   - Open your browser and navigate to `https://localhost:5001` or `http://localhost:5000`

## 🎮 Features

### Card Management
- **Create Cards**: Add new character cards with detailed information
- **View Collection**: Browse all cards in a responsive grid layout
- **Card Details**: View comprehensive card information including stats and abilities
- **Edit Cards**: Update existing card information
- **Delete Cards**: Remove cards with confirmation prompts

### Card Properties
- **Name**: Card display name
- **Character Name**: Hunter x Hunter character name
- **Rarity**: SSR, SR, R, or N (Normal)
- **Description**: Character background information
- **Image URL**: Link to character image
- **Card Number**: Unique identifier
- **Attack Power**: Combat strength (1-100)
- **Defense Power**: Defense capability (1-100)
- **Special Ability**: Unique character technique
- **Timestamps**: Creation and modification dates

### User Authentication
- **Registration**: Create new user accounts
- **Login/Logout**: Secure authentication
- **Protected Routes**: Card management requires authentication

### Visual Design
- **Greed Island Theme**: Custom styling inspired by the anime
- **Responsive Design**: Works on desktop, tablet, and mobile
- **Interactive Elements**: Hover effects and animations
- **Color-coded Rarities**: Visual distinction for card rarity levels

## 🗄️ Database Schema

### Identity Database (ApplicationDbContext)
- **AspNetUsers**: User accounts and authentication
- **AspNetRoles**: User roles and permissions
- **AspNetUserRoles**: User-role relationships

### Cards Database (GreedDbContext)
- **Cards**: Character card information
  - Id (Primary Key)
  - Name, Rarity, Description
  - CharacterName, ImageUrl, CardNumber
  - AttackPower, DefensePower, SpecialAbility
  - DateCreated, DateModified

## 🔧 Configuration

### Connection Strings
```json
{
  "ConnectionStrings": {
    "DefaultConnection": "Server=(localdb)\\mssqllocaldb;Database=GreedIslandAuth;Trusted_Connection=true;MultipleActiveResultSets=true",
    "GreedConnection": "Server=(localdb)\\mssqllocaldb;Database=GreedIslandCards;Trusted_Connection=true;MultipleActiveResultSets=true"
  }
}
```

### Seed Data
The application includes sample Hunter x Hunter character cards:
- Gon Freecss (SSR)
- Killua Zoldyck (SSR)
- Kurapika (SSR)
- Leorio Paradinight (SR)
- Hisoka Morow (SSR)

## 🎨 Customization

### Adding New Card Properties
1. Update the `Card` model in `Models/Card.cs`
2. Create a new migration: `dotnet ef migrations add AddNewProperty`
3. Update the database: `dotnet ef database update`
4. Update the views to include the new property

### Modifying the Theme
- Edit `wwwroot/css/site.css` for styling changes
- Update `Views/Shared/_Layout.cshtml` for layout modifications
- Modify individual view files for page-specific styling

## 🧪 Testing

### Manual Testing Checklist
- [ ] User registration and login
- [ ] Create new card with all fields
- [ ] View cards collection
- [ ] Edit existing card
- [ ] Delete card with confirmation
- [ ] Responsive design on different screen sizes
- [ ] Form validation and error handling

### Automated Testing
```bash
# Run all tests
dotnet test

# Run with coverage
dotnet test --collect:"XPlat Code Coverage"
```

## 🚨 Troubleshooting

### Common Issues

1. **Database Connection Errors**
   - Ensure SQL Server LocalDB is installed
   - Check connection strings in `appsettings.json`
   - Verify database migrations are applied

2. **Authentication Issues**
   - Clear browser cookies and cache
   - Check Identity configuration in `Program.cs`
   - Verify user registration is working

3. **Image Display Problems**
   - Ensure image URLs are valid and accessible
   - Check for CORS issues with external images
   - Verify image file formats are supported

## 📝 Development Notes

### TODO Items in Views
Each view template includes detailed TODO comments for:
- Enhanced form validation
- Image preview functionality
- Search and filter capabilities
- Additional JavaScript features
- UI/UX improvements

### Future Enhancements
- Card trading system
- Deck building functionality
- Battle simulation
- Advanced search and filtering
- Card rarity statistics
- Export/import collections

## 🤝 Contributing

1. Fork the repository
2. Create a feature branch: `git checkout -b feature-name`
3. Commit changes: `git commit -m "Add feature"`
4. Push to branch: `git push origin feature-name`
5. Submit a pull request

## 📄 License

This project is created for educational purposes as part of a programming fundamentals course.

## 👨‍💻 Author

**JMark Garcia**  
BSIT 31A2  
Programming Fundamentals - Lab 3

## 🙏 Acknowledgments

- Hunter x Hunter manga/anime series by Yoshihiro Togashi
- ASP.NET Core documentation
- Bootstrap framework
- Font Awesome icons
