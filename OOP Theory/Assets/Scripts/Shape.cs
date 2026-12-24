using System;
using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;

public class Shape : MonoBehaviour
{
    public string ShapeName {get; private set;}
    public string ShapeColor { get; private set;}
    
    public TextMeshPro speechBubble;
    private const float CharactersPerSecond = 10;
    protected string DisplayedText = "";
    private bool _isRunning = false;
    private bool _canvasGone = false;
    
    Camera _mCamera;
    protected Shape(string name, string color)
    {
        ShapeName = name;
        ShapeColor = color;
    }

    private void Awake()
    {
        _mCamera = Camera.main;
        speechBubble = gameObject.GetComponentInChildren<TextMeshPro>();
        speechBubble.text = "";
    }

    protected virtual void DisplayText()
    {
        if (!_isRunning)
        {
            StartCoroutine(TypeText(DisplayedText));
        }
    }


    private IEnumerator TypeText(string line)
    {
        _isRunning = true;
        string textBuffer = null;
        foreach (char c in line)
        {
            textBuffer += c;
            speechBubble.text = textBuffer;
            yield return new WaitForSeconds(1 / CharactersPerSecond);
        }
        yield return new WaitForSeconds(2);
        speechBubble.text = "";
        _isRunning = false;
    }

    void Update()
    {
        Mouse mouse = Mouse.current;
        if (mouse.leftButton.wasPressedThisFrame)
        {
            Vector3 mousePosition = mouse.position.ReadValue();
            Ray ray = _mCamera.ScreenPointToRay(mousePosition);
            if (Physics.Raycast(ray, out RaycastHit hit))
            {
                if (!_canvasGone)
                {
                    Component canvas = FindAnyObjectByType<Canvas>();
                    if (canvas == null)
                    {
                        _canvasGone = true;
                    }
                }
                if (gameObject.name == hit.collider.gameObject.name && _canvasGone)
                {
                    DisplayText();
                }
            }
        }
    }
}
