using GameLib_CS.GameLib;
using GameLib_CS.Shooting.Scenes.MainGameScene;
using SDL2;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using GameLib_CS.Shooting.Scenes.NewGameScene;
using GameLib_CS.Shooting.Scenes.TitleScene;
namespace GameLib_CS
{
    internal class ShootingEntry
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
            sceneManager.RegisterScene("mainGameScene", new MainGameScene());
            sceneManager.RegisterScene("newGameScene", new NewGameScene());
            sceneManager.RegisterScene("titleScene", new TitleScene());
            sceneManager.RegisterScene("introductionGameScene", new IntroductionGameScene());
            sceneManager.SetActiveScene("introductionGameScene");
        }
    }
}
