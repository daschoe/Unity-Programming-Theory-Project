using System;

public class Cylinder : Shape
{
    private Cylinder() : base("cylinder", "blue")
    {
    }

    protected override void DisplayText()
    {
        DisplayedText = "Hi, I'm a " + ShapeName + " and I'm " + ShapeColor + ".\n I'm tall!";
        base.DisplayText();
    }
}
