using System.Collections;
using UnityEngine;
using UnityEngine.Networking;
using UnityEngine.UI;

public class APIManager : MonoBehaviour
{
    public InputField ingredientInput;
    public Transform recipeListParent;
    public GameObject recipeItemPrefab;

    string url = "http://127.0.0.1:5000/get_recipes";

    public void GetRecipes()
    {
        StartCoroutine(SendIngredient());
    }

    IEnumerator SendIngredient()
    {
        string ingredient = ingredientInput.text;
        if (string.IsNullOrEmpty(ingredient)) yield break;

        string jsonData = "{\"ingredient\":\"" + ingredient + "\"}";
        UnityWebRequest req = new UnityWebRequest(url, "POST");
        byte[] bodyRaw = System.Text.Encoding.UTF8.GetBytes(jsonData);
        req.uploadHandler = new UploadHandlerRaw(bodyRaw);
        req.downloadHandler = new DownloadHandlerBuffer();
        req.SetRequestHeader("Content-Type", "application/json");

        yield return req.SendWebRequest();

        if (req.result == UnityWebRequest.Result.Success)
        {
            RecipeResponse response = JsonUtility.FromJson<RecipeResponse>(req.downloadHandler.text);
            foreach (Transform child in recipeListParent)
                Destroy(child.gameObject);

            foreach (string recipe in response.recipes)
            {
                GameObject item = Instantiate(recipeItemPrefab, recipeListParent);
                item.GetComponent<Text>().text = "🍴 " + recipe;
            }
        }
        else
        {
            Debug.Log("API Error: " + req.error);
        }
    }
}

[System.Serializable]
public class RecipeResponse
{
    public string[] recipes;
}
