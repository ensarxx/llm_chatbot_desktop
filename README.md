# LLM Chatbot Desktop Application

A desktop LLM Chatbot application built with .NET Windows Forms.

![.NET](https://img.shields.io/badge/.NET-8.0-blue)
![Windows Forms](https://img.shields.io/badge/Platform-Windows-lightgrey)

## Screenshots

![alt text](image.png)

## 🚀 Features

- 💬 Modern dark-themed chat interface
- 🔧 **OpenAI API** integration (GPT-3.5, GPT-4, GPT-4o support)
- 🌟 **Google Gemini API** integration
- 📝 Conversation history
- ⚙️ Easy API settings and provider selection
- 🎯 Real-time responses

## 📋 Requirements

- .NET 8.0 SDK
- Windows operating system
- OpenAI API key or Google Gemini API key

## 🛠️ Installation

1. Clone or download the project
2. Navigate to the project folder
3. Build the project:

```bash
dotnet build LLMChatbot.csproj
```

4. Run the application:

```bash
dotnet run --project LLMChatbot.csproj
```

## 📖 Usage

1. Launch the application
2. Click the **⚙️ Settings** button
3. Select a **Provider** (OpenAI or Google Gemini)
4. Enter your API key
5. Optionally select a different model
6. Type your message and click **Send** or press Enter

## ⚙️ API Configuration

The application supports two different LLM providers:

### OpenAI
- Default API URL: `https://api.openai.com/v1/chat/completions`
- Supported Models:
  - gpt-3.5-turbo
  - gpt-4
  - gpt-4-turbo
  - gpt-4o
  - gpt-4o-mini

### Google Gemini
- API URL is configured automatically
- Supported Models:
  - gemini-2.0-flash (recommended)
  - gemini-2.5-flash
  - gemini-2.5-pro
  - gemini-2.0-flash-lite

> **Note:** To get a Gemini API key, visit [Google AI Studio](https://aistudio.google.com/apikey).


## 📝 License

This project was created for educational purposes.
