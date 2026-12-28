# C# Text Adventure Engine

Hey there! First of all, sorry for my code. I’m just learning C# right now—I'm reading a programming book and building this project along the way to practice what I learn.

Here was my mindset: I needed a goal simple enough to implement at a beginner level, yet complex enough that almost every new chapter from the book could improve or reshape it. So, I chose to **build a game engine for text-based quests**.

## Project Roadmap
My plan for this engine is:
1. **The Core Engine** — what you see in this repository right now.
2. **Optional Modules** — add-ons that can be toggled on or off without breaking the core gameplay (like a character sheet, inventory, etc.).

That’s for the future, though. For now—**tremble and despair at my terrible code!**

## How It Works

If you want to give it a try, create or download a text file named `Event_list.txt` in the program's directory.

Inside this file, data is separated using the pipe symbol `|` *(be careful: this is the vertical bar `|`, not the letter L or i)*.

There are two types of lines you can write in the file:

### 1. Text Line (Event Description)
Format:
`IDGG|My Text[[Tag]] next text`

* **`IDGG`** (everything before the first `|`) — the Event ID. All lines starting with the same ID will be grouped and displayed together.
* **`My Text[[Tag]] next text`** — the story text. You can embed a `[[Tag]]` inside square brackets.
* **How tags work:** The tag is stripped from the text before showing it to the player (so they only see *"My Text next text"*), while the engine saves the tag in memory. If the player encounters the exact same tag again later, it gets removed (acting as a toggle: gain item/status -> lose item/status).

### 2. Choice Line (Player Options)
Format with conditions:
`IDGG|ChoiceText|FD|Tag|tag1|tag2`

Format without conditions:
`IDGG|ClearChoiceText|FD|`

* **`IDGG`** — the Event ID this choice belongs to.
* **`ChoiceText`** — the option text displayed to the player.
* **`FD`** — the target Event ID this choice leads to.
* **`Tag|tag1|tag2`** (everything after the third `|`) — the required tags the player must have collected for this choice to appear. To make a choice always available without conditions, simply leave everything after the third `|` blank (like in the second example).

## Parsing & Game Over Conditions
* You can write as many text lines and choices per event as you want.
* You can scatter lines in any random order throughout `Event_list.txt`—the program will automatically sort and group everything by ID.
* **Game Over** happens when the player reaches an event with no choices, or when a choice points to a non-existent Event ID.
