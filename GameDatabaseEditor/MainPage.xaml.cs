using CommunityToolkit.Maui.Views;
using GameDatabaseEditor.Utilities;
using GameDatabaseEditor.Views;
using GameEngine.GameData;
using GgeAction = GameEngine.GameData.Action;

namespace GameDatabaseEditor;

public partial class MainPage : ContentPage
{
    public GameDatabase _gameDatabase;
    private string? _currentFilePath;
    private bool _roomEditorOpen;
    private bool _wordEditorOpen;
    private bool _itemEditorOpen;
    private bool _messageEditorOpen;
    private bool _actionEditorOpen;

    public MainPage()
    {
        InitializeComponent();

        _gameDatabase = new GameDatabase();
        this.BindingContext = _gameDatabase;
        UpdateSaveButtonState();
        UpdateCurrentFileLabel();
    }

    /// <summary>
    /// Enables or disables the Save button based on whether the current database
    /// passes every edit check, and updates the health indicator next to the
    /// Check Database button. Called whenever the database is replaced or edited.
    /// </summary>
    private void UpdateSaveButtonState()
    {
        int problemCount = DatabaseValidator.Validate(_gameDatabase).Count;

        btnSaveDatabase.IsEnabled = problemCount == 0;

        borderCheckDatabase.Stroke = problemCount == 0 ? Colors.Green : Colors.Red;
        lblDatabaseHealth.Text = problemCount == 0
            ? "Database is ready to save."
            : $"{problemCount} problem(s) — see Check Database.";
        lblDatabaseHealth.TextColor = problemCount == 0 ? Colors.Green : Colors.Red;
    }

    /// <summary>
    /// Updates the label that shows which file the current database came from,
    /// or that no file has been opened or saved yet.
    /// </summary>
    private void UpdateCurrentFileLabel()
    {
        if (string.IsNullOrEmpty(_currentFilePath))
        {
            lblCurrentFile.Text = "No file — unsaved database";
        }
        else
        {
            lblCurrentFile.Text = _currentFilePath;
        }
    }

    private async void btnAddRoom_Clicked(object sender, EventArgs e)
    {
        var newRoom = new Room
        {
            Id = GeneralUtilities.GetIdNumber(_gameDatabase.Rooms.OrderBy(r => r.Id).Cast<IIdentifiable>().ToList())
        };
        var roomView = new RoomEditorView();
        roomView.Rooms = _gameDatabase.Rooms;
        roomView.Items = _gameDatabase.Items;
        roomView.EditedRoom = newRoom;


        var popup = SetupEditorPopup(roomView, EditorTypes.Room, EditorModes.Add);
        AttachValidator(popup, _gameDatabase, newRoom);

        await this.ShowPopupAsync(popup);

        if (popup.Result?.Result is true)
        {
            _gameDatabase.Rooms.Add(newRoom);
            UpdateSaveButtonState();
        }
    }

    private Popup SetupEditorPopup(ContentView editorView, EditorTypes editorType, EditorModes editorMode)
    {
        var popup = new GenericEditorPopup()
        {
            Color = this.BackgroundColor,
            CanBeDismissedByTappingOutsideOfPopup = false,
            Parent = this,
        };

        popup.EditorView = editorView;
        popup.EditorType = editorType;
        popup.EditorMode = editorMode;

        return popup;
    }

    /// <summary>
    /// Attaches a draft validator to a popup so Save is blocked while the draft has problems.
    /// </summary>
    private static void AttachValidator(Popup popup, GameDatabase database, object draft)
    {
        if (popup is not GenericEditorPopup genericPopup)
        {
            return;
        }

        genericPopup.Validator = draft switch
        {
            Room room => () => DraftValidator.Validate(room, database),
            Word word => () => DraftValidator.Validate(word, database),
            Item item => () => DraftValidator.Validate(item, database),
            Message message => () => DraftValidator.Validate(message, database),
            GgeAction action => () => DraftValidator.Validate(action, database),
            _ => throw new ArgumentException($"Unsupported draft type {draft.GetType().Name}.", nameof(draft))
        };
    }

    private void btnRemoveRoom_Clicked(object sender, EventArgs e)
    {
        Room? removedRoom = lstRooms.SelectedItem as Room;
        if (removedRoom != null)
        {
            GeneralUtilities.RemoveRoom(_gameDatabase, removedRoom);
            UpdateSaveButtonState();
        }
    }

    private async void btnEditRoom_Clicked(object sender, EventArgs e)
    {
        if (lstRooms.SelectedItem is Room room)
        {
            await EditRoomAsync(room);
        }
    }

    private async void Room_DoubleTapped(object sender, TappedEventArgs e)
    {
        if (sender is BindableObject { BindingContext: Room room })
        {
            await EditRoomAsync(room);
        }
    }

    private async Task EditRoomAsync(Room room)
    {
        if (_roomEditorOpen)
        {
            return;
        }

        _roomEditorOpen = true;
        try
        {
            var editSession = new RoomEditSession(room);
            var roomView = new RoomEditorView
            {
                Rooms = _gameDatabase.Rooms,
                Items = _gameDatabase.Items,
                EditedRoom = editSession.Draft
            };
            var popup = SetupEditorPopup(roomView, EditorTypes.Room, EditorModes.Edit);
            AttachValidator(popup, _gameDatabase, editSession.Draft);
            await this.ShowPopupAsync(popup);

            if (popup.Result?.Result is true)
            {
                editSession.Save();
                UpdateSaveButtonState();
            }
        }
        finally
        {
            _roomEditorOpen = false;
        }
    }

    private async void btnAddWord_Clicked(object sender, EventArgs e)
    {
        var newWord = new Word
        {
            Id = GeneralUtilities.GetIdNumber(_gameDatabase.Words.OrderBy(w => w.Id).Cast<IIdentifiable>().ToList())
        };
        var wordView = new WordEditorView();
        wordView.EditedWord = newWord;

        var popup = SetupEditorPopup(wordView, EditorTypes.Word, EditorModes.Add);
        AttachValidator(popup, _gameDatabase, newWord);

        await this.ShowPopupAsync(popup);

        if (popup.Result?.Result is true)
        {
            _gameDatabase.Words.Add(newWord);
            UpdateSaveButtonState();
        }
    }

    private async Task EditWordAsync(Word word)
    {
        if (_wordEditorOpen)
        {
            return;
        }

        _wordEditorOpen = true;
        try
        {
            var editSession = new WordEditSession(word);
            var wordView = new WordEditorView
            {
                EditedWord = editSession.Draft
            };
            var popup = SetupEditorPopup(wordView, EditorTypes.Word, EditorModes.Edit);
            AttachValidator(popup, _gameDatabase, editSession.Draft);
            await this.ShowPopupAsync(popup);

            if (popup.Result?.Result is true)
            {
                editSession.Save();
                UpdateSaveButtonState();
            }
        }
        finally
        {
            _wordEditorOpen = false;
        }
    }

    private async void btnRemoveWord_Clicked(object sender, EventArgs e)
    {
        Word? removedWord = lstWords.SelectedItem as Word;
        if (removedWord != null)
        {
            GeneralUtilities.RemoveWord(_gameDatabase, removedWord);
            UpdateSaveButtonState();
        }
    }

    private async void btnEditWord_Clicked(object sender, EventArgs e)
    {
        if (lstWords.SelectedItem is Word word)
        {
            await EditWordAsync(word);
        }
    }

    private async void Word_DoubleTapped(object sender, TappedEventArgs e)
    {
        if (sender is BindableObject { BindingContext: Word word })
        {
            await EditWordAsync(word);
        }
    }

    private async void btnAddItem_Clicked(object sender, EventArgs e)
    {
        var newItem = new Item
        {
            Id = GeneralUtilities.GetIdNumber(_gameDatabase.Items.OrderBy(i => i.Id).Cast<IIdentifiable>().ToList())
        };
        var itemView = new ItemEditorView();
        itemView.EditedItem = newItem;

        var popup = SetupEditorPopup(itemView, EditorTypes.Item, EditorModes.Add);
        AttachValidator(popup, _gameDatabase, newItem);

        await this.ShowPopupAsync(popup);

        if (popup.Result?.Result is true)
        {
            _gameDatabase.Items.Add(newItem);
            UpdateSaveButtonState();
        }
    }

    private async Task EditItemAsync(Item item)
    {
        if (_itemEditorOpen)
        {
            return;
        }

        _itemEditorOpen = true;
        try
        {
            var editSession = new ItemEditSession(item);
            var itemView = new ItemEditorView
            {
                EditedItem = editSession.Draft
            };
            var popup = SetupEditorPopup(itemView, EditorTypes.Item, EditorModes.Edit);
            AttachValidator(popup, _gameDatabase, editSession.Draft);
            await this.ShowPopupAsync(popup);

            if (popup.Result?.Result is true)
            {
                editSession.Save();
                UpdateSaveButtonState();
            }
        }
        finally
        {
            _itemEditorOpen = false;
        }
    }

    private void btnRemoveItem_Clicked(object sender, EventArgs e)
    {
        Item? removedItem = lstItems.SelectedItem as Item;
        if (removedItem != null)
        {
            GeneralUtilities.RemoveItem(_gameDatabase, removedItem);
            UpdateSaveButtonState();
        }
    }

    private async void btnEditItem_Clicked(object sender, EventArgs e)
    {
        if (lstItems.SelectedItem is Item item)
        {
            await EditItemAsync(item);
        }
    }

    private async void Item_DoubleTapped(object sender, TappedEventArgs e)
    {
        if (sender is BindableObject { BindingContext: Item item })
        {
            await EditItemAsync(item);
        }
    }

    private async void btnAddMessage_Clicked(object sender, EventArgs e)
    {
        var newMessage = new Message
        {
            Id = GeneralUtilities.GetIdNumber(_gameDatabase.Messages.OrderBy(m => m.Id).Cast<IIdentifiable>().ToList())
        };
        var messageView = new MessageEditorView();
        messageView.EditedMessage = newMessage;

        var popup = SetupEditorPopup(messageView, EditorTypes.Message, EditorModes.Add);
        AttachValidator(popup, _gameDatabase, newMessage);

        await this.ShowPopupAsync(popup);

        if (popup.Result?.Result is true)
        {
            _gameDatabase.Messages.Add(newMessage);
            UpdateSaveButtonState();
        }
    }

    private async Task EditMessageAsync(Message message)
    {
        if (_messageEditorOpen)
        {
            return;
        }

        _messageEditorOpen = true;
        try
        {
            var editSession = new MessageEditSession(message);
            var messageView = new MessageEditorView
            {
                EditedMessage = editSession.Draft
            };
            var popup = SetupEditorPopup(messageView, EditorTypes.Message, EditorModes.Edit);
            AttachValidator(popup, _gameDatabase, editSession.Draft);
            await this.ShowPopupAsync(popup);

            if (popup.Result?.Result is true)
            {
                editSession.Save();
                UpdateSaveButtonState();
            }
        }
        finally
        {
            _messageEditorOpen = false;
        }
    }

    private void btnRemoveMessage_Clicked(object sender, EventArgs e)
    {
        Message? removedMessage = lstMessages.SelectedItem as Message;
        if (removedMessage != null)
        {
            GeneralUtilities.RemoveMessage(_gameDatabase, removedMessage);
            UpdateSaveButtonState();
        }
    }

    private async void btnEditMessage_Clicked(object sender, EventArgs e)
    {
        if (lstMessages.SelectedItem is Message message)
        {
            await EditMessageAsync(message);
        }
    }

    private async void Message_DoubleTapped(object sender, TappedEventArgs e)
    {
        if (sender is BindableObject { BindingContext: Message message })
        {
            await EditMessageAsync(message);
        }
    }

    private async void btnAddAction_Clicked(object sender, EventArgs e)
    {
        var newAction = new GgeAction
        {
            Id = GeneralUtilities.GetIdNumber(_gameDatabase.Actions.OrderBy(a => a.Id).Cast<IIdentifiable>().ToList())
        };
        var actionView = new ActionEditorView();
        actionView.Words = _gameDatabase.Words;
        actionView.EditedAction = newAction;

        var popup = SetupEditorPopup(actionView, EditorTypes.Action, EditorModes.Add);
        AttachValidator(popup, _gameDatabase, newAction);

        await this.ShowPopupAsync(popup);

        if (popup.Result?.Result is true)
        {
            _gameDatabase.Actions.Add(newAction);
            UpdateSaveButtonState();
        }
    }

    private async Task EditActionAsync(GgeAction action)
    {
        if (_actionEditorOpen)
        {
            return;
        }

        _actionEditorOpen = true;
        try
        {
            var editSession = new ActionEditSession(action);
            var actionView = new ActionEditorView
            {
                Words = _gameDatabase.Words,
                EditedAction = editSession.Draft
            };
            var popup = SetupEditorPopup(actionView, EditorTypes.Action, EditorModes.Edit);
            AttachValidator(popup, _gameDatabase, editSession.Draft);
            await this.ShowPopupAsync(popup);

            if (popup.Result?.Result is true)
            {
                editSession.Save();
                UpdateSaveButtonState();
            }
        }
        finally
        {
            _actionEditorOpen = false;
        }
    }

    private void btnRemoveAction_Clicked(object sender, EventArgs e)
    {
        GgeAction? removedAction = lstActions.SelectedItem as GgeAction;
        if (removedAction != null)
        {
            _gameDatabase.Actions.Remove(removedAction);
            UpdateSaveButtonState();
        }
    }

    private async void btnEditAction_Clicked(object sender, EventArgs e)
    {
        if (lstActions.SelectedItem is GgeAction action)
        {
            await EditActionAsync(action);
        }
    }

    private async void Action_DoubleTapped(object sender, TappedEventArgs e)
    {
        if (sender is BindableObject { BindingContext: GgeAction action })
        {
            await EditActionAsync(action);
        }
    }

    private async void btnOpenDatabase_Clicked(object sender, EventArgs e)
    {
        var file = await FilePicker.Default.PickAsync(new PickOptions
        {
            PickerTitle = "Load GGE Database",
            FileTypes = new FilePickerFileType(new Dictionary<DevicePlatform, IEnumerable<string>>
                {
                    { DevicePlatform.WinUI, new[] { ".gge" } }, // file extension
                })
        });

        if (file != null)
        {
            string? filePath = Path.GetDirectoryName(file.FullPath);
            string fileName = file.FileName;

            if (filePath != null)
            {
                _gameDatabase = new GameDatabase();
                _gameDatabase.Load(filePath, fileName);
                _currentFilePath = Path.Join(filePath, fileName);
            }

            this.BindingContext = _gameDatabase;
            UpdateSaveButtonState();
            UpdateCurrentFileLabel();
        }
    }

    private async void btnNewDatabase_Clicked(object sender, EventArgs e)
    {
        bool isEmpty = GeneralUtilities.IsDatabaseEmpty(_gameDatabase);

        bool setupNewDatabase = true;
        if (!isEmpty)
        {
            setupNewDatabase = await DisplayAlertAsync("Database not empty!", "The current database has objects. Are you sure you want to overwrite?", "Yes", "No");
        }

        if (setupNewDatabase)
        {
            _gameDatabase = GeneralUtilities.GetFreshDatabase();
            _currentFilePath = null;

            this.BindingContext = _gameDatabase;
            UpdateSaveButtonState();
            UpdateCurrentFileLabel();
        }
    }

    private async void btnCheckDatabase_Clicked(object sender, EventArgs e)
    {
        var problems = DatabaseValidator.Validate(_gameDatabase);

        if (problems.Count == 0)
        {
            await DisplayAlertAsync("Database check", "No problems found. The database is ready to save.", "OK");
            return;
        }

        await DisplayAlertAsync("Database check",
            $"Found {problems.Count} problem(s):\n\n" + string.Join("\n", problems),
            "OK");
    }

    private async void btnSaveDatabase_Clicked(object sender, EventArgs e)
    {
        var file = await FilePicker.Default.PickAsync(new PickOptions
        {
            PickerTitle = "Save GGE Database",
            FileTypes = new FilePickerFileType(new Dictionary<DevicePlatform, IEnumerable<string>>
                {
                    { DevicePlatform.WinUI, new[] { ".gge" } }, // file extension
                })
        });

        if (file != null)
        {
            string? filePath = Path.GetDirectoryName(file.FullPath);
            string fileName = file.FileName;

            // Safety net: the Save button is disabled while the database has
            // problems, but re-check in case state changed since the last refresh.
            var problems = DatabaseValidator.Validate(_gameDatabase);
            if (problems.Count > 0)
            {
                await DisplayAlertAsync("Cannot save database",
                    "The database has problems that must be fixed first:\n\n" + string.Join("\n", problems),
                    "OK");
                UpdateSaveButtonState();
                return;
            }

            if (filePath != null)
            {
                _gameDatabase.Save(filePath, fileName);
                _currentFilePath = Path.Join(filePath, fileName);
                UpdateCurrentFileLabel();
            }
        }
    }
}
