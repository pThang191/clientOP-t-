using Cysharp.Threading.Tasks;
using DG.Tweening;
using System;
using System.Collections.Generic;
using System.Linq;
using Sirenix.OdinInspector;
using UnityEngine;
using UnityEngine.AddressableAssets;
using UnityEngine.ResourceManagement.AsyncOperations;
using UnityEngine.SceneManagement;
using UIScripts.SystemUI;
using CharacterScript.Player;
using CharacterScript.Enemy;
using CharacterScript.NPC;
using Data;
using CharacterScript.Base;
using UIScripts.UIOverlay;


public partial class GameController : MonoBehaviour
{
    public static GameController Instance;
    #region
    [Header("Controller")]
    public CharacterPlayer _mainCharacter;  
    [SerializeField] GameObject _MainDataGame;
    public LoadData loadData;
    public Canvas _CanvasTextPopUp;
    public RectTransform _rectTransformcanvas;
    private PoolingContronller _poolingContronller=>PoolingContronller.Instance;
    private PrefabManager _prefabManager=>PrefabManager.Instance;
    private GameData _gameData=>GameData.Instance;
    private GameEvent _gameEvent=>GameEvent.Instance;

    private UIManager _uiManager=>UIManager.Instance;
    [SerializeField] private AsyncOperationHandle<GameObject>? handleMapCurrent = null;
    #endregion
    #region
    [Header("Map")]
    [ShowInInspector, ReadOnly]public int _idMap;
    [ShowInInspector, ReadOnly] private GameObject _mapCurrent;
    [ShowInInspector] public GameObject _mainUI;
    [ShowInInspector, ReadOnly] public ReadDataBox _dataBox;
    [ShowInInspector, ReadOnly] public ReadBoxMap2 _boxMap2;
    #endregion
    #region
    [Header("Data")]
    [ShowInInspector, ReadOnly] public List<CharacterPlayer> _characterPlayers;
    [ShowInInspector, ReadOnly] public List<EnemyCharacter> _enemyCharacters;
    [ShowInInspector, ReadOnly] public List<NpcCharacter> _npcCharacters;
    [ShowInInspector, ReadOnly] public List<NpcCharacter> _listItemMap;
    [ShowInInspector, ReadOnly] public List<BoxLeaveMap> _listBox;
    #endregion
    private void Awake()
    {
        if (Instance == null)
            Instance = this;
        else
            Destroy(gameObject);

    }

    public static bool HasInstance => Instance != null;
    #region DisConncet
    public void ActiveDisConncet()
    {
        MainThreadDispatcher.Enqueue(() =>
        {
            GameServer.gI().Shutdown();
            SceneManager.LoadScene(2);
            Time.timeScale = 1;
            DOTween.timeScale = 1;

        });

    }
    #endregion
    public void DoFixedUpdate()
    {

    }

    public void DoUpdate()
    {
        try
        {
            if (_mainCharacter != null)
            {
                _mainCharacter.DoUpdate();
            }
            foreach (CharacterPlayer player in _characterPlayers)
            {
                player.DoUpdate();
            }
        }
        catch (Exception ex)
        {
            string errorDetail = $"Exception: {ex.GetType().Name}\nMessage: {ex.Message}\nStackTrace:\n{ex.StackTrace}";
            MainLog.LogError($"Xảy ra lỗi:", errorDetail, ReadColor.PastelGreen);
        }
       

    }
    #region Start
    private async void Start()
    {
        try
        {
            Time.timeScale = 1;
            QualitySettings.vSyncCount = 0;
            Application.targetFrameRate = 60;
            Screen.sleepTimeout = SleepTimeout.NeverSleep;
            Screen.SetResolution(1280, 720, fullscreenMode: FullScreenMode.Windowed);
            if (GameData.HasInstance)
            {
                Instantiate(_mainUI);
            }
            await UIDelaySystem.WaitUntil(() => _uiManager.Get<UILoading>(WindowType.UI_Loading) != null, this);
            _uiManager.Get<UILoading>(WindowType.UI_Loading).OpenMe();
            _boxMap2.Init();
            LoadData.Initialize();
            Physics2D.IgnoreLayerCollision(7, 7);
            Physics2D.IgnoreLayerCollision(6, 10);
            //Physics2D.IgnoreLayerCollision(6, 9);
            //Physics2D.IgnoreLayerCollision(6, 10);
            //Physics2D.IgnoreLayerCollision(8, 10);
            _gameEvent.Subscribe<CharData>(ListEventGame.Game_PlayerJoinMap.ToString(), PlayerJoinMap);
            _gameEvent.Subscribe<int>(ListEventGame.Game_PlayerLeaveMap.ToString(), PlayerLeaveMap);
            _gameEvent.Subscribe<MobData>(ListEventGame.Game_LoadEnemy.ToString(), LoadEnemy);
            _gameEvent.Subscribe<NpcData>(ListEventGame.Game_LoadNPC.ToString(), LoadNpc);
            _gameEvent.Subscribe<Waypoint>(ListEventGame.Game_LoadBox.ToString(), LoadBox);
            _gameEvent.Subscribe(ListEventGame.Game_LoadMap.ToString(), LoadDaTaMap);
            _gameEvent.Subscribe<Character>(ListEventGame.Game_SelectTarget.ToString(),TargetController.Instance.TarGetNow);
            await UIDelaySystem.WaitUntil(() => _boxMap2.iscomplete, this);         
            foreach (var data in GameData.Instance._CharacterInMap)
            {
                PlayerJoinMap(data);
            }
            LoadDaTaMap();
           
        }
        catch (Exception ex)
        {
            MainLog.LogError($"Khởi động Gamecontroller thất bại", ex.Message, ReadColor.Coral);
        }

    }
    #endregion
    #region Load Data
    
    #endregion LoadBox
    private void LoadBox(Waypoint waypoint)
    {
        try
        {
            GameObject newo = new GameObject();
            switch (waypoint._type)
            {
                case 0:
                    newo = PoolingContronller.Instance.Spawn(PrefabManager.Instance.GetPrefab(KeyPrefab.BoxMiddle.ToString()), new Vector2(waypoint._x, waypoint._y));

                    break;
                case 1:
                    newo = PoolingContronller.Instance.Spawn(PrefabManager.Instance.GetPrefab(KeyPrefab.BoxLeft.ToString()), new Vector2(waypoint._x, waypoint._y));

                    break;
                case 2:
                    newo = PoolingContronller.Instance.Spawn(PrefabManager.Instance.GetPrefab(KeyPrefab.BoxRight.ToString()), new Vector2(waypoint._x, waypoint._y));

                    break;
            }
            BoxLeaveMap character = newo.GetComponent<BoxLeaveMap>();         
            character.Onload(waypoint._name, waypoint._type);
            _listBox.Add(character);
        }
        catch(Exception ex)
        {
            string errorDetail = $"Exception: {ex.GetType().Name}\nMessage: {ex.Message}\nStackTrace:\n{ex.StackTrace}";
            MainLog.LogError($"Tạo box không thành công{waypoint._name}", errorDetail, ReadColor.PastelGreen);
        }
    }
    #region LoadMap
    private async void LoadDaTaMap()
    {
       
       
        try
        {
            if (_mapCurrent != null)
            {
                if (handleMapCurrent.HasValue)
                {
                    Addressables.Release(handleMapCurrent.Value);
                    handleMapCurrent = null;
                }
                Destroy(_mapCurrent); _mapCurrent = null; }
            _idMap = GameData.Instance._titleMapData._mapID;
            handleMapCurrent = Addressables.LoadAssetAsync<GameObject>($"Map{_idMap}");
            var sprite = await handleMapCurrent.Value;
            GameObject map = Instantiate(sprite, _MainDataGame.transform);
            _mapCurrent = map;
            if (_mapCurrent != null)
            {
                LoadMainPlayer();
               //_dataBox.ReadDataBoxHere();
                _boxMap2.LoadData();
               
            }
            await UIDelaySystem.WaitUntil(() => CameraFollow.Instance.transform.position == CameraFollow.Instance.transformTarget, this);

            _uiManager.Get<UILoading>(WindowType.UI_Loading).CloseMe();
        }
        catch (Exception ex)
        {
            string errorDetail = $"Exception: {ex.GetType().Name}\nMessage: {ex.Message}\nStackTrace:\n{ex.StackTrace}";
            MainLog.LogError($"Tạo Map không thành công Map:{_idMap}", errorDetail, ReadColor.PastelGreen);
        }
    }
    #endregion
    #region LoadMainPlayer
    private void LoadMainPlayer()
    {
        try
        {
            if (_mainCharacter == null)
            {
                GameObject newo = Instantiate(_prefabManager.GetPrefab(KeyPrefab.Player.ToString()));              
                _mainCharacter = newo.GetComponentInChildren<CharacterPlayer>();              
            }
            _mainCharacter.transform.SetParent(_MainDataGame.transform, false);
            _mainCharacter._CharData = GameData.Instance._DataMain;
            _mainCharacter._isMain = true;
            _mainCharacter._Movment.rb.gravityScale = 0;
            _mainCharacter.Init();
            _mainCharacter.SetBoxMain(false);
            _mainCharacter.gameObject.SetActive(true);
            _mainCharacter.transform.position = new Vector2(GameData.Instance._DataMain._x, GameData.Instance._DataMain._y);         
        }
        catch (Exception ex)
        {
            string errorDetail = $"Exception: {ex.GetType().Name}\nMessage: {ex.Message}\nStackTrace:\n{ex.StackTrace}";
            MainLog.LogError($"Load PlayerMain Thất bại", $"\n{errorDetail}", ReadColor.Silver);
        }


    }
    #endregion
    #region LoadItem
    private void LoadItem(ItemMapData itemMapData)
    {
        try
        {

        }
        catch (Exception ex)
        {
            string errorDetail = $"Exception: {ex.GetType().Name}\nMessage: {ex.Message}\nStackTrace:\n{ex.StackTrace}";
            MainLog.LogError($"Load Item Thất bại", $"\n{errorDetail}", ReadColor.Silver);
        }
    }
    #endregion
    #region LoadNPC
    private void LoadNpc(NpcData npcData)
    {
        try
        {
            GameObject newo = _poolingContronller.Spawn(_prefabManager.GetPrefab(KeyPrefab.NPC.ToString()), Vector2.zero);
            NpcCharacter character = newo.GetComponent<NpcCharacter>();
            character._npcData = npcData;
            character.Init();
            _npcCharacters.Add(character);
        }
        catch (Exception ex)
        {
            string errorDetail = $"Exception: {ex.GetType().Name}\nMessage: {ex.Message}\nStackTrace:\n{ex.StackTrace}";
            MainLog.LogError($"Load NPC Thất bại", $"\n{errorDetail}", ReadColor.Silver);
        }
    }
    #endregion
    #region LoadEnemy
    private void LoadEnemy(MobData mobData)
    {
        try
        {
            GameObject newo = _poolingContronller.Spawn(_prefabManager.GetPrefab(KeyPrefab.Enemy.ToString()), Vector2.zero);
            EnemyCharacter character = newo.GetComponent<EnemyCharacter>();
            character._enemyData = mobData;
            character.Init();
            _enemyCharacters.Add(character);
        }
        catch (Exception ex)
        {
            string errorDetail = $"Exception: {ex.GetType().Name}\nMessage: {ex.Message}\nStackTrace:\n{ex.StackTrace}";
            MainLog.LogError($"Load Enemy Thất bại", $"\n{errorDetail}", ReadColor.Silver);
        }

    }
    #endregion
    #region PlayerJoinMap
    private void PlayerJoinMap(CharData charData)
    {
        try
        {
            GameObject newo = _poolingContronller.Spawn(_prefabManager.GetPrefab(KeyPrefab.Player.ToString()), Vector2.zero);
            CharacterPlayer player = newo.GetComponent<CharacterPlayer>();
            player._CharData = charData;
            player.Init();
            player._Movment.rb.bodyType = RigidbodyType2D.Static;
            player.SetBoxActive(true);
            player._Animation.ChangeSorting(-1);
            newo.transform.position = new Vector2(charData._x, charData._y);
            _characterPlayers.Add(player);
        }
        catch (Exception ex)
        {
            string errorDetail = $"Exception: {ex.GetType().Name}\nMessage: {ex.Message}\nStackTrace:\n{ex.StackTrace}";
            MainLog.LogError($"Xảy ra lỗi khi Player {charData._namePlayer} vào map", $"\n{errorDetail}", ReadColor.Silver);

        }

    }
    #endregion
    #region PlayerLeaveMap
    private void PlayerLeaveMap(int id)
    {
        try
        {
            CharacterPlayer characterPlayer = _characterPlayers.FirstOrDefault(x => x._CharData._playerId == id);
            if (characterPlayer != null)
            {
                characterPlayer.LeaveMap();
            }
        }
        catch (Exception ex)
        {
            string errorDetail = $"Exception: {ex.GetType().Name}\nMessage: {ex.Message}\nStackTrace:\n{ex.StackTrace}";
            MainLog.LogError($"Xảy ra lỗi khi Playerid {id} Rời map", $"\n{errorDetail}", ReadColor.Silver);

        }

    }
    #endregion

    #region Clean Map
    public void CleanMap()
    {
        TargetController.Instance.TarGetNow(null);
        foreach (var data in _characterPlayers)
        {
            _poolingContronller.Despawn(data.gameObject);
        }
        foreach (var data in _enemyCharacters)
        {
            data.DestroyEvent();
            _poolingContronller.Despawn(data.gameObject);
        }
        foreach (var data in _npcCharacters)
        {
            _poolingContronller.Despawn(data.gameObject);
        }
        foreach (var data in _listBox)
        {
            _poolingContronller.Despawn(data.gameObject);
        }
        Destroy(_mapCurrent);
        _mapCurrent = null;
        try
        {
            _gameData._CharacterInMap.Clear();
            _gameData._mobDatas.Clear();
            _gameData._npcDatas.Clear();
            _characterPlayers.Clear();
            _enemyCharacters.Clear();
            _npcCharacters.Clear();
            _listBox.Clear();
            _gameData._titleMapData._lstWayPoint.Clear();
        }
        catch { }
        //_dataBox.RemoveBox();
    }
    #endregion
    public CharacterPlayer FindPlayerInMap(int playerId)
    {
        return (_mainCharacter != null && _gameData._DataMain._playerId == playerId) ? _mainCharacter : _characterPlayers.FirstOrDefault(x => x._CharData._playerId == playerId);
    }
    private void OnDestroy()
    {
        _gameEvent.Unsubscribe<CharData>(ListEventGame.Game_PlayerJoinMap.ToString(), PlayerJoinMap);
        _gameEvent.Unsubscribe<int>(ListEventGame.Game_PlayerLeaveMap.ToString(), PlayerLeaveMap);
        _gameEvent.Unsubscribe<MobData>(ListEventGame.Game_LoadEnemy.ToString(), LoadEnemy);
        _gameEvent.Unsubscribe<NpcData>(ListEventGame.Game_LoadNPC.ToString(), LoadNpc);
        _gameEvent.Unsubscribe<Waypoint>(ListEventGame.Game_LoadBox.ToString(), LoadBox);
        _gameEvent.Unsubscribe(ListEventGame.Game_LoadMap.ToString(), LoadDaTaMap);
    }
}