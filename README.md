# Tummy Rumble

"Well, MY elephant wears body armor!"

"Well, I farted. Armor has holes!"

[**Download the browser game**](Play/TummyRumble.zip?raw=true) · [Unity project](Assets/Feast.unity)

Unzip the download and open `TummyRumble.html` in a modern desktop browser with WebAssembly enabled. The game, drawings, score and sound effects are inside that one file. If your browser restricts local files, serve the extracted folder with `python3 -m http.server 4592 --bind 127.0.0.1` and open the game through that server. Keep the same browser and location for local saves.

![The Bazoonka turns Chili Blast into confetti](Docs/duel.png)

## Get the last word

Draw a route across a diner placemat. Win five arguments with other kids, then face Uncle Thunder at Thanksgiving Dinner. Each turn your rival invents a ridiculous move. Reply with one of four drawings. Each slip shows how much damage you deal and take, including bonuses. If you knock them out, they can't hit back.

- **Fort beats Bonk.** An armored elephant can take a confetti blast.
- **Fart beats Fort.** Even a pillow fort has air holes.
- **Bonk beats Fart.** Interrupt a butt trumpet with a moon.

A one-up adds 2 damage and blocks 5. Each consecutive one-up adds another point of block, up to 8. Gas powers up every fart for the rest of the fight. Try loading up on Space Beans before you play Black Hole Fart.

After a victory you recover up to 5 HP. Choose a new drawing or skip it to heal up to 9 more. After wins two and four, take a snack with a lasting effect or add 3 power to a card. The daily dare uses the same seed for everyone each UTC day.

Click or tap to play. **1–4** select cards, **R** redraws, and **Esc** pauses or goes back. Settings include separate volume controls, reduced motion, faster battles and fullscreen. The game autosaves completed actions locally. Starting another run replaces the current one after confirmation.

## Develop

- **Unity** — Add the repository root to Unity Hub with Editor 2021.3.33f1. Open `Assets/Feast.unity` and press Play. The empty scene boots `Rumble.cs` at runtime. Build the included scene through File → Build Settings.
- **Web** — Install .NET 8, then run `dotnet publish Web/Web.csproj -c Release`. Serve `Web/bin/Release/net8.0/publish/wwwroot` as a static site. To make a standalone copy after publishing, run `python3 Tools/standalone.py TummyRumble.html`. The ZIP under Play is a packaged snapshot.
- **Shared code** — `Assets/Run.cs` contains the rules and deterministic shuffle. `Book.cs` and `Duel.cs` draw the menus, cards and animations through `ITable`. The Unity and browser hosts supply input, rendering, saves and audio.
- **Tests** — `dotnet run --project Tests` checks the rules, animations, save round trips, all routes and 3,000 simulated runs. Add `-p:UnityRefs=/path/to/modules` to compile the Unity host against a directory of UnityEngine module DLLs. For a browser playthrough install Python Playwright and Chromium, then run `python3 Tools/playtest.py URL` against the served game.
- **Art and audio** — `node Tools/draw.cjs` redraws the crayon textures and sprite sheets. `python3 Tools/audio.py` regenerates the original diner swing loop and 18 card cues. Both use standard libraries.

[Patrick Hand](Assets/Resources/PatrickHand-OFL.txt) by Patrick Wagesreiter is distributed under the SIL Open Font License. Browser runtime notices are in [Web/wwwroot/licenses](Web/wwwroot/licenses).
