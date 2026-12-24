public class Sphere : Shape
{
    private Sphere() : base("sphere", "yellow")
    {
    }

    protected override void DisplayText()
    {
        DisplayedText = "I'm shiny!\nI'm a " + ShapeName + " and I'm " + ShapeColor + ".";
        base.DisplayText();
    }
}
