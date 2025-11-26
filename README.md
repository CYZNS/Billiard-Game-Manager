# 🎱 Billiard Hub Manager

A C# Windows Forms application designed to streamline the management of billiard tables, track session times, and automate billing calculations.

![Game Screenshot](image.png)

## 📝 Description
Billiard Hub Manager allows parlor owners to manage up to 8 tables simultaneously. It handles player registration, real-time session tracking, and financial calculations based on customizable hourly rates. The system features an intelligent queue mechanism that automatically assigns the first available table to new players.

## ✨ Features
* **Multi-Table Management:** Simultaneously track status and time for 8 independent tables.
* **Smart Allocation:** Automatically finds and assigns the first available table to a new player.
* **Dynamic Billing:** Calculates final costs based on session duration and user-defined hourly rates.
* **Session Control:** Full control to **Start**, **Pause**, and **End** sessions.
* **Receipt Generation:** Instantly generates a receipt popup with the final price upon ending a session.
* **Real-Time Timer:** Visual `hh:mm:ss` stopwatch for every active table.

## 🛠️ Built With
* **Language:** C#
* **Framework:** .NET Windows Forms (WinForms)
* **IDE:** Visual Studio

## 💻 How It Works (Code Highlights)
This project demonstrates several key programming concepts:
* **Event Handling:** Uses a **single event handler** for multiple buttons (Start, Stop, Pause) by utilizing the `Tag` property to identify which table is being controlled. This adheres to the **DRY (Don't Repeat Yourself)** principle.
* **Arrays & Loops:** Manages table states using arrays to handle logic efficiently without code duplication.
* **Timers:** Utilizes `System.Windows.Forms.Timer` for accurate real-time tracking.


## 📸 Usage
1.  **Register:** Enter a "Player Name" and the "Hourly Rate" at the top.
2.  **Add:** Click the `ADD +` button. The system will unlock the first available table.
3.  **Play:** Click `Start` on the specific table to begin the timer.
4.  **Pause:** Use `Pause` if the players take a break (timer stops).
5.  **Finish:** Click `End` to close the session and view the calculated receipt.


## 👤 Author
**[Your Name]**
* LinkedIn: [ www.linkedin.com/in/yazanaldalati12 ]

---
*This project was created for educational purposes to demonstrate proficiency in C# and Windows Forms development.*
