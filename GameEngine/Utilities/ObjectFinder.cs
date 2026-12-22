using GameEngine.GameData;

namespace GameEngine.Utilities;

internal static class ObjectFinder
{
    /// <summary>
    /// Gets a Room object from its Room.Id.
    /// </summary>
    /// <param name="rooms">A collection of Rooms to search.</param>
    /// <param name="roomId">The <c>Room.Id</c> of the Room to find.</param>
    /// <returns>The matching Room.</returns>
    public static Room GetRoom(IEnumerable<Room> rooms, int roomId)
    {
        return rooms.Where(r => r.Id == roomId).First();
    }

    /// <summary>
    /// Gets the Items that match the provided item ids.
    /// </summary>
    /// <param name="items">A collection of Items to search.</param>
    /// <param name="itemIds">The <c>Item.Ids</c> of the Items to find.</param>
    /// <returns>The matching Items.</returns>
    public static List<Item> GetItems(IEnumerable<Item> items, IEnumerable<int> itemIds)
    {
        return items.Where(i => itemIds.Contains(i.Id)).ToList<Item>();
    }

    /// <summary>
    /// Gets an Item object from its Item.Id.
    /// </summary>
    /// <param name="items">A collection of Items to search.</param>
    /// <param name="itemId">The <c>Item.Id</c> of the Item to find.</param>
    /// <returns>The matching Item. If an Item wasn't found, null is returned.</returns>
    public static Item? GetItem(IEnumerable<Item> items, int itemId)
    {
        return items.Where(i => i.Id == itemId).FirstOrDefault();
    }

    /// <summary>
    /// Gets an Item object from its short name.
    /// </summary>
    /// <param name="items">A collection of Items to search.</param>
    /// <param name="itemShortName">The short name the player typed to refer to the Item.</param>
    /// <returns>The matching Item. If an Item wasn't found, null is returned.</returns>
    public static Item? GetItem(IEnumerable<Item> items, string itemShortName)
    {
        return items.Where(i => i.ShortName == itemShortName).FirstOrDefault();
    }

    /// <summary>
    /// Gets a Message object from its Message.Id.
    /// </summary>
    /// <param name="messages">A collection of Messages to search.</param>
    /// <param name="messageId">The <c>Message.Id</c> of the Message to find.</param>
    /// <returns>The matching Message. If a Message wasn't found, null is returned.</returns>
    public static Message? GetMessage(IEnumerable<Message> messages, int messageId)
    {
        return messages.Where(m=>m.Id==messageId).FirstOrDefault();
    }

    /// <summary>
    /// Gets the <c>Word</c> object from a string.
    /// </summary>
    /// <param name="words">A collection of Words</param>
    /// <param name="command">The string command the translates to a Word.</param>
    /// <returns>The translated Word. If a Word wasn't found, null is returned.</returns>
    public static Word? GetWord(IEnumerable<Word> words, string command)
    {
        Word? word = null;

        word = words.Where(w => w.Name == command).FirstOrDefault();
        if (word == null)
            word = words.Where(w => w.Aliases.Contains(command)).FirstOrDefault();

        return word;
    }
}
