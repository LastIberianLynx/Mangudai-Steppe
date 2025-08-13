using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using CodeMonkey;
using CodeMonkey.Utils;
public abstract class Collectible : MonoBehaviour
{

    private void OnTriggerEnter2D(Collider2D collision)
    {
        //SnakeManager snake = collision.GetComponent<SnakeManager>();
        //FindObjectsOfType
        //FindObjectOfType

        SnakeUnit unit = collision.GetComponent<SnakeUnit>();

        if (!unit)
            return;
        //Destroy(unit.gameObject);
        GameObject temp = unit.manager.CreateUnit(unit.manager.bodyParts[1], unit.manager.snakeBody[0].transform.position, false);
        unit.manager.snakeBody.Add(temp);

        //FunctionPeriodic.Create(() =>
        //{
        //    CMDebug.TextPopup("nom nom", temp.transform.position, 3);
        //}, 3); //check unity code monkey snake tut

        //if (snake != null)
        //{
        //    OnCollected(snake); //this wont work we need a C# script in snakebody[0]
        Destroy(gameObject);
        //}
    }

    // This is the method each collectible type will customize
    protected abstract void OnCollected(SnakeManager snake);
}
