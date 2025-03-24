using GameLib_CS.GameLib.Manager;
using GameLib_CS.GameLib.Scenes.GameObjects;
using GameLib_CS.GameLib.Scenes.GameObjects.Components;
using OpenTK.Mathematics;   
using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading.Tasks;

namespace GameLib_CS.Shooting.Scenes.MainGameScene.GameObjects.Fields.BackGrounds
{
    internal class BackGround : GameObject
    {
        private float _parallaxFactor = 0.5f;
        private float _parallaxSpeed = -100f;
        private float _parallaxZFactor = 200f;
        private int _numTextures = 2;
        private int _numOverride = 1; // テレポートの位置を調性できる
        private Vector2 _sizeFactor = new Vector2(1.75f, 1.75f);
        private Vector2 _textureSize;
        private string _texturePath = "images/123.jpg";
        private Color4 _color = Color4.White;

        private List<GameObject> _backTextures = new();
        public Color4 GetColor() => _color;
        public override void Load()
        {
            base.Load();
            SetNumTexture(_numTextures);
            SetLayer(-10);
        }
        public void SetNumOverride(int num)
        {
            _numOverride = num;
        }

        // 背景テクスチャの数を設定し、再構築
        public void SetNumTexture(int num)
        {
            // 古いテクスチャを削除
            foreach (var textureObject in _backTextures)
                RemoveChild(textureObject.Name);
            _backTextures.Clear();

            _numTextures = num;
            UpdateTextureSize();

            for (int i = 0; i < _numTextures; i++)
            {
                var textureObject = AddChild<TextureObject>($"Texture_{i}");
                var sprite = textureObject.AddComponent<Sprite>();
                sprite.SetSize(_textureSize);
                sprite.SetTexture(_texturePath);
                sprite.SetColor(_color);
                sprite.SetLayer(-1);

                textureObject.GetTransform().LocalPosition = new Vector3(
                    i * _textureSize.X,
                    0f,
                    CalculateZPosition());

                _backTextures.Add(textureObject);
            }
        }

        // テクスチャサイズ更新（画面サイズ基準）
        private void UpdateTextureSize()
        {
            var canvasSize = GetScene().GetCanvas().GetCanvasSize();
            _textureSize = new Vector2(
                canvasSize.X * _sizeFactor.X,
                canvasSize.Y * _sizeFactor.Y);
        }

        // Z位置をパララックスに応じて計算
        private float CalculateZPosition()
        {
            return ((2 / _parallaxFactor) - 1) * _parallaxZFactor;
        }

        // 色設定を即座に反映
        public void SetColor(Color4 color)
        {
            _color = color;
            foreach (var tex in _backTextures)
                tex.GetComponent<Sprite>().SetColor(_color);
        }

        // パララックスの強さ、速度を設定
        public void SetParallax(float factor, float z = 200f, float speed = -100f)
        {
            _parallaxFactor = factor;
            _parallaxZFactor = z;
            _parallaxSpeed = speed;

            // Z位置を再計算して更新
            foreach (var tex in _backTextures)
                tex.GetTransform().LocalPosition = new Vector3(
                    tex.GetTransform().LocalPosition.X,
                    tex.GetTransform().LocalPosition.Y,
                    CalculateZPosition());
        }

        // サイズファクターを更新（テクスチャサイズを即座に変更）
        public void SetSizeFactor(float sizeX, float sizeY)
        {
            _sizeFactor = new Vector2(sizeX, sizeY);
            UpdateTextureSize();

            for (int i = 0; i < _backTextures.Count; i++)
            {
                var tex = _backTextures[i];
                tex.GetComponent<Sprite>().SetSize(_textureSize);
                tex.GetTransform().LocalPosition = new Vector3(
                    i * _textureSize.X,
                    0f,
                    CalculateZPosition());
            }
        }

        // テクスチャを設定・即座に反映
        public void SetTexture(string path)
        {
            _texturePath = path;
            foreach (var tex in _backTextures)
                tex.GetComponent<Sprite>().SetTexture(path);
        }

        public override void Update()
        {
            base.Update();
            UpdateParallaxMovement();
        }

        // 背景移動（ループ処理込み）
        private void UpdateParallaxMovement()
        {
            float deltaX = _parallaxSpeed * _parallaxFactor * SDLTimer.DeltaTime;

            foreach (var tex in _backTextures)
            {
                var pos = tex.GetTransform().LocalPosition;
                pos.X += deltaX;

                // 画面外に出たら反対側に移動（左方向への移動前提）
                if (pos.X <= -_textureSize.X)
                    pos.X += _textureSize.X * _numTextures * _numOverride;

                tex.GetTransform().LocalPosition = pos;
            }
        }

        // 追加機能：パララックスを上下方向にも対応させる
        public void SetVerticalParallax(float verticalSpeed)
        {
            _verticalSpeed = verticalSpeed;
        }
        private float _verticalSpeed = 0f; // 上下方向の速度（追加機能）

        // 上下方向のパララックス（追加）
        private void UpdateVerticalParallax()
        {
            if (_verticalSpeed == 0f) return;

            float deltaY = _verticalSpeed * _parallaxFactor * SDLTimer.DeltaTime;

            foreach (var tex in _backTextures)
            {
                var pos = tex.GetTransform().LocalPosition;
                pos.Y += deltaY;

                // 縦方向のループ処理
                if (pos.Y <= -_textureSize.Y)
                    pos.Y += _textureSize.Y * _numTextures;
                else if (pos.Y >= _textureSize.Y * (_numTextures - 1))
                    pos.Y -= _textureSize.Y * _numTextures;

                tex.GetTransform().LocalPosition = pos;
            }
        }
    }

}
