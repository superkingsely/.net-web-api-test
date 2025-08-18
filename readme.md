dotnet watch run --launch-profile http for d csproj folder

dotnet add package Microsoft.EntityFrameworkCore
dotnet add package Microsoft.EntityFrameworkCore.Sqlite
dotnet add package Microsoft.EntityFrameworkCore.Tools
dotnet add package Microsoft.EntityFrameworkCore.Design

"ConnectionStrings": {
  "DefaultConnection": "Data Source=MyWebApi/mydatabase.db"
}