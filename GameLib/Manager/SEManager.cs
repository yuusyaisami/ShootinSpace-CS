using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading.Tasks;
namespace GameLib_CS.GameLib.Manager
{
    using System;
    using System.Collections.Generic;
    using SDL2;

    public class SEManager
    {
        private static SEManager? _instance; // シングルトンインスタンス
        public static SEManager Instance => _instance ??= new SEManager(); // インスタンス取得
        private static bool _initialized = false;
        private Dictionary<string, IntPtr> _soundEffects = new();
        private Dictionary<string, int> _channelMap = new(); // SE を再生するチャンネルを管理
        private int _audioFrequency = 44100;  // サンプルレート (Hz)
        private ushort _audioFormat = SDL_mixer.MIX_DEFAULT_FORMAT; // デフォルトフォーマット
        private int _audioChannels = 2;       // ステレオ (2ch)
        private int _chunkSize = 2048;        // バッファサイズ
        private int _globalVolume = SDL_mixer.MIX_MAX_VOLUME; // デフォルト音量 (最大)

        // **シングルトンのため private コンストラクタ**
        private SEManager()
        {
            if (!_initialized)
            {
                if (SDL_mixer.Mix_OpenAudio(_audioFrequency, _audioFormat, _audioChannels, _chunkSize) < 0)
                {
                    Console.WriteLine($"SDL_mixer 初期化失敗: {SDL.SDL_GetError()}");
                }
                else
                {
                    _initialized = true;
                    
                }
            }
        }

        /// <summary>
        /// 効果音をロードして登録
        /// </summary>
        public void LoadSE(string name, string filePath)
        {
            if (_soundEffects.ContainsKey(name))
            {
                Console.WriteLine($"効果音 '{name}' は既にロード済み");
                return;
            }

            IntPtr sound = SDL_mixer.Mix_LoadWAV(filePath);
            if (sound == IntPtr.Zero)
            {
                Console.WriteLine($"効果音ロード失敗: {filePath} - {SDL.SDL_GetError()}");
                return;
            }

            _soundEffects[name] = sound;
            SDL_mixer.Mix_VolumeChunk(sound, _globalVolume); // 全体音量を適用
        }

        /// <summary>
        /// 効果音を再生し、チャンネル情報を記録
        /// </summary>
        public void PlaySE(string name, int loops = 0)
        {
            if (!_soundEffects.ContainsKey(name))
            {
                Console.WriteLine($"効果音 '{name}' が見つかりません");
                return;
            }

            int channel = SDL_mixer.Mix_PlayChannel(-1, _soundEffects[name], loops);
            if (channel >= 0)
            {
                _channelMap[name] = channel; // 再生チャンネルを記録
            }
        }

        /// <summary>
        /// 全体の音量を設定
        /// </summary>
        public void SetGlobalVolume(int volume)
        {
            _globalVolume = Math.Clamp(volume, 0, SDL_mixer.MIX_MAX_VOLUME);
            SDL_mixer.Mix_Volume(-1, _globalVolume); // 全チャンネルに適用

            foreach (var se in _soundEffects.Values)
            {
                SDL_mixer.Mix_VolumeChunk(se, _globalVolume);
            }
        }

        /// <summary>
        /// 指定した効果音の音量を設定
        /// </summary>
        public void SetVolume(string name, int volume)
        {
            if (!_soundEffects.ContainsKey(name))
            {
                Console.WriteLine($"効果音 '{name}' が見つかりません");
                return;
            }

            SDL_mixer.Mix_VolumeChunk(_soundEffects[name], Math.Clamp(volume, 0, SDL_mixer.MIX_MAX_VOLUME));
        }

        /// <summary>
        /// 指定した SE を停止
        /// </summary>
        public void StopSE(string name)
        {
            if (_channelMap.TryGetValue(name, out int channel))
            {
                SDL_mixer.Mix_HaltChannel(channel);
                _channelMap.Remove(name);
            }
        }

        /// <summary>
        /// すべての効果音を停止
        /// </summary>
        public void StopAll()
        {
            SDL_mixer.Mix_HaltChannel(-1);
            _channelMap.Clear();
        }

        /// <summary>
        /// 指定した SE をフェードアウト
        /// </summary>
        public void FadeOutSE(string name, int fadeTimeMs)
        {
            if (_channelMap.TryGetValue(name, out int channel))
            {
                SDL_mixer.Mix_FadeOutChannel(channel, fadeTimeMs);
            }
        }

        /// <summary>
        /// すべての SE をフェードアウト
        /// </summary>
        public void FadeOutAll(int fadeTimeMs)
        {
            SDL_mixer.Mix_FadeOutChannel(-1, fadeTimeMs);
            _channelMap.Clear();
        }

        /// <summary>
        /// 効果音を解放
        /// </summary>
        public void Dispose()
        {
            foreach (var sound in _soundEffects.Values)
            {
                SDL_mixer.Mix_FreeChunk(sound);
            }
            _soundEffects.Clear();
            _channelMap.Clear();
            SDL_mixer.Mix_CloseAudio();
            _initialized = false;
        }
    }
}



public static class SDL_mixer
{
    private const string SDL_MIXER_LIB = "SDL2_mixer.dll";

    // **定数の手動定義**
    public const ushort MIX_DEFAULT_FORMAT = 0x8010;  // AUDIO_S16LSB
    public const int MIX_MAX_VOLUME = 128;            // 最大音量

    // **SDL_mixer の初期化**
    [DllImport(SDL_MIXER_LIB, CallingConvention = CallingConvention.Cdecl)]
    public static extern int Mix_OpenAudio(int frequency, ushort format, int channels, int chunksize);

    [DllImport(SDL_MIXER_LIB, CallingConvention = CallingConvention.Cdecl)]
    public static extern void Mix_CloseAudio();

    // **音声データのロード**
    [DllImport(SDL_MIXER_LIB, CallingConvention = CallingConvention.Cdecl)]
    public static extern IntPtr Mix_LoadWAV(string file);

    [DllImport(SDL_MIXER_LIB, CallingConvention = CallingConvention.Cdecl)]
    public static extern void Mix_FreeChunk(IntPtr chunk);

    // **音声の再生**
    [DllImport(SDL_MIXER_LIB, CallingConvention = CallingConvention.Cdecl)]
    public static extern int Mix_PlayChannel(int channel, IntPtr chunk, int loops);

    // **音量の設定**
    [DllImport(SDL_MIXER_LIB, CallingConvention = CallingConvention.Cdecl)]
    public static extern int Mix_Volume(int channel, int volume);

    [DllImport(SDL_MIXER_LIB, CallingConvention = CallingConvention.Cdecl)]
    public static extern int Mix_VolumeChunk(IntPtr chunk, int volume);

    // **効果音の停止**
    [DllImport(SDL_MIXER_LIB, CallingConvention = CallingConvention.Cdecl)]
    public static extern void Mix_HaltChannel(int channel);

    // **フェードアウト**
    [DllImport(SDL_MIXER_LIB, CallingConvention = CallingConvention.Cdecl)]
    public static extern int Mix_FadeOutChannel(int channel, int ms);
}
