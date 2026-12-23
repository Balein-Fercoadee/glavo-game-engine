using CommunityToolkit.Maui.Views;

namespace GameDatabaseEditor.Views;

public partial class GenericEditorPopup : Popup
{
    private EditorModes _editorMode;
    private EditorTypes _editorType;

    /// <summary>
    /// Gets or sets the validation callback run when Save is clicked. When it returns
    /// problems, the popup stays open and shows them instead of closing.
    /// </summary>
    public Func<List<string>>? Validator { get; set; }

    /// <summary>
    /// Sets the editor view for the popup
    /// </summary>
    public ContentView EditorView
    {
        set
        {
            // Add the view to the second row, across all columns
            homeGrid.AddWithSpan(value, 1, 0, 1, 3);
        }
    }

    /// <summary>
    /// Sets whether the popup is adding a new object or editing an existing one. Used to build the popup header.
    /// </summary>
    public EditorModes EditorMode
    {
        set
        {
            _editorMode = value;
            lblTitle.Text = BuildPopupHeader();
        }
    }

    /// <summary>
    /// Sets the type of object being edited, which is used to build the popup header.
    /// </summary>
    public EditorTypes EditorType
    {
        set
        {
            _editorType = value;
            lblTitle.Text = BuildPopupHeader();
        }
    }

    public GenericEditorPopup()
    {
        InitializeComponent();
    }

    private void btnCancel_Clicked(object sender, EventArgs e)
    {
        Close(false);
    }
    private async void btnSave_Clicked(object sender, EventArgs e)
    {
        if (Validator != null)
        {
            var problems = Validator();
            if (problems.Count > 0)
            {
                await DisplayProblemsAsync(problems);
                return;
            }
        }

        Close(true);
    }

    private async Task DisplayProblemsAsync(List<string> problems)
    {
        string message = "Fix these before saving:\n\n" + string.Join("\n", problems);

        // Popups have no DisplayAlert; route the alert through the hosting page.
        if (Parent is Page page)
        {
#pragma warning disable CS0618 // DisplayAlertAsync is not available on every target framework
            await page.DisplayAlert("Cannot save yet", message, "OK");
#pragma warning restore CS0618
        }
    }

    private string BuildPopupHeader()
    {
        string editorType = string.Empty;
        string editorMode = string.Empty;

        switch (_editorType)
        {
            case EditorTypes.Room:
            case EditorTypes.Word:
            case EditorTypes.Item:
            case EditorTypes.Message:
            case EditorTypes.Action:
                editorType = _editorType.ToString();
                break;

            default:
                editorType = "Unset";
                break;
        }

        switch (_editorMode)
        {
            case EditorModes.Add:
                editorMode = _editorMode.ToString();
                break;

            case EditorModes.Edit:
                editorMode = _editorMode.ToString();
                break;

            default:
                editorMode = "Unset";
                break;
        }

        return $"{editorMode} {editorType}";
    }
}