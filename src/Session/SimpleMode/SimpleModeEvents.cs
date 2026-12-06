using Nitrate.Events;

namespace Nitrate;

using static SimpleModeUtils;

public static class SimpleModeEvents
{
    public static void OnMessageEvent(object? sender, DocumentEventArgs @event)
    {
        Message(@event.Message, @event.EventType);
    }
}