using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Food : Collectible
{
    protected override void OnCollected(SnakeManager snake)
    {
        Debug.Log("Food collected!");
        snake.OnFoodCollected(); // Or snake.OnFoodCollected(), depending on what you want
    }
}
