using UnityEngine;
using UnityEngine.UI;

public class SetSize : MonoBehaviour
{
    public GridLayoutGroup gridLayoutGroup;
    public int Scalex;
    public int Scaley;
    void Start()
    {
        gridLayoutGroup.cellSize = new Vector2(Screen.width / Scalex, Screen.height / Scaley);
    }
    

}
