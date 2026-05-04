# 🧪 UI Automation Framework (C# + Selenium + NUnit)

A simple but scalable UI test automation framework built with **C#**, **Selenium WebDriver**, and **NUnit**, using the **Page Object Model (POM)** design pattern.

---

## 📌 Tech Stack

- C#
- .NET 8
- Selenium WebDriver
- NUnit
- Page Object Model (POM)

---

## 📁 Project Structure

The framework is organized using the Page Object Model (POM) to ensure maintainability and scalability.


Driver/ → WebDriver setup and management

Base/ → BaseTest and BasePage classes

Config/ → Configuration reader (app settings)

Helpers/ → Utilities (Logger)

Models/ → Data models used in tests (e.g. User)

Pages/ → Page Object classes (LoginPage, InventoryPage, CartPage, etc.)

TestData/ → Test data providers and static test inputs

Tests/ → Test classes containing test scenarios

## 🧪 How to Run Tests

### 🔹 Prerequisites
- .NET 8 SDK installed
- Visual Studio or VS Code
- Chrome browser installed

---

### 🔹 Run Tests via Command Line

Navigate to the project root and run:

dotnet restore
dotnet test

### 🔹 Run Tests via Visual Studio

Open the solution file (.sln)
Build the solution (Ctrl + Shift + B)
Open Test Explorer
Click Run All Tests

