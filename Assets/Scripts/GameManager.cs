using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

[Serializable]
public class Ingredient
{
    public string name;
    // 在实际项目中可使用 Sprite 引用
}

[Serializable]
public class Order
{
    public List<Ingredient> ingredients = new List<Ingredient>();
    public float timeLimit = 10f; // seconds
}

public class GameManager : MonoBehaviour
{
    public Text orderText;
    public Image timerFill;
    public Text scoreText;

    private Order currentOrder;
    private float timer;
    private int score = 0;

    private List<Ingredient> allIngredients = new List<Ingredient>();

    void Start()
    {
        // 初始化示例配料
        allIngredients.Add(new Ingredient() { name = "Bun Top" });
        allIngredients.Add(new Ingredient() { name = "Patty" });
        allIngredients.Add(new Ingredient() { name = "Lettuce" });
        allIngredients.Add(new Ingredient() { name = "Tomato" });
        allIngredients.Add(new Ingredient() { name = "Cheese" });
        allIngredients.Add(new Ingredient() { name = "Sauce" });

        NextOrder();
        UpdateScoreUI();
    }

    void Update()
    {
        if (currentOrder != null)
        {
            timer -= Time.deltaTime;
            if (timerFill != null)
            {
                timerFill.fillAmount = Mathf.Clamp01(timer / currentOrder.timeLimit);
            }
            if (timer <= 0f)
            {
                FailOrder();
            }
        }
    }

    void NextOrder()
    {
        currentOrder = GenerateRandomOrder();
        timer = currentOrder.timeLimit;
        if (orderText != null)
        {
            orderText.text = OrderToString(currentOrder);
        }
    }

    Order GenerateRandomOrder()
    {
        Order o = new Order();
        int count = UnityEngine.Random.Range(2, 5);
        for (int i = 0; i < count; i++)
        {
            int idx = UnityEngine.Random.Range(0, allIngredients.Count);
            o.ingredients.Add(allIngredients[idx]);
        }
        o.timeLimit = UnityEngine.Random.Range(8f, 16f);
        return o;
    }

    string OrderToString(Order o)
    {
        string s = "Order:\n";
        foreach (var ing in o.ingredients)
        {
            s += "- " + ing.name + "\n";
        }
        return s;
    }

    public void OnServeButton()
    {
        // 这里演示判定逻辑：简化为随机成功或失败
        bool success = UnityEngine.Random.value > 0.3f;
        if (success)
        {
            CompleteOrder();
        }
        else
        {
            FailOrder();
        }
    }

    void CompleteOrder()
    {
        score += 10;
        UpdateScoreUI();
        // 播放完成音效（需将 AudioSource 与音效绑定在场景中）
        NextOrder();
    }

    void FailOrder()
    {
        score = Mathf.Max(0, score - 5);
        UpdateScoreUI();
        NextOrder();
    }

    void UpdateScoreUI()
    {
        if (scoreText != null)
            scoreText.text = "Score: " + score;
    }
}
