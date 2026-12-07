# 🌲 Whispering Woods
### An AI-Driven Magical Forest Survival & Exploration Game

<p align="center">
  <a href="https://youtu.be/Qxx_Ts1XLUI">
    <img src="https://img.youtube.com/vi/Qxx_Ts1XLUI/maxresdefault.jpg" alt="Whispering Woods Gameplay Demo" width="100%">
  </a>
</p>

<p align="center">
  <strong>▶ <a href="https://youtu.be/Qxx_Ts1XLUI](https://www.youtube.com/watch?v=bHlmCY2zc0w">Watch Gameplay Demo</a></strong>
</p>

---

**Whispering Woods** is an atmospheric 3D adventure game built with Unity, combining procedural environment generation, intelligent AI characters, interactive storytelling, and survival mechanics.

Explore a mysterious enchanted forest, encounter supernatural creatures, interact with an intelligent forest guardian, and survive alongside a loyal wolf companion. The world combines traditional game AI with generative AI to create more dynamic and immersive interactions.

## 🎮 Game Overview

The player finds themselves in a mysterious forest filled with magical creatures, hidden dangers, and ancient secrets.

Unlike traditional games where every character follows a completely predefined dialogue system, Whispering Woods introduces AI-driven interactions that allow the player to communicate with the forest guardian through dynamically generated conversations.

The experience combines exploration, survival, companion mechanics, and intelligent NPC behaviour within a procedurally generated environment.

## ✨ Key Features

### 🌳 Procedurally Generated Environment
- Procedural forest terrain generation using Perlin noise.
- Large-scale terrain generation with a 1000 × 1000 terrain configuration.
- Forest environment populated with natural elements and atmospheric scenery.
- Universal Render Pipeline (URP) for modern real-time rendering.

### 🧙 AI-Powered Forest Guardian
- Interactive forest guardian named **Eldrin**.
- Powered by Google's Gemini generative AI.
- Dynamic conversational responses rather than relying exclusively on predefined dialogue.
- Contextual interaction between the player and the guardian.
- Guardian wandering behaviour with the ability to stop and respond when approached for dialogue.
- Interactive dialogue UI with message bubbles and conversation panels.

### 🐺 Intelligent Wolf Companion
- A companion wolf that accompanies the player throughout the forest.
- Companion interaction and command mechanics.
- Wolf attack behaviour against nearby threats.
- Hunger and health-related gameplay mechanics.
- Berry collection as part of the companion's survival system.

### 👻 Supernatural Encounters
- Ghost entities that introduce danger and unpredictability.
- Interactive combat and enemy encounters.
- AI-driven character behaviour and environmental interactions.

### 🔥 Survival Mechanics
- Six campfire locations distributed throughout the environment.
- Campfire-based gameplay interactions.
- Wolf hunger and health systems.
- Collectible resources and companion management.

### 🎥 Camera & Player Interaction
- Cinemachine-powered camera system.
- Unity Input System integration.
- Interactive gameplay controls and UI.
- Real-time character and environment interaction.

---

## 🧠 Technical Architecture

The project combines traditional game development techniques with generative AI.

| System | Technology / Approach |
|---|---|
| Game Engine | Unity 6 |
| Rendering | Universal Render Pipeline (URP) |
| Environment Generation | Procedural Generation, Perlin Noise |
| Guardian Intelligence | Google Gemini API |
| Guardian Behaviour | Custom Unity AI Behaviour |
| Companion AI | Custom Wolf AI Systems |
| Camera | Cinemachine |
| Input | Unity Input System |
| UI | Unity UI |
| Programming Language | C# |

### AI Integration

One of the main technical aspects of Whispering Woods is integrating a generative AI model into a real-time Unity game.

The forest guardian, Eldrin, uses Google's Gemini model to generate conversational responses when the player interacts with him.

The integration connects the game's interaction system with an external generative AI service, allowing dialogue to be generated dynamically rather than selecting exclusively from a fixed collection of dialogue lines.

The guardian also has an independent wandering behaviour. When the player initiates an interaction, the wandering behaviour is interrupted so that the guardian can engage in conversation.

This creates a combination of conventional game AI and generative AI within the same character system.

---

## 🕹️ Controls

| Key / Input | Action |
|---|---|
| H | Call the wolf companion |
| Q / Right Mouse Button | Command the wolf to attack |
| Mouse | Interact with game UI and dialogue |
 
*Additional movement and interaction controls depend on the configured player input system.*

---

## 🛠️ Getting Started

### Prerequisites

- Unity Hub
- Unity 6.3 (6000.3.25f1)
- Git
- Google Gemini API access for AI-powered guardian conversations

### Installation

**1. Clone the repository**

```bash
git clone https://github.com/fardinAhmed285/Whispering-Woods.git
```

**2. Open Unity Hub**

- Select `Add` or `Add project from disk`.
- Navigate to the cloned `Whispering-Woods` directory.
- Open the project using Unity 6.3.

**3. Allow Unity to import the project**

Unity will automatically resolve the required packages and import the project assets.

**4. Configure Gemini API access**

The guardian's conversational functionality requires access to Google's Gemini API.

Configure the API credentials according to the project's Gemini integration. Keep API keys private and never commit credentials to the repository.

**5. Run the game**

Open the appropriate game scene in Unity and press the Play button.

---

## 📦 Dependencies

The project uses the following Unity packages:

- Universal Render Pipeline (URP) 17.3.0
- Cinemachine 3.1.7
- Input System 1.20.0
- AI Navigation 2.0.14
- Unity UI
- Unity Timeline

External AI integration:
- Google Gemini API

---

## 👥 Team & Contributions

Whispering Woods was developed collaboratively, with responsibilities distributed across project management, AI engineering, and game design.

| Team Member | Role | Responsibilities |
|---|---|---|
| Axel | Project Manager | Project coordination and management |
| Fardin Ahmed | AI & Technical Development | AI systems, Gemini integration, procedural environment systems, and gameplay mechanics |
| Victor | Pending... | Pending... |
| Abu | AI & Game Design | Game design, visual direction, and environment design |

### My Contributions — Fardin Ahmed

My primary focus was the technical and AI development of Whispering Woods.

Key contributions included:

- Implementing procedural terrain generation using Perlin noise.
- Developing the Gemini-powered forest guardian interaction system.
- Integrating generative AI into Unity for dynamic NPC conversations.
- Implementing guardian wandering and interaction behaviour.
- Developing wolf companion interaction and command mechanics.
- Working on gameplay systems connecting AI behaviour, UI interactions, and player input.
- Integrating different gameplay components into the overall Unity project.

---

## 🚀 Future Improvements

Potential areas for further development include:

- Persistent conversational memory for AI characters.
- More advanced NPC decision-making and autonomous behaviour.
- Expanded enemy AI and combat mechanics.
- Additional companion commands and behaviours.
- Dynamic quests and AI-generated missions.
- More complex survival and resource-management systems.
- Expanded procedural world generation.
- Improved environmental storytelling and exploration mechanics.

---

## 📂 Project Structure

The repository follows the standard Unity project structure:

```text
Whispering-Woods/
│
├── Assets/
│   ├── Scenes/
│   ├── Scripts/
│   ├── Materials/
│   ├── Prefabs/
│   ├── Models/
│   ├── Textures/
│   ├── Audio/
│   └── ...
│
├── Packages/
│   └── manifest.json
│
├── ProjectSettings/
│
├── Recordings/
│
├── .gitignore
└── README.md
```

*Individual asset and script directories may evolve as development progresses.*

---

## 🎯 Project Objectives

Whispering Woods explores how traditional game development techniques can be combined with modern generative AI to create more interactive gaming experiences.

The project focuses on:

- Combining procedural generation with immersive 3D environments.
- Integrating Large Language Models into interactive game characters.
- Developing autonomous and command-driven companion behaviour.
- Connecting AI systems with real-time gameplay mechanics.
- Exploring the possibilities of AI-driven storytelling in video games.

---



---

*Built with Unity & C#.
