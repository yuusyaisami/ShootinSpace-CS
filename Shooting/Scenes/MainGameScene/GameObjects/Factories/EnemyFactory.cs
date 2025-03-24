using GameLib_CS.GameLib.Scenes.GameObjects;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;

namespace GameLib_CS.Shooting.Scenes.MainGameScene.GameObjects.Factories
{
    internal class EnemyFactory
    {
        private int _id = 0;
        private static EnemyFactory _instance;
        public static EnemyFactory Instance => _instance ??= new EnemyFactory();
        private Dictionary<string, Type> _enemyTypes = new Dictionary<string, Type>();
        /// <summary>
        /// 敵の種類を登録
        /// </summary>
        public void Register<T>(string name) where T : Enemy, new()
        {
            if (!_enemyTypes.ContainsKey(name))
            {
                _enemyTypes[name] = typeof(T);
            }
        }

        /// <summary>
        /// 登録された名前から敵を生成
        /// </summary>
        public Enemy CreateEnemy(GameObject parent, string name)
        {
            if (_enemyTypes.TryGetValue(name, out Type type))
            {
                // **適切なジェネリックメソッドを取得**
                MethodInfo method = parent.GetType().GetMethods()
                    .Where(m => m.Name == "AddChild" && m.IsGenericMethod)
                    .Where(m =>
                        m.GetParameters().Length == 2 &&
                        m.GetParameters()[0].ParameterType == typeof(string) &&
                        m.GetParameters()[1].ParameterType == typeof(object[]))
                    .FirstOrDefault();

                if (method == null)
                {
                    throw new MissingMethodException($"Method 'AddChild<T>(string, params object[])' not found in {parent.GetType()}");
                }

                // **ジェネリックメソッドの型を適用**
                MethodInfo genericMethod = method.MakeGenericMethod(type);

                // **メソッドの実行**
                Enemy enemy = (Enemy)genericMethod.Invoke(parent, new object[] { $"Enemy{_id++}", new object[0] });

                return enemy;
            }

            throw new ArgumentException($"Enemy type '{name}' is not registered.");
        }
    }
}

