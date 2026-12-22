using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GameDatabaseEditor
{
    /// <summary>
    /// Enumeration of the modes an editor popup can operate in.
    /// </summary>
    public enum EditorModes
    {
        /// <summary>
        /// The popup is creating a new object.
        /// </summary>
        Add,
        /// <summary>
        /// The popup is editing an existing object.
        /// </summary>
        Edit
    }

    /// <summary>
    /// Enumeration of the object types that can be edited.
    /// </summary>
    public enum EditorTypes
    {
        /// <summary>
        /// A game Action.
        /// </summary>
        Action,
        /// <summary>
        /// A game Item.
        /// </summary>
        Item,
        /// <summary>
        /// A game Message.
        /// </summary>
        Message,
        /// <summary>
        /// A game Room.
        /// </summary>
        Room,
        /// <summary>
        /// A game Word.
        /// </summary>
        Word,
    }
}
