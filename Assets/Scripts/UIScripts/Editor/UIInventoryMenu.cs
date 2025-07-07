using UnityEngine;
using UnityEditor;
using UIScripts.UIWindow;

public class UIInventoryMenu
{
    [MenuItem("GameObject/UIScript/UIInventory", false, 11)]
    public static void CreateUIInventory(MenuCommand menuCommand)
    {
       
        GameObject go = new GameObject("UIInventory");
        go.AddComponent<UIInventory>();        
        GameObject parent = menuCommand.context as GameObject;
        if (parent != null)
        {
            GameObjectUtility.SetParentAndAlign(go, parent);
        }
        else
        {
            Canvas canvas = GameObject.FindObjectOfType<Canvas>();
            if (canvas != null)
                go.transform.SetParent(canvas.transform, false);
        }

        
        Selection.activeObject = go;
        Undo.RegisterCreatedObjectUndo(go, "Create UIInventory");
    }
}
