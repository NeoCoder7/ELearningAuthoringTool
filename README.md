# ELearning Authoring Tool Backend API

A RESTful API built with **ASP.NET Core** and **Entity Framework Core** for managing e-learning modules. This project demonstrates modern backend development practices using C#, MVC architecture, and SQLite database.

## 🚀 Features

- **CRUD Operations**: Create, Read, Update, and Delete learning modules
- **RESTful API**: Clean and intuitive API endpoints
- **Entity Framework Core**: ORM for database operations
- **SQLite Database**: Lightweight, serverless database
- **Swagger/OpenAPI**: Interactive API documentation
- **MVC Architecture**: Well-structured codebase following industry standards

## 🛠️ Technologies Used

- **C#** (.NET 6.0)
- **ASP.NET Core WebAPI**
- **Entity Framework Core**
- **SQLite**
- **Swagger/OpenAPI**
- **JSON** for data exchange

## 📋 Prerequisites

- [.NET 6.0 SDK](https://dotnet.microsoft.com/download) or later
- A code editor (VS Code, Visual Studio, or Rider)
- Git

## ⚙️ Getting Started

### 1. Clone the repository
```bash
git clone https://github.com/NeoCoder7/ELearningAuthoringTool.git
cd ELearningAuthoringTool
```

### 2. Install dependencies
```bash
dotnet restore
```

### 3. Run database migrations
```bash
dotnet ef migrations add InitialCreate
dotnet ef database update
```

### 4. Run the application
```bash
dotnet run
```

### 5. Access the API

Open your browser and navigate to:
- Swagger UI: `https://localhost:5001/swagger`
- API Base URL: `https://localhost:5001/api`

## 📡 API Endpoints

| Method | Endpoint | Description |
|--------|----------|-------------|
| GET | `/api/modules` | Get all modules |
| GET | `/api/modules/{id}` | Get module by ID |
| POST | `/api/modules` | Create new module |
| PUT | `/api/modules/{id}` | Update existing module |
| DELETE | `/api/modules/{id}` | Delete module |

## 📦 Project Structure

```
ELearningAuthoringTool/
├── Controllers/
│   └── ModulesController.cs
├── Data/
│   └── DataContext.cs
├── Models/
│   └── Module.cs
├── Properties/
├── appsettings.json
├── Program.cs
└── README.md
```

## 📝 Module Model

```csharp
public class Module
{
    public int Id { get; set; }
    public string Title { get; set; }
    public string Content { get; set; }
    public string Author { get; set; }
    public bool Published { get; set; }
    public DateTime CreatedAt { get; set; }
}
```

## 🧪 Testing the API

You can test the API using:
- **Swagger UI** (recommended for beginners)
- **Postman** or **Insomnia**
- **curl** commands

### Example: Create a Module
```bash
curl -X POST https://localhost:5001/api/modules \
  -H "Content-Type: application/json" \
  -d '{
    "title": "Introduction to C#",
    "content": "Learn the basics of C# programming",
    "author": "Your Name",
    "published": true
  }'
```

## 🎯 Future Enhancements

- [ ] Add user authentication and authorization
- [ ] Implement pagination for large datasets
- [ ] Add search and filtering capabilities
- [ ] Deploy to cloud (Azure/AWS)
- [ ] Add unit and integration tests
- [ ] Implement Docker containerization

## 👨‍💻 Author

**NeoCoder7**
- GitHub: [@NeoCoder7](https://github.com/NeoCoder7)

## 📄 License

This project is open source and available under the [MIT License](LICENSE).

---

⭐ If you find this project helpful, please give it a star!
