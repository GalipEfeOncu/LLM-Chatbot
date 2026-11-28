# LLM Chatbot

A Windows Forms coursework project demonstrating asynchronous requests to the Gemini API from a desktop chat interface.

**Status:** Coursework · **Stack:** C# · .NET 8 · Windows Forms · Gemini 2.5 Flash-Lite

## What it does

- Takes a prompt from the form, sends it to Gemini and displays the response in the chat view.
- Disables entry while a request is running and displays a message when local configuration is missing.

## Getting started

On Windows, install the .NET 8 SDK and open the [solution](./LLM-ChatBot/LLM-ChatBot.sln). Add a local `App.config` under `LLM-ChatBot/` with an `appSettings` entry named `GeminiApiKey`. Use your own Gemini API key and keep the config local. Run the app and submit a prompt.

## Project structure

- [`Form1.cs`](./LLM-ChatBot/Form1.cs) contains the form logic, Gemini request construction and response handling.

## Scope and limitations

Prompts are sent to Google's Gemini API.

## License

See [LICENSE](./LICENSE).
