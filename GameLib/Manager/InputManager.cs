using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GameLib_CS.GameLib.Manager
{
    using System;
    using System.Collections.Generic;
    using System.IO;
    using System.Text.Json;
    using OpenTK.Windowing.GraphicsLibraryFramework;
    using SDL2;
    using SharpDX.DirectInput;

    public class InputManager
    {
        private static InputManager? _instance;
        public static InputManager Instance => _instance ??= new InputManager();

        private Dictionary<string, InputAction> _actions = new();
        private DirectInput _directInput;
        private Joystick? _joystick;
        private bool _isFirst = true;
        private readonly string _configPath = "Config/InputBindingConfig.json";

        int threshold = 32500; // デバイスに合わせた適切な閾値に調整
        int deadLine = 1000;

        private InputManager()
        {
            LoadConfig(); // 起動時に設定をロード
            InitializeDirectInput(); // DirectInput の初期化
        }
        /// <summary>
        /// DirectInput を初期化
        /// </summary>
        private void InitializeDirectInput()
        {
            _directInput = new DirectInput();

            // ゲームパッド（ジョイスティック）を探す
            var devices = _directInput.GetDevices(DeviceType.Gamepad, DeviceEnumerationFlags.AttachedOnly);
            if (devices.Count == 0)
            {
                devices = _directInput.GetDevices(DeviceType.Joystick, DeviceEnumerationFlags.AttachedOnly);
            }

            if (devices.Count > 0)
            {
                _joystick = new Joystick(_directInput, devices[0].InstanceGuid);
                _joystick.Acquire(); // ゲームパッドを取得
                Console.WriteLine($"DirectInput デバイス '{devices[0].ProductName}' を認識しました。");
            }
            else
            {
                Console.WriteLine("DirectInput デバイスが見つかりません。");
            }
        }
        /// <summary>
        /// JSON ファイルから入力設定を読み込む
        /// </summary>
        public void LoadConfig()
        {
            if (!File.Exists(_configPath))
            {
                Console.WriteLine("キー設定ファイルが見つかりません。デフォルトの設定を使用します。");
                return;
            }

            try
            {
                string json = File.ReadAllText(_configPath);
                var config = JsonSerializer.Deserialize<Dictionary<string, InputConfig>>(json);

                if (config == null)
                {
                    Console.WriteLine("キー設定ファイルの読み込みに失敗しました。");
                    return;
                }

                foreach (var kvp in config)
                {
                    InputAction action = CreateAction(kvp.Key);

                    // **キーボードの読み込み**
                    foreach (var key in kvp.Value.Keys)
                    {
                        if (Enum.TryParse(key, out SDL.SDL_Keycode keycode))
                        {
                            action.AddKeyBinding(keycode);
                        }
                    }

                    // **ゲームパッドボタンの読み込み**
                    foreach (var button in kvp.Value.Gamepad)
                    {
                        if (Enum.TryParse(button, out SDL.SDL_GameControllerButton gamepadButton))
                        {
                            action.AddGamepadBinding(gamepadButton);
                        }
                    }

                    // **マウスボタンの読み込み**
                    foreach (var button in kvp.Value.MouseButtons)
                    {
                        if (int.TryParse(button.ToString(), out int mouseButton))
                        {
                            action.AddMouseBinding(mouseButton);
                        }
                    }
                }

                Console.WriteLine("キー設定を正常にロードしました。");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"キー設定の読み込みエラー: {ex.Message}");
            }
        }
        public void UpdateDirectInput()
        {
            if (_joystick == null)
                return;

            try
            {
                _joystick.Poll();
                var state = _joystick.GetCurrentState();
                if (state == null)
                    return;

                // ボタンの処理（既存のコード）
                var buttons = state.Buttons;
                for (int i = 0; i < buttons.Length; i++)
                {
                    bool isPressed = buttons[i];
                    SDL.SDL_GameControllerButton mappedButton = MapDirectInputButtonToSDL(i);
                    foreach (var action in _actions.Values)
                    {
                        if (action.MatchesGamepad(mappedButton))
                        {
                            if(action.GetPrevious() != isPressed)
                            action.ControllerState(isPressed);
                        }
                    }
                }

                // POVハット（十字キー）の処理
                if (state.PointOfViewControllers.Length > 0)
                {
                    int pov = state.PointOfViewControllers[0];
                    // POVが-1の場合は入力なしを意味します
                    if (pov != -1)
                    {
                        // 角度は単位1/100度: 0=上, 9000=右, 18000=下, 27000=左
                        UpdateControlAction("MoveUp", pov == 0);
                        UpdateControlAction("MoveRight", pov == 9000);
                        UpdateControlAction("MoveDown", pov == 18000);
                        UpdateControlAction("MoveLeft", pov == 27000);
                    }
                    else
                    {
                        // POV入力がなければ、各方向のアクションのリセット処理などを検討
                    }
                }

                // ジョイスティックのアナログ軸処理の例
                int x = state.X;
                int y = state.Y;
                

                if (_isFirst)
                {
                    _isFirst = false;
                    threshold = x;
                    deadLine = threshold / 2;
                }
                // X軸（左右）

                UpdateControlAction("MoveLeft", x < threshold - deadLine);


                UpdateControlAction("MoveRight", x > threshold + deadLine);

                // Y軸（上下） 
                UpdateControlAction("MoveUp", y < threshold - deadLine);
                UpdateControlAction("MoveDown", y > threshold + deadLine);
            }
            catch (Exception ex)
            {
                Console.WriteLine($"DirectInputポーリングエラー: {ex.Message}");
            }
        }
        private void UpdateControlAction(string name, bool state)
        {
            if(Instance.GetAction(name)?.GetPrevious() != state)
            {
                Instance.GetAction(name)?.ControllerState(state);
            }
        }
        private SDL.SDL_GameControllerButton MapDirectInputButtonToSDL(int directButtonIndex)
        {
            switch (directButtonIndex)
            {
                case 2: return SDL.SDL_GameControllerButton.SDL_CONTROLLER_BUTTON_A;
                case 1: return SDL.SDL_GameControllerButton.SDL_CONTROLLER_BUTTON_B;
                case 0: return SDL.SDL_GameControllerButton.SDL_CONTROLLER_BUTTON_X;
                case 3: return SDL.SDL_GameControllerButton.SDL_CONTROLLER_BUTTON_Y;
                default:
                    return SDL.SDL_GameControllerButton.SDL_CONTROLLER_BUTTON_A;
            }
        }


        /// <summary>
        /// JSON ファイルに現在のキー設定を保存
        /// </summary>
        public void SaveConfig()
        {
            try
            {
                Dictionary<string, InputConfig> config = new();
                foreach (var kvp in _actions)
                {
                    config[kvp.Key] = new InputConfig
                    {
                        Keys = kvp.Value.GetKeyBindings().Select(k => k.ToString()).ToList(),
                        Gamepad = kvp.Value.GetGamepadBindings().Select(g => g.ToString()).ToList(),
                        MouseButtons = kvp.Value.GetMouseBindings().ToList() // **マウスボタンをリストに変換**
                    };
                }

                string json = JsonSerializer.Serialize(config, new JsonSerializerOptions { WriteIndented = true });
                File.WriteAllText(_configPath, json);
                Console.WriteLine("キー設定を保存しました。");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"キー設定の保存エラー: {ex.Message}");
            }
        }


        /// <summary>
        /// 新しい InputAction を作成
        /// </summary>
        public InputAction CreateAction(string name)
        {
            if (_actions.ContainsKey(name))
            {
                return _actions[name];
            }

            var action = new InputAction(name);
            _actions[name] = action;
            return action;
        }

        /// <summary>
        /// 既存の InputAction を取得
        /// </summary>
        public InputAction? GetAction(string name)
        {
            return _actions.TryGetValue(name, out var action) ? action : null;
        }

        /// <summary>
        /// SDL イベント処理 (キー, マウス, ゲームパッド入力を監視)
        /// </summary>
        public void HandleEvent(SDL.SDL_Event e)
        {
            switch (e.type)
            {
                case SDL.SDL_EventType.SDL_KEYDOWN:
                    ProcessKeyEvent(e.key.keysym.sym, true);
                    break;
                case SDL.SDL_EventType.SDL_KEYUP:
                    ProcessKeyEvent(e.key.keysym.sym, false);
                    break;
                case SDL.SDL_EventType.SDL_MOUSEBUTTONDOWN:
                    ProcessMouseEvent(e.button.button, true);
                    break;
                case SDL.SDL_EventType.SDL_MOUSEBUTTONUP:
                    ProcessMouseEvent(e.button.button, false);
                    break;
                case SDL.SDL_EventType.SDL_CONTROLLERBUTTONDOWN:
                    ProcessGamepadEvent(e.cbutton.button, true);
                    break;
                case SDL.SDL_EventType.SDL_CONTROLLERBUTTONUP:
                    ProcessGamepadEvent(e.cbutton.button, false);
                    break;
            }
        }

        /// <summary>
        /// キーイベントを処理
        /// </summary>
        private void ProcessKeyEvent(SDL.SDL_Keycode key, bool pressed)
        {
            foreach (var action in _actions.Values)
            {
                if (action.MatchesKey(key))
                {
                    action.UpdateState(pressed);
                }
            }
        }

        /// <summary>
        /// マウスイベントを処理
        /// </summary>
        private void ProcessMouseEvent(int button, bool pressed)
        {
            foreach (var action in _actions.Values)
            {
                if (action.MatchesMouse(button))
                {
                    action.UpdateState(pressed);
                }
            }
        }

        /// <summary>
        /// ゲームパッドイベントを処理
        /// </summary>
        private void ProcessGamepadEvent(byte button, bool pressed)
        {
            foreach (var action in _actions.Values)
            {
                if (action.MatchesGamepad((SDL.SDL_GameControllerButton)button))
                {
                    action.UpdateState(pressed);
                }
            }
        }

        /// <summary>
        /// 各フレームのリセット処理 (キー, マウス, ゲームパッドの状態をリセット)
        /// </summary>
        public void ResetFrame()
        {
            foreach (var action in _actions.Values)
            {
                action.ResetFrameState();
            }
        }
    }

    /// <summary>
    /// JSON 設定用クラス
    /// </summary>
    public class InputConfig
    {
        public List<string> Keys { get; set; } = new();
        public List<string> Gamepad { get; set; } = new();
        public List<int> MouseButtons { get; set; } = new();
    }

    public class InputAction
    {
        public string Name { get; }
        private HashSet<SDL.SDL_Keycode> _keyBindings = new();
        private HashSet<SDL.SDL_GameControllerButton> _gamepadBindings = new();
        private HashSet<int> _mouseBindings = new();

        public bool IsPressed { get; private set; }
        public bool IsHeld { get; private set; }
        public bool IsReleased { get; private set; }
        private bool _previous;

        public InputAction(string name)
        {
            Name = name;
        }

        public void AddKeyBinding(SDL.SDL_Keycode key)
        {
            _keyBindings.Add(key);
        }

        public void AddGamepadBinding(SDL.SDL_GameControllerButton button)
        {
            _gamepadBindings.Add(button);
        }

        // **マウスボタンのバインドを追加**
        public void AddMouseBinding(int button)
        {
            _mouseBindings.Add(button);
        }
        public void ControllerState(bool state)
        {
            if(state == _previous)
            {
                
            }
            else
            {
                _previous = state;
                UpdateState(state);

            }
        }
        public void UpdateState(bool pressed)
        {
            
            if (pressed)
            {
                IsReleased = false;
                if (!IsHeld)
                {
                    IsPressed = true;
                    IsHeld = true;
                }
                else
                {
                    IsPressed = false;
                }
            }
            else
            {
                if (IsHeld)
                {
                    IsReleased = true;
                }
                else
                {
                    IsReleased = false;
                }
                IsPressed = false;
                IsHeld = false;
            }
        }

        public void ResetFrameState()
        {
            IsPressed = false;
            IsReleased = false;
        }
        public bool GetPrevious() => _previous;
        public bool MatchesKey(SDL.SDL_Keycode key) => _keyBindings.Contains(key);
        public bool MatchesGamepad(SDL.SDL_GameControllerButton button) => _gamepadBindings.Contains(button);
        public bool MatchesMouse(int button) => _mouseBindings.Contains(button);
        public IEnumerable<SDL.SDL_Keycode> GetKeyBindings() => _keyBindings;
        public IEnumerable<SDL.SDL_GameControllerButton> GetGamepadBindings() => _gamepadBindings;
        public IEnumerable<int> GetMouseBindings() => _mouseBindings;
    }


}


/*
 * // 設定をロード
InputManager.Instance.LoadConfig();

// 設定を手動で追加
InputAction moveUp = InputManager.Instance.CreateAction("MoveUp");
moveUp.AddKeyBinding(SDL.SDL_Keycode.SDLK_w);
moveUp.AddKeyBinding(SDL.SDL_Keycode.SDLK_UP);

// 設定を保存
InputManager.Instance.SaveConfig();

 */