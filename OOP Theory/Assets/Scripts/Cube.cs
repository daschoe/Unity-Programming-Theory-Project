public class Cube : Shape
{
    private Cube() : base("cube", "red")
    {
    }

    protected override void DisplayText()
    {
        DisplayedText = "Hello, I'm a " + ShapeName + " and I'm " + ShapeColor + ".";
        base.DisplayText();
    }
    
}
