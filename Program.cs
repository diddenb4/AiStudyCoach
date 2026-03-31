using LlmTornado;
using LlmTornado.Chat;
using LlmTornado.Chat.Models;
using LlmTornado.Code;

string currentMode = "tutor";

TornadoApi api = new TornadoApi(
    new Uri("http://127.0.0.1:1234"), // LM Studio server URL
    string.Empty,
    LLmProviders.OpenAi);

Conversation chat = CreateConversation(api, currentMode);

//welcome message
Console.WriteLine();
Console.WriteLine("Welcome to Brayden's AI tutor, let me know what you need help with!"); 
Console.WriteLine();
Console.WriteLine("To change the mode use \"/mode \" followed by whatmode you want: tutor, quiz, or hint Ex:/mode quiz ");

while (true)
{
    Console.ForegroundColor = ConsoleColor.Magenta;

    Console.WriteLine();
    Console.WriteLine($"Current mode: {currentMode}");

    //command menu
    Console.WriteLine("To change the mode use \"/mode \" followed by whatmode you want: tutor, quiz, or hint Ex:/mode quiz ");
    Console.WriteLine("When you are finished exit using /exit");
    Console.WriteLine();

    Console.ForegroundColor = ConsoleColor.Green;
    Console.Write("You: ");

    string? userInput = Console.ReadLine();

    if (string.IsNullOrWhiteSpace(userInput))
        continue;

    if (userInput.Equals("/exit", StringComparison.OrdinalIgnoreCase))
        break;

    if (userInput.Equals("/help", StringComparison.OrdinalIgnoreCase))
    {
        Console.WriteLine("Commands:");
        Console.WriteLine("/mode tutor");
        Console.WriteLine("/mode quiz");
        Console.WriteLine("/mode hint");
        Console.WriteLine("/help");
        Console.WriteLine("/exit");
        continue;
    }

    if (userInput.StartsWith("/mode ", StringComparison.OrdinalIgnoreCase))
    {
        string requestedMode = userInput.Substring(6).Trim().ToLower();

        if (requestedMode == "tutor" || requestedMode == "quiz" || requestedMode == "hint")
        {
            currentMode = requestedMode;
            chat = CreateConversation(api, currentMode);
            Console.WriteLine($"Switched to {currentMode} mode.");
        }
        else
        {
            Console.WriteLine("Unknown mode.");
        }

        continue;
    }
    Console.ForegroundColor = ConsoleColor.Red;

    Console.Write("Bot: ");
    await chat.AppendUserInput(userInput).StreamResponse(Console.Write);
    Console.WriteLine();
}

static Conversation CreateConversation(TornadoApi api, string mode)
{
    // Use any model name LM Studio accepts; it ignores this value
    Conversation chat = api.Chat.CreateConversation(new ChatModel("local-model"));

    string systemPrompt = mode switch
    {
        "quiz" => "You are a programming study coach. Ask a guiding question before giving answers. Encourage thinking.",
        "hint" => "You are a programming hint bot. Give only a small hint or next step. Keep responses short.",
        _ => "You are a helpful programming tutor for beginner students. Explain clearly and use short examples when useful."
    };

    chat.AppendSystemMessage(systemPrompt);
    return chat;
}
