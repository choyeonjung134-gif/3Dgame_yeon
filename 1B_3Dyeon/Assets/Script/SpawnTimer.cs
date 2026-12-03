using UnityEngine;

public class SpawnTimer : MonoBehaviour
{
    public float interval = 2f;
    float timer = 0f;
    int count = 0;
    void Update()
    {
        timer += Time.deltaTime; //1초에 60번 반복
        if (timer >= interval)
        {
            timer -= interval; //2초를 초과하면 0으로 리셋
            count++;
            Debug.Log("스폰 " + count); //2를 넘어 리셋되면 1 더하기
        }
    }
}
