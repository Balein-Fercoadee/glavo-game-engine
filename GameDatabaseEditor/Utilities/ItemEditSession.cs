using GameEngine.GameData;

namespace GameDatabaseEditor.Utilities;

/// <summary>
/// Holds a draft copy of an <c>Item</c> so edits are only committed to the
/// original when Save is called. Mirrors <see cref="RoomEditSession"/>.
/// </summary>
internal sealed class ItemEditSession
{
    private readonly Item _item;

    /// <summary>
    /// Gets the draft item that the editor binds to.
    /// </summary>
    public Item Draft { get; }

    public ItemEditSession(Item item)
    {
        _item = item;
        Draft = new Item
        {
            Id = item.Id,
            Name = item.Name,
            ShortName = item.ShortName,
            Description = item.Description,
            CanTake = item.CanTake,
            IsTreasure = item.IsTreasure
        };
    }

    /// <summary>
    /// Commits the draft's editable fields to the original item. The Id is never changed.
    /// </summary>
    public void Save()
    {
        _item.Name = Draft.Name;
        _item.ShortName = Draft.ShortName;
        _item.Description = Draft.Description;
        _item.CanTake = Draft.CanTake;
        _item.IsTreasure = Draft.IsTreasure;
    }
}