<h1 align="center">Tech Library</h1>

<p align="center">
  <a href="LICENSE"><img src="https://img.shields.io/badge/LICENSE-MIT-2E7D32?style=for-the-badge" alt="License: MIT"></a>
  <a href="https://unity.com/"><img src="https://img.shields.io/badge/ENGINE-Unity_6000.3-000000?style=for-the-badge&logo=unity&logoColor=white" alt="Engine: Unity 6000.3"></a>
  <a href="https://learn.microsoft.com/dotnet/csharp/"><img src="https://img.shields.io/badge/LANGUAGE-C%23-239120?style=for-the-badge" alt="Language: C#"></a>
  <a href="https://unity.com/srp/universal-render-pipeline"><img src="https://img.shields.io/badge/RENDER_PIPELINE-URP_17.3-000000?style=for-the-badge&logo=unity&logoColor=white" alt="Render pipeline: URP 17.3"></a>
  <a href="https://docs.unity3d.com/Packages/com.unity.inputsystem@1.20/manual/index.html"><img src="https://img.shields.io/badge/INPUT-Input_System_1.20-000000?style=for-the-badge&logo=unity&logoColor=white" alt="Input: Input System 1.20"></a>
  <img src="https://img.shields.io/badge/PLATFORM-Windows_%7C_Web-0078D4?style=for-the-badge" alt="Platform: Windows and Web">
</p>

<p align="center">
  <a href="#features">Features</a> · <a href="#quick-start">Quick Start</a> · <a href="#controls">Controls</a> · <a href="#build">Build</a> · <a href="#deploy-to-vercel">Deploy to Vercel</a> · <a href="#license">License</a>
</p>

<p align="center"><em>A first-person game where you run an IT library and learn IT topics.</em></p>

## Features

* You are the librarian of an IT library. Patrons come to your desk and ask about an IT topic.
* Find the correct book on the shelves. Read it and give it to the patron.
* Answer the patron's follow-up question. Then read a short explanation of the topic.
* The game has 60 topics in 6 categories. The topics go from basic to advanced.
* The categories are Basic IT, Computer Systems, Programming, IT Programming Languages, Networking, and IT Challenge.
* You get points and coins for each patron. Mistakes do not remove points.
* Use coins to buy library upgrades. Collect badges. Go up through 6 librarian ranks.
* The game saves your progress. When you start again, the game continues from the last patron.
* The 3D view can have a pixel-art style. Use Settings to select Off, Soft, or Retro.
* A guided tutorial helps new players with the first patron.
* You can play with a keyboard and a mouse, or with a touch screen.
* The game sets its render size to the screen and to the speed of the device, so it runs smoothly on large screens and on phones.

## Patrons

The library has 14 regular patrons. Each patron always has the same name, role, look, and way of talking. Each patron has a pixel-art face that blinks.

| Role | Patrons |
|---|---|
| Student | Shintaro (BSIT 2nd year), Sean (SHS, ICT strand), Mae (BSCS freshman), Trixy (SHS, ICT strand), Jhamille (BSIT 4th year, capstone) |
| Teacher | Ma'am Grace (IT instructor), Sir Vincent (programming professor) |
| IT professional | Paul (network engineer), Stephanie (software developer), Nicolai (system administrator) |
| Curious visitor | Anne (office worker), Marco (small business owner), Lola Cora (retired teacher), Kenji (gamer and streamer) |

Students come more often at the start. Teachers and IT professionals come more often later, and they ask the more difficult follow-up questions. The same patron does not come two times in a row. The cast is in `Assets/_TechLib/Scripts/Data/PatronCast.cs`.

## Settings

The default settings are:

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

## Tutorial

New players see three welcome pages, then a guided tutorial with the first patron. The tutorial has 8 steps. A gold marker shows what to use next: the patron, the catalog computer, or the correct shelf sign. Each step ends when you do the action.

* Select **Hide** (key 1) to make the tutorial card small. Select **TUTORIAL** (key 1) to show it again.
* Select **Skip tutorial** (key 2) to stop it.
* To play the tutorial again, open the Pause menu and select **How to Play**.

## Saved progress

The game saves your progress automatically. The Windows app saves to a file. A web browser saves to the browser storage (IndexedDB) for the game's web address. The progress stays when you close the tab or restart the device.

The browser does not keep the progress in these cases:

* You use a private or incognito window.
* You clear the browsing data or the site data for the game.
* You use a different browser, a different device, or a different web address.

## Quick Start

1. Install Unity Hub.
2. In Unity Hub, install Unity **6000.3.28f1**.
3. Add the module **Windows Build Support** for a Windows build. Add the module **Web Build Support** for a web build.
4. Clone this repository.
5. In Unity Hub, select **Add project from disk**. Select the repository folder.
6. Open the project. Unity imports the assets. The first import can take some minutes.
7. Push **Play**. The game always starts at the start screen.

The scenes are in `Assets/Scenes`. The game uses two scenes: `MainMenu` and `Library`.

## Controls

| Key | Action |
|---|---|
| W, A, S, D | Move |
| Mouse | Look |
| Space | Jump |
| E | Pick up a book. Talk to a patron. Give a book. Use the catalog. |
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

### Touch screens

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

Hold a phone sideways (landscape). In portrait, the game shows a message to turn the device. In fullscreen, the game keeps landscape on phones that allow it.

The text and buttons are larger on small screens. They also adjust when the browser bars show or hide.

## Build

### Windows

1. Select **File > Build Profiles**.
2. Select **Windows**.
3. Make sure that the scene list has `MainMenu` first and `Library` second.
4. Select **Build**. Select the folder `Builds/Windows`.

Git does not track the `Builds/` folder.

### Web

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

## Project Structure

| Path | Content |
|---|---|
| `Assets/_TechLib/Scripts/Core` | Game loop, save system, scores, and audio |
| `Assets/_TechLib/Scripts/Data` | Topics, patron types, ranks, badges, and upgrades |
| `Assets/_TechLib/Scripts/Gameplay` | Library world, patrons, books, and player movement |
| `Assets/_TechLib/Scripts/Art` | Pixel-art textures and the pixel camera |
| `Assets/_TechLib/Scripts/UI` | Start screen, menus, pop-ups, and loading screen |
| `Assets/_TechLib/Scripts/Editor` | Editor tool: Play starts at the start screen |
| `Assets/_TechLib/Resources` | Background art, font, and materials |
| `Assets/Scenes` | The scenes `MainMenu` and `Library` |

The game makes the library, the patrons, the textures, and the sounds in code when it starts.

## Admin demo

The **ADMIN DEMO** button on the start screen opens a demo of a finished library. The demo needs the admin password.

In the demo, everything is at the maximum:

* All 60 topics are learned.
* All badges are unlocked.
* All upgrades are owned.
* The rank is IT Sage.

The demo saves nothing. Your own progress does not change. The demo has no **Reset progress** button. To stop the demo, open the Pause menu and select **Leave Library**.

The code keeps only a SHA-256 hash of the password. This is a lock for demos, not a security control.

## Performance

The game keeps the work for each frame small, so it stays smooth on phones and after long play:

* The room merges the parts that do not move into static batches. This includes the upgrades.
* Small round parts use a low-poly sphere. Glowing parts share one material for each colour.
* Many saves in one frame become one write.
* The start screen frees the memory that the library scene used.

## Source code

The source code is on GitHub: <https://github.com/shintaro-szk/tech-lib>. The start screen, the About page, and the Pause menu have a link to it.

## Credits

* Font: [Pixelify Sans](https://github.com/eifetx/Pixelify-Sans), copyright 2021 The Pixelify Sans Project Authors. The font uses the SIL Open Font License 1.1. The license text is in `Assets/_TechLib/Resources/Fonts/PixelifySans-OFL.txt`.

## License

This project uses the MIT License. Read the [LICENSE](LICENSE) file for the full text.
