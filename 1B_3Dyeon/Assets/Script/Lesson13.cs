using UnityEngine;

public class Lesson13 : MonoBehaviour
{
    [ContextMenu("상속")]
    void UseChild()
    {
        RangedEnemy archer = new RangedEnemy();
        archer.name = "궁수";
        archer.hp = 20;
        archer.range = 8;
        archer.TakeDamage(5);
        archer.Shoot();
    }

}
