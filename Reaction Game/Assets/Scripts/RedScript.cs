using UnityEngine;

public class RedScript : MonoBehaviour
{
    public GameObject Restart;

    private void OnMouseDown()
    {

        Instantiate(Restart, new Vector2(0, 1), Quaternion.identity); // Поражение
      
    }
}
