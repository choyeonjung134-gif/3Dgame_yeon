using UnityEngine;

public class Lesson12 : MonoBehaviour
{
    [ContextMenu("복사")]
    void CopyPaste()
    {
        int a = 12 - 5;
        if (a < 1) a = 1;
        int b = 3 - 10;
        if (b < 1) b = 1;
        int c = 20 - 4;
        if (c < 1) c = 1;
        Debug.Log(a + " " + b + " " + c);
    }

    int GetDamage(int attack, int defense)
    {
        int damage = attack - defense;
        if (damage < 1) return 1;
        return damage;
    }

    [ContextMenu("함수")]
    void UseFunction()
    {
        int a = GetDamage(12, 5);
        int b = GetDamage(3, 10);
        int c = GetDamage(20, 4);
        Debug.Log(a + " " + b + " " + c);
    }


    void PrintHp(int hp)
    {
        Debug.Log("HP " + hp);
    }

    int GetHalf(int value)
    {
        return value / 2;
    }

    [ContextMenu("반환")]
    void ReturnTest()
    {
        PrintHp(GetHalf(50));
    }

    public int gold = 100;   // 필드

    int AddBonus(int amount)   // 매개변수 amount
    {
        int bonus = amount / 10;   // 지역 변수 bonus
        gold = gold + amount + bonus;
        return bonus;
    }

    [ContextMenu("변수의 종류")]
    void VariableKinds()
    {
        int a = AddBonus(200);
        int b = AddBonus(50);
        Debug.Log(gold + " " + a + " " + b);
    }

    int Square(int x) { return x * x; }
    void AddOne(int x) { x = x + 1; }
    void Fill(int[] arr) { arr[0] = 9; }

    [ContextMenu("예측 1")]
    void Predict1()
    {
        int a = 3;
        AddOne(a);
        Debug.Log(a);
        Debug.Log(Square(a) + Square(2));
        Debug.Log(Square(Square(2)));
        int[] nums = { 1, 2 };
        Fill(nums);
        Debug.Log(nums[0]);
    }

    float GetAverage(int[] values)
    {
        if (values.Length == 0) return 0;
        int sum = 0;
        foreach (int value in values)
        {
            sum += value;
        }
        return (float)sum / values.Length;
    }

    [ContextMenu("평균")]
    void ShowAverage()
    {
        int[] scores = { 90, 75 };
        Debug.Log(GetAverage(scores));
        Debug.Log(GetAverage(new int[0]));
    }

    [ContextMenu("흩어진 값")]
    void SeparateVariables()
    {
        string[] names = { "슬라임", "고블린" };
        int[] hps = { 30, 50 };
        int[] attacks = { 5, 8 };

        hps[1] -= 20;
        Debug.Log(names[1] + " " + hps[1] + " " + attacks[1]);
    }

    [ContextMenu("객체")]
    void MakeObjects()
    {
        Monster slime = new Monster();
        slime.name = "슬라임";
        slime.hp = 30;
        slime.attack = 5;
        Monster goblin = new Monster();
        goblin.name = "고블린";
        goblin.hp = 50;

        slime.hp -= 10;
        Debug.Log(slime.name + " " + slime.hp);
        Debug.Log(goblin.name + " " + goblin.hp + " " + goblin.attack);
    }

    [ContextMenu("메서드")]
    void UseMethods()
    {
        Monster slime = new Monster();
        slime.name = "슬라임";
        slime.hp = 30;
        Monster goblin = new Monster();
        goblin.hp = 50;

        slime.TakeDamage(45);
        goblin.TakeDamage(45);
        Debug.Log(slime.hp + " " + slime.IsDead());
        Debug.Log(goblin.hp + " " + goblin.IsDead());
    }


}
