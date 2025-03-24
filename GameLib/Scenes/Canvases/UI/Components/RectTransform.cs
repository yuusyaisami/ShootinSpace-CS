using GameLib_CS.GameLib.Scenes._Renderer;
using GameLib_CS.GameLib.Scenes.GameObjects.Components;
using OpenTK.Mathematics;

namespace GameLib_CS.GameLib.Scenes.Canvases.UI.Components
{
    public class RectTransform : UIComponent
    {
        // **ローカル座標**
        private Vector3 _localPosition = Vector3.Zero;
        private Vector3 _localRotation = Vector3.Zero;
        private Vector2 _localScale = Vector2.One;

        // **ワールド座標**
        public Vector3 GlobalPosition => CalculateGlobalPosition();
        public Vector3 GlobalRotation => CalculateGlobalRotation();
        public Vector2 GlobalScale => CalculateGlobalScale();

        // **アンカー (描写基準)**
        private Anchor _anchor = Anchor.TopLeft;
        private Vector2 _size = new Vector2(100, 100); // **UIのサイズ**

        private Matrix4 _cachedMatrix = Matrix4.Identity;
        private bool _isMatrixDirty = true; // **行列の更新フラグ**

        public Anchor Anchor
        {
            get => _anchor;
            set
            {
                _anchor = value;
                MarkDirty();
            }
        }

        public Vector2 Size
        {
            get => _size;
            set
            {
                _size = value;
                MarkDirty();
            }
        }

        // **ローカル座標の取得・設定**
        public Vector3 LocalPosition
        {
            get => _localPosition;
            set
            {
                _localPosition = value;
                MarkDirty();
            }
        }

        public Vector3 LocalRotation
        {
            get => _localRotation;
            set
            {
                _localRotation = value;
                MarkDirty();
            }
        }

        public Vector2 LocalScale
        {
            get => _localScale;
            set
            {
                _localScale = value;
                MarkDirty();
            }
        }

        public RectTransform? GetParentRectTransform()
        {
            return GetOwner().GetParent()?.GetComponent<RectTransform>();
        }

        // **ワールド座標の計算**
        private Vector3 CalculateGlobalRotation()
        {
            RectTransform? parentTransform = GetParentRectTransform();

            if (parentTransform == null)
            {
                return _localRotation;
            }

            // **親の回転行列を作成**
            Matrix4 parentRotationMatrix =
                Matrix4.CreateRotationX(MathHelper.DegreesToRadians(parentTransform.GlobalRotation.X)) *
                Matrix4.CreateRotationY(MathHelper.DegreesToRadians(parentTransform.GlobalRotation.Y)) *
                Matrix4.CreateRotationZ(MathHelper.DegreesToRadians(parentTransform.GlobalRotation.Z));

            // **ローカル回転を親の回転行列に適用**
            Vector3 transformedRotation = Vector3.TransformNormal(_localRotation, parentRotationMatrix);

            return parentTransform != null ? parentTransform.GlobalRotation + _localRotation : _localRotation;
        }

        // **修正: 位置補正を GlobalPosition の計算時にのみ適用**
        private Vector3 CalculateGlobalPosition()
        {
            RectTransform? parentTransform = GetParentRectTransform();

            // 親が存在しない場合は、アンカーオフセットだけを反映
            if (parentTransform == null)
            {
                return _localPosition + new Vector3(GetNormalizedAnchor() * _localScale);
            }

            // 親のスケールを考慮したアンカーオフセットを取得
            Vector2 parentAnchorOffset = parentTransform.GetNormalizedAnchor() * parentTransform.GlobalScale;

            // 親の位置＋親のアンカーオフセット（基準点を取得）
            Vector3 parentAnchorPosition = parentTransform.GlobalPosition;

            // 自身のアンカーオフセット（自身のサイズとスケールに基づく）
            Vector2 ownAnchorOffset = GetNormalizedAnchor() * GlobalScale;

            // ローカル位置を親の回転に合わせて回転
            Matrix4 parentRotationMatrix =
                Matrix4.CreateRotationX(MathHelper.DegreesToRadians(parentTransform.GlobalRotation.X)) *
                Matrix4.CreateRotationY(MathHelper.DegreesToRadians(parentTransform.GlobalRotation.Y)) *
                Matrix4.CreateRotationZ(MathHelper.DegreesToRadians(parentTransform.GlobalRotation.Z));

            Vector3 rotatedLocalPosition = Vector3.TransformPosition(_localPosition, parentRotationMatrix);

            // 最終的な位置 = 親アンカー基準点 + 回転済みのローカル位置 + 自身のアンカーオフセット
            return parentAnchorPosition + rotatedLocalPosition + new Vector3(ownAnchorOffset);
        }



        private Vector2 CalculateGlobalScale()
        {
            RectTransform? parentTransform = GetParentRectTransform();
            return parentTransform != null ? parentTransform.GlobalScale * _localScale : _localScale;
        }

        // **ポジション・回転・スケールを設定**
        public void SetPosition(Vector3 position, bool isGlobal = true)
        {
            if (isGlobal)
            {
                RectTransform? parentTransform = GetParentRectTransform();
                _localPosition = parentTransform != null ? position - parentTransform.GlobalPosition : position;
            }
            else
            {
                _localPosition = position;
            }
            MarkDirty();
        }

        public void SetRotation(Vector3 rotation, bool isGlobal = true)
        {
            RectTransform? parentTransform = GetParentRectTransform();
            Vector3 prevGlobalRotation = GlobalRotation;

            if (isGlobal)
            {
                _localRotation = parentTransform != null ? rotation - parentTransform.GlobalRotation : rotation;
            }
            else
            {
                _localRotation = rotation;
            }

            MarkDirty();

            // **親の回転が変わった場合、子の位置補正を適用**
            //if (parentTransform != null)
            //{
                AdjustPositionForParentRotation(prevGlobalRotation, parentTransform.GlobalRotation);
            //}
        }

        // **親の回転に応じて子の位置を補正**
        private void AdjustPositionForParentRotation(Vector3 prevRotation, Vector3 newRotation)
        {
            RectTransform? parentTransform = GetParentRectTransform();
            if (parentTransform == null) return;

            // **回転の変化量を計算**
            Vector3 rotationDelta = newRotation - prevRotation;

            // **現在のローカル座標を取得**
            Vector3 localPos = _localPosition;

            // **回転行列を適用**
            Matrix4 rotationMatrix = Matrix4.CreateRotationX(MathHelper.DegreesToRadians(rotationDelta.X)) *
                                     Matrix4.CreateRotationY(MathHelper.DegreesToRadians(rotationDelta.Y)) *
                                     Matrix4.CreateRotationZ(MathHelper.DegreesToRadians(rotationDelta.Z));

            // **ローカル座標を回転させて更新**
            Vector3 newLocalPos = Vector3.TransformPosition(localPos, rotationMatrix);
            _localPosition = newLocalPos;

            MarkDirty();
        }


        public void SetScale(Vector2 scale, bool isGlobal = true)
        {
            if (isGlobal)
            {
                RectTransform? parentTransform = GetParentRectTransform();
                _localScale = parentTransform != null ? scale / parentTransform.GlobalScale : scale;
            }
            else
            {
                _localScale = scale;
            }
            MarkDirty();
        }

        // **ワールド座標を更新**
        private void UpdateGlobalTransform()
        {
            foreach (var child in GetOwner().GetRootChildren())
            {
                RectTransform? childTransform = child.GetComponent<RectTransform>();
                if (childTransform != null)
                {
                    childTransform.UpdateGlobalTransform();
                }
            }
        }

        private Vector2 GetAnchorOffset()
        {
            return _anchor switch
            {
                Anchor.TopLeft => new Vector2(_size.X / 2, _size.Y / 2),
                Anchor.TopCenter => new Vector2(0, -_size.Y / 2),
                Anchor.TopRight => new Vector2(_size.X / 2, -_size.Y / 2),
                Anchor.MiddleLeft => new Vector2(-_size.X / 2, 0),
                Anchor.Center => Vector2.Zero,
                Anchor.MiddleRight => new Vector2(_size.X / 2, 0),
                Anchor.BottomLeft => new Vector2(-_size.X / 2, _size.Y / 2),
                Anchor.BottomCenter => new Vector2(0, _size.Y / 2),
                Anchor.BottomRight => new Vector2(_size.X / 2, _size.Y / 2),
                _ => Vector2.Zero
            };
        }
        // ここでは normalizedAnchor を返す関数を作る
        private Vector2 GetNormalizedAnchor()
        {
            return _anchor switch
            {
                Anchor.TopLeft => new Vector2(0, 0),
                Anchor.TopCenter => new Vector2(0.5f, 0),
                Anchor.TopRight => new Vector2(1, 0),
                Anchor.MiddleLeft => new Vector2(0, 0.5f),
                Anchor.Center => new Vector2(0.5f, 0.5f),
                Anchor.MiddleRight => new Vector2(1, 0.5f),
                Anchor.BottomLeft => new Vector2(0, 1),
                Anchor.BottomCenter => new Vector2(0.5f, 1),
                Anchor.BottomRight => new Vector2(1, 1),
                _ => new Vector2(0.5f, 0.5f)
            };
        }




        // **行列を取得（キャッシュあり）**
        public Matrix4 GetMatrix4()
        {
            if (_isMatrixDirty)
            {
                RecalculateMatrix();
            }
            return _cachedMatrix;
        }

        // **行列を再計算**
        private void RecalculateMatrix()
        {
            Vector3 globalPosition = GlobalPosition;
            Vector3 globalRotation = GlobalRotation;
            Vector2 globalScale = GlobalScale;

            Matrix4 translation = Matrix4.CreateTranslation(globalPosition + new Vector3(GetAnchorOffset().X, GetAnchorOffset().Y, 0f));
            Matrix4 rotation = Matrix4.CreateRotationX(MathHelper.DegreesToRadians(globalRotation.X)) *
                               Matrix4.CreateRotationY(MathHelper.DegreesToRadians(globalRotation.Y)) *
                               Matrix4.CreateRotationZ(MathHelper.DegreesToRadians(globalRotation.Z));
            Matrix4 scale = Matrix4.CreateScale(globalScale.X, -globalScale.Y, 1.0f);

            _cachedMatrix = scale * rotation * translation;
            _isMatrixDirty = false; // **更新完了**
        }

        // **行列の更新フラグを設定**
        private void MarkDirty()
        {
            _isMatrixDirty = true;
            // **子オブジェクトも影響を受けるため、再帰的にフラグを設定**
            foreach (var child in GetOwner().GetRootChildren())
            {
                RectTransform? childTransform = child.GetComponent<RectTransform>();
                if (childTransform != null)
                {
                    childTransform.MarkDirty();
                }
            }
        }
    }
}