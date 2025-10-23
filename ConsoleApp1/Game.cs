using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using OpenTK.Graphics.OpenGL4;
using OpenTK.Mathematics;
using OpenTK.Windowing.Common;
using OpenTK.Windowing.Desktop;
using OpenTK.Windowing.GraphicsLibraryFramework;

namespace ConsoleApp1
{
    internal class Game : GameWindow
    {
        int width;
        int height;

        float[] vertices =
        {
            -0.5f, 0.5f, 0.0f, //TOP
            0.5f, 0.5f, 0.0f,//BL
            0.5f, -0.5f, 0.0f,
            -0.5f, -0.5f, 0.0f,

        };

        uint[] indices =
        {
            0, 1, 2, 2, 3, 0,

        };

        

        int vao; // stand for vertex array object
        int vbo; // stand for vertex buffer object
        int ebo;

        int shaderProgram;
        int shaderProgram2;


        public Game(int width, int height) : base(GameWindowSettings.Default, NativeWindowSettings.Default)
        {
            this.width = width;
            this.height = height;



            CenterWindow(new Vector2i(this.width, this.height));
        }

        protected override void OnResize(ResizeEventArgs e)
        {
            base.OnResize(e);

            GL.Viewport(0, 0, e.Width, e.Height);
            this.width = e.Width;
            this.height = e.Height;
        }

        protected override void OnLoad()
        {
            base.OnLoad();

            vao = GL.GenVertexArray();
            vbo = GL.GenBuffer();
            ebo = GL.GenBuffer();

            GL.BindVertexArray(vao);
            GL.BindBuffer(BufferTarget.ArrayBuffer,vbo);
            GL.BufferData(BufferTarget.ArrayBuffer, vertices.Length * sizeof(float), vertices, BufferUsageHint.StaticDraw);

            GL.BindBuffer(BufferTarget.ElementArrayBuffer,ebo);
            GL.BufferData(BufferTarget.ElementArrayBuffer, indices.Length * sizeof(uint), indices, BufferUsageHint.StaticDraw);
          
            GL.VertexAttribPointer(0, 3, VertexAttribPointerType.Float, false, 0 , 0);
            GL.EnableVertexAttribArray(0);

            shaderProgram = GL.CreateProgram();

            int vertexShader = GL.CreateShader(ShaderType.VertexShader);
            GL.ShaderSource(vertexShader, LoadShaderSource("Default.vert"));
            GL.CompileShader(vertexShader);

            int fragmentShader = GL.CreateShader(ShaderType.FragmentShader);
            GL.ShaderSource(fragmentShader, LoadShaderSource("Default.frag"));
            GL.CompileShader(fragmentShader);

            GL.AttachShader(shaderProgram, vertexShader);
            GL.AttachShader(shaderProgram, fragmentShader);
            GL.LinkProgram(shaderProgram);

            GL.DeleteShader(vertexShader);
            GL.DeleteShader (fragmentShader);

            shaderProgram2 = GL.CreateProgram();

            int vertexShader2 = GL.CreateShader(ShaderType.VertexShader);
            GL.ShaderSource(vertexShader2, LoadShaderSource("default2.vert"));
            GL.CompileShader(vertexShader2);

            int fragmentShader2 = GL.CreateShader(ShaderType.FragmentShader);
            GL.ShaderSource(fragmentShader2, LoadShaderSource("default2.frag"));
            GL.CompileShader(fragmentShader2);

            GL.AttachShader(shaderProgram2, vertexShader2);
            GL.AttachShader(shaderProgram2, fragmentShader2);
            GL.LinkProgram(shaderProgram2);

            GL.DeleteShader(vertexShader2);
            GL.DeleteShader(fragmentShader2);

        }

        protected override void OnUnload()
        {
            base.OnUnload();

            GL.DeleteVertexArray(vao);
            GL.DeleteBuffer(vbo);
            GL.DeleteProgram(shaderProgram);
        }

        protected override void OnRenderFrame(FrameEventArgs args)
        {
            GL.ClearColor(1.0f, 0.0f, 0.0f, 1.0f);
            GL.Clear(ClearBufferMask.ColorBufferBit);
            double timeValue = GLFW.GetTime();
            double colorValue = Math.Sin(timeValue) / 2.0f + 0.5f;

            int colorLocation = GL.GetUniformLocation(shaderProgram, "ourColor");

            GL.UseProgram(shaderProgram);
            GL.Uniform4(colorLocation, 0.0f, 0.0f, (float)colorValue, 1.0f);

            GL.BindVertexArray(vao);
            
            GL.DrawElements(PrimitiveType.Triangles, 6, DrawElementsType.UnsignedInt, 0);
           // GL.DrawArrays(PrimitiveType.Triangles, 0, 3);

            //GL.UseProgram(shaderProgram2);
            //GL.BindVertexArray(vao);
            //GL.DrawArrays(PrimitiveType.Triangles, 3, 6);

            Context.SwapBuffers();
            base.OnRenderFrame(args);
        }

        protected override void OnUpdateFrame(FrameEventArgs args)
        {
            base.OnUpdateFrame(args);
        }

        public static string LoadShaderSource(string filePath)
        {
            string shaderSource = "";

            try
            {
                using (StreamReader reader = new StreamReader("../../../Shaders/" + filePath)) 
                {
                    shaderSource = reader.ReadToEnd();
                }
            }
            catch (Exception e)
            {
                Console.WriteLine("Failed to load: " + e.Message);
            }

            return shaderSource;
        }


    }
}
