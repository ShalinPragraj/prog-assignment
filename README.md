Project/app name:
TaskOneDraft
Current version 1.0
---------------------------------------------------------------------------
Description:
The app is a Contract Monthly Claim System (CMCS). It is an MVC Web App that allows Lecturers to submit claims that calculate how much they should be paid. Once they submit a claim, it can either get accepted or rejected by a programme coordinator or academic manager.

The application does the following:
1) Create an Account
2) Login
3) Create roles as an admin
4) Submit claims as a lecturer
5) View and track the claim status
6) Approve or reject claims as a programme coordinator or academic manager
---------------------------------------------------------------------------
Version:
Microsoft Visual Studio Community 2022 (64-bit) - Current
Version 17.11.0

---------------------------------------------------------------------------
Hardware specs:
1.8 GHz or faster processor. Quad-core or better recommended.
2 GB of RAM.8GB of RAM recommended.
20 to 50GB of available hard disk space.
Install Microsoft Visual Studio Community 2012 on a Solid State Drive(SSD) for better performance.

---------------------------------------------------------------------------
Software specs
Windows 10 version 1703 or higher: Home, Professional, Education, and Enterprise (LTSC and S are not supported).
Windows 11 version 21H2 or higher: Home, Pro, Pro Education, Pro for Workstations, Enterprise, and Education.

---------------------------------------------------------------------------
Installation Instructions:
Microsoft Visual Studio 2022 is required
Microsoft Visual Studio Community 2022 (64-bit) - Current
Version 17.11.0

---------------------------------------------------------------------------
How to run the program:
Once the project/solution is opened, click on 'Start' towards the upper center of visual studio.

---------------------------------------------------------------------------
Login:
Once the program is running, and the home page of the web browser is displayed, you will first have to create
an account. To do this, you will have to click on the Register button on the top right of the Welcome web page, 
to the left of the Login button. 

You will now be greeted with the Register web page. On this page, you will have to enter your First Name, last Name, Email, password and password confirmation.
The password has to contain letters, numbers, and a special character. You will then have to confirm your password. If the 
passwords do not match, you will not be allowed to continue. When you click on Register, your email will be confirmed 
and you will then be allowed to login.

You will then go to the login web page, which is done by clicking on the login button on the top right of the web page. 
Here, you will enter your email and password. If the email and password is correct, you will be logged in. 
You will also be redirected to the home page. You can use all the functionalities of the web application from this point.

---------------------------------------------------------------------------
Steps to use the application:
Once you are at the home page, you must follow the following steps to use the application:
	1) Home Page
	2) Register
	3) Login
        4) Create roles as an admin
	5) Submit claims
	6) Approve and reject claims
	7) Track claim status
 
---------------------------------------------------------------------------
1) Home Page
This is the page that you will be greeted with when you enter the web application. This is a hub for the you to access all the web
applications functionalities, such as:
1) Register
2) Login
3) submit claims
4) View claims
5) Approve or reject claims
---------------------------------------------------------------------------
2) Create roles
Admins will be able to create roles that will be stored in the database and users will be able to login as these roles.

Admins will have to click on the create roles button on the nav bar. Once this is done you will be greeted with the create roles page.

the aim of this function is to allow admins to create roles for the web app.

Steps to use the application (For admins creating roles)
         1) You will have to enter the name of the role you want to create then click the create role button and the role will be created.
	 
---------------------------------------------------------------------------

3) Register
You will have to click on the register button on the top right of the web page, next to the login button. Once this is done,
you will be greeted with the register page.

The aim of this function is to allow users to create an account so that they can login and see only their information 
regarding their role in working with claims.

Steps to use the application(For the register web page)
	1) You will have to enter your First Name in the textbox labeled 'First Name'.
	2) You will then have to enter your Last Name in the textbox labeled 'Last Name'
	3) You will have to enter your Email in the textbox labeled 'Email'.
        4) You will have to enter your Password in the textbox labeled 'Password'.
        5) You will have to enter your Password again in the textbox labeled 'Confirm Password'.
	6) You will then click on the 'Register' button, and it will save all your data to the 'User' table.

NOTE: If any information is not entered in the textboxes, an error will appear telling the user to enter the information
      that was missed.
      
---------------------------------------------------------------------------
4) Login
You will have to click on the login button on the top right of the web page. Once this is done,
you will be greeted with the login page.

The aim of this function is to allow the user to login with their Email and password so that they can access
their own data.

Steps to use the application(For the login screen)
	1) You will have to enter your Email in the textbox labeled 'Email'.
	2) You will then have to enter your password in the textbox labeled 'Password'
	3) You will then click on the 'Login' button. If you already have an account, you will be logged in,
	   and all your data will be shown. If you do not have an account, you will not be logged in,
	   and you will have to create an account before logging in. This can be done by clicking on the register button.

NOTE: If any information is not entered in the textboxes, an error will appear telling the user to enter the information
      that was missed.
      
---------------------------------------------------------------------------
5) Submit claims (When logged in as a lecturer)
You will have to click on the Submit Claims button on the top left hand side of the webpage next to the Home button.

The aim of this function is to allow the user to Submit a claim on the web app.

Steps to use the application(Submitting claims)
	1) You will have to enter all your information including hours worked and the start and end date of your work period on the website
 
---------------------------------------------------------------------------
6) Track Claims (as a lecturer)
This is done on the Verify claims page.

The aim of this function is to allow lecturers to view the status of their claims where it will say 'pending' until a programme coordinator or academic manager approves or rejects it where it will either say 'approved' or 'rejected'.

---------------------------------------------------------------------------
7) Approve or reject claims (As a programme coordinator or Academic Manager)
This is done on the Verify claims page.

The aim of this function is to allow the programme coordinator or academic manager that is logged in to approve and reject claims.

Steps to use the application(For approving and rejecting claims)
	1) When the approve or reject button is clicked, the claim status will change from pending to approved or rejected.
	2) This will then reflect for the lecturer who submitted the claim.
 
---------------------------------------------------------------------------
FAQs
1) Question:
Can data be kept after the program is closed?
   Answer:
Yes, data can be kept after the program is closed.

2) Question:
What happens if I accidentally press the incorrect button when approving and rejecting claims?
   Answer:
You can you can easily click the button you intended to and the status will be updated as you intended.

3) Question:
Will the program give me the total amount I am meant to receive for my work period?
   Answer:
The program automatically calculates the total amount you are meant to receive for your work period. 

4) Question:
Will I be able to see the status of my claim as soon as it is updated?
   Answer:
You will be able to see the status of your claim as soon as it is updated. 
---------------------------------------------------------------------------
Code attribution(Acknowledgements)
Part 1:

Joydip Kanjilal
-> InfoWorld, How to work with EF Core migrations in ASP.NET Core
-> How to drop a table
-> Link: https://www.infoworld.com/article/3691114/how-to-work-with-ef-core-migrations-in-aspnet-core.html#:~:text=If%20you%20need%20to%20undo,the%20most%20recently%20applied%20migration.

Priyanka Singh
-> C#Corner, Complete Login And Registration System In ASP.NET MVC Application With Database Connection
-> Registration and Login page explained
-> Link: https://www.c-sharpcorner.com/article/simple-login-and-registration-form-in-asp-net-mvc-using-ado-net/

Coders Media
-> YouTube Channel, Edit Records in table in Sql database using Asp net mvc part2
->Link: https://www.youtube.com/watch?v=uuPjl4nF0Ig

tutorialsEU - C#
-> YouTube Channel, Create DROPDOWNS in ASP.NET Core using DropDownList and GetEnumSelectList!
->Link: https://youtu.be/pigM1PojI0Q?si=jBQaXlZNmV2NaAcH

---------------------------------------------------------------------------
Frameworks and plugins used:
<?xml version="1.0" encoding="utf-8" ?>
<configuration>
    <startup> 
        <supportedRuntime version="v4.0" sku=".NETFramework,Version=v4.7.2" />
    </startup>
</configuration>
---------------------------------------------------------------------------
Changes based on feedback:
->I have used identity to store user data to the tables in my database.
->I have changed the layout to be more seamless to users.
->The design is more intuitive to users as the register and login is now located in the nav bar.
->The design is structured as a website with buttons in the nav bar informing users on what each page does.
->There is error and exception handling as users will need to enter the correct details when registering and logging in as well as when submitting claims as a lecturer or approving and rejecting claims as a programme coordinator or academic manager

---------------------------------------------------------------------------
Developer info
Name: Shalin Saul Pragraj
Email: ST10039022@vcconnect.edu.za

---------------------------------------------------------------------------
Github Repository link:
https://github.com/VCWVL/prog6212-part-2-st10039022.git
