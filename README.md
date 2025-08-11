jkBankATMSimulation Console App (C# .NET Core)
Overview
A simple ATM Simulation Console Application built with C# and .NET Core demonstrating core Object-Oriented Programming (OOP) concepts and SOLID principles.

This project follows a layered architecture:

DAL (Data Access Layer) — contains data models and repository interfaces/implementations

BLL (Business Logic Layer) — handles authentication and transaction services

UI (User Interface) — a simple console app to interact with the ATM

Features
Login using Account Number and PIN

Check account balance

Deposit money

Withdraw money (with overdraft support for checking accounts)

Input validation to ensure safe user interactions

Technologies Used
C# 10 / .NET 7.0

Console Application

Object-Oriented Programming (Encapsulation, Inheritance, Polymorphism)

SOLID Principles (Single Responsibility, Dependency Injection)

Layered Architecture (DAL, BLL, UI)

In-memory data storage (List) as a fake database

Sample Accounts for Testing
Account Type	Account Number	PIN	Initial Balance	Overdraft Limit
Savings Account	123456	1111	1000	None
Checking Account	654321	2222	500	Up to -500

Getting Started
Prerequisites
.NET 7.0 SDK

How to Run
Clone this repository:
git clone https://github.com/your-username/atm-simulation.git
cd atm-simulation

git clone https://github.com/your-username/atm-simulation.git
cd atm-simulation
