<h1 align="center">
  <img src="docs/assets/logo.png" alt="Tech Library" width="600">
</h1>

<p align="center">
  <a href="LICENSE"><img src="https://img.shields.io/badge/LICENSE-MIT-2E7D32?style=for-the-badge" alt="License: MIT"></a>
  <a href="https://unity.com/"><img src="https://img.shields.io/badge/ENGINE-Unity_6000.3-000000?style=for-the-badge&logo=unity&logoColor=white" alt="Engine: Unity 6000.3"></a>
  <a href="https://learn.microsoft.com/dotnet/csharp/"><img src="https://img.shields.io/badge/LANGUAGE-C%23-239120?style=for-the-badge" alt="Language: C#"></a>
  <a href="https://unity.com/srp/universal-render-pipeline"><img src="https://img.shields.io/badge/RENDER_PIPELINE-URP_17.3-000000?style=for-the-badge&logo=unity&logoColor=white" alt="Render pipeline: URP 17.3"></a>
  <a href="https://docs.unity3d.com/Packages/com.unity.inputsystem@1.20/manual/index.html"><img src="https://img.shields.io/badge/INPUT-Input_System_1.20-000000?style=for-the-badge&logo=unity&logoColor=white" alt="Input: Input System 1.20"></a>
  <img src="https://img.shields.io/badge/UI-uGUI_2.0_%2B_TextMesh_Pro-000000?style=for-the-badge&logo=unity&logoColor=white" alt="UI: uGUI 2.0 and TextMesh Pro">
  <img src="https://img.shields.io/badge/PLATFORM-Windows_%7C_Web-0078D4?style=for-the-badge" alt="Platform: Windows and Web">
  <img src="https://img.shields.io/badge/HOSTING-Vercel-000000?style=for-the-badge&logo=vercel&logoColor=white" alt="Hosting: Vercel">
</p>

<p align="center">
  <a href="#about-this-project">About</a> · <a href="#overview">Overview</a> · <a href="#preview">Preview</a> · <a href="#features">Features</a> · <a href="#play-on-windows">Download</a> · <a href="#setup-instructions">Setup</a> · <a href="#troubleshooting">Troubleshooting</a> · <a href="#build-for-windows">Build</a> · <a href="#how-to-play">How to Play</a> · <a href="#controls">Controls</a> · <a href="#game-logic">Game Logic</a> · <a href="#team">Team</a> · <a href="#license">License</a>
</p>

<p align="center"><em>A first-person game where you run an IT library and learn IT topics. Each patron asks about one topic. You find the book, give it, and answer a question about it.</em></p>

## About This Project

This project was developed for educational purposes as a game development project for a BSIT 2nd Year course, INTE 201: Programming 3 (Structured Programming), at university.

### Development Methodology

This project was developed through the lessons of the course. Intent-Driven Software Development and generative AI-assisted development backed up this work.

The parts below describe the lessons, the two approaches, and the practices used to plan, build, and check the game. The [Development History](#development-history) shows the steps in order.

#### Course Lessons

Each lesson of the course has a part in the game:

| Lesson | Where the game uses it |
|---|---|
| Introduction to C# Programming | All the game code is C#, in `Assets/_TechLib/Scripts`. |
| Lesson 1: Flowchart, Algorithm and Pseudocode | The flowchart and the pseudocode in [Game Logic](#game-logic). |
| Lesson 3: Data Types and Variables | `SaveData` keeps the score, the coins, and the streak as `int`, the fastest serve as `float`, IDs as `string`, and flags as `bool`. Enums such as `GameState` and `Category` name the states and the shelves. |
| Lesson 4: Conditional Statements | An `if` statement in `LibraryGame.HandOver()` checks for the right book. A `switch` statement in `LibraryGame.Start()` restores the saved phase. |
| Lesson 5: Iteration Statements | The catalog search `TopicDatabase.Search()` uses `foreach` and `while` loops. |
| Lesson 6: Class and Objects | Classes such as `LibraryGame`, `ScoreSystem`, and `PatronNPC` run the game. Each topic is a `TopicData` object. |
| Lesson 7: Inheritance and Polymorphism | `ThemeUpgrade` inherits from `Upgrade` and overrides `IsTheme`. `FireFlicker`, `FishSwim`, and `CatIdle` inherit from `IdleAnimation` and override `Animate()`. |
| Lesson 8: Constructors | `FollowUp` and `TopicData` have overloaded constructors. The copy constructor `SaveData(SaveData)` calls `this()`, and `ThemeUpgrade` calls `base(...)`. |
| Lesson 9: Structs and Interfaces | `SummaryLine` and `SpawnWeight` are structs. The desk, the catalog, the shelf signs, the shop board, the books, and the patrons use the `IInteractable` interface. |

#### Intent-Driven Software Development

Each step started with a written intent: what the player must be able to do, and how to see that it works. Then the step was built and checked against that intent in play tests. Read [Iterative and Incremental Development](#iterative-and-incremental-development) and [Testing and Quality Checks](#testing-and-quality-checks).

#### Generative AI-Assisted Development

Generative AI tools helped write and review the code and the documentation. Each change had a set intent, and each result was reviewed, played, and tested before the final decision. Each change went into Git as a reviewed commit.

#### Iterative and Incremental Development

The game was built in small steps. After each step, the game was complete and playable. Each step added one part:

1. The patron loop, the saves, pause, and fullscreen.
2. Touch controls for phones and tablets.
3. Performance work: render-size limits and static batches.
4. The cast of 14 patrons.
5. The guided tutorial.
6. The Admin Demo.

Each step was played before the next one started. Problems found in play became fixes in the next step.

#### Algorithm Design

The flowchart and the pseudocode in [Game Logic](#game-logic) show the algorithm of the game. They use the symbols and the commands from Lesson 1 of the course. The code follows the same steps. Each step of the pseudocode has a part in the code:

| Pseudocode step | Code |
|---|---|
| `READ score, coins, streak from saveFile` | `SaveSystem.Load()` |
| `PRINT patronRequest` | `LibraryUI.ShowRequest()` |
| `READ searchWord` | `TopicDatabase.Search()` |
| `WHILE chosenBook <> topicBook` | `LibraryGame.HandOver()` |
| `WHILE answer <> correctAnswer` | `LibraryUI.ShowFollowUp()` |
| `COMPUTE points` | `ScoreSystem.CompletePatron()` |
| `WRITE score, coins, streak to saveFile` | `SaveSystem.Save()` |

#### Modular, Object-Oriented Design

Each folder in `Scripts` has one job. Core runs the game. Data keeps the content. Gameplay makes the 3D world. Art makes the textures. UI makes the screens. Read [Project Structure](#project-structure) for each file.

* **Interfaces:** the desk, the catalog computer, the shelf signs, the shop board, the books, and the patrons all use the `IInteractable` interface. The game finds the object that the player looks at and calls `Use()`. It does not need to know the type of the object.
* **Encapsulation:** each class shows only the methods that other classes need. For example, other classes read the save data only through `SaveSystem`.
* **Partial classes:** large classes are in more than one file, so each file stays easy to read. Examples are `LibraryWorld`, `LibraryUI`, and `TopicDatabase`.

#### Data-Driven Content

The topics, the patrons, the ranks, the badges, and the upgrades are data tables in `TopicDatabase`, `PatronCast`, and `Rewards`. The game logic reads the tables. To add a topic, you add one entry to the table. You do not change the logic.

#### Procedural Generation

The game makes its content in code when it starts. This includes the library room, the shelves and books, the patrons, the pixel-art textures, the UI frames, and the sounds. This gives:

* A small download, because there are almost no image, model, or sound files.
* One art style in all parts of the game.
* Easy changes. One change in C# changes the asset everywhere.

#### Version Control with Conventional Commits

The project uses Git and GitHub. Each commit has one change and a message in the Conventional Commits format:

* `feat`: a new feature, for example `feat(touch): add touch controls`.
* `fix`: a bug fix, for example `fix(render): stop shelf z-fighting`.
* `perf`: a performance improvement.
* `refactor`: a change to the code that does not change the game.
* `docs` and `chore`: the README and the repository files.

The text in parentheses is the part of the game that changed.

#### Continuous Delivery

Each step of the game has a new web build. When a new web build is pushed to GitHub, Vercel deploys it automatically. Read [Deploy to Vercel](#deploy-to-vercel). The Windows build is a download in the GitHub releases. So the newest version is always available to play.

#### Testing and Quality Checks

The project has no automated unit tests. Each change is tested by hand:

* **Play testing:** each new feature is played in the Unity editor and in the web build, with the mouse, the keyboard, and touch input.
* **Performance soak test:** after a change, one session serves 30 patrons with all upgrades owned. Memory, object counts, and draw batches must stay flat. This test found a memory leak in the patron labels. The fix is in the history.
* **Build checks:** each web build is started in a browser before it is pushed. This found a shader variant and collider types that the build removed. A base material in `Resources` and the file `link.xml` now keep them.
* **Bug fixes:** each problem found becomes a `fix` or `perf` commit, for example the shelf z-fighting and the chandelier light flicker.

## Overview

You are the librarian of an IT library. Patrons walk to your desk and ask about an IT topic. You use the catalog computer to find the shelf. Then you get the correct book and give it to the patron. The patron asks a follow-up question about the book. A short explanation of the topic follows. You get points and coins for each patron.

The library has 60 topics in 6 categories. Each category has its own shelf with 10 books. The topics go from basic (level 1) to advanced (level 10).

| Shelf | Wall | Levels | Two of the 10 topics |
|---|---|---|---|
| Basic IT | Left wall, at the back | 1 to 10 | Bits and Bytes, Cybersecurity Basics |
| Computer Systems | Left wall, at the center | 1 to 10 | The CPU, Virtualization |
| Programming | Left wall, near the entrance | 1 to 10 | Variables and Data Types, Recursion |
| IT Programming Languages | Right wall, at the back | 1 to 10 | Python, Kotlin and Swift |
| Networking | Right wall, at the center | 1 to 10 | IP Addresses, The OSI Model |
| IT Challenge | Right wall, near the entrance | 1 to 10 | Binary Counting Challenge, Logic Gates |

"Left" and "right" are from your desk, when you look at the entrance. Each shelf has a brass sign with its category name.

## Preview

### Walkthrough Video

<p align="center">
  <a href="https://cdn.jsdelivr.net/gh/shintaro-szk/tech-lib@main/docs/screenshots/walkthrough.mp4"><img src="docs/screenshots/walkthrough.png" alt="Play the walkthrough video. The frame shows the patron Anne at the desk, her request at the top of the screen, and the Library Catalog computer." width="720"></a>
</p>
<p align="center"><em>A 3-minute walkthrough with the game sound: the start screen, the tutorial, two patrons, the Library Shop, the Journal, and the Admin Demo. Select the image to play the video in your browser, or <a href="docs/screenshots/walkthrough.mp4">download the MP4 file</a>.</em></p>

### Screenshots

The video comes from the Windows build. All images come from the web build of the game.

<p align="center">
  <img src="docs/screenshots/start-screen.gif" alt="The start screen: the wooden TECH LIBRARY sign moves up and down slowly, gold dust rises, and a light moves across the OPEN SOURCE ON GITHUB plaque." width="720">
</p>
<p align="center"><em>The start screen. The buttons are START, SETTINGS, ABOUT, and LEAVE. ADMIN DEMO is at the bottom left, and the GitHub link is at the bottom right.</em></p>

<p align="center">
  <img src="docs/screenshots/library-tour.gif" alt="The view turns 360 degrees from the desk: the patron at the desk, the catalog computer, the six shelves with their signs, the chandeliers, and the arched windows." width="720">
</p>
<p align="center"><em>A full turn from the desk. The left wall has Basic IT, Computer Systems, and Programming. The right wall has IT Programming Languages, Networking, and IT Challenge.</em></p>

<p align="center">
  <img src="docs/screenshots/catalog-search.gif" alt="The player opens the Library Catalog and types the word bytes. The result is Bits and Bytes, on the Basic IT shelf, upper (eye-level) row." width="720">
</p>
<p align="center"><em>The catalog. Type a word from the request. The result shows the shelf and the row.</em></p>

<p align="center">
  <img src="docs/screenshots/find-book.gif" alt="The player walks to the Basic IT shelf, looks at the book Bits and Bytes until it slides out, picks it up, reads it, and selects Keep this book." width="720">
</p>
<p align="center"><em>The player walks to the shelf, picks up the book, reads it, and keeps it.</em></p>

<p align="center">
  <img src="docs/screenshots/serve-patron.gif" alt="The player gives the book to the patron Anne. Anne asks how many bits are in one byte. The player selects 8. The explanation shows, and then the summary shows 165 points, 16 coins, and two new badges." width="720">
</p>
<p align="center"><em>The player gives the book, answers the question, reads the explanation, and gets points.</em></p>

<p align="center">
  <img src="docs/screenshots/admin-demo-room.gif" alt="The Admin Demo room with navy walls, the Catalog Pro screen, the library cat on the desk, and the rank IT Sage with 9,999 coins." width="720">
</p>
<p align="center"><em>The Admin Demo. All upgrades are in the room: navy walls, Catalog Pro, and the library cat on the desk.</em></p>

<table>
  <tr>
    <td width="50%" valign="top">
      <img src="docs/screenshots/library.png" alt="The desk view: the patron Anne asks about megabytes and gigabytes. The catalog computer is on the left, and the score panel is at the top right.">
      <p><em>The desk. The request is at the top. The score panel is at the top right.</em></p>
    </td>
    <td width="50%" valign="top">
      <img src="docs/screenshots/shelf.png" alt="The Basic IT shelf: the book Bits and Bytes slides out, and the text says Bits and Bytes, (E) Pick up and read.">
      <p><em>The book under the crosshair slides out and shows its title.</em></p>
    </td>
  </tr>
  <tr>
    <td width="50%" valign="top">
      <img src="docs/screenshots/book.png" alt="The book reader for Bits and Bytes, Basic IT, level 1, with the buttons Keep this book and Put it back.">
      <p><em>The book reader. Keep the book, or put it back.</em></p>
    </td>
    <td width="50%" valign="top">
      <img src="docs/screenshots/give.png" alt="The player holds the book Bits and Bytes in front of the patron. The text says (E) Give Bits and Bytes to Anne.">
      <p><em>Bring the book to the patron and push E to give it.</em></p>
    </td>
  </tr>
  <tr>
    <td width="50%" valign="top">
      <img src="docs/screenshots/question.png" alt="The follow-up question: How many bits are in one byte? The answers are 4, 8, and 16.">
      <p><em>The follow-up question. The answer is in the book.</em></p>
    </td>
    <td width="50%" valign="top">
      <img src="docs/screenshots/explanation.png" alt="The Did you know? explanation for Bits and Bytes, with the note Added to your journal (J) and a Continue button.">
      <p><em>The explanation. The topic goes into the journal.</em></p>
    </td>
  </tr>
  <tr>
    <td width="50%" valign="top">
      <img src="docs/screenshots/summary.png" alt="The Perfect Service summary: Helped Anne +50, right book +50, answer +50, speed +0, perfect streak x1.1, 165 points, 16 coins, and the badges First Patron and Perfect Service.">
      <p><em>The summary shows each bonus, the points, the coins, and new badges.</em></p>
    </td>
    <td width="50%" valign="top">
      <img src="docs/screenshots/journal.png" alt="The Librarian's Journal: 1 of 60 topics learned, with one button and one progress bar for each of the six categories.">
      <p><em>The journal shows the learned topics in each category.</em></p>
    </td>
  </tr>
  <tr>
    <td width="50%" valign="top">
      <img src="docs/screenshots/badges.png" alt="Badges and Stats: rank Intern, score 165, 2 of 16 badges. First Patron and Perfect Service are unlocked. The other badges are locked.">
      <p><em>Badges and Stats. The list scrolls.</em></p>
    </td>
    <td width="50%" valign="top">
      <img src="docs/screenshots/shop.png" alt="The Library Shop with 16 coins: Desk Plants 40, Golden Desk Lamp 60, Poster Pack 70, Royal Rug 80, and the wall themes.">
      <p><em>The Library Shop. Use coins to buy upgrades.</em></p>
    </td>
  </tr>
  <tr>
    <td width="50%" valign="top">
      <img src="docs/screenshots/aquarium.png" alt="The Aquarium upgrade near the entrance, with fish in the tank.">
      <p><em>The Aquarium upgrade, near the entrance.</em></p>
    </td>
    <td width="50%" valign="top">
      <img src="docs/screenshots/phone.png" alt="A phone screen in landscape: the move stick on the left, and the JUMP, USE, JOURNAL, and PAUSE buttons on the right.">
      <p><em>A phone in landscape, with the touch controls. This image is from the Admin Demo.</em></p>
    </td>
  </tr>
</table>

## Features

* A first-person 3D library that the game makes in code when it starts.
* 60 IT topics in 6 categories. Each topic has a book text, a follow-up question, and a short explanation.
* 14 regular patrons. Each patron has the same name, role, look, and words each time.
* A catalog computer with a word search.
* Points, coins, a perfect streak, 6 librarian ranks, and 16 badges.
* A Library Shop with 11 upgrades that change the room.
* A journal for all learned topics.
* A guided tutorial for new players.
* An Admin Demo of a finished library. The demo needs a password.
* Keyboard and mouse controls, and touch controls for phones and tablets.
* Three pixel styles for the 3D view: Off, Soft, and Retro.
* Automatic saves in the Windows app and in the web browser.
* A Windows build and a web build. The web build is on Vercel.

## Play on Windows

You do not need Unity to play the game on Windows.

1. Go to the [latest release](https://github.com/shintaro-szk/tech-lib/releases/latest).
2. Download the file `TechLibrary-Windows.zip`.
3. Right-click the zip file and select **Extract All**. Do not start the game from inside the zip file.
4. Open the extracted folder and start `TechLibrary.exe`.
5. Windows can show the message "Windows protected your PC", because the game has no digital signature. Select **More info**, then select **Run anyway**.

Keep all the files in the folder together. `TechLibrary.exe` needs the folder `TechLibrary_Data` and the file `UnityPlayer.dll` next to it.

## Setup Instructions

Use these steps to open the project in Unity.

### 1. Install Unity

1. Install Unity Hub.
2. In Unity Hub, install Unity **6000.3.28f1**. Use this version only. A different version can change or break the project.
3. Add the module **Windows Build Support** for a Windows build. Add the module **Web Build Support** for a web build.

### 2. Get the project files

Use one of these methods:

* **GitHub Desktop:** Select **File > Clone repository > URL**. Enter `https://github.com/shintaro-szk/tech-lib.git`, then select **Clone**.
* **Git:** Run this command:

  ```
  git clone https://github.com/shintaro-szk/tech-lib.git
  ```

* **ZIP file:** On the GitHub page, select **Code > Download ZIP**. Right-click the zip file and select **Extract All**.

The project folder must contain the folders `Assets`, `Packages`, and `ProjectSettings`.

### 3. Open the project in Unity Hub

> [!IMPORTANT]
> Do not select **New project**. A new project is empty. It does not contain the game.

1. In Unity Hub, select **Projects**.
2. Select **Add > Add project from disk**.
3. Select the project folder (the folder that contains `Assets`, `Packages`, and `ProjectSettings`). Then select **Open**.
4. Select the project in the list to open it. Unity imports the assets. The first import can take some minutes.
5. Push **Play**. The game always starts at the start screen, from any open scene.

The scenes are in `Assets/Scenes`. The game uses two scenes: `MainMenu` and `Library`. The game code is in `Assets/_TechLib`.

## Troubleshooting

| Problem | Cause | Solution |
|---|---|---|
| Unity shows a "URP Empty Template" panel, a `SampleScene`, and no `_TechLib` folder. | You made a new empty project. It is not this repository. | Close Unity. In Unity Hub, select **Add > Add project from disk** and select the project folder. Do not select **New project**. |
| Unity Hub shows "Add project from disk" errors, or the folder is not a valid project. | The selected folder is not the project folder. | Select the folder that contains `Assets`, `Packages`, and `ProjectSettings`. For a ZIP download, this is the `tech-lib-main` folder inside the extracted folder. |
| Unity Hub asks for a different editor version. | Unity **6000.3.28f1** is not installed. | Install Unity **6000.3.28f1** in Unity Hub. Do not upgrade the project to a different version. |
| Push **Play** and nothing happens, or the console shows errors. | The first import is not complete. | Wait until the progress bar at the bottom right stops. Then push **Play** again. |
| `TechLibrary.exe` does not start, or it shows a missing file error. | The game started from inside the zip file, or a file is missing. | Extract all files from the zip file. Keep `TechLibrary_Data` and `UnityPlayer.dll` next to `TechLibrary.exe`. |
| Windows shows "Windows protected your PC". | The game has no digital signature. | Select **More info**, then select **Run anyway**. |

## Build for Windows

1. Select **File > Build Profiles**.
2. Select **Windows**.
3. Make sure that the scene list has `MainMenu` first and `Library` second.
4. Select **Build**. Select the folder `Builds/Windows`.

Git does not track the `Builds/` folder.

To share the Windows build as a release:

1. Put all the files in `Builds/Windows` into the zip file `TechLibrary-Windows.zip`. Do not include the folder that ends in `_BurstDebugInformation_DoNotShip`. The game does not use it.
2. On GitHub, go to **Releases > Draft a new release**.
3. Make a new tag, for example `v0.1.0`. Attach the zip file, then select **Publish release**.

## Build for the Web

1. Make sure that Unity has the module **Web Build Support**.
2. Select **File > Build Profiles**.
3. Select **Web**, then select **Switch Platform**. Wait until the switch is complete.
4. Select **Build**. Select the folder `webgl` in the repository root.
5. Keep the file `webgl/vercel.json`. Vercel needs it to send the compressed files correctly.
6. Test the build before you push it. If the room shows no walls or furniture (only text), build again without a platform switch. The first build after a switch from Windows can have incorrect shaders.

The web build is static files: HTML, JavaScript, WebAssembly, and data files. It does not need a server or .NET.

## Deploy to Vercel

1. Push the repository to GitHub.
2. In Vercel, select **Add New > Project**.
3. Import the GitHub repository.
4. Set **Root Directory** to `webgl`.
5. Set **Framework Preset** to **Other**.
6. Keep **Build Command** empty. Vercel does not build the game. Unity builds the game on your computer.
7. Select **Deploy**.

To update the web version, make a new web build into `webgl`. Commit and push the changes. Vercel deploys the new version.

## How to Play

### Game Flow

1. Select **START** on the start screen.
2. The loading screen shows. Then the library opens behind your desk.
3. New players see three welcome pages and then the tutorial.
4. A patron walks in through the entrance and stops at your desk.
5. The request shows at the top of the screen.
6. Find the book, give it to the patron, and answer the question (see [Serve a Patron](#serve-a-patron)).
7. The summary shows the points and the coins. Select **Next patron**.
8. The patron takes the book and walks out. The book goes back to its shelf.
9. The next patron walks in. This loop continues.

The game saves after each step. When you select **START** again, the game continues from the same patron and the same step.

### Serve a Patron

1. Read the request at the top of the screen. The request names a topic.
2. Look at the patron and push **E** to talk. This step is optional.
3. Look at the catalog computer on your desk and push **E**.
4. Type a word from the request. Each word must be in the title or in the text of a book. Type at least 2 letters.
5. Read the result. It gives the shelf and the row, for example "Shelf: Basic IT, upper (eye-level) row". The catalog shows a maximum of 7 results.
6. Push **Esc** to close the catalog.
7. Walk to the shelf. Look at a book on the correct row. The book slides out and shows its title.
8. Push **E** to pick up the book. The book reader opens.
9. Read the book. If it is the correct book, select **Keep this book**. If not, select **Put it back** and try a different book.
10. Walk to the patron. Look at the patron and push **E** to give the book.
11. If the book is not correct, the patron says so. The book goes back to its shelf, and the mistake counts. Get the correct book.
12. If the book is correct, the patron asks a follow-up question with three answers. Select the correct answer. The answer is in the book text.
13. If the answer is not correct, the game disables that answer. The mistake counts. Select a different answer.
14. Read the "Did you know?" explanation. The topic goes into your journal. Select **Continue**.
15. Read the summary. Select **Next patron**.

While you hold a book, push **R** to read it again, or push **Q** to put it back on its shelf.

### Topic Order and Shelves

Each shelf has two rows of real topic books, with 5 books on each row:

* The upper (eye-level) row has levels 1 to 5. A brass tag on the row says "LEVELS 1-5".
* The lower row has levels 6 to 10. Its tag says "LEVELS 6-10".
* A real topic book has a gold band near the top of its spine. The other books on the shelves are decoration.

Patrons ask for the topics in a fixed order. First, they ask for level 1 of each category. Then they ask for level 2 of each category, and so on, to level 10. After all 60 topics, the game shows a message, and a new round of patrons starts. Patrons in a new round use different request lines.

### Patrons

The library has 14 regular patrons. Each patron always has the same name, role, look, and words. Each patron has a pixel-art face that blinks.

| Role | Patrons |
|---|---|
| Student | Shintaro (BSIT 2nd year), Sean (SHS, ICT strand), Mae (BSCS freshman), Trixy (SHS, ICT strand), Jhamille (BSIT 4th year, capstone) |
| Teacher | Ma'am Grace (IT instructor), Sir Vincent (programming professor) |
| IT professional | Paul (network engineer), Stephanie (software developer), Nicolai (system administrator) |
| Curious visitor | Anne (office worker), Marco (small business owner), Lola Cora (retired teacher), Kenji (gamer and streamer) |

Students and curious visitors come more often at the start. Teachers and IT professionals come more often later. Teachers and IT professionals ask tough questions: they always ask the last follow-up question of a topic, and their points get × 1.2. The same patron does not come two times in a row. The cast is in `Assets/_TechLib/Scripts/Data/PatronCast.cs`.

### Points and Coins

Each patron gives points. Mistakes never remove points. A mistake only cancels a bonus and resets the perfect streak.

| Part | Points |
|---|---|
| Help the patron | +50 |
| Correct book on the first try | +50 |
| Correct answer on the first try | +50 |
| Speed | +50 at 45 seconds or less. After 45 seconds, the bonus decreases. At 120 seconds or more, the bonus is 0. |
| Teacher or IT professional (tough questions) | × 1.2 |
| Perfect streak | × (1 + 0.1 for each perfect patron in the streak), maximum × 2.0 |

* A perfect patron has no wrong book and no wrong answer. Each perfect patron adds 1 to the streak. A mistake sets the streak to 0.
* The coins are the points divided by 10, with a minimum of 1 coin.
* The timer runs only while the patron waits and you walk or use the catalog. It stops while you read a book, use a menu, or pause the game.

Example: Anne asks about Bits and Bytes. The book and the answer are correct on the first try, and the speed bonus is 0. This is the first perfect patron, so the streak multiplier is × 1.1. The result is (50 + 50 + 50 + 0) × 1.1 = 165 points and 16 coins.

### Ranks

Your total points give your rank. A new rank shows a banner.

| Rank | Total points |
|---|---|
| Intern | 0 |
| Library Assistant | 1,000 |
| Librarian | 3,000 |
| Senior Librarian | 6,000 |
| Head Librarian | 10,000 |
| IT Sage | 16,000 |

### Badges

The game has 16 badges. A new badge shows a banner. To see the badges, open the journal and select **Badges & Stats**.

| Badge | How to get it |
|---|---|
| First Patron | Serve your first patron. |
| Perfect Service | Serve a patron with no mistakes. |
| On a Roll | Get a streak of 5 perfect patrons. |
| Ten in a Row | Get a streak of 10 perfect patrons. |
| Speed Reader | Serve a patron in less than 20 seconds. |
| Regular Helper | Serve 10 patrons. |
| Library Favorite | Serve 25 patrons. |
| Full Round | Serve 60 patrons. |
| First 1,000 Points | Get 1,000 points in total. |
| Big Spender | Buy 3 library upgrades. |
| Basic IT Expert | Learn all Basic IT topics. |
| Computer Systems Expert | Learn all Computer Systems topics. |
| Programming Expert | Learn all Programming topics. |
| IT Programming Languages Expert | Learn all IT Programming Languages topics. |
| Networking Expert | Learn all Networking topics. |
| IT Challenge Expert | Learn all IT Challenge topics. |

### Library Shop

Use coins to buy upgrades for the library. To open the shop, look at the shop board on the back wall and push **E**. You can also open the Pause menu and select **Library Shop**.

| Upgrade | Price (coins) | What it does |
|---|---|---|
| Desk Plants | 40 | Puts two small plants on your desk. |
| Golden Desk Lamp | 60 | Changes the desk lamp to brass, with a warmer and larger light. |
| Poster Pack | 70 | Puts four more IT posters on the side walls. |
| Royal Rug | 80 | Changes the rug in front of the desk to blue and gold. |
| Wall Theme: Mint | 100 | Paints the walls mint green. |
| Wall Theme: Lavender | 100 | Paints the walls lavender. |
| Wall Theme: Navy | 120 | Paints the walls navy blue. |
| Catalog Pro | 150 | The catalog also gives the position of the book on the row, for example "book 1 of 5 from the left". |
| Fireplace Corner | 200 | Puts a fireplace with a fire and a candle near the entrance. |
| Aquarium | 250 | Puts a fish tank near the entrance. Fish swim in the tank. |
| Library Cat | 300 | Puts a cat on your desk. The cat sleeps. |

After you buy a wall theme, select **Apply** to use it, or **Remove** to stop it. Only one wall theme is active at a time.

### Journal

Push **J** to open the journal. The journal shows the number of learned topics and one progress bar for each category. Select a category to see its 10 topics. Select a learned topic to read its book again. A topic that you did not learn yet shows as "? ? ?".

### Tutorial

New players see three welcome pages: the job, the service loop, and the controls. Then the tutorial starts with the first patron. The tutorial has 8 steps:

1. Look around.
2. Walk and jump.
3. Talk to the patron.
4. Use the catalog.
5. Go to the correct shelf and pick up a book on a LEVELS row.
6. Read the book and keep it if it is correct.
7. Give the book to the patron.
8. Answer the question and read the explanation.

A gold marker shows what to use next: the patron, the catalog computer, or the sign of the correct shelf. Each step ends when you do the action.

* Select **Hide** (key 1) to make the tutorial card small. Select **TUTORIAL** (key 1) to show it again.
* Select **Skip tutorial** (key 2) to stop it.
* To play the tutorial again, open the Pause menu and select **How to Play**.

### Pause Menu

Push **Esc** or **P**, or select the **PAUSE** button, to open the Pause menu. The Pause menu has these items:

* **Resume**: Go back to the game.
* **Journal**: Open the journal.
* **Library Shop**: Open the shop.
* **Settings**: Change the settings.
* **How to Play**: Show the welcome pages and the tutorial again.
* **Return to Desk**: Go back to your desk if you are stuck.
* **Leave Library**: Save and go to the start screen.

The Pause menu also has a link to the source code on GitHub.

## Controls

| Key | Action |
|---|---|
| W, A, S, D | Move |
| Mouse | Look |
| Space | Jump |
| E | Pick up a book. Talk to a patron. Give a book. Use the catalog. Use the shop board. |
| R | Read the book that you hold |
| Q | Put the book back |
| J | Open the journal |
| Esc or P | Pause the game, or close a pop-up (P only pauses and resumes) |
| 1 | Hide or show the tutorial card |
| 2 | Skip the tutorial |
| PAUSE button (top right) | Pause the game. Click it when the mouse pointer shows. |

While you walk, the mouse is locked to the game and the pointer does not show. Use the keys above for the buttons on the screen. When a menu or a pop-up opens, the game unlocks the mouse and the pointer shows, also in fullscreen.

Long lists in pop-ups (the shop, the journal, badges, books) scroll. Drag the list, or use the mouse wheel or the scrollbar. On a small screen the text keeps its full size.

If you are stuck, or you fall out of the room, open the Pause menu and select **Return to Desk**. If you get out of the room, the game also brings you back automatically.

To close the game, select **LEAVE** on the start screen. In a web browser, a page cannot close its tab. The game leaves fullscreen and tells you to close the tab.

In a web browser, click the game to lock the mouse. Push Esc to unlock the mouse. The game then pauses. The mouse turns the view only when it is locked. When the screen shows "Click to look around", click the game.

In a web browser, the game goes to fullscreen at your first click, tap, or key push, also on the loading screen. A browser does not allow fullscreen before that. Safari on iPhone does not have fullscreen for web pages.

When Fullscreen is On, Esc does not stop fullscreen:

* Windows app: Esc only pauses the game.
* Chrome and Edge: one push of Esc pauses the game and shows the mouse pointer. The page stays fullscreen. To leave fullscreen, hold Esc for 2 seconds, or set Fullscreen to Off.
* Firefox and Safari: the browser always leaves fullscreen when you push Esc. The game goes back to fullscreen when you click Resume or START.

### Keyboard Shortcuts

- E: Use the object at the crosshair
- R: Read the book that you hold
- Q: Put the book back
- J: Journal
- Esc or P: Pause
- 1: Hide or show the tutorial card
- 2: Skip the tutorial

### Touch Screens

The game also works on phones, tablets, and touch screens. The touch controls show when you touch the screen.

| Control | Action |
|---|---|
| Stick on the left side | Move. The stick shows where your thumb touches. |
| Swipe on the right side | Look |
| USE | Pick up a book. Talk to a patron. Give a book. Use the catalog. |
| JUMP | Jump |
| READ | Read the book that you hold |
| PUT BACK | Put the book back |
| JOURNAL | Open the journal |
| PAUSE | Pause the game |

READ and PUT BACK show only while you hold a book.

Hold a phone sideways (landscape). In portrait, the game shows a message to turn the device. In fullscreen, the game keeps landscape on phones that allow it.

The text and buttons are larger on small screens. They also adjust when the browser bars show or hide.

## Settings

Open **SETTINGS** on the start screen, or open the Pause menu and select **Settings**. The default settings are:

| Setting | Default |
|---|---|
| Fullscreen | On |
| Pixel style | Off |
| Look sensitivity | 20% |
| Master volume, music, sound effects | 100% |

The defaults also apply one time to saves from an earlier version. After that, the game keeps your changes.

Pixel style:

* **Off**: a smooth image.
* **Soft**: pixel art with about 540 lines. Each pixel has the same size on all screens.
* **Retro**: large pixels, with about 300 lines.

All styles use smoothed textures at a distance, so books and floors do not flicker when you move.

**Reset progress** clears all progress: topics, journal, points, coins, badges, upgrades, and the tutorial. The settings stay. The game asks you to confirm first. Then the library starts again from the first patron.

## Saved Progress

The game saves your progress automatically. The Windows app saves to a file. A web browser saves to the browser storage (IndexedDB) for the game's web address. The progress stays when you close the tab or restart the device.

The browser does not keep the progress in these cases:

* You use a private or incognito window.
* You clear the browsing data or the site data for the game.
* You use a different browser, a different device, or a different web address.

## Admin Demo

The **ADMIN DEMO** button on the start screen opens a demo of a finished library. The demo needs the admin password. The password is not in this README.

<p align="center">
  <img src="docs/screenshots/admin-prompt.png" alt="The Admin Demo pop-up on the start screen, with an empty password field and the buttons Open Demo and Back." width="640">
</p>
<p align="center"><em>The password pop-up. The field shows stars when you type. A wrong password shows "Wrong password."</em></p>

In the demo, everything is at the maximum:

* All 60 topics are learned.
* All 16 badges are unlocked.
* All 11 upgrades are owned, with the navy wall theme.
* The rank is IT Sage, with 20,000 points and 9,999 coins.

The demo saves nothing. Your own progress does not change. The demo has no **Reset progress** button. A small "ADMIN DEMO" tag shows on the screen. To stop the demo, open the Pause menu and select **Leave Library**.

<p align="center">
  <img src="docs/screenshots/demo-room.png" alt="The Admin Demo at the desk: rank IT Sage, 9,999 coins, the CATALOG PRO screen, the library cat on the desk, and the ADMIN DEMO tag below the PAUSE button." width="720">
</p>
<p align="center"><em>The Admin Demo at the desk.</em></p>

The code keeps only a SHA-256 hash of the password. This is a lock for demos, not a security control.

## Game Logic

The flowchart and the pseudocode show the loop for each patron, from the request to the points. They use the flowchart symbols and the pseudocode commands from the lesson on algorithms.

### Flowchart

<p align="center">
  <img src="docs/assets/flowchart.svg" alt="Flowchart of the patron loop" width="640">
</p>

### Pseudocode

```text
START
READ score, coins, streak from saveFile
SET playAgain = "Yes"
WHILE playAgain = "Yes"
    SET wrongBooks = 0
    SET wrongAnswers = 0
    PRINT patronRequest
    READ searchWord
    PRINT shelf and row of the book
    READ chosenBook
    WHILE chosenBook <> topicBook
        SET wrongBooks = wrongBooks + 1
        PRINT "That is not the book I need."
        READ chosenBook
    PRINT question
    READ answer
    WHILE answer <> correctAnswer
        SET wrongAnswers = wrongAnswers + 1
        READ answer
    PRINT explanation
    COMPUTE points as 50 + bookBonus + answerBonus + speedBonus
    IF patron = "Teacher" or patron = "IT Professional" THEN
        COMPUTE points as points * 1.2
    IF wrongBooks = 0 and wrongAnswers = 0 THEN
        SET streak = streak + 1
    ELSE
        SET streak = 0
    COMPUTE points as points * streakBonus
    COMPUTE coins as coins + points / 10
    SET score = score + points
    PRINT points and coins
    WRITE score, coins, streak to saveFile
    READ playAgain
END
```

The symbol `<>` means "not equal". The bonuses follow the rules in [Points and Coins](#points-and-coins).

## Performance

The game keeps the work for each frame small, so it stays smooth on phones and after long play:

* The room merges the parts that do not move into static batches. This includes the upgrades.
* The large surfaces (floor, ceiling, walls) are tiles. Each tile gets light only from the lamps near it.
* Small round parts use a low-poly sphere. Parts that glow share one material for each colour.
* Many saves in one frame become one write.
* The start screen frees the memory that the library scene used.
* The game sets its render size to the screen and to the speed of the device.

## Project Structure

```
Assets/
├── _TechLib/
│   ├── Scripts/
│   │   ├── Core/                       # Game loop and systems
│   │   │   ├── LibraryGame.cs          # Patron loop, input, pop-ups, and the shop
│   │   │   ├── SaveSystem.cs           # Save data, settings, and the Admin Demo
│   │   │   ├── ScoreSystem.cs          # Points, bonuses, streak, and coins
│   │   │   ├── Tutorial.cs             # Welcome pages and the 8 tutorial steps
│   │   │   ├── AudioManager.cs         # Sounds and music (made in code)
│   │   │   └── Browser.cs              # Mouse lock, fullscreen, and links in the web build
│   │   ├── Data/                       # Game content
│   │   │   ├── TopicDatabase.cs        # Topics, levels 1 to 5, and the catalog search
│   │   │   ├── TopicDatabase.Advanced.cs  # Topics, levels 6 to 10
│   │   │   ├── TopicData.cs            # Topic and category types
│   │   │   ├── PatronCast.cs           # The 14 regular patrons
│   │   │   ├── PatronProfile.cs        # Patron types and how often they come
│   │   │   └── Rewards.cs              # Ranks, badges, and upgrades
│   │   ├── Gameplay/                   # The 3D world
│   │   │   ├── LibraryWorld.cs         # Room, desk, shelves, books, lights
│   │   │   ├── LibraryWorld.Upgrades.cs  # Shop board and upgrade objects
│   │   │   ├── Interactables.cs        # IInteractable: desk, catalog, shelves, and shop board
│   │   │   ├── PatronNPC.cs            # Patron body, face, walk, and speech bubble
│   │   │   ├── BookObject.cs           # Book movement and highlight
│   │   │   └── FirstPersonController.cs  # Walk, look, and jump
│   │   ├── Art/                        # Pixel art made in code
│   │   │   ├── PixelArt.cs             # Textures, UI frames, and icons
│   │   │   ├── CharacterArt.cs         # Patron faces and clothes
│   │   │   └── PixelCamera.cs          # Pixel styles Off, Soft, and Retro
│   │   ├── UI/                         # Screens and pop-ups
│   │   │   ├── MainMenuBootstrap.cs    # Start screen, About, and the Admin Demo button
│   │   │   ├── LibraryUI.cs            # HUD, book reader, question, catalog, journal
│   │   │   ├── LibraryUI.Rewards.cs    # Score panel, summary, shop, and badges
│   │   │   ├── TouchControls.cs        # Stick and touch buttons
│   │   │   ├── LoadingScreen.cs        # Loading screen
│   │   │   └── UIKit.cs                # Shared UI parts, settings, and scroll lists
│   │   └── Editor/
│   │       └── StartFromMainMenu.cs    # Play starts at the start screen
│   ├── Plugins/WebGL/
│   │   └── TechLibBrowser.jslib        # Browser functions for the web build
│   └── Resources/                      # Background art, font, and materials
├── Scenes/                             # MainMenu and Library
└── WebGLTemplates/TechLibrary/         # The web page around the game
docs/                                   # README images
webgl/                                  # The web build that Vercel uses
```

The game makes the library, the patrons, the textures, and the sounds in code when it starts.

## Tech Stack

- Unity 6000.3.28f1
- C#
- Universal Render Pipeline (URP) 17.3
- Input System 1.20 (keyboard, mouse, and touch)
- uGUI 2.0 with TextMesh Pro
- Unity Web build with Brotli compression
- Vercel (static hosting for the web build)
- Pixelify Sans font

## Development History

The Git history shows these steps.

- **29 Nov 2026**: Repository setup, MIT license, and the first README. Unity project with saves that work in a browser, the font, pause, and fullscreen. First web build with Vercel headers. Fixes for shaders in player builds.
- **30 Nov 2026**: Touch controls for phones, tablets, and touch screens. Render-size limits, static batches, and no point-light shadows. New default settings, the desktop PAUSE button, the LEAVE button, and fullscreen on Esc. The cast of 14 patrons. Fixes for title icons, the toast icon, the desk lamp, and the scene colour.
- **1 Dec 2026**: Fixes for shelf flicker, texture mipmaps, MSAA, and even pixel sizes. The guided tutorial, Return to Desk, page fullscreen, and touch fixes. Mouse release in fullscreen menus, key shortcuts, 100% volume, and GitHub links. A fix for chandelier light flicker and larger pop-up text.
- **2 Dec 2026**: The Admin Demo and fixes for performance and a memory leak.

Each step also has a new web build.

## Source Code

The source code is on GitHub: <https://github.com/shintaro-szk/tech-lib>. The start screen, the About page, and the Pause menu have a link to it.

## Team

Tech Library is a project of the group **Lorem Ipsum**. The members are:

* Datu, Grace Anne B.
* Antonio, Stephanie Mae D.
* Quilaton, Paul Vincent M.
* Reazon, Jhamille Trixy M.
* Suzuki, Shintaro A.
* Taylo, Sean Nicolai S.

## Credits

* Font: [Pixelify Sans](https://github.com/eifetx/Pixelify-Sans), copyright 2021 The Pixelify Sans Project Authors. The font uses the SIL Open Font License 1.1. The license text is in `Assets/_TechLib/Resources/Fonts/PixelifySans-OFL.txt`.

## License

This project uses the MIT License. Read the [LICENSE](LICENSE) file for the full text.
