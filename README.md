# QuizMaster

**Mobile Game UI/UX Prototype | Unity 6**

QuizMaster is a self-initiated mobile game interface prototype developed to demonstrate a 2D/UI Artist's workflow, from visual design and asset preparation to interactive implementation in Unity. The project explores a playful casual-game visual language with a purple-and-gold color palette, expressive owl avatars, clear navigation, and responsive UI feedback.

## Features

| Area | Implementation |
| --- | --- |
| Loading screen | Animated owl and loading indicators, followed by the main menu |
| Main menu | Illustrated interface, top HUD, animated button feedback, and bottom navigation |
| Shop | Scrollable shop interface with coin packs, boosters, and an Owl Pack code-entry field |
| Ranks | Locked leaderboard preview and level-unlock messaging |
| Avatar selection | Four selectable owl avatars, two locked slots, live profile icon updates, and persistent selection |
| Settings | Independent music, sound, and vibration preferences with persistent settings |
| Motion and audio | Animated popups, button press feedback, background music, and UI sound effects |

The UI is designed for portrait-oriented mobile screens, with particular attention to readability, visual hierarchy, icon consistency, and interaction feedback.

## Development Timeline

| Stage | Work completed |
| --- | --- |
| Phase 1 — Visual design | Established the visual direction, designed the menu and supporting screens, and prepared UI artwork and assets. |
| Phase 2 — Unity integration | Built the loading screen, main menu, HUD, Home/Shop/Ranks navigation, shop layout, and initial popup structures. |
| Phase 3 — Interaction and polish | Added button feedback, menu and popup animations, avatar selection, persistent settings, and audio feedback. |
| 30 December 2026 — Android validation | Built and installed the prototype on a physical Android device (Vivo V2530), reviewed the interface at device size, refined the navigation label outlines, and rebuilt the application. |
| 30 December 2026 — Version control | Prepared the Unity repository, cleaned generated and machine-specific files, and created the initial Git commit for project delivery. |

The early phases are listed in development order rather than assigned unverified calendar dates. Git history begins on 30 December 2026; the earlier phases were completed before the repository was initialized.

## Technical Details

- **Engine:** Unity 6.7 LTS (6000.7.1f1)
- **UI:** Unity UI (uGUI), RectTransform, prefabs, and TextMesh Pro
- **Language:** C#
- **Persistence:** PlayerPrefs for avatar and settings preferences
- **Audio:** Separate music and sound-effect playback
- **Target:** Android, portrait orientation
- **Device validation:** Prototype installed and visually reviewed on a physical Android device

## How to Open the Project

1. Clone or download this repository.
2. Open Unity Hub and add the downloaded `QuizMaster` project folder.
3. Open the project using Unity 6.7 LTS (6000.7.1f1).
4. Allow Unity to finish importing assets and resolving packages.
5. Open the loading scene in `Assets/Scenes` and enter Play Mode. The preview transitions to the main menu.

To build for Android, install Android Build Support (including the required SDK, NDK, and OpenJDK modules), select the Android build profile, and use Build or Build And Run.

## Prototype Scope

This is a UI/UX implementation and interaction demonstration, not a complete quiz game or a production-ready release. The Play button, shop offers, leaderboard, code redemption, Rate Us, and Contact Us serve as interface previews; gameplay, real payments, online services, and external integrations are outside the current scope. The vibration preference includes mobile preview feedback; physical vibration should be verified separately on the target device.

---

**Gizem Kamer**  
2D / UI Artist
