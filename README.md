# C# Task Manager (Console)

A functional To-Do list application that runs in the terminal. This project demonstrates basic CRUD (Create, Read, Update, Delete) operations in C#.

## ✨ Key Features
* **Dynamic Storage:** Uses `List<string>` to manage tasks in real-time.
* **Command Parsing:** Handles user commands like `add`, `list`, and `remove` using string methods (`.Split`, `.ToLower`, `.StartsWith`).
* **Safe Removal:** Implements index-based removal with bounds checking to prevent errors.
* **Alphabetical View:** Automatically sorts tasks when listing (via LINQ).

## 🛠️ Technical Implementation
* **Language:** C# 12 / .NET 9
* **Data Structures:** `List<T>` for task storage.
* **LINQ:** Used for sorting and filtering data.

## 📖 Lessons Learned
This project was a deep dive into **String manipulation**. I learned how to clean user input using `.Trim()` and `.ToLower()` and how to separate command keywords from user data using `.Split(' ', 2)`.