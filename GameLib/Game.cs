// GameLib Engine
namespace GameLib_CS.GameLib
{
    using SDL2;
    using OpenTK;
    using OpenTK.Graphics.OpenGL4;
    using OpenTK.Mathematics;
    using GameLib_CS.GameLib.Manager;
    using Steamworks;

    public class Game
    {
        private bool IsSteam = true;
        public Game()
        {

        }
        public int InitLib()
        {
            // ゲームエンジンの基底ライブラリを読み込む
            // SDLの初期化
            if (SDL.SDL_Init(SDL.SDL_INIT_VIDEO | SDL.SDL_INIT_AUDIO) < 0)
            {
                Console.WriteLine($"SDL_Init Error: {SDL.SDL_GetError()}");
                return -1;
            }
            
            if (WindowManager.Init() < 0)
            {
                Console.WriteLine("windowの初期化に失敗");
                return -1;
            }
            SDLTimer.Init();
            PostProcessRenderer.Instance.Initialize(1920, 1080);
            if (SteamManager.Init() < 0)
            {
                IsSteam = false;
                Console.WriteLine("SteamWorksの初期化に失敗しました(Steamは起動していますか？)");
                return -1;
            }
            return 0;

        }
        
        public void Update()
        {
            if (IsSteam)
            SteamAPI.RunCallbacks();
            SDLTimer.Update();
            SceneManager.Instance.Update();
            InputManager.Instance.ResetFrame();
            InputManager.Instance.UpdateDirectInput();
            PostProcessRenderer.Instance.Update();
            
        }
        public void HandleEvent(SDL.SDL_Event e)
        {
            WindowManager.HandleEvent(e);
            InputManager.Instance.HandleEvent(e);
            InputManager.Instance.UpdateDirectInput();
            SceneManager.Instance.HandleEvent(e);

        }
        public void Render()
        {
            GL.Clear(ClearBufferMask.ColorBufferBit);
            SceneManager.Instance.Render();
            WindowManager.SwapWindow();
        }
        public void Shutdown()
        {
            WindowManager.Shutdown();
            SteamManager.Shutdown();
            SEManager.Instance.Dispose();
            SDL.SDL_Quit();
            TextureManager.Instance.UnloadAllTextures();
        }


        // Getメソッド
        public SceneManager GetSceneManager()
        {
            return SceneManager.Instance;
        }
    }
}
