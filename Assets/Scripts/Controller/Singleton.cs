using UIScripts.SystemUI;
using UnityEngine;

public abstract class Singleton<T> : MonoBehaviour where T : MonoBehaviour {
    private static T instance;

   
    public static T Instance {
        get {
            if(instance == null) {
                instance = FindObjectOfType<T>();
                if(instance == null) {
                   
                }
            }
            return instance;
        }
    }

    public static bool HasInstance => instance != null;

    public void Preload() { }

    protected virtual void Awake() {
        if(instance == null) {
            instance = this as T;          
            OnAwake();
        } else if(instance != this) {
            MainLog.LogError("[SINGLETON]",$" There is more than one instance of class {0} in the scene!::{typeof(T)}",ReadColor.Red );
            Destroy(this.gameObject);
            return;
        }
    }

    protected virtual void OnAwake() {
    }

    protected virtual void OnDestroy() {
        instance = null;
    }
}

public class SingletonSO<T> : ScriptableObject where T : ScriptableObject {
    private static T instance;

    public static T Instance {
        get {
            if(instance == null) {
                instance = Resources.Load<T>(typeof(T).ToString());
                if(instance == null) {
                    MainLog.LogError("[SINGLETON]", $" The asset {{0}} could not be found in resource folder!!::{typeof(T)}", ReadColor.Red);
                }
            }
            return instance;
        }
    }

    public static bool HasInstance => instance != null;

    protected virtual void OnEnable() {
        this.hideFlags |= HideFlags.DontUnloadUnusedAsset;
    }

    protected virtual void OnDestroy() {
        instance = null;
    }
}