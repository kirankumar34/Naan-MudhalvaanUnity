using UnityEngine;
using UnityEngine.UI;
using System.Collections.Generic;

public class RecipeUI : MonoBehaviour
{
    [Header("UI References")]
    public Transform recipeListParent;      // ScrollView Content
    public GameObject recipeItemPrefab;     // Prefab for recipe item
    public Text infoText;                   // Info label (optional)

    private List<GameObject> currentItems = new List<GameObject>();

    public void ClearRecipes()
    {
        foreach (GameObject obj in currentItems)
        {
            Destroy(obj);
        }
        currentItems.Clear();

        if (infoText != null)
            infoText.text = "Enter an ingredient to get recipes!";
    }

    public void DisplayRecipes(string[] recipes)
    {
        ClearRecipes();

        if (recipes == null || recipes.Length == 0)
        {
            if (infoText != null)
                infoText.text = "No recipes found.";
            return;
        }

        foreach (string recipe in recipes)
        {
            GameObject newItem = Instantiate(recipeItemPrefab, recipeListParent);
            Text recipeText = newItem.GetComponent<Text>();
            recipeText.text = "🍳 " + recipe;
            currentItems.Add(newItem);
        }

        if (infoText != null)
            infoText.text = "Showing " + recipes.Length + " recipes.";
    }
}
