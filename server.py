from flask import Flask, request, jsonify
import json

app = Flask(__name__)

# Load recipe data
with open("recipes.json") as f:
    recipes = json.load(f)

@app.route('/get_recipes', methods=['POST'])
def get_recipes():
    data = request.get_json()
    ingredient = data.get("ingredient", "").lower()

    if ingredient in recipes:
        return jsonify({"recipes": recipes[ingredient]})
    else:
        return jsonify({"recipes": ["No recipes found. Try another ingredient."]})

if __name__ == "__main__":
    app.run(host="0.0.0.0", port=5000)