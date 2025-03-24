
namespace GameLib_CS.GameLib.Manager
{
    using OpenTK.Graphics.OpenGL4;
    using OpenTK;
    using OpenTK.Mathematics;
    using SDL2;
    using OpenTK.Windowing.GraphicsLibraryFramework;

    internal class WindowManager
    {
        private static bool _initialized = false;
        public static bool Initialized => _initialized;

        static bool _isFullscreen = false; // 現在のウィンドウ状態を保持
        static Color4 _clearColor = new Color4(30f / 255f, 30f / 255f, 30f / 255f, 1f);
        static IntPtr window;
        static IntPtr glContext;

        static Vector2 windowSize = new Vector2(1920, 1080);
        public static int Init(bool VSync=true)
        {
            // SDLウィンドウ作成
            window = SDL.SDL_CreateWindow("SDL + OpenTK (>_<)",
                SDL.SDL_WINDOWPOS_CENTERED,
                SDL.SDL_WINDOWPOS_CENTERED,
                (int)windowSize.X, (int)windowSize.Y,
                SDL.SDL_WindowFlags.SDL_WINDOW_OPENGL | SDL.SDL_WindowFlags.SDL_WINDOW_RESIZABLE);
            if (window == IntPtr.Zero)
            {
                Console.WriteLine($"SDL_CreateWindow Error: {SDL.SDL_GetError()}");
                SDL.SDL_Quit();
                return -1;
            }

            // OpenGLコンテキスト作成
            glContext = SDL.SDL_GL_CreateContext(window);
            if (glContext == IntPtr.Zero)
            {
                Console.WriteLine($"SDL_GL_CreateContext Error: {SDL.SDL_GetError()}");
                SDL.SDL_DestroyWindow(window);
                SDL.SDL_Quit();
                return-1;
            }

            // **OpenTK に OpenGL の関数ポインタをロード**
            GL.LoadBindings(new SDLGLLoader());

            // OpenTKのコンテキストを初期化
            GL.Viewport(0, 0, (int)windowSize.X, (int)windowSize.Y);
            SetVSync(VSync);
            GL.ClearColor(_clearColor);
            GL.Enable(EnableCap.Blend);
            //GL.Enable(EnableCap.Texture2D);

            GL.BlendFunc(BlendingFactor.SrcAlpha, BlendingFactor.OneMinusSrcAlpha);
            return 0;
        }
        public static void HandleEvent(SDL.SDL_Event e)
        {
            if (e.type == SDL.SDL_EventType.SDL_KEYDOWN)
            {
                if (e.key.keysym.sym == SDL.SDL_Keycode.SDLK_F11)
                {
                    ToggleFullscreen();
                }
            }
            if (e.type == SDL.SDL_EventType.SDL_WINDOWEVENT)
            {
                if (e.window.windowEvent == SDL.SDL_WindowEventID.SDL_WINDOWEVENT_RESIZED)
                {
                    GL.Viewport(0, 0, e.window.data1, e.window.data2);
                }
            }
            if(e.type == SDL.SDL_EventType.SDL_WINDOWEVENT)
            {
                if (e.window.windowEvent == SDL.SDL_WindowEventID.SDL_WINDOWEVENT_RESIZED)
                {
                    int newWidth = e.window.data1;
                    int newHeight = e.window.data2;

                    // **16:9 の比率でサイズを調整**
                    int adjustedWidth = newWidth;
                    int adjustedHeight = newHeight;

                    if ((float)newWidth / newHeight > 16.0f / 9.0f)
                    {
                        // **幅の方が長すぎる場合 → 高さを基準に修正**
                        adjustedWidth = (int)(newHeight * (16.0f / 9.0f));
                    }
                    else
                    {
                        // **高さの方が長すぎる場合 → 幅を基準に修正**
                        adjustedHeight = (int)(newWidth * (9.0f / 16.0f));
                    }

                    ResizeWindow(adjustedWidth, adjustedHeight);
                }
            }
        }
        public static void ResizeWindow(int adjustedWidth, int adjustedHeight)
        {
            // **アスペクト比を固定したサイズに調整**
            SDL.SDL_SetWindowSize(window, adjustedWidth, adjustedHeight);
            windowSize = new Vector2(adjustedWidth, adjustedHeight);
            GL.Viewport(0, 0, adjustedWidth, adjustedHeight);
            PostProcessRenderer.Instance.Resize(adjustedWidth, adjustedHeight);
        }
        public static void SetClearColor(Color4 color)
        {
            _clearColor = color;
        }
        public static void ToggleFullscreen()
        {
            _isFullscreen = !_isFullscreen;

            if (_isFullscreen)
            {
                SDL.SDL_SetWindowFullscreen(window, (uint)SDL.SDL_WindowFlags.SDL_WINDOW_FULLSCREEN_DESKTOP);
                SDL.SDL_GetWindowSize(window, out int width, out int height);
                ResizeWindow(width, height);
            }
            else
            {
                SDL.SDL_SetWindowFullscreen(window, 0);
                SDL.SDL_GetWindowSize(window, out int width, out int height);
                ResizeWindow(width, height);
            }
        }
        public static void Update()
        {

        }
        public static void SwapWindow()
        {
            SDL.SDL_GL_SwapWindow(window);
        }
        public static Vector2 GetWindowSize()
        {
            return windowSize;
        }
        public static void SetVSync(bool enable)
        {
            if (enable)
                if (SDL.SDL_GL_SetSwapInterval(-1) < 0) // まずアダプティブ VSync を試す
                    SDL.SDL_GL_SetSwapInterval(1); // 失敗したら通常の VSync
            else SDL.SDL_GL_SetSwapInterval(0); // VSync 無効
        }
        public static void Shutdown()
        {
            SDL.SDL_GL_DeleteContext(glContext);
            SDL.SDL_DestroyWindow(window);
        }

    }




    // **SDL2 用の OpenGL ローダー**
    public class SDLGLLoader : IBindingsContext
    {
        public IntPtr GetProcAddress(string procName)
        {
            return SDL.SDL_GL_GetProcAddress(procName);
        }
    }
}