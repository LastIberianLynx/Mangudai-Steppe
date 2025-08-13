using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using CodeMonkey;
using CodeMonkey.Utils;

public class ArrowsBundle : MonoBehaviour
{
    [SerializeField] private int ammoAmount = 6;          // How much ammo this bundle gives
    [SerializeField] private float popupTime = 2f;        // How long the text stays
    [SerializeField] private float popupScale = 0.25f;    // Visual scale

    private void OnTriggerEnter2D(Collider2D collision)
    {
        SnakeUnit unit = collision.GetComponent<SnakeUnit>();
        if (!unit) return;

        // Give ammo
        unit.manager.Ammo += ammoAmount;

        // Create a small, crisp world-space text
        Vector3 startPos = unit.transform.position + Vector3.up * 0.5f;

        TextMesh textMesh = UtilsClass.CreateWorldText(
            $"+{ammoAmount} Ammo",
            null,
            startPos,
            fontSize: 30,            // keep high for crispness
            color: Color.yellow,
            TextAnchor.LowerLeft,
            TextAlignment.Left,
            UtilsClass.sortingOrderDefault
        );

        // Scale down to appear small
        textMesh.transform.localScale = Vector3.one * popupScale;

        // Destroy text after popupTime seconds
        Destroy(textMesh.gameObject, popupTime);

        // Destroy the bundle object
        Destroy(gameObject);
    }
}
