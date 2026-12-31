# Malaysia Football Manager

Unity 6.3 LTS project for a realistic football manager career that starts in Malaysian village football (`liga kampung`) and can climb to Malaysian, Asian, and world leagues.

## Phase 1 status

This repository contains the Phase 1 foundation:

- Unity **6000.3.31f1** (Unity 6.3 LTS)
- Universal Render Pipeline (URP) with HD-oriented mobile settings
- Android target, landscape orientation, ARM64, IL2CPP
- Main menu titled **Malaysia Football Manager**
- One simple 3D football pitch scene
- Career data for coach reputation, team, and league level

Full match simulation is not in this phase.

## Open the project

1. Install [Unity Hub](https://unity.com/download) and **Unity 6000.3.31f1**.
2. Add the Android Build Support module, including OpenJDK and Android SDK/NDK tools.
3. In Unity Hub, choose **Add > Add project from disk**.
4. Select the `MalaysiaFootballManager` folder.
5. Open the project and let Package Manager restore URP and related packages.
6. Open `Assets/Scenes/MainMenu.unity` and press Play.

On first launch, the editor menu **Malaysia Football Manager > Apply Phase 1 Android Settings** can reapply Android landscape, IL2CPP, and URP mobile quality.

## Controls in Phase 1

- **Kerjaya Baru** starts a village career and stores coach, team, and league data.
- **Sambung Kerjaya** opens the pitch if a save exists.
- **Lihat Padang** opens the 3D pitch preview.
- **Keluar** quits Play Mode or the player.

## Career ladder

1. Liga Kampung
2. Liga Daerah
3. Liga Negeri
4. Liga A1 Semi-Pro
5. Liga Super Malaysia
6. Liga Asia
7. World League

Village careers start with low reputation, a small budget, difficult sponsorship, rare broadcasts, and prize money that is meant to be negotiated in later phases.

## Project layout

```
MalaysiaFootballManager/
  Assets/Scenes/MainMenu.unity
  Assets/Scenes/FootballPitch.unity
  Assets/Scripts/Career/
  Assets/Scripts/UI/
  Assets/Scripts/Pitch/
  Assets/Settings/          URP assets
```
