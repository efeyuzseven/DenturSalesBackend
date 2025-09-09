# CardataBackend
## Getting Started
### Prerequisities
- create a **.env** file in the root directory of the project and set **CONNECTION_STRING** to your connection string.
  - your connection string should look like : ```"Host=localhost;Database=Dentur;Username=username;Password=password;"```
----------------------------------------------------
example .env file:
```
CONNECTION_STRING=Host=localhost;Database=Dentur;Username=postgres;Password=123;
```
username and password is your postgres user's.

------------------------------------------------------
## Running the Application
- Run Update-Database in the Package Manager Console, to apply migrations if you already haven't. 
- Start the application
