using Telegram.Bot;



var client = new TelegramBotClient(args[0]);

string GetAnswer(string msg)
{
    string answer = "🐥";
    
    if(msg.Contains("hi"))
    {
        answer = "Дратути!";
    }

    return answer;
}

client.StartReceiving(
    (c, arg, _) =>
    {
        Console.WriteLine($"{DateTime.Now}: {arg.Message.Chat.FirstName}");
        return c.SendMessage(arg.Message.Chat.Id,
        GetAnswer(arg.Message.Text.ToLower()));
    },
    (_, _, _) => Task.CompletedTask
    );

Console.WriteLine("StartReceiving ...");

Console.ReadLine();