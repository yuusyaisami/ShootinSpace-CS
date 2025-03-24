
using ENet;
using GameLib_CS.GameLib;
using GameLib_CS.GameLib.Manager;
using GameLib_CS.GameLib.Scenes;
using GameLib_CS.GameLib.Scenes.GameObjects.Coroutines;
using SDL2;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Numerics;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading.Tasks;
using System;
using System;
using System.Text;
using Steamworks;
using Newtonsoft.Json; // JSON変換用
/*
class GameEntry
{
    static void Main()
    {
        Game game = new Game();
        game.InitLib();
        SetScene(game);
        SDL.SDL_Event e;
        bool running = true;
        while (running)
        {
            while (SDL.SDL_PollEvent(out e) != 0)
            {
                if (e.type == SDL.SDL_EventType.SDL_QUIT)
                {
                    running = false;
                }
                game.HandleEvent(e);
            }

            game.Update();
            game.Render();
        }

        // 後処理
        game.Shutdown();
    }

    private static void SetScene(Game game)
    {
        var sceneManager = game.GetSceneManager();
        sceneManager.RegisterScene("menu", new MenuScene("menu"));
        sceneManager.RegisterScene("load", new LoadScene("load"));
        sceneManager.RegisterScene("tetris1", new Tetris1Scene("tetris1"));
        sceneManager.LoadScene("menu", "load", true);
    }
    
    
}


class ChatMessage
{
    public string Command { get; set; }  // "Message" / "Exit" などのコマンド
    public string Message { get; set; }  // 実際のメッセージ
}
*/