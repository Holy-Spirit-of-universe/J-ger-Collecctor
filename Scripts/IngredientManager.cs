using Godot;
using System.Collections.Generic;

public partial class IngredientManager : Node
{
    public static IngredientManager Instance { get; private set; }

    private HashSet<Ingredient.IngredientType> _collected = new();
    private bool _allCollectedShown = false;

    private Control _hintWindow;

    public override void _Ready()
    {
        Instance = this;
        _hintWindow = GetTree().Root.FindChild("AllIngredientsHint", true, false) as Control;
        if (_hintWindow != null)
            _hintWindow.Visible = false;
    }

    public void Collect(Ingredient.IngredientType type)
    {
        if (_collected.Contains(type)) return;

        _collected.Add(type);
        GD.Print($"Собран ингредиент: {type}. Всего: {_collected.Count}/3");

        if (_collected.Count >= 3 && !_allCollectedShown)
        {
            _allCollectedShown = true;
            ShowAllCollectedHint();
        }
    }

    public bool HasAllIngredients()
    {
        return _collected.Count >= 3;
    }

    private void ShowAllCollectedHint()
    {
        if (_hintWindow != null)
        {
            _hintWindow.Visible = true;

            // Скрыть через 5 секунд
            var timer = GetTree().CreateTimer(5.0);
            timer.Timeout += () =>
            {
                if (_hintWindow != null)
                    _hintWindow.Visible = false;
            };
        }
        else
        {
            GD.Print("Все ингредиенты собраны! Подойдите к котлу и нажмите E.");
        }
    }
}