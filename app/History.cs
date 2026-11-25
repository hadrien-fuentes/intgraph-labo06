namespace PlateEditor;

public sealed class History
{
    private readonly Stack<PlatePlan> undo = new(), redo = new();
    public bool CanUndo => undo.Count > 0;
    public bool CanRedo => redo.Count > 0;
    public void Record(PlatePlan before) { undo.Push(before); redo.Clear(); }
    public PlatePlan Undo(PlatePlan current) { redo.Push(current.Clone()); return undo.Pop(); }
    public PlatePlan Redo(PlatePlan current) { undo.Push(current.Clone()); return redo.Pop(); }
    public void Clear() { undo.Clear(); redo.Clear(); }
}
