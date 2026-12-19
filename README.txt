Open the project folder in Visual Studio 2022 and restore NuGet packages. Ensure firebase-service-account.json Build Action = Content and Copy to Output Directory = Copy if newer.
FLEXILEAVE MANAGEMENT SYSTEM
============================

1. PROJECT OVERVIEW
-------------------

FlexiLeave is a web-based Leave Management System developed using ASP.NET Core MVC and Firebase. The system is designed to simplify and manage employee leave requests through a structured approval process involving Supervisors and Heads of Department (HODs).

The application provides a centralized dashboard where authorized personnel can review leave requests, make approval recommendations, issue final decisions, and access previously processed leave records.

The system integrates Firebase Authentication for user login and Firebase Cloud Firestore for storing and retrieving user information and leave request records.


2. MAIN FEATURES
----------------

- User Authentication:
  Allows registered Supervisors and HODs to log in using their Firebase Authentication credentials.

- Role-Based Access:
  Provides different dashboard experiences for Supervisors and HODs, depending on their assigned roles.

- Supervisor Review:
  Supervisors can view incoming employee leave requests, inspect request details, and either recommend or decline a recommendation.

- HOD Approval:
  HODs can review requests processed by Supervisors and make the final decision to approve or reject leave applications.

- Leave Request Details:
  Displays employee information, leave type, dates, total leave days, reasons, request status, and supporting document information where available.

- Feedback:
  Allows HODs to provide optional feedback when making final leave decisions.

- Leave History:
  Stores and displays previously processed leave requests, including their final approval status.

- Password Recovery:
  Provides a password recovery feature that allows users to request a password reset through Firebase Authentication.

- Notifications:
  Includes a Firebase Cloud Messaging notification service for sending push notifications where the required Firebase messaging configuration and employee device tokens are available.


3. APPROVAL WORKFLOW
--------------------

The system follows a two-level leave approval process.

STEP 1: EMPLOYEE SUBMITS A REQUEST

An employee submits a leave application through the connected employee application. The request is stored in the Firebase Firestore "leave_requests" collection.

STEP 2: SUPERVISOR REVIEW

The Supervisor logs into the web application and accesses the Supervisor Dashboard.

The Supervisor can:
- View submitted leave requests.
- Open individual requests to inspect their details.
- Recommend a request for approval.
- Decline to recommend a request.

The Supervisor's decision is recorded, and the request is forwarded to the HOD for final review.

STEP 3: HOD FINAL DECISION

The HOD logs into the application and accesses the HOD Dashboard.

The HOD can:
- View requests awaiting final approval.
- Review the Supervisor's recommendation.
- Inspect employee leave information.
- Provide optional feedback.
- Approve or reject the leave request.

STEP 4: LEAVE HISTORY

After the HOD makes a final decision, the request is transferred to the "leaveHistory" Firestore collection.

The processed request is removed from the intermediate "leaves" collection, and its final decision is recorded for historical reference.


4. TECHNOLOGIES USED
--------------------

Backend:
- C#
- ASP.NET Core MVC
- .NET 8

Frontend:
- HTML5
- CSS3
- JavaScript
- Razor Views

Database and Backend Services:
- Firebase Cloud Firestore
- Firebase Authentication
- Firebase Admin SDK
- Firebase Cloud Messaging

Development Environment:
- Visual Studio / Visual Studio Code
- .NET SDK 8
- NuGet Package Manager


5. PROJECT STRUCTURE
--------------------

LeaveManagement/
|
|-- Controllers/
|   |-- AuthController.cs
|   |-- DashboardController.cs
|   |-- LeaveHistoryController.cs
|   |-- LeaveRequestsController.cs
|
|-- Models/
|   |-- FirebaseAuthResponse.cs
|   |-- LeaveRequestDetailModel.cs
|
|-- Services/
|   |-- FirebaseAuthService.cs
|   |-- FirestoreService.cs
|   |-- NotificationService.cs
|
|-- Views/
|   |-- Auth/
|   |   |-- Login.cshtml
|   |   |-- ForgotPassword.cshtml
|   |
|   |-- Dashboard/
|   |   |-- Index.cshtml
|   |   |-- Details.cshtml
|   |
|   |-- LeaveHistory/
|       |-- Index.cshtml
|
|-- wwwroot/
|   |-- css/
|   |-- js/
|
|-- Properties/
|-- Program.cs
|-- appsettings.json
|-- LeaveManagement.csproj
|-- LeaveManagement.sln
|-- README.txt


6. FIREBASE DATABASE COLLECTIONS
--------------------------------

The application interacts with the following Firestore collections:

users
Stores user information and assigned roles used during authentication and role verification.

leave_requests
Stores incoming employee leave applications and their approval status.

leaves
Stores requests that have undergone Supervisor review and are awaiting the HOD's final decision.

leaveHistory
Stores completed leave requests together with their final decisions and processing information.


7. INSTALLATION AND CONFIGURATION
---------------------------------

Requirements:

- .NET 8 SDK
- ASP.NET Core Runtime 8
- Visual Studio or Visual Studio Code
- A configured Firebase project
- Firebase Authentication enabled
- Firebase Cloud Firestore database configured

Firebase Configuration:

1. Create or use an existing Firebase project.
2. Enable Firebase Authentication.
3. Configure the required sign-in method.
4. Set up Cloud Firestore.
5. Configure the Firebase project ID and Web API key in appsettings.json.
6. Generate a Firebase service account credential for server-side Firestore access.
7. Configure the credential path using the Firebase CredentialPath setting.

IMPORTANT:
The Firebase service account JSON file contains sensitive credentials. Do not publish it to GitHub or distribute it publicly. Store credentials securely and configure them separately for each environment.


8. HOW TO RUN THE APPLICATION
-----------------------------

STEP 1:
Open the LeaveManagement project folder in Visual Studio or Visual Studio Code.

STEP 2:
Open the terminal in the project directory.

STEP 3:
Restore the required NuGet packages:

dotnet restore

STEP 4:
Build the application:

dotnet build

STEP 5:
Run the application:

dotnet run

STEP 6:
Open the HTTPS address displayed in the terminal in your web browser.

The application should open on the FlexiLeave login page.


9. AUTHENTICATION AND USER ROLES
--------------------------------

The application supports two user roles:

SUPERVISOR
Responsible for reviewing incoming employee leave requests and forwarding recommendations to the HOD.

HOD (HEAD OF DEPARTMENT)
Responsible for reviewing Supervisor-processed requests and making the final approval or rejection decision.

Users must already have valid Firebase Authentication accounts and corresponding user records with the appropriate roles in Firestore.


10. PROJECT PURPOSE
-------------------

The purpose of FlexiLeave is to improve the efficiency of employee leave administration by digitizing the review and approval process.

By integrating a mobile-based leave submission system with a web-based management dashboard, the solution provides a more organized approach to processing applications, monitoring approval progress, recording decisions, and maintaining leave history.

The system aims to reduce manual administrative work, improve communication between approval levels, and provide a centralized platform for managing employee leave applications.


