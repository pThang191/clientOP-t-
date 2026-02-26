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
using UnityEditor;

public partial class GameController : MonoBehaviour
{
    public static GameController Instance;
    #region
    [Header("Controller")]

    /// <summary>
    /// Người chơi chính trong bản đồ.
    /// </summary>
    public CharacterPlayer _mainCharacter;

    /// <summary>
    /// GameObject chứa dữ liệu chính của game (thường là hệ thống quản lý toàn cục).
    /// </summary>
   public GameObject _MainDataGame;

    /// <summary>
    /// Script xử lý load dữ liệu bản đồ, NPC, đạn, enemy...
    /// </summary>
    public LoadData loadData;

    /// <summary>
    /// Canvas chứa hiệu ứng popup chữ (như sát thương, hồi máu...).
    /// </summary>
    public Canvas _CanvasTextPopUp;

    /// <summary>
    /// RectTransform của canvas text popup, dùng để định vị hiển thị popup.
    /// </summary>
    public RectTransform _rectTransformcanvas;

    /// <summary>
    /// Quản lý pool hiệu ứng, đạn, text popup... để tối ưu hiệu năng.
    /// </summary>
    private PoolingContronller _poolingContronller => PoolingContronller.Instance;

    /// <summary>
    /// Quản lý prefab trong game, dùng để spawn các đối tượng từ key.
    /// </summary>
    private PrefabManager _prefabManager => PrefabManager.Instance;

    /// <summary>
    /// Chứa dữ liệu chính của game (inventory, player, enemy...).
    /// </summary>
    private GameData _gameData => GameData.Instance;

    /// <summary>
    /// Quản lý và phát các sự kiện game như enemy chết, player hồi máu...
    /// </summary>
    private GameEvent _gameEvent => GameEvent.Instance;

    /// <summary>
    /// Quản lý các UI đang mở và thao tác UI chung.
    /// </summary>
    private UIManager _uiManager => UIManager.Instance;

    private CameraFollow _cameraFollow=>CameraFollow.Instance;

    /// <summary>
    /// Handle bất đồng bộ cho bản đồ hiện tại, dùng để quản lý việc load bằng Addressables.
    /// </summary>
    [SerializeField] private AsyncOperationHandle<GameObject>? handleMapCurrent = null;

    #endregion

    #region
    [Header("Map")]

    /// <summary>
    /// ID của bản đồ hiện tại đang được load và hiển thị.
    /// </summary>
    [ShowInInspector, ReadOnly]
    public int _idMap;

    /// <summary>
    /// GameObject đại diện cho bản đồ hiện tại trong scene (được load từ Addressables).
    /// </summary>
    [ShowInInspector, ReadOnly]
    private GameObject _mapCurrent;

    /// <summary>
    /// GameObject chứa UI chính trong game (HUD, thanh máu, kỹ năng...).
    /// </summary>
    [ShowInInspector]
    public GameObject _mainUI;

    /// <summary>
    /// Dữ liệu box định nghĩa các vùng tương tác hoặc khu vực trong bản đồ, dùng để đọc và xử lý các box (như zone quái, trigger...).
    /// </summary>
    [ShowInInspector, ReadOnly]
    public ReadDataBox _dataBox;

    /// <summary>
    /// Dữ liệu bản đồ nền thứ 2 (hoặc các box phụ khác), dùng để hỗ trợ hiển thị hoặc tương tác phụ trên bản đồ.
    /// </summary>
    [ShowInInspector, ReadOnly]
    public ReadBoxMap2 _boxMap2;

    #endregion

    #region
    [Header("Data")]

    /// <summary>
    /// Danh sách tất cả người chơi (CharacterPlayer) đang có mặt trên bản đồ hiện tại.
    /// </summary>
    [ShowInInspector, ReadOnly]
    public List<CharacterPlayer> _characterPlayers;

    /// <summary>
    /// Danh sách tất cả quái vật (EnemyCharacter) đang có mặt trên bản đồ hiện tại.
    /// </summary>
    [ShowInInspector, ReadOnly]
    public List<EnemyCharacter> _enemyCharacters;

    /// <summary>
    /// Danh sách tất cả NPC (NpcCharacter) đang có mặt trên bản đồ hiện tại.
    /// </summary>
    [ShowInInspector, ReadOnly]
    public List<NpcCharacter> _npcCharacters;

    /// <summary>
    /// Danh sách các NPC hoặc vật phẩm đặc biệt được đặt trên bản đồ (ví dụ: shop, vật phẩm tương tác...).
    /// </summary>
    [ShowInInspector, ReadOnly]
    public List<NpcCharacter> _listItemMap;

    /// <summary>
    /// Danh sách các box cho phép người chơi rời khỏi bản đồ hiện tại (chuyển sang bản đồ khác).
    /// </summary>
    [ShowInInspector, ReadOnly]
    public List<BoxLeaveMap> _listBox;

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
        if (_mainCharacter != null)
        {
            _mainCharacter.DoFixedUpdate();
        }
        foreach (CharacterPlayer player in _characterPlayers)
        {
            player.DoFixedUpdate();
        }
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
    /// <summary>
    /// Hàm khởi tạo chính của GameController.
    /// Được gọi khi game bắt đầu để:
    /// - Đăng ký các sự kiện liên quan đến bản đồ, quái, NPC, người chơi.
    /// - Cài đặt cấu hình hiển thị và hiệu suất (vSync, FPS, độ phân giải).
    /// - Hiển thị UI chính và UI loading.
    /// - Khởi tạo bản đồ và dữ liệu boxMap.
    /// - Bật các thiết lập vật lý cần thiết.
    /// - Load lại dữ liệu bản đồ và sinh các thực thể (player, enemy, NPC...).
    /// </summary>
    private async void Start()
    {
        try
        {
            // Đăng ký các sự kiện game
            _gameEvent.Subscribe<CharData>(ListEventGame.Game_PlayerJoinMap.ToString(), PlayerJoinMap);
            _gameEvent.Subscribe<int>(ListEventGame.Game_PlayerLeaveMap.ToString(), PlayerLeaveMap);
            _gameEvent.Subscribe<MobData>(ListEventGame.Game_LoadEnemy.ToString(), LoadEnemy);
            _gameEvent.Subscribe<NpcData>(ListEventGame.Game_LoadNPC.ToString(), LoadNpc);
            _gameEvent.Subscribe<Waypoint>(ListEventGame.Game_LoadBox.ToString(), LoadBox);
            _gameEvent.Subscribe(ListEventGame.Game_LoadMap.ToString(), LoadDaTaMap);
            _gameEvent.Subscribe<Character>(ListEventGame.Game_SelectTarget.ToString(), TargetController.Instance.TarGetNow);

            // Cấu hình game
            Time.timeScale = 1;
            QualitySettings.vSyncCount = 0;
            Application.targetFrameRate = 60;
            Screen.sleepTimeout = SleepTimeout.NeverSleep;
            Screen.SetResolution(1280, 720, fullscreenMode: FullScreenMode.Windowed);

            // Tạo UI nếu đã có dữ liệu
            if (GameData.HasInstance)
            {
                Instantiate(_mainUI);
            }

            // Chờ đến khi UI Loading sẵn sàng
            await UIDelaySystem.WaitUntil(() => _uiManager.Get<UILoading>(WindowType.UI_Loading) != null, this);
            _uiManager.Get<UILoading>(WindowType.UI_Loading).OpenMe();

            // Khởi tạo box map
            _boxMap2.Init();

            // Khởi tạo dữ liệu và ignore va chạm cần thiết
            LoadData.Initialize();
            Physics2D.IgnoreLayerCollision(7, 7);   // Ví dụ: enemy với enemy
            Physics2D.IgnoreLayerCollision(6, 10);  // Ví dụ: player với trigger

            // Chờ đến khi boxMap load xong
            await UIDelaySystem.WaitUntil(() => _boxMap2.iscomplete, this);

            // Load lại danh sách player trong map hiện tại
            foreach (var data in _gameData._CharacterInMap)
            {
                PlayerJoinMap(data);
            }

            // Gọi lại Load map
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
    /// <summary>
    /// Tạo và khởi tạo box chuyển map (BoxLeaveMap) tương ứng với waypoint truyền vào.
    /// - Dựa vào type của waypoint (0: giữa, 1: trái, 2: phải) để chọn prefab tương ứng.
    /// - Spawn box tại tọa độ chỉ định.
    /// - Gán tên và kiểu cho box thông qua hàm `Onload`.
    /// - Thêm box mới vào danh sách `_listBox` trong map hiện tại.
    /// </summary>
    /// <param name="waypoint">Waypoint chứa thông tin tọa độ, loại và tên box.</param>
    private void LoadBox(Waypoint waypoint)
    {
        try
        {
            GameObject newo = new GameObject();

            switch (waypoint._type)
            {
                case 0:
                    newo = _poolingContronller.Spawn(_prefabManager.GetPrefab(KeyPrefab.BoxMiddle.ToString()), new Vector2(waypoint._x, waypoint._y));
                    break;
                case 1:
                    newo = _poolingContronller.Spawn(_prefabManager.GetPrefab(KeyPrefab.BoxLeft.ToString()), new Vector2(waypoint._x, waypoint._y));
                    break;
                case 2:
                    newo = _poolingContronller.Spawn(_prefabManager.GetPrefab(KeyPrefab.BoxRight.ToString()), new Vector2(waypoint._x, waypoint._y));
                    break;
            }

            BoxLeaveMap character = newo.GetComponent<BoxLeaveMap>();
            character.Onload(waypoint._name, waypoint._type);
            _listBox.Add(character);
        }
        catch (Exception ex)
        {
            string errorDetail = $"Exception: {ex.GetType().Name}\nMessage: {ex.Message}\nStackTrace:\n{ex.StackTrace}";
            MainLog.LogError($"Tạo box không thành công {waypoint._name}", errorDetail, ReadColor.PastelGreen);
        }
    }

    #region LoadMap
    /// <summary>
    /// Load dữ liệu bản đồ hiện tại từ Addressables dựa trên ID map trong `GameData`.
    /// - Nếu có map cũ đang tồn tại, sẽ hủy và giải phóng bộ nhớ.
    /// - Load prefab bản đồ mới thông qua Addressables và instantiate vào game.
    /// - Sau khi map được load thành công:
    ///     + Gọi `LoadMainPlayer()` để load nhân vật chính.
    ///     + Gọi `_boxMap2.LoadData()` để nạp dữ liệu box map.
    ///     + Đợi đến khi camera di chuyển xong mới đóng UI loading.
    /// </summary>
    private async void LoadDaTaMap()
    {
        try
        {
            // Giải phóng map cũ nếu có
            if (_mapCurrent != null)
            {
                if (handleMapCurrent.HasValue)
                {
                    Addressables.Release(handleMapCurrent.Value);
                    handleMapCurrent = null;
                }
                Destroy(_mapCurrent);
                _mapCurrent = null;
            }

            // Lấy ID bản đồ hiện tại
            _idMap = GameData.Instance._titleMapData._mapID;
            handleMapCurrent = Addressables.LoadAssetAsync<GameObject>($"Map{_idMap}");
            var sprite = await handleMapCurrent.Value;
            if (sprite is null)
            {

                MainLog.LogError($"Tạo Map không thành công Map:{_idMap}", $"Không tìm thấy Map với ID: {_idMap} trong Addressables.", ReadColor.PastelGreen);
                GameServer.gI().ChatZone("m 1");

                return;
            }
            GameObject map = Instantiate(sprite, _MainDataGame.transform);
            _mapCurrent = map;

            if (_mapCurrent != null)
            {
                LoadMainPlayer();
                _boxMap2.LoadData();
              
            }
           
            await UIDelaySystem.WaitUntil(()=>_mainCharacter!=null && _mainCharacter.gameObject.activeInHierarchy,this);
            _cameraFollow.transform.position =_mainCharacter.transform.position;

            await UIDelaySystem.Delay(1f, this);
            _uiManager.Get<UILoading>(WindowType.UI_Loading).CloseMe();
        }
        catch (Exception ex)
        {
            string errorDetail = $"Exception: {ex.GetType().Name}\nMessage: {ex.Message}\nStackTrace:\n{ex.StackTrace}";
            MainLog.LogError($"Tạo Map không thành công Map:{_idMap}", errorDetail, ReadColor.PastelGreen);
#if UNITY_EDITOR
            EditorUtility.DisplayDialog("LoadMap thất bại", $"Có lỗi trong quá trình tạo Map:{_idMap} \nBạn sẽ được đưa về map 1", "OK");
             GameServer.gI().ChatZone("m 1");
             return;
#endif
            GameServer.gI().ChatZone("m 1");
        }
    }

    #endregion
    #region LoadMainPlayer
    /// <summary>
    /// Load và khởi tạo nhân vật chính (Main Player) trong bản đồ hiện tại.
    /// - Nếu `_mainCharacter` chưa tồn tại, instantiate từ prefab "Player".
    /// - Gán dữ liệu nhân vật từ `GameData.Instance._DataMain`.
    /// - Đặt nhân vật là chính (`_isMain = true`), vô hiệu hóa trọng lực, và gọi Init.
    /// - Đặt nhân vật vào đúng vị trí tọa độ được lưu từ `GameData`.
    /// - Nếu xảy ra lỗi trong quá trình khởi tạo, log lỗi đầy đủ thông tin.
    /// </summary>
    private void LoadMainPlayer()
    {
        try
        {
            if (_mainCharacter == null)
            {
                GameObject newo = Instantiate(_prefabManager.GetPrefab(KeyPrefab.Player.ToString()));
                _mainCharacter = newo.GetComponentInChildren<CharacterPlayer>();
                _mainCharacter.gameObject.SetActive(false);
            }

            // Đặt parent và cấu hình nhân vật chính
            _mainCharacter.transform.SetParent(_MainDataGame.transform, false);
            _mainCharacter._CharData = GameData.Instance._DataMain;
            _mainCharacter._isMain = true;
            _mainCharacter._Movment.rb.gravityScale = 0;

            _mainCharacter.Init();
            _mainCharacter.SetBoxMain(false);
           

            // Đặt vị trí ban đầu dựa trên dữ liệu
            _mainCharacter.transform.position = new Vector2(
                GameData.Instance._DataMain._x,
                GameData.Instance._DataMain._y
            );
            _mainCharacter.gameObject.SetActive(true);
        }
        catch (Exception ex)
        {
            string errorDetail = $"Exception: {ex.GetType().Name}\nMessage: {ex.Message}\nStackTrace:\n{ex.StackTrace}";
            MainLog.LogError($"Load PlayerMain Thất bại", $"\n{errorDetail}", ReadColor.Silver);
        }
    }

    #endregion
    #region LoadItem
    /// <summary>
    /// Load vật phẩm xuất hiện trên bản đồ từ dữ liệu `ItemMapData`.
    /// - Dùng trong quá trình khởi tạo bản đồ hoặc khi nhận sự kiện tạo item.
    /// - Nếu có lỗi xảy ra, log chi tiết thông qua `MainLog`.
    /// </summary>
    /// <param name="itemMapData">Dữ liệu của vật phẩm sẽ được spawn trên bản đồ (tọa độ, loại item, ID...)</param>
    private void LoadItem(ItemMapData itemMapData)
    {
        try
        {
            // TODO: Thêm xử lý tạo prefab vật phẩm tương ứng từ itemMapData
        }
        catch (Exception ex)
        {
            string errorDetail = $"Exception: {ex.GetType().Name}\nMessage: {ex.Message}\nStackTrace:\n{ex.StackTrace}";
            MainLog.LogError($"Load Item Thất bại", $"\n{errorDetail}", ReadColor.Silver);
        }
    }

    #endregion
    #region LoadNPC
    /// <summary>
    /// Tạo và khởi tạo NPC từ dữ liệu <paramref name="npcData"/> truyền vào.
    /// - Spawn prefab NPC từ hệ thống Pooling.
    /// - Gán dữ liệu cho NPC và gọi Init() để thiết lập.
    /// - Thêm NPC vào danh sách quản lý `_npcCharacters`.
    /// - Nếu gặp lỗi trong quá trình tạo, ghi log chi tiết qua `MainLog`.
    /// </summary>
    /// <param name="npcData">Dữ liệu dùng để khởi tạo NPC (vị trí, ID, tên, skin...)</param>
    private void LoadNpc(NpcData npcData)
    {
        try
        {
            GameObject newo = _poolingContronller.Spawn(_prefabManager.GetPrefab(KeyPrefab.NPC.ToString()), Vector2.zero);
            NpcCharacter character = newo.GetComponent<NpcCharacter>();
            character._npcData = npcData;
            character.Init();
            _npcCharacters.Add(character);
            MainLog.Log($"Thông Báo \nNPC: {npcData._nameNpc} \nvới id:{npcData._npcId}", $"\nVừa Spawn tại vị trí: ({npcData._x},{npcData._y})", ReadColor.Silver);

        }
        catch (Exception ex)
        {
            string errorDetail = $"Exception: {ex.GetType().Name}\nMessage: {ex.Message}\nStackTrace:\n{ex.StackTrace}";
            MainLog.LogError($"Load NPC Thất bại", $"\n{errorDetail}", ReadColor.Silver);
        }
    }

    #endregion
    #region LoadEnemy
    /// <summary>
    /// Tạo và khởi tạo một quái vật (Enemy) dựa trên dữ liệu <paramref name="mobData"/>.
    /// - Lấy prefab Enemy từ hệ thống PrefabManager.
    /// - Spawn từ PoolingController tại vị trí (0,0).
    /// - Gán dữ liệu cho Enemy và gọi Init() để khởi tạo logic.
    /// - Thêm Enemy vào danh sách quản lý `_enemyCharacters`.
    /// - Ghi log chi tiết nếu xảy ra lỗi trong quá trình tạo.
    /// </summary>
    /// <param name="mobData">Dữ liệu dùng để khởi tạo Enemy, bao gồm vị trí, máu, cấp độ, ID,...</param>
    private void LoadEnemy(MobData mobData)
    {
        try
        {
            GameObject newo = _poolingContronller.Spawn(_prefabManager.GetPrefab(KeyPrefab.Enemy.ToString()), Vector2.zero);
            EnemyCharacter character = newo.GetComponent<EnemyCharacter>();
            character._enemyData = mobData;
            character.Init();
            _enemyCharacters.Add(character);
            MainLog.Log($"Thông Báo \nEnemy: {mobData._nameEnemy} \nvới id:{mobData._idEnemy}", $"\nVừa Spawn tại vị trí: ({mobData._xEnemy},{mobData._yEnemy})", ReadColor.Silver);

        }
        catch (Exception ex)
        {
            string errorDetail = $"Exception: {ex.GetType().Name}\nMessage: {ex.Message}\nStackTrace:\n{ex.StackTrace}";
            MainLog.LogError($"Load Enemy Thất bại", $"\n{errorDetail}", ReadColor.Silver);
        }
    }
    #endregion
    #region PlayerJoinMap
    /// <summary>
    /// Xử lý khi một người chơi khác tham gia bản đồ.
    /// - Tạo mới một đối tượng người chơi (Player) từ prefab.
    /// - Gán dữ liệu nhân vật từ <paramref name="charData"/>.
    /// - Khởi tạo, đặt rigidbody thành static (để không di chuyển).
    /// - Kích hoạt collider và thay đổi thứ tự render.
    /// - Đặt vị trí ban đầu của nhân vật.
    /// - Thêm nhân vật vào danh sách quản lý `_characterPlayers`.
    /// </summary>
    /// <param name="charData">Dữ liệu nhân vật từ server, bao gồm vị trí, tên, cấp độ, ID,...</param>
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
            MainLog.Log($"Người Chơi \nPlayer: {charData._namePlayer} \nvới id:{charData._playerId}", $"\nVừa Vào Map tại vị trí: ({charData._x},{charData._y})", ReadColor.Silver);
        }
        catch (Exception ex)
        {
            string errorDetail = $"Exception: {ex.GetType().Name}\nMessage: {ex.Message}\nStackTrace:\n{ex.StackTrace}";
            MainLog.LogError($"Xảy ra lỗi khi \nPlayer: {charData._namePlayer} \nvới id:{charData._playerId} vào map", $"\n{errorDetail}", ReadColor.Silver);
        }
    }

    #endregion
    #region PlayerLeaveMap
    /// <summary>
    /// Xử lý khi một người chơi rời khỏi bản đồ.
    /// - Tìm nhân vật trong danh sách `_characterPlayers` bằng <paramref name="id"/>.
    /// - Nếu tìm thấy, gọi hàm <c>LeaveMap()</c> để xử lý việc rời map (ẩn hoặc xoá player, tuỳ logic bên trong).
    /// </summary>
    /// <param name="id">ID của người chơi rời bản đồ.</param>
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
    /// <summary>
    /// Xóa toàn bộ dữ liệu và đối tượng liên quan đến bản đồ hiện tại:
    /// - Hủy mục tiêu hiện tại.
    /// - Trả các đối tượng Player, Enemy, NPC và Box về hệ thống pooling.
    /// - Gọi <c>DestroyEvent()</c> cho mỗi Enemy để dọn dẹp event.
    /// - Xóa GameObject bản đồ hiện tại.
    /// - Dọn dẹp tất cả danh sách dữ liệu liên quan trong bộ nhớ game.
    /// </summary>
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
        catch (Exception ex)
        {
            string errorDetail = $"Exception: {ex.GetType().Name}\nMessage: {ex.Message}\nStackTrace:\n{ex.StackTrace}";
            MainLog.LogError($"Xảy ra lỗi khi Clean Map", $"\n{errorDetail}", ReadColor.Silver);
        }
    }

    #endregion
    /// <summary>
    /// Tìm và trả về đối tượng <see cref="CharacterPlayer"/> trong bản đồ hiện tại theo <paramref name="playerId"/>.
    /// Ưu tiên trả về nhân vật chính nếu trùng ID.
    /// </summary>
    /// <param name="playerId">ID của người chơi cần tìm.</param>
    /// <returns>
    /// Trả về đối tượng <see cref="CharacterPlayer"/> tương ứng nếu tìm thấy; nếu không có, trả về <c>null</c>.
    /// </returns>
    public CharacterPlayer FindPlayerInMap(int playerId)
    {
        return (_mainCharacter != null && _gameData._DataMain._playerId == playerId)
            ? _mainCharacter
            : _characterPlayers.FirstOrDefault(x => x._CharData._playerId == playerId);
    }

    public EnemyCharacter FindEnemyInMap(int index)
    {
        return _enemyCharacters.FirstOrDefault(x => x._enemyData._indexEnemy == index);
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