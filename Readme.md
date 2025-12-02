### This is the connection string to connect to local database MSSQLEXPRESS
### "Server=localhost\\SQLEXPRESS;Database=Adonis;Trusted_Connection=True;TrustServerCertificate=True"

### How the app is connecting a Sql Docker image the Connection String is the next:
### "DefaultConnection":"Server=localhost,1433;Database=WebApiDocker;User Id=sa;Password=VanessaKirby#99;TrustServerCertificate=True;"

### The final version of Connection String to connect using Docker-compose
### Realize Server=sqlserver, the word 'sqlserver'was taken from Docer-Compose sqlserver:   <-- sqlserver section
### Server=sqlserver;Database=WebApiDocker;User Id=sa;Password=VanessaKirby#99;TrustServerCertificate=True;