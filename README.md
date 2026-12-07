# 🌲 Whispering Woods

**Whispering Woods** is an AI-powered survival adventure game developed in Unity. Explore a mysterious forest, interact with intelligent characters, survive supernatural threats, and rely on an AI-controlled wolf companion as you uncover the secrets hidden within the woods.

The project combines traditional game development with AI-driven interactions, autonomous NPC behaviour, and companion AI to create a more dynamic gameplay experience.

\<p align="center">   \<a href="[https://youtu.be/Qxx_Ts1XLUI](https://youtu.be/Qxx_Ts1XLUI)">     \<img src="[https://img.youtube.com/vi/Qxx_Ts1XLUI/maxresdefault.jpg](https://img.youtube.com/vi/Qxx_Ts1XLUI/maxresdefault.jpg)" alt="Whispering Woods Gameplay Demo" width="800">   \</a>   \<br>   \<b>▶ Watch the Gameplay Demo\</b> \</p>

---

## 🎮 Game Features

### 🌲 Procedurally Generated Forest

- Large forest environment generated using procedural terrain techniques.
- Perlin Noise-based terrain generation.
- Dense forest environment designed for exploration and survival.
- Dynamic environmental elements and campfire locations.

### 🤖 AI-Powered Guardian – Eldrin

- An intelligent Guardian character powered by Google's Gemini API.
- Context-aware conversations with the player.
- Dynamic dialogue instead of relying entirely on predefined responses.
- Autonomous wandering behaviour.
- Guardian movement and behaviour adapt when the player initiates interaction.

### 🐺 AI Wolf Companion

- Companion wolf that assists the player throughout the game.
- Call the wolf to your location.
- Command the wolf to attack nearby threats.
- Wolf health and hunger mechanics.
- Berry collection to support the wolf's survival.

### 👻 Supernatural Enemies

- Ghosts that introduce threats throughout the forest.
- Survival-focused gameplay.
- Player and companion cooperation when dealing with hostile entities.

### 🔥 Campfire System

- Six campfire locations distributed throughout the environment.
- Campfires serve as important environmental gameplay elements.
- Integrated campfire management.

---

## 🧠 Artificial Intelligence Implementation

One of the main objectives of Whispering Woods is to integrate AI into gameplay beyond traditional scripted interactions.

| AI Component          | Implementation                              |
| --------------------- | ------------------------------------------- |
| Guardian Intelligence | Google Gemini API                           |
| Dynamic Conversations | Context-aware LLM interactions              |
| Guardian Behaviour    | Autonomous wandering and interaction states |
| Wolf Companion        | AI-controlled companion behaviour           |
| Enemy Interaction     | Companion attack mechanics                  |

### AI Guardian Architecture

The Guardian, Eldrin, uses Google's Gemini model to generate conversational responses.

The interaction system connects the player's dialogue interface with the Guardian's AI backend.

Key capabilities:

- Generates dynamic responses based on player interactions.
- Supports contextual conversations.
- Integrates with Unity's UI dialogue system.
- Coordinates dialogue interactions with the Guardian's movement behaviour.

**AI Model:** Gemini 3.8 Flash

---

## 🛠️ Technology Stack

| Technology                      | Purpose                               |
| ------------------------------- | ------------------------------------- |
| Unity                           | Game engine                           |
| C#                              | Gameplay programming and game systems |
| Universal Render Pipeline (URP) | Graphics rendering                    |
| Google Gemini API               | AI-powered conversations              |
| Cinemachine 3                   | Camera management                     |
| Unity Input System              | Player input handling                 |
| Perlin Noise                    | Procedural terrain generation         |

### Unity Packages

- Universal Render Pipeline
- Cinemachine 3.1.7
- Input System 1.16.0

---

## 🎮 Controls

| Key / Input        | Action                     |
| ------------------ | -------------------------- |
| H                  | Call the wolf companion    |
| Q                  | Command the wolf to attack |
| Right Mouse Button | Command the wolf to attack |

---

## 📂 Project Structure

```text
Whispering-Woods/
│
├── Assets/
│   ├── Scripts/
│   │   ├── AI/
│   │   ├── Guardian/
│   │   ├── Wolf/
│   │   └── Gameplay/
│   │
│   ├── Scenes/
│   ├── Prefabs/
│   ├── Materials/
│   ├── Models/
│   ├── Textures/
│   ├── Audio/
│   └── UI/
│
├── Packages/
│
├── ProjectSettings/
│
├── Recordings/
│
└── README.md
```

*Note: The structure above illustrates the main logical areas of the project; individual folder names may differ in the actual Unity project.*

---

## 🚀 Getting Started

### Prerequisites

- Unity Hub
- Compatible Unity Editor version
- Git
- Google Gemini API key

### Installation

**1. Clone the repository**

```bash
git clone https://github.com/fardinAhmed285/Whispering-Woods.git
```

**2. Open the project**

- Launch Unity Hub.
- Select Add Project.
- Navigate to the cloned repository.
- Open the project using its compatible Unity Editor version.

**3. Configure the Gemini API**

Configure your Google Gemini API credentials according to the project's AI integration setup.

Do not commit API keys or other sensitive credentials to the repository.

**4. Run the game**

Open the main game scene in Unity and press Play.

---

## 👥 Development Team

Whispering Woods was developed collaboratively, with team members responsible for different areas of the game.

| Team Member  | Role                               |
| ------------ | ---------------------------------- |
| Axel         | Project Manager                    |
| Fardin Ahmed | AI Developer / Technical Developer |
| Victor       | AI Developer / Technical Developer |
| Abu          | AI Designer                        |

### My Contributions – Fardin Ahmed

My primary focus was the AI implementation and technical development of the game.

Key contributions included:

- Implementing the AI-powered Guardian using Google's Gemini API.
- Developing the Guardian's dynamic dialogue and interaction system.
- Integrating AI-generated responses with Unity's dialogue UI.
- Implementing autonomous Guardian wandering and interaction behaviour.
- Working on AI companion functionality and gameplay integration.
- Integrating AI systems with the wider Unity gameplay architecture.

---

## 🎥 Gameplay Demo

Experience Whispering Woods in action:

[**Watch the Full Gameplay Demo on YouTube**](https://youtu.be/Qxx_Ts1XLUI)

---

## 📌 Project Information

- **Project:** Whispering Woods
- **Category:** AI-powered Survival Adventure
- **Game Engine:** Unity
- **Primary Language:** C#
- **AI Integration:** Google Gemini
- **Development Type:** Collaborative Team Project

---

## 📜 License

This repository is available for educational and portfolio purposes. Please contact the project contributors before redistributing or reusing project assets and materials.
