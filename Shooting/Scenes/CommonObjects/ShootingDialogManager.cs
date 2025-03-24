using GameLib_CS.GameLib.Scenes.Canvases.UI.UIObjects;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading.Tasks;
using OpenTK.Mathematics;
using Steamworks;
namespace GameLib_CS.Shooting.Scenes.CommonObjects
{
    internal class ShootingDialogManager : DialogManager
    {
        private List<(string m, int t_i, int i_i)> messages = new List<(string m, int t_i, int i_i)>();
        public override void Load()
        {
            base.Load();
            SetActive(false);
            SetDialog<ShootingDialog>("dialog");
            GetBackGround().SetTexture("images/BackGround2.png");
            GetBackGround().SetSize(1920f - 90f * 2f, 300f);
            GetBackGround().GetRectTransform().LocalPosition = new Vector3(90f, 700f, 0);
            GetBackGround().SetColor(new Color4(1f, 1f, 1f, 0.75f));
        }
            public enum FaceType
        {
            Normal,
            Smail,
            Troubled,
            Lament,
            Other1,
            Other2,
            Other3

        }
        public void InitIntro2()
        {
            messages.Clear();
            messages.Add(("永遠に続く退屈な旅だと思っていたのにな...", 1, -1));
            messages.Add(("目前の惑星はかつて知的生命体が存在した惑星だ。現在は全滅したとのデータがあるが、油断は禁物だ。", 0, 0));
            messages.Add(("…あの「ジェノサイド事件」と関係が？", 1, -1));
            messages.Add(("その話をする必要はない。なお、ゼノン04機体の回収も命じる。迅速に回収し、問題の解析はこちらで行う。", 0, -1));
            messages.Add(("(ゼノン04か…初期型の旧式モデルだったはずだが、まだ稼働していたのか？)", 1, -1));
            messages.Add(("了解しました、任務を開始します。", 1, 3));
        }

        public void InitIntro3()
        {
            messages.Clear();
            messages.Add(("移動はWASDです。射撃はClick", 1, 2));
            messages.Add(("触れれば即座に機体が溶解します。慎重に進みましょう。", 1, 1));
            messages.Add(("低速推進モード(Shiftキー)で機体の移動速度を低下させれます。", 1, 1));
            messages.Add(("3回攻撃を耐えられます。4回目でゲームオーバーです。", 1, 1));
            messages.Add(("またDirectInputの入力を受け付けます。PSやSwitchでのコントローラーでプレイ可能です(XInputにもおそらく対応)", 1, 2));
        }

        public void InitIntro4()
        {
            messages.Clear();
            messages.Add(("どういうこと？メトロイドの挙動が妙に不自然だわ…。", 1, 0));
            messages.Add(("まるで意志を持って動いているよう…。", 1, 0));
            messages.Add(("ガ、ガガ…エネ…エネ…", 2, 0));
        }
        public void InitIntro5()
        {
            messages.Clear();
            messages.Add(("な、何！？メトロイドが変形した！？", 1, 2));
            messages.Add(("エネ、エネミー発見。排除を開始する。", 2, 0));
            messages.Add(("メトロイドじゃないわ！惑星防衛用の擬態ドローンだ！", 1, 2));
            messages.Add(("ちょうどいい、少し体を慣らす相手になってもらうわ！", 1, 4));
        }
        public void InitIntro1()
        {
            messages.Clear();
            messages.Add(("こちら統合宇宙連合司令部。ストライカーズ404、応答せよ。", 0, -1));
            messages.Add(("こちらストライカーズ404。明瞭に受信しています。", 1, 0));
            messages.Add(("オメガシグナルが発信されてから、既に48時間が経過した。", 0, -1));
            messages.Add(("調査に派遣した探索船ゼノン04が突如通信を絶ち、完全に消息を絶った。", 0, -1));
            messages.Add(("(コールドスリープから覚醒したばかりだというのに、また厄介な仕事か...)", 1, -1));
            messages.Add(("久々の任務ですね。腕が鳴りますよ。", 1, 3));
            messages.Add(("通信途絶の直前、ゼノン04に何か異常は報告されていましたか？", 1, 0));
            messages.Add(("いや、それが何もないのだ。まるで最初から存在しなかったかのように、突然消えた。", 0, -1));
            messages.Add(("なるほど…。座標を送ってください。直ちに現地へ向かいます。", 1, -1));
            messages.Add(("いや、その必要はない。", 0, -1));
            messages.Add(("…なぜです？", 1, 1));
            messages.Add(("目の前に見えている惑星が、その調査対象だからだ。", 0, -1));
            messages.Add(("……え？", 1, 0));
        }

        public override IEnumerator Conversation()
        {
            IsPeriod = false;
            foreach ((string m, int id, int icon) talk in messages)
            {
                StartCoroutine(TalkCoroutine(talk.m, talk.id, talk.icon));
                IsTalking = true;
                while (IsTalking) yield return null;
            }
            IsPeriod = true;
            SetActive(false);
        }
    }
}
