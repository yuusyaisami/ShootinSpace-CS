using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GameLib_CS.GameLib.Manager
{
    using Steamworks;
    using System.Data;
    using System.Diagnostics;
    using System.Runtime.InteropServices;

    public class SteamManager
    {
        private static bool _initialized = false;

        public static bool Initialized => _initialized;

        public static int Init()
        {
            if (_initialized)
                return 0;

            if (!SteamAPI.Init())
            {
                return -1;
            }

            _initialized = true;
            return 0;
        }

        public static void Shutdown()
        {
            if (_initialized)
            {
                SteamAPI.Shutdown();
                _initialized = false;
            }
        }
    }

    public class SDLTimer
    {
        private static ulong _frequency;
        private static ulong _lastTime;

        private static float _elapsedTimeAccumulator = 0f;
        private static int _frameCount = 0;
        private static float _currentFPS = 0f;

        public static float DeltaTime { get; private set; }

        // 現在のFPSを返すプロパティ
        public static float CurrentFPS => _currentFPS;

        [DllImport("SDL2.dll", CallingConvention = CallingConvention.Cdecl)]
        private static extern ulong SDL_GetPerformanceCounter();

        [DllImport("SDL2.dll", CallingConvention = CallingConvention.Cdecl)]
        private static extern ulong SDL_GetPerformanceFrequency();

        public static void Init()
        {
            _frequency = SDL_GetPerformanceFrequency();
            _lastTime = SDL_GetPerformanceCounter();
        }

        public static void Update()
        {
            ulong currentTime = SDL_GetPerformanceCounter();
            DeltaTime = (float)(currentTime - _lastTime) / _frequency;
            _lastTime = currentTime;

            // FPS計算処理
            _elapsedTimeAccumulator += DeltaTime;
            _frameCount++;

            // 1秒ごとにFPSを更新
            if (_elapsedTimeAccumulator >= 1f)
            {
                _currentFPS = _frameCount / _elapsedTimeAccumulator;
                _frameCount = 0;
                _elapsedTimeAccumulator = 0f;
            }
        }

        public static int GenerateSeed()
        {
            return (int)((DateTime.Now.Ticks / 10000 + DateTime.Now.Millisecond) % 1000000);
        }
    }




}
