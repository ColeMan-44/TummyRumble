# Tummy Rumble

![The competitive eaters](Assets/Resources/Fighters.png)

A single-player deckbuilding food tour. Beat three local rivals and dethrone Uncle Thunder at Thanksgiving Dinner.

## Play

Add this folder in Unity Hub with Unity 2021.3.33f1. Open Assets/Feast.unity and press Play. The scene starts empty and creates the interface, camera and audio at runtime. For a desktop build, use File → Build Settings → PC, Mac & Linux Standalone → Build and Run.

Choose a highlighted stop. Spend three energy per turn by clicking cards. Gas boosts each hit for the entire fight. Block absorbs the incoming fart and expires on your next turn. Try Box Fan before Backdraft, or stack Beans before Double Dip. Watch your HP when using Hot Sauce. You recover 7 HP between fights and can draft a card or skip for up to 12 extra HP. Losing ends the run.

## Test

With .NET 8, run `dotnet run --project Tests` from the repository root. This checks the rules and simulates 100 seeded runs. To also compile the presentation layer, pass `-p:UnityRefs=/path/to/managed/modules` pointing to the directory containing UnityEngine.CoreModule.dll and its sibling module assemblies. These checks do not launch Unity.

Art and original music are under Assets/Resources. Attack audio is synthesized in Rumble.cs.
