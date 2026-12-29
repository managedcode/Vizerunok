using ManagedCode.Vizerunok.Color;

namespace ManagedCode.Vizerunok.Drawing;

internal sealed partial class Composition
{
    // Six steps per unit cover half bricks and thirds without rounding errors.
    // Identify the right and bottom of the canvas with its left and top.
    private readonly record struct Joint(bool Vertical, int At, int From, int To);
    private readonly record struct Cell(int Role, double X, double Y, double Size, bool Mirror, int Turn);
    private readonly List<Cell> _cells = [];
    private readonly List<Joint> _lines = [];
    private static int Steps(double value) => (int)Math.Round(value * 6);

    private bool CheckJoints(Dictionary<(int Role, double Size), Contacts> forms, bool repair)
    {
        var pending = new Dictionary<Joint, Cell>();
        var missing = new List<Joint>();
        foreach (var cell in _cells)
        {
            var half = cell.Size / 2;
            var left = Steps(cell.X - half);
            var right = Steps(cell.X + half);
            var top = Steps(cell.Y - half);
            var bottom = Steps(cell.Y + half);
            var width = Steps(Width);
            // A brick straddling x=0 has two copies. Its middle is continuous.
            if (left >= 0) Meet(new(true, left, top, bottom), cell);
            if (right <= width) Meet(new(true, right % width, top, bottom), cell);
            Meet(new(false, top, Math.Max(0, left), Math.Min(width, right)), cell);
            Meet(new(false, bottom % Steps(24), Math.Max(0, left), Math.Min(width, right)), cell);
        }

        if (pending.Count != 0) return false;
        if (missing.Count == 0) return true;
        if (!repair) return false;

        // Second plan: keep the motif order and add fine dividers only to
        // open joins. A divider on the cut needs a half on each copy.
        foreach (var joint in missing)
        {
            Line(joint.Vertical, joint.At / 6d, joint.From / 6d, joint.To / 6d);
            if (joint.At == 0) Line(joint.Vertical, joint.Vertical ? Width : 24, joint.From / 6d, joint.To / 6d);
        }
        return CheckJoints(forms, repair: false);

        void Meet(Joint joint, Cell cell)
        {
            foreach (var line in _lines)
            {
                if (joint.Vertical == line.Vertical && joint.At == line.At &&
                    joint.From >= line.From && joint.To <= line.To) return;
            }
            if (!pending.Remove(joint, out var other))
            {
                pending.Add(joint, cell);
                return;
            }

            var a = forms[(cell.Role, cell.Size)].Edge(joint.Vertical, cell.Mirror, cell.Turn);
            var b = forms[(other.Role, other.Size)].Edge(joint.Vertical, other.Mirror, other.Turn);
            if (cell.Role == other.Role && cell.Size == other.Size && a.SequenceEqual(b)) return;
            if (a.ContainsAnyExcept((byte)0) || b.ContainsAnyExcept((byte)0)) missing.Add(joint);
        }
    }

    private void Line(bool vertical, double at, double from, double to)
    {
        _lines.Add(new(vertical, Steps(at), Steps(from), Steps(to)));
        var half = _field is LetterBands ? 0.055 : 0.15;
        if (vertical) Rail(Math.Max(0, at - half), from, Math.Min(Width, at + half), to);
        else Rail(from, Math.Max(0, at - half), to, Math.Min(24, at + half));
    }
}
