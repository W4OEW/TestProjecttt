using UnityEngine;
using UnityEngine.UI;
using System.Collections.Generic;

public class Generatorscript : MonoBehaviour
{
    public int StartIndex; // Определяет местоположение первой зелёной плитки
    private Text ScoreText; // Переменная с ссылкой счёт
    private Vector2 StartPos; // Содержит местоположение первой зелёной плитки
    public GameObject[] Plates; // Содержит префабы 
    public Vector2[] Positions; // Содержит возможные начальные позиции
    List<GameObject> PlatesToDelete; // Определяет какие плитки необходимо удалить

    void Start()
    {
        ScoreText = GameObject.FindGameObjectWithTag("Counter").GetComponent<Text>(); // Ссылка на счёт
        PlatesToDelete = new List<GameObject>();
        PlatesToDelete.AddRange(GameObject.FindGameObjectsWithTag("RedPlate"));
        PlatesToDelete.AddRange(GameObject.FindGameObjectsWithTag("GreenPlate"));
        if (PlatesToDelete != null)
        {
            foreach (GameObject plate in PlatesToDelete) // Удаляет плитки
            {

                Destroy(plate);

            }
        }
    }

    private void OnMouseDown()
    {
        ScoreText.text = "Score: 0";
        Instantiate(Plates[2], new Vector2(-5, 0), Quaternion.identity);
        StartIndex = Random.Range(0, Positions.Length);
            StartPos = Positions[StartIndex];

                    Instantiate(Plates[0], StartPos, Quaternion.identity);

            for (int i = 0; i < Positions.Length;i++)
            {
                if (StartIndex != i)
                {
                    Instantiate(Plates[1], Positions[i], Quaternion.identity);
                
                }
            }
        Destroy(gameObject);
        
    } 
}
