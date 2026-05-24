#  Student Management System

A **full-stack Student Management System** built with **Blazor Server (frontend)** and **ASP.NET Core Web API (backend)**.  
The system uses **Entity Framework Core**, **JWT authentication**, and **Swagger API documentation**.  
It provides a **secure, interactive, and responsive** platform for managing student data with visual insights.

---

#  Features
-  **Authentication** – User login & signup using **JWT**  
-  **Student Management** – Add, view, update, and delete students  
-  **Data Visualization** – Student distribution charts based on **gender**  
-  **REST API** – Backend services built with **ASP.NET Core Web API + DTO classes**  
-  **Swagger Integration** – Interactive API documentation for testing endpoints  
-  **Blazor Server Frontend** – Clean UI powered by **MudBlazor** components  

---

# 🛠 Tech Stack

## Frontend ( StudentDatabase)
- **Blazor Server**  
- **MudBlazor** (UI components)  

## Backend ( APIPROJECT)
- **ASP.NET Core Web API**  
- **Entity Framework Core (SQL Server)**  
- **JWT Authentication**  
- **Swagger** (API testing & docs)  
- **Services + DTO Pattern**  

## Database
- **SQL Server**

---

#  Installation & Setup

## 1️⃣ Clone the Repository

- git clone https://github.com/Rabbia-Noor/StudentManagementSystem.git
- cd StudentManagementSystem
  
## 2️⃣ Backend Setup (APIPROJECT)
- Open the APIPROJECT folder in Visual Studio
- Update the connection string in appsettings.json to match your SQL Server
- Run database migrations:
- dotnet ef database update
- Start the backend API:

- Open Swagger UI at:
- https://localhost:5001/swagger
  
## 3️⃣ Frontend Setup (StudentDatabase)
Open the StudentDatabase folder in Visual Studio
- Update the API base URL in appsettings.json or Program.cs
- Run the Blazor frontend:
- Open in browser:
- https://localhost:5002
  
##  Usage
- Register or log in with JWT authentication
- Manage students: Add → View → Update → Delete
- View charts of students distribution by gender
- Use Swagger to test API endpoints

##  Screenshots
###  Login  
<img src="images/login.jpg" alt="Login" width="500"/>

###  Signup  
<img src="images/signup.jpg" alt="Signup" width="500"/>

###  Add Student  
<img src="images/add_student.jpg" alt="Add Student" width="500"/>

###  Delete Student  
<img src="images/delete.jpg" alt="Delete Student" width="500"/>

###  View Students  
<img src="images/view.jpg" alt="View Students" width="500"/>

###  Gender Distribution  
<img src="images/distribution.jpg" alt="Distribution" width="500"/>

##  API Endpoints
Method	Endpoint	Description
- GET	/api/students	Get all students
- GET	/api/students/{id}	Get student by ID
- POST	/api/students	Add a new student (using DTO)
- PUT	/api/students/{id}	Update student by ID
- DELETE	/api/students/{id}	Delete student by ID
- POST	/api/auth/login	User login (JWT)
- POST	/api/auth/register	User registration

## Future Enhancements
-  Role-based access (Admin, Teacher, Student)
-  Advanced analytics dashboard (grades, attendance, performance)
-  Export data (PDF, Excel)
-  Deploy to Azure with CI/CD pipelines

###  Author
[Rabbia Noor](https://github.com/Rabbia-Noor)
