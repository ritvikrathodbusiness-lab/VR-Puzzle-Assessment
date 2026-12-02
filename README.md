# Meta Quest VR Assessment - Placement Puzzle

## Project Overview
This project is a VR application developed for the Meta Quest 3/3S/Pro using Unity and the Meta All-in-One SDK. It features a hand-tracking and controller-based placement puzzle where users must place the correct shapes into their corresponding sockets.

## 🛠️ Prerequisites
- **Unity Version:** Unity 6 (6000.5.3f1) or newer.
- **SDK:** Meta XR All-in-One SDK (v1.209.0+)
- **Target Platform:** Android (Meta Quest)

## 🚀 Setup Instructions
1. Clone this repository to your local machine.
2. Open the project in Unity Hub using the specified Unity version.
3. In Unity, ensure the platform is set to **Android** (`File > Build Settings`).
4. Go to `Edit > Project Settings > XR Plug-in Management` and ensure **OpenXR** and **Meta XR Feature** are enabled.
5. Open the `SampleScene` located in `Assets/Scenes`.
6. Press Play in the Unity Editor (make sure your Quest is connected via Link) or Build and Run to the device.

## 🎮 Features & Controls
- **Hand Tracking & Controllers:** Seamless auto-switching between hands and Touch controllers.
- **Interaction:** Grab, throw, and place the Cube, Sphere, and Cylinder.
- **Puzzle Logic:** Sockets enforce correct shape placement. Incorrect shapes are rejected and respawned. Correct shapes snap into place.
- **Wrist Menu:** Look at your left wrist to open the menu (Reset Scene, Restart Task, Toggle Hands).
- **Completion:** Placing all three correct shapes opens the door.

## 🔗 Deliverables
- **Build File (APK):** https://drive.google.com/file/d/1lrWLbWGUa8nOF8v-CBfnoEh9Bb_qB8OI/view?usp=sharing
- **Video Demo:** https://drive.google.com/file/d/1E74ibKh_b7W0wFd7T8d5e99ILZlD6CRk/view?usp=drive_link

## 👨‍💻 Author
- **Ritvik** - ritvikrathodbusiness@gmail.com