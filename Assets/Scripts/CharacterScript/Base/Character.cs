using CharacterScript.Base;
using CharacterScript.Interface;
using CharacterScript.NPC;
using Cysharp.Threading.Tasks;
using Sirenix.OdinInspector;
using Spine.Unity;
using TMPro;
using UIScripts.SystemUI;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.EventSystems;
namespace CharacterScript.Base
{
    public abstract class Character : MonoBehaviour
    {
        public virtual void Init()
        {

        }
        protected virtual void Awake()
        {

        }
        protected virtual void Start()
        {

        }
        public virtual void DoUpdate()
        {

        }
        public virtual void DoFixedUpdate()
        {

        }
        protected virtual void OnEnable()
        {
            
        }
        protected virtual void OnDisable()
        {
           
        }

        protected virtual void OnMouseDown()
        {
           
           
           
        }
        public virtual float GetposX()
        {
            return transform.position.x;
        }

        public virtual float GetposY() { return transform.position.y; } 
     
        
    }
}

