using UnityEngine;
using System.Collections.Generic;
using System.Collections;
using UnityEngine.UI;

public class GameScript : MonoBehaviour
{
    public List<Vector2> Positions; // Содержит возможные позиции
    public GameObject[] Plates; // Содержит префабы
    public float Scale = 8; // Содержит размер плиток
    private GameObject SpawnObject; // Содержит последнюю созданную плитку
    private int RandomIndex; // Определяет местоположение зелёной плитки
    private Text ScoreText; // Содержит обьект счёта
    private int Score = 0; // Содержит счёт
    private float Time = 0.04f; // Содержит время таймера
    private int TimeScore = 0; // Содержит время таймера

    void Start()
    {

        Plates[2] = GameObject.FindGameObjectWithTag("Timer"); // Ссылка на таймер
        ScoreText = GameObject.FindGameObjectWithTag("Counter").GetComponent<Text>(); // Ссылка на счёт
        StartCoroutine(TimerCoroutine());

    }



    private void OnMouseDown()
    {
        TimeScore = 0; // Сбрасывает таймер
        Score++;
        ScoreText.text = "Score: " + Score;
        Dificulty(); 
        Plates[2].transform.localScale = new Vector2(Plates[2].transform.localScale.x, 1); // Сбрасывает таймер
        GameObject[] RedPlates = GameObject.FindGameObjectsWithTag("RedPlate");
        foreach (GameObject RedPlate in RedPlates)
        {
            Destroy(RedPlate);
        }
        RandomIndex = Random.Range(0, Positions.Count);
        transform.position = Positions[RandomIndex];
        for (int i = 0; i < Positions.Count; i++)
        {

            if (RandomIndex != i)
            {
                SpawnObject = Instantiate(Plates[1], Positions[i], Quaternion.identity);
                SpawnObject.transform.localScale = new Vector2(Scale, Scale);
            }

        }

    }

    private void Dificulty() // Изменяет сложность игры взависимости от счёта
    {
        switch (Score)
        {
            case 2:
                Time = 0.035f;
                    break;
        case 5:
                Time = 0.03f;
            Scale = 7;
            transform.localScale = new Vector2(Scale, Scale);
            Positions[0] = new Vector2(3, 2);
            Positions[1] = new Vector2(0, 2);
            Positions[2] = new Vector2(-3, 2);
            Positions[3] = new Vector2(3, -2);
            Positions.Add(new Vector2(0, -2));
            Positions.Add(new Vector2(-3, -2));
                break;
            case 7:
                Time = 0.025f;
                    break;
            case 10:
                Time = 0.022f;
                    break;
            case 12:
                Time = 0.02f;
                      break;

            case 15:
                
                Time = 0.018f;
            Scale = 6;
            transform.localScale = new Vector2(Scale, Scale);
            Positions[0] = new Vector2(3, 2.5f);
            Positions[1] = new Vector2(0, 2.5f);
            Positions[2] = new Vector2(-3, 2.5f);
            Positions[3] = new Vector2(3, 0);
            Positions[4] = new Vector2(-3, 0);
            Positions[5] = new Vector2(0, 0);
            Positions.Add(new Vector2(0, -2.5f));
            Positions.Add(new Vector2(3, -2.5f));
            Positions.Add(new Vector2(-3, -2.5f));
                break;
            case 20:
                Time = 0.016f;
                break;
            case 30:
                Time = 0.014f;
                break;
            case 40:
                Time = 0.012f;
                    break;
            case 50:
                Time = 0.009f;
                    break;
        }
    }

    private IEnumerator TimerCoroutine() // Таймер
    {
        while(true) 
            {
                yield return new WaitForSeconds(Time);
            Plates[2].transform.localScale = new Vector2(Plates[2].transform.localScale.x , Plates[2].transform.localScale.y - 0.0200f);
            TimeScore++;
            }
    }
    void Update()
    {
        if(TimeScore >= 50)
        {

            Instantiate(Plates[3], new Vector2(0, 1), Quaternion.identity); // Поражение

        }


    }
}
