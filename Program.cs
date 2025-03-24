/*
using System;
using System.Runtime.InteropServices;
using GameLib_CS;
using GameLib_CS.GameLib;
using GameLib_CS.GameLib.Manager;
using OpenTK.Graphics.OpenGL4;
using OpenTK.Mathematics;
using GameLib_CS.GameLib.Scenes._Renderer;

using SDL2;
// **SDL2 用の OpenGL ローダー**

class Program
{
    static void Main()
    {
        // SDL 初期化
        if (SDL.SDL_Init(SDL.SDL_INIT_VIDEO) < 0)
        {
            Console.WriteLine($"SDL_Init Error: {SDL.SDL_GetError()}");
            return;
        }

        SteamManager.Init();

        // SDLウィンドウ作成
        IntPtr window = SDL.SDL_CreateWindow("SDL + OpenTK",
            SDL.SDL_WINDOWPOS_CENTERED,
            SDL.SDL_WINDOWPOS_CENTERED,
            1980, 1080,
            SDL.SDL_WindowFlags.SDL_WINDOW_OPENGL | SDL.SDL_WindowFlags.SDL_WINDOW_RESIZABLE);

        if (window == IntPtr.Zero)
        {
            Console.WriteLine($"SDL_CreateWindow Error: {SDL.SDL_GetError()}");
            SDL.SDL_Quit();
            return;
        }

        // OpenGLコンテキスト作成
        IntPtr glContext = SDL.SDL_GL_CreateContext(window);
        if (glContext == IntPtr.Zero)
        {
            Console.WriteLine($"SDL_GL_CreateContext Error: {SDL.SDL_GetError()}");
            SDL.SDL_DestroyWindow(window);
            SDL.SDL_Quit();
            return;
        }

        // **OpenTK に OpenGL の関数ポインタをロード**
        GL.LoadBindings(new SDLGLLoader());

        // OpenTKのコンテキストを初期化
        GL.Viewport(0, 0, 1980, 1080);
        SDL.SDL_GL_SetSwapInterval(0); // 0 = VSync OFF, 1 = VSync ON

        GL.ClearColor(0.2f, 0.3f, 0.3f, 1.0f);
        GL.Enable(EnableCap.Blend);
        //GL.Enable(EnableCap.Texture2D);

        GL.BlendFunc(BlendingFactor.SrcAlpha, BlendingFactor.OneMinusSrcAlpha);
        //Matrix4 _projection = Matrix4.CreateOrthographicOffCenter(0, 1980, 1080, 0, -1000, 1000);
        //Matrix4 view = Matrix4.Identity;
        
        Matrix4 _projection = Matrix4.CreatePerspectiveFieldOfView(
            MathHelper.DegreesToRadians(60.0f),
            1980f / 1080f,
            0.1f, 10000.0f
        );

        Matrix4 view = Matrix4.LookAt(
            new Vector3(200.0f, 0.0f, -800.0f), // カメラ位置
            Vector3.Zero,
            new Vector3(0.0f, -1.0f, 0.0f) // **Y 軸の向きを反転**
        );
        TextRenderer2 textRenderer = new TextRenderer2("fonts/DotFont.ttf", 48);
        textRenderer.SetPosition(new Vector2(100f, 100f));
        textRenderer.SetRotation(0.0f, 0.0f, 0.0f);
        
        ImageRenderer2 imageRenderer = new ImageRenderer2("images/123.jpg", 198, 108);
        imageRenderer.SetPosition(new Vector2(500f, 0f));
        imageRenderer.SetRotation(0.0f, 0f, 0f);
        imageRenderer.SetScale(1f);
        imageRenderer.SetAnchor(Anchor.Center);
        float angleX = 0.0f;
        float angleY = 0.0f;
        SDLTimer deltaTimeManager = new SDLTimer();
        // メインループ
        float earthRotation = 0.0f;
        float orbitRotation = 0.0f;

        bool running = true;
        SDL.SDL_Event e;
        while (running)
        {
            while (SDL.SDL_PollEvent(out e) != 0)
            {
                if (e.type == SDL.SDL_EventType.SDL_QUIT)
                {
                    running = false;
                }
                else if(e.type == SDL.SDL_EventType.SDL_WINDOWEVENT)
                {
                    if (e.window.windowEvent == SDL.SDL_WindowEventID.SDL_WINDOWEVENT_RESIZED)
                    {
                        GL.Viewport(0, 0, e.window.data1, e.window.data2);
                    }
                }
            }

            // 画面をクリア
            GL.Clear(ClearBufferMask.ColorBufferBit);
            imageRenderer.RenderImage(_projection, view);
           
            imageRenderer.LookAtTarget(new Vector3(0, 0, 0));
            textRenderer.RenderText("Hello, OpenGL! with 日本語オオオ",_projection, view, 0.0f, 0.0f);
            
            // **エラーをチェック**
            ErrorCode error = GL.GetError();
            if (error != ErrorCode.NoError)
            {
                Console.WriteLine($"OpenGL エラー: {error}");
            }

            // ダブルバッファをスワップ
            SDL.SDL_GL_SwapWindow(window);
        }

        // 後処理
        SDL.SDL_GL_DeleteContext(glContext);
        SDL.SDL_DestroyWindow(window);
        SDL.SDL_Quit();
        SteamManager.Shutdown();
    }
}
*/