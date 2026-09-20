/*
 As constantes dos pré-processors estão nos arquivos ".csproj"
 desse projeto e da CG_Biblioteca.
*/

using CG_Biblioteca;
using OpenTK.Graphics.OpenGL4;
using OpenTK.Mathematics;
using OpenTK.Windowing.Common;
using OpenTK.Windowing.Desktop;
using OpenTK.Windowing.GraphicsLibraryFramework;
using System;
using System.Collections.Generic;
// using System.Diagnostics;

namespace gcgcg
{
  public class Mundo : GameWindow
  {
    private static Objeto mundo = null;

    private char rotuloAtual = '?';
    private Dictionary<char, Objeto> grafoLista = [];
    private Objeto objetoSelecionado = null;

    #region Joystick virtual
    private const double raioMaior = 0.3;
    private const double raioMenor = 0.1;
    // Centro do joystick deslocado em (raio, raio): o circulo maior fica tangente aos dois
    // eixos positivos, encostando na origem. Mesma posicao do executavel de referencia.
    private readonly Ponto4D centroMaior = new(raioMaior, raioMaior, 0);
    private Circulo circuloMenor = null;
    private Ponto pontoCentroMenor = null;
    private Retangulo retanguloBBoxInterna = null;
    #endregion
    private Transformacao4D matrizGrafo = new();

#if CG_Gizmo
    private readonly float[] _sruEixos =
    [
       0.0f,  0.0f,  0.0f, /* X- */      0.5f,  0.0f,  0.0f, /* X+ */
       0.0f,  0.0f,  0.0f, /* Y- */      0.0f,  0.5f,  0.0f, /* Y+ */
       0.0f,  0.0f,  0.0f, /* Z- */      0.0f,  0.0f,  0.5f  /* Z+ */
    ];
    private int _vertexBufferObject_sruEixos;
    private int _vertexArrayObject_sruEixos;

    // // FPS
    // private int frames = 0;
    // private Stopwatch stopwatch = new();
#endif

    private Shader _shaderVermelha;
    private Shader _shaderVerde;
    private Shader _shaderAzul;
    private Shader _shaderCiano;
    private Shader _shaderBranca;
    private Shader _shaderAmarela;

    public Mundo(GameWindowSettings gameWindowSettings, NativeWindowSettings nativeWindowSettings)
      : base(gameWindowSettings, nativeWindowSettings)
    {
      mundo ??= new Objeto(null, ref rotuloAtual); //padrão Singleton
    }

    protected override void OnLoad()
    {
      base.OnLoad();

      Utilitario.Diretivas();
#if CG_DEBUG      
      Console.WriteLine("Tamanho interno da janela de desenho: " + FramebufferSize.X + "x" + FramebufferSize.Y);
#endif

      GL.ClearColor(0.0f, 0.0f, 0.0f, 1.0f);

      #region Cores
      _shaderVermelha = new Shader("Shaders/shader.vert", "Shaders/shaderVermelha.frag");
      _shaderVerde = new Shader("Shaders/shader.vert", "Shaders/shaderVerde.frag");
      _shaderAzul = new Shader("Shaders/shader.vert", "Shaders/shaderAzul.frag");
      _shaderCiano = new Shader("Shaders/shader.vert", "Shaders/shaderCiano.frag");
      _shaderBranca = new Shader("Shaders/shader.vert", "Shaders/shaderBranca.frag");
      _shaderAmarela = new Shader("Shaders/shader.vert", "Shaders/shaderAmarela.frag");
      #endregion

#if CG_Gizmo
      #region Eixos: SRU  
      _vertexBufferObject_sruEixos = GL.GenBuffer();
      GL.BindBuffer(BufferTarget.ArrayBuffer, _vertexBufferObject_sruEixos);
      GL.BufferData(BufferTarget.ArrayBuffer, _sruEixos.Length * sizeof(float), _sruEixos, BufferUsageHint.StaticDraw);
      _vertexArrayObject_sruEixos = GL.GenVertexArray();
      GL.BindVertexArray(_vertexArrayObject_sruEixos);
      GL.VertexAttribPointer(0, 3, VertexAttribPointerType.Float, false, 3 * sizeof(float), 0);
      GL.EnableVertexAttribArray(0);
      #endregion

      // stopwatch.Start();
#endif

      #region Objetos: joystick virtual
      // Meio-lado da BBox INTERNA = quadrado inscrito no circulo maior: r * cos(45).
      double meioLadoBBox = Matematica.GerarPtosCirculoSimetrico(raioMaior);

      Circulo circuloMaior = new Circulo(mundo, ref rotuloAtual, raioMaior, centroMaior)
      {
        PrimitivaTipo = PrimitiveType.LineLoop,
        PrimitivaTamanho = 1,
        ShaderObjeto = _shaderBranca
      };

      retanguloBBoxInterna = new Retangulo(mundo, ref rotuloAtual,
                                           new Ponto4D(centroMaior.X - meioLadoBBox, centroMaior.Y - meioLadoBBox),
                                           new Ponto4D(centroMaior.X + meioLadoBBox, centroMaior.Y + meioLadoBBox))
      {
        PrimitivaTipo = PrimitiveType.LineLoop,
        PrimitivaTamanho = 1,
        ShaderObjeto = _shaderBranca
      };

      circuloMenor = new Circulo(mundo, ref rotuloAtual, raioMenor, new Ponto4D(centroMaior.X, centroMaior.Y, 0))
      {
        PrimitivaTipo = PrimitiveType.LineLoop,
        PrimitivaTamanho = 1,
        ShaderObjeto = _shaderBranca
      };

      pontoCentroMenor = new Ponto(mundo, ref rotuloAtual, new Ponto4D(centroMaior.X, centroMaior.Y, 0))
      {
        PrimitivaTipo = PrimitiveType.Points,
        PrimitivaTamanho = 10,
        ShaderObjeto = _shaderAmarela
      };
      // Comeca com o circulo MAIOR selecionado, como no executavel de referencia: assim a
      // BBox automatica (circunscrita, amarela, +-0.3) aparece junto do quadrado inscrito
      // (branco, +-0.212), que e justamente o contraste cobrado no exercicio.
      objetoSelecionado = circuloMaior;
      #endregion

#if CG_Privado
      #region Objeto: circulo - origem
      objetoSelecionado = new Circulo(mundo, ref rotuloAtual, 0.2)
      {
        ShaderObjeto = new Shader("Shaders/shader.vert", "Shaders/shaderAmarela.frag")
      };
      #endregion
      #region Objeto: circulo
      objetoSelecionado = new Circulo(mundo, ref rotuloAtual, 0.1, new Ponto4D(0.0, -0.5))
      {
        ShaderObjeto = new Shader("Shaders/shader.vert", "Shaders/shaderAmarela.frag")
      };
      #endregion
      #region Objeto: SrPalito  
      objetoSelecionado = new SrPalito(mundo, ref rotuloAtual);
      #endregion
      #region Objeto: SplineBezier
      objetoSelecionado = new SplineBezier(mundo, ref rotuloAtual);
      #endregion
      #region Objeto: SplineInter
      objetoSelecionado = new SplineInter(mundo, ref rotuloAtual);
      #endregion
#endif

    }

    protected override void OnRenderFrame(FrameEventArgs e)
    {
      base.OnRenderFrame(e);

      GL.Clear(ClearBufferMask.ColorBufferBit);
#if CG_DEBUG
      CheckGLError("Após GL.Clear");
#endif

      matrizGrafo.AtribuirIdentidade();
      mundo.Desenhar(matrizGrafo, objetoSelecionado);

#if CG_Gizmo
      Gizmo_Sru3D();

      // frames++;
      // if (stopwatch.ElapsedMilliseconds >= 1000)
      // {
      //   Console.WriteLine($"FPS: {frames}");
      //   frames = 0; 
      //   stopwatch.Restart();
      // }
#endif
      SwapBuffers();
    }

    protected override void OnUpdateFrame(FrameEventArgs e)
    {
      base.OnUpdateFrame(e);

      #region Teclado
      var estadoTeclado = KeyboardState;
      if (estadoTeclado.IsKeyPressed(Keys.Escape))
        Close();

      #region Teclado do enunciado: mover o centro do circulo menor
      const double passo = 0.01;
      if (estadoTeclado.IsKeyPressed(Keys.C)) MoverCentroMenor(0, +passo);
      if (estadoTeclado.IsKeyPressed(Keys.B)) MoverCentroMenor(0, -passo);
      if (estadoTeclado.IsKeyPressed(Keys.E)) MoverCentroMenor(-passo, 0);
      if (estadoTeclado.IsKeyPressed(Keys.D)) MoverCentroMenor(+passo, 0);
      #endregion

      #region Funções de apoio para o desenvolvimento. Não é do enunciado  
      if (estadoTeclado.IsKeyPressed(Keys.Space))
        objetoSelecionado = Grafocena.GrafoCenaProximo(mundo, objetoSelecionado, grafoLista);

      if (estadoTeclado.IsKeyPressed(Keys.F))
        Grafocena.GrafoCenaImprimir(mundo, grafoLista);
      if (estadoTeclado.IsKeyPressed(Keys.T))
      {
        if (objetoSelecionado != null)
          Console.WriteLine(objetoSelecionado);
        else
          Console.WriteLine("objetoSelecionado: MUNDO \n__________________________________\n");
      }

      if (estadoTeclado.IsKeyPressed(Keys.Right) && objetoSelecionado != null)
      {
        if (objetoSelecionado.PontosListaTamanho > 0)
        {
          objetoSelecionado.PontosAlterar(new Ponto4D(objetoSelecionado.PontosId(0).X + 0.005, objetoSelecionado.PontosId(0).Y, 0), 0);
          objetoSelecionado.ObjetoAtualizar();
        }
      }

      #endregion
      #endregion

      #region  Mouse
      int janelaLargura = FramebufferSize.X;
      int janelaAltura = FramebufferSize.Y;
      Ponto4D mousePonto = new(MousePosition.X, MousePosition.Y);
      Ponto4D sruPonto = Utilitario.NDC_TelaSRU(janelaLargura, janelaAltura, mousePonto);

      if (estadoTeclado.IsKeyPressed(Keys.LeftShift) && objetoSelecionado != null && objetoSelecionado.PontosListaTamanho > 0)
      {
        objetoSelecionado.PontosAlterar(sruPonto, 0);
        objetoSelecionado.ObjetoAtualizar();
      }

      #endregion
    }

    protected override void OnResize(ResizeEventArgs e)
    {
      base.OnResize(e);

#if CG_DEBUG      
      Console.WriteLine("Tamanho interno da janela de desenho: " + FramebufferSize.X + "x" + FramebufferSize.Y);
#endif
      GL.Viewport(0, 0, FramebufferSize.X, FramebufferSize.Y);
    }

    protected override void OnUnload()
    {
      mundo.OnUnload();

      GL.BindBuffer(BufferTarget.ArrayBuffer, 0);
      GL.BindVertexArray(0);
      GL.UseProgram(0);

#if CG_Gizmo
      GL.DeleteBuffer(_vertexBufferObject_sruEixos);
      GL.DeleteVertexArray(_vertexArrayObject_sruEixos);
#endif

      GL.DeleteProgram(_shaderVermelha.Handle);
      GL.DeleteProgram(_shaderVerde.Handle);
      GL.DeleteProgram(_shaderAzul.Handle);
      GL.DeleteProgram(_shaderCiano.Handle);
      GL.DeleteProgram(_shaderBranca.Handle);
      GL.DeleteProgram(_shaderAmarela.Handle);

      base.OnUnload();
    }

    /// <summary>
    /// Move o centro do circulo menor sem deixa-lo sair do circulo maior.
    /// Ordem exigida pelo enunciado:
    ///   1) teste pela BBox INTERNA (quadrado inscrito) do circulo maior -> aceite rapido;
    ///   2) so na coroa entre o quadrado e o circulo, distancia euclidiana AO QUADRADO (sem raiz).
    /// Todo canto do quadrado inscrito esta SOBRE o circulo, entao dentro do quadrado
    /// implica, por construcao, dentro do circulo.
    /// </summary>
    private void MoverCentroMenor(double dx, double dy)
    {
      Ponto4D ptoAtual = pontoCentroMenor.PontosId(0);
      Ponto4D ptoCandidato = new(ptoAtual.X + dx, ptoAtual.Y + dy, 0);

      bool dentro = Matematica.Dentro(retanguloBBoxInterna.Bbox(), ptoCandidato);
      if (!dentro)
        dentro = Matematica.DistanciaQuadrado(centroMaior, ptoCandidato) <= (raioMaior * raioMaior);

      if (!dentro)
        return;

      pontoCentroMenor.PontosAlterar(ptoCandidato, 0);
      circuloMenor.Atualizar(new Ponto4D(ptoCandidato.X, ptoCandidato.Y, 0));
    }

    private void Gizmo_Sru3D()
    {
#if CG_Gizmo
#if CG_OpenGL
      var transform = Matrix4.Identity;
      GL.BindVertexArray(_vertexArrayObject_sruEixos);
      // EixoX
      _shaderVermelha.SetMatrix4("transform", transform);
      _shaderVermelha.Use();
      GL.DrawArrays(PrimitiveType.Lines, 0, 2);
      // EixoY
      _shaderVerde.SetMatrix4("transform", transform);
      _shaderVerde.Use();
      GL.DrawArrays(PrimitiveType.Lines, 2, 2);
      // EixoZ
      _shaderAzul.SetMatrix4("transform", transform);
      _shaderAzul.Use();
      GL.DrawArrays(PrimitiveType.Lines, 4, 2);
#endif
#endif
    }

#if CG_DEBUG
    public static void CheckGLError(string message = "")
    {
        var error = GL.GetError();
        if (error != OpenTK.Graphics.OpenGL4.ErrorCode.NoError)
        {
            Console.WriteLine($"[OpenGL Error] {error} {message}");
        }
    }
#endif

  }
}
