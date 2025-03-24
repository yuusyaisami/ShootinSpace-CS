using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GameLib_CS
{
    using System;
    using System.IO;
    using OpenTK.Graphics.OpenGL4;
    using OpenTK.Mathematics;
    using OpenTK.Windowing.Desktop;

    public class Shader
    {
        public int Handle { get; private set; }
        private static int _currentShader = 0;  // ⭐ 現在使用中のシェーダーを記録

        public Shader(string vertexPath, string fragmentPath)
        {
            // シェーダーコードをファイルから読み込む
            string vertexCode = File.ReadAllText(vertexPath, Encoding.UTF8);
            string fragmentCode = File.ReadAllText(fragmentPath, Encoding.UTF8);

            // シェーダーをコンパイル
            int vertexShader = GL.CreateShader(ShaderType.VertexShader);
            GL.ShaderSource(vertexShader, vertexCode);
            GL.CompileShader(vertexShader);
            CheckShaderCompilation(vertexShader, "VERTEX");

            int fragmentShader = GL.CreateShader(ShaderType.FragmentShader);
            GL.ShaderSource(fragmentShader, fragmentCode);
            GL.CompileShader(fragmentShader);
            CheckShaderCompilation(fragmentShader, "FRAGMENT");

            // シェーダープログラムの作成
            Handle = GL.CreateProgram();
            GL.AttachShader(Handle, vertexShader);
            GL.AttachShader(Handle, fragmentShader);
            GL.LinkProgram(Handle);
            CheckProgramLinking(Handle);

            // シェーダーオブジェクトを削除（リンク後は不要）
            GL.DeleteShader(vertexShader);
            GL.DeleteShader(fragmentShader);
        }

        private void CheckShaderCompilation(int shader, string type)
        {
            GL.GetShader(shader, ShaderParameter.CompileStatus, out int success);
            if (success == 0)
            {
                string infoLog = GL.GetShaderInfoLog(shader);
                Console.WriteLine($"ERROR::SHADER_COMPILATION_ERROR of type: {type}\n{infoLog}\n");
            }
        }

        private void CheckProgramLinking(int program)
        {
            GL.GetProgram(program, GetProgramParameterName.LinkStatus, out int success);
            if (success == 0)
            {
                string infoLog = GL.GetProgramInfoLog(program);
                Console.WriteLine($"ERROR::PROGRAM_LINKING_ERROR\n{infoLog}\n");

                // 🚨 無効なプログラムとしてマークする
                Handle = 0;
            }
        }


        public void Use()
        {
            if (Handle == 0)
            {
                Console.WriteLine("❌ Cannot use shader: program was not linked successfully.");
                return;
            }
            // **現在のシェーダーがすでに使われている場合は切り替えない**
            if (_currentShader != Handle)
            {
                GL.UseProgram(Handle);
                _currentShader = Handle;
            }
        }

        public void SetBool(string name, bool value)
        {
            int location = GL.GetUniformLocation(Handle, name);
            GL.Uniform1(location, value ? 1 : 0);
        }
        public void SetInt(string name, int value)
        {
            int location = GL.GetUniformLocation(Handle, name);
            GL.Uniform1(location, value);
        }

        public void SetFloat(string name, float value)
        {
            int location = GL.GetUniformLocation(Handle, name);
            GL.Uniform1(location, value);
        }

        public void SetVector2(string name, Vector2 value)
        {
            int location = GL.GetUniformLocation(Handle, name);
            GL.Uniform2(location, value);
        }

        public void SetVector3(string name, Vector3 value)
        {
            int location = GL.GetUniformLocation(Handle, name);
            GL.Uniform3(location, value);
        }

        public void SetVector4(string name, Vector4 value)
        {
            int location = GL.GetUniformLocation(Handle, name);
            GL.Uniform4(location, value);
        }

        public void SetMatrix4(string name, Matrix4 matrix)
        {
            int location = GL.GetUniformLocation(Handle, name);
            GL.UniformMatrix4(location, false, ref matrix);
        }

        public void Delete()
        {
            GL.DeleteProgram(Handle);
        }
    }

}
