using System.Collections.ObjectModel;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using OrbisPro.Controls;
using OrbisPro.Input;
using OrbisPro.Localization;
using OrbisPro.Services;
using OrbisPro.Typing;

namespace OrbisPro.Shell;

/// <summary>What a typed text is used for.</summary>
internal enum TextKind
{
    Text,

    /// <summary>Hidden while it is typed.</summary>
    Password,

    /// <summary>Numbers and PINs, which need Latin letters in every language.</summary>
    Code
}

/// <summary>
/// Asks for a line of text. Works with the physical keyboard, the mouse, and an on-screen keyboard for gamepads.
/// </summary>
internal sealed partial class TextInput : Overlay
{
    private const int Columns = 12;

    private readonly List<List<OrbisButton>> _rows = [];
    private readonly IReadOnlyList<KeyboardLayout> _layouts = KeyboardLayout.Choices();
    private readonly TextKind _kind;
    private int _layout;
    private int _row;
    private int _column;
    private bool _shift;
    private Page _page;
    private bool _revealed;

    /// <summary>True while a key of the on-screen keyboard changes the text.</summary>
    private bool _isTyping;

    /// <summary>The next Korean letter still belongs to the last syllable.</summary>
    private bool _isComposing;

    /// <summary>Position of the first letter that can still become a Chinese character, or -1.</summary>
    private int _readingStart = -1;

    private string _candidates = string.Empty;
    private int _candidatePage;

    public TextInput(string title, string text, TextKind kind)
    {
        InitializeComponent();
        _kind = kind;
        if (kind != TextKind.Text)
            _layout = Math.Max(0, _layouts.ToList().FindIndex(layout => layout.IsLatin));
        Heading.Text = title;
        Field.Text = text;

        if (kind == TextKind.Password)
        {
            // The dots cover the characters exactly because both use a font with equal widths.
            Field.FontFamily = Mask.FontFamily;
            InputMethod.SetIsInputMethodEnabled(Field, false);
            CommandManager.AddPreviewExecutedHandler(Field, OnFieldCommand);
            Field.LayoutUpdated += (_, _) => PlaceMask();
        }

        HintRow.Hints = CreateHints();
        BuildKeys();
        _row = _rows.FindIndex(keys => keys.Count > 0 && char.IsLetter(((string)keys[0].Content)[0]));
        ShowSelection();
        ShowText();
        Loaded += (_, _) =>
        {
            Field.Focus();
            Field.CaretIndex = Field.Text.Length;
        };
    }

    private enum Page
    {
        Letters,
        Symbols,
        Accents
    }

    /// <summary>The typed text, or null when the user cancelled.</summary>
    public string? Result { get; private set; }

    public override bool IsTyping => true;

    public override bool OnKey(Key key)
    {
        switch (key)
        {
            case Key.Enter:
                Accept();
                return true;
            case Key.Escape:
                Cancel();
                return true;
            case Key.Tab:
                return true;
            default:
                return false;
        }
    }

    public override void OnButton(PadButton button, bool repeat)
    {
        switch (button)
        {
            case PadButton.Up or PadButton.ScrollUp:
                MoveRow(-1);
                break;
            case PadButton.Down or PadButton.ScrollDown:
                MoveRow(1);
                break;
            case PadButton.Left:
                MoveColumn(-1);
                break;
            case PadButton.Right:
                MoveColumn(1);
                break;
            case PadButton.L1:
                MoveCaret(EditingCommands.MoveLeftByCharacter);
                break;
            case PadButton.R1:
                MoveCaret(EditingCommands.MoveRightByCharacter);
                break;
            case PadButton.Cross when !repeat:
                ((Action)_rows[_row][_column].Tag)();
                break;
            case PadButton.Square:
                DeleteCharacter();
                break;
            case PadButton.Triangle when !repeat:
                InsertSpace();
                break;
            case PadButton.L2 when !repeat:
                ToggleShift();
                break;
            case PadButton.L3 when !repeat:
                NextPage();
                break;
            case PadButton.Options when !repeat && _kind == TextKind.Password:
                _revealed = !_revealed;
                ShowText();
                break;
            case PadButton.R2 or PadButton.Options when !repeat:
                Accept();
                break;
            case PadButton.Circle when !repeat:
                Cancel();
                break;
        }
    }

    public override void Cancel()
    {
        SoundService.Play(UiSound.CloseOptions);
        base.Cancel();
    }

    private void Accept()
    {
        Result = Field.Text;
        SoundService.Play(UiSound.Select);
        Close();
    }

    private ObservableCollection<Hint> CreateHints()
    {
        var hints = new ObservableCollection<Hint>
        {
            new(PadButton.Circle, "Hint.Cancel") { KeyName = "Esc" },
            new(PadButton.L2, "Hint.Shift") { KeyName = "" },
            new(PadButton.Square, "Hint.DeleteCharacter") { KeyName = "" },
            new(PadButton.Triangle, "Hint.Space") { KeyName = "" }
        };
        if (_kind == TextKind.Password)
            hints.Add(new Hint(PadButton.Options, "Hint.ShowPassword") { KeyName = "" });
        hints.Add(new Hint(PadButton.R2, "Hint.Done") { KeyName = "Enter" });
        return hints;
    }

    #region Text

    private void Insert(string text)
    {
        Change(() =>
        {
            Field.SelectedText = text;
            Field.CaretIndex = Field.SelectionStart + Field.SelectionLength;
        });
        SoundService.Play(UiSound.Move);
    }

    private void DeleteCharacter()
    {
        if (Field.SelectionLength == 0 && Field.CaretIndex == 0)
            return;

        if (!_isComposing || !ReplaceLast(Hangul.RemoveLast))
            Change(() => EditingCommands.Backspace.Execute(null, Field));
        if (_readingStart >= 0)
            FindCandidates();
        SoundService.Play(UiSound.Back);
    }

    /// <summary>The commands move to the side that they name, also in Arabic and Hebrew texts.</summary>
    private void MoveCaret(RoutedUICommand command)
    {
        command.Execute(null, Field);
        EndWord();
        SoundService.Play(UiSound.Move);
    }

    /// <summary>Replaces the character before the caret. Returns false when there is nothing to replace.</summary>
    private bool ReplaceLast(Func<char, string?> change)
    {
        var position = Field.CaretIndex - 1;
        if (position < 0 || Field.SelectionLength > 0 || change(Field.Text[position]) is not { } text)
            return false;

        Change(() =>
        {
            Field.Select(position, 1);
            Field.SelectedText = text;
            Field.CaretIndex = position + text.Length;
        });
        return true;
    }

    private void Change(Action change)
    {
        _isTyping = true;
        change();
        _isTyping = false;
    }

    private void OnTextChanged(object sender, TextChangedEventArgs e)
    {
        if (Mask is null)
            return;

        // A text typed on a real keyboard does not continue the word of the on-screen keyboard.
        if (!_isTyping)
            EndWord();
        ShowText();
    }

    /// <summary>A click with the mouse or the arrow keys of a real keyboard also end the word.</summary>
    private void OnSelectionChanged(object sender, RoutedEventArgs e)
    {
        if (!_isTyping && _rows.Count > 0)
            EndWord();
    }

    private void ShowText()
    {
        // A name keeps its own direction, an empty field has the direction of the page.
        Field.FlowDirection = _kind != TextKind.Text ? FlowDirection.LeftToRight
            : Field.Text.Length == 0 ? Loc.Instance.Direction
            : TextDirection.Of(Field.Text);

        var masked = _kind == TextKind.Password && !_revealed;
        Field.Foreground = masked ? Brushes.Transparent : Brushes.White;
        Mask.Text = masked ? new string('\u2022', Field.Text.Length) : string.Empty;
    }

    private void PlaceMask()
    {
        var start = Field.GetRectFromCharacterIndex(0);
        if (start.IsEmpty)
            return;

        if (!Canvas.GetLeft(Mask).Equals(start.X))
            Canvas.SetLeft(Mask, start.X);
        if (!Canvas.GetTop(Mask).Equals(start.Y))
            Canvas.SetTop(Mask, start.Y);
    }

    /// <summary>A hidden password must not reach the clipboard.</summary>
    private void OnFieldCommand(object sender, ExecutedRoutedEventArgs e)
    {
        if (!_revealed && (e.Command == ApplicationCommands.Copy || e.Command == ApplicationCommands.Cut))
            e.Handled = true;
    }

    #endregion

    #region On-screen keyboard

    private void BuildKeys()
    {
        KeyGrid.Children.Clear();
        KeyGrid.RowDefinitions.Clear();
        KeyGrid.ColumnDefinitions.Clear();
        _rows.Clear();
        for (var i = 0; i < Columns; i++)
            KeyGrid.ColumnDefinitions.Add(new ColumnDefinition());

        var layout = _layouts[_layout];
        if (ChineseReadings.For(layout.Code) is not null)
            AddRow(CreateCandidateKeys());

        var rows = _page switch
        {
            Page.Symbols => KeyboardLayout.Split(KeyboardLayout.Symbols),
            Page.Accents when _shift => [.. KeyboardLayout.Split(KeyboardLayout.Accents).Select(row => row.Select(layout.ToUpper).ToArray())],
            Page.Accents => KeyboardLayout.Split(KeyboardLayout.Accents),
            _ => layout.Keys(_shift)
        };
        foreach (var row in rows)
            AddRow([.. row.Select(text => CreateKey(text, 1, () => TypeCharacter(text)))]);

        AddRow(
        [
            CreateKey("\u21E7", 2, ToggleShift),
            CreateKey(_page switch { Page.Letters => "#+=", Page.Symbols => "àéñ", _ => layout.Letters }, 1, NextPage),
            CreateKey(layout.Name, 1, NextLayout),
            CreateKey("\u25C4", 1, () => MoveCaret(EditingCommands.MoveLeftByCharacter)),
            CreateKey("\u25BA", 1, () => MoveCaret(EditingCommands.MoveRightByCharacter)),
            CreateKey("\u2423", 3, InsertSpace),
            CreateKey("\u232B", 1, DeleteCharacter),
            CreateKey("OK", 2, Accept)
        ]);
        ShowSelection();
    }

    private void AddRow(List<OrbisButton> keys)
    {
        var row = KeyGrid.RowDefinitions.Count;
        KeyGrid.RowDefinitions.Add(new RowDefinition());
        var column = 0;
        foreach (var key in keys)
        {
            Grid.SetRow(key, row);
            Grid.SetColumn(key, column);
            column += Grid.GetColumnSpan(key);
            KeyGrid.Children.Add(key);
        }

        _rows.Add(keys);
    }

    private OrbisButton CreateKey(string text, int span, Action action)
    {
        var key = new OrbisButton { Content = text, Tag = action, Margin = new Thickness(3), Padding = default, Height = double.NaN };
        Grid.SetColumnSpan(key, span);
        key.Hovered += Select;
        key.Clicked += sender =>
        {
            Select(sender);
            action();
        };
        return key;
    }

    private void TypeCharacter(string text)
    {
        var layout = _layouts[_layout];
        var key = text[0];
        if (layout.Code == KeyboardLayout.Japanese && Kana.IsChange(key))
        {
            ReplaceLast(last => Kana.Change(last, key));
            SoundService.Play(UiSound.Move);
            return;
        }

        if (layout.Code == KeyboardLayout.Korean)
        {
            if (_isComposing && ReplaceLast(last => Hangul.Join(last, key)))
                SoundService.Play(UiSound.Move);
            else
                Insert(text);
            _isComposing = true;
        }
        else
        {
            TypeReading(text, ChineseReadings.For(layout.Code));
        }

        // Like on a phone, Shift only applies to the next character.
        if (!_shift || layout.KeepsShift && _page == Page.Letters)
            return;

        _shift = false;
        BuildKeys();
    }

    private void InsertSpace()
    {
        Insert(" ");
        EndWord();
    }

    private void ToggleShift()
    {
        _shift = !_shift;
        SoundService.Play(UiSound.Move);
        BuildKeys();
    }

    private void NextPage()
    {
        _page = _page switch { Page.Letters => Page.Symbols, Page.Symbols => Page.Accents, _ => Page.Letters };
        _shift = false;
        SoundService.Play(UiSound.Move);
        BuildKeys();
    }

    private void NextLayout()
    {
        _layout = (_layout + 1) % _layouts.Count;
        _page = Page.Letters;
        _shift = false;
        SoundService.Play(UiSound.Move);
        EndWord();
        BuildKeys();
    }

    /// <summary>Letters typed from now on start a new syllable.</summary>
    private void EndWord()
    {
        _isComposing = false;
        _readingStart = -1;
        ShowCandidates(string.Empty);
    }

    private void Select(OrbisButton key)
    {
        for (var row = 0; row < _rows.Count; row++)
        {
            var column = _rows[row].IndexOf(key);
            if (column >= 0)
                (_row, _column) = (row, column);
        }

        ShowSelection();
    }

    /// <summary>Moves to the key above or below, also when the rows have keys of different width.</summary>
    private void MoveRow(int step)
    {
        var position = Grid.GetColumn(_rows[_row][_column]);
        do
        {
            _row = (_row + step + _rows.Count) % _rows.Count;
        }
        while (_rows[_row].Count == 0);
        _column = _rows[_row].FindLastIndex(key => Grid.GetColumn(key) <= position);
        SoundService.Play(UiSound.Move);
        ShowSelection();
    }

    private void MoveColumn(int step)
    {
        var count = _rows[_row].Count;
        _column = (_column + step + count) % count;
        SoundService.Play(UiSound.Move);
        ShowSelection();
    }

    private void ShowSelection()
    {
        // Another keyboard can have fewer rows and keys.
        _row = Math.Min(_row, _rows.Count - 1);
        while (_rows[_row].Count == 0)
            _row++;
        _column = Math.Clamp(_column, 0, _rows[_row].Count - 1);

        for (var row = 0; row < _rows.Count; row++)
        {
            for (var column = 0; column < _rows[row].Count; column++)
                _rows[row][column].IsSelected = row == _row && column == _column;
        }
    }

    #endregion

    #region Chinese characters

    /// <summary>
    /// Types a letter of a Chinese keyboard. The letters stay in the text until the user selects a character for them, so Latin
    /// words need no other keyboard.
    /// </summary>
    private void TypeReading(string text, ChineseReadings? readings)
    {
        var position = Field.SelectionStart;
        Insert(text);
        if (readings is null)
            return;

        if (!readings.IsLetter(text[0]))
        {
            EndWord();
            return;
        }

        if (_readingStart < 0)
            _readingStart = position;
        FindCandidates();
    }

    private void FindCandidates()
    {
        if (Field.CaretIndex <= _readingStart || ChineseReadings.For(_layouts[_layout].Code) is not { } readings)
        {
            EndWord();
            return;
        }

        ShowCandidates(readings.Find(Field.Text[_readingStart..Field.CaretIndex]).Characters);
    }

    private void ShowCandidates(string characters)
    {
        if (_candidates == characters && _candidatePage == 0)
            return;

        _candidates = characters;
        _candidatePage = 0;
        ReplaceCandidateKeys();
    }

    /// <summary>The upper row offers the characters. Its last key shows more of them.</summary>
    private List<OrbisButton> CreateCandidateKeys()
    {
        if (_candidates.Length <= Columns)
            return [.. _candidates.Select(CreateCandidate)];

        const int perPage = Columns - 1;
        return [.. _candidates.Skip(_candidatePage * perPage).Take(perPage).Select(CreateCandidate), CreateKey("\u2026", 1, NextCandidates)];
    }

    private OrbisButton CreateCandidate(char character) => CreateKey(character.ToString(), 1, () => Choose(character));

    private void NextCandidates()
    {
        const int perPage = Columns - 1;
        _candidatePage = (_candidatePage + 1) * perPage < _candidates.Length ? _candidatePage + 1 : 0;
        SoundService.Play(UiSound.Move);
        ReplaceCandidateKeys();
        _column = _rows[0].Count - 1;
        ShowSelection();
    }

    private void ReplaceCandidateKeys()
    {
        if (_rows.Count == 0 || ChineseReadings.For(_layouts[_layout].Code) is null)
            return;

        foreach (var key in _rows[0])
            KeyGrid.Children.Remove(key);

        _rows[0] = CreateCandidateKeys();
        for (var column = 0; column < _rows[0].Count; column++)
        {
            Grid.SetColumn(_rows[0][column], column);
            KeyGrid.Children.Add(_rows[0][column]);
        }

        ShowSelection();
    }

    /// <summary>Replaces the letters of the first syllable. The characters for the next one follow.</summary>
    private void Choose(char character)
    {
        if (_readingStart < 0 || ChineseReadings.For(_layouts[_layout].Code) is not { } readings)
            return;

        var end = Field.CaretIndex;
        var length = readings.Find(Field.Text[_readingStart..end]).Length;
        Change(() =>
        {
            Field.Select(_readingStart, length);
            Field.SelectedText = character.ToString();
            Field.CaretIndex = end - length + 1;
        });
        SoundService.Play(UiSound.Select);
        _readingStart++;
        FindCandidates();

        // The next syllable can have the same characters. Then the row stays, but the selection begins at the first one again.
        _column = 0;
        ShowSelection();
    }

    #endregion
}
